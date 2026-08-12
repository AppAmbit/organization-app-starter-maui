using Microsoft.Extensions.DependencyInjection;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        _services = services;
        services.GetRequiredService<AppSession>().SessionEvent += OnSessionEvent;
    }

    private void OnSessionEvent(AuthSessionEvent evt)
    {
        if (evt == AuthSessionEvent.RemotelyInvalidated)
        {
            _ = MainThread.InvokeOnMainThreadAsync(async () =>
            {
                await Shell.Current.GoToAsync($"//{nameof(Views.Auth.AuthGatePage)}");
                await Shell.Current.DisplayAlertAsync(
                    "Session Expired",
                    "Your session was closed. You signed in on another device.",
                    "OK");
            });
        }
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(_services.GetRequiredService<AppShell>());
        var appSession = _services.GetRequiredService<AppSession>();

        _ = RestoreSessionAsync();
        ProcessLaunchNotification();

        window.Resumed += (_, _) =>
        {
            var push = _services.GetRequiredService<PushNotificationService>();
            _ = push.DrainPendingNotificationsAsync();
            push.NotifyRefresh();
            _ = CheckSessionOnResumeAsync(appSession);
        };

        return window;
    }

    partial void ProcessLaunchNotification();

    private async Task CheckSessionOnResumeAsync(AppSession session)
    {
        var isValid = await session.CheckSessionOnResumeAsync();
        if (isValid) return;

        var sessionService = _services.GetRequiredService<ISessionService>();
        var local = await sessionService.GetLocalSessionAsync();

        await Task.WhenAll(
            Task.Run(() => sessionService.ClearLocalSession()),
            local is not null
                ? sessionService.DeleteSessionAsync(local.Token)
                : Task.CompletedTask,
            SafeAsync(() => _services.GetRequiredService<NotificationStore>().ClearAsync()),
            Task.Run(() => _services.GetRequiredService<AnalyticsService>().UserLoggedOut())
        );

        session.EmitSessionEvent(AuthSessionEvent.RemotelyInvalidated);
        session.SetUser(null);
    }

    private static async Task SafeAsync(Func<Task> action)
    {
        try { await action(); } catch { }
    }

    private async Task RestoreSessionAsync()
    {
        var session = _services.GetRequiredService<AppSession>();
        var sessionService = _services.GetRequiredService<ISessionService>();

        try
        {
            var result = await sessionService.RestoreSessionAsync();
            if (result is not null)
            {
                session.SetUser(result.User);
                session.SetLoading(false);

                var valid = await result.OnInvalidated;
                if (!valid)
                {
                    sessionService.ClearLocalSession();
                    session.EmitSessionEvent(AuthSessionEvent.RemotelyInvalidated);
                    session.SetUser(null);
                }
            }
            else
            {
                session.SetLoading(false);
            }
        }
        catch
        {
            session.SetLoading(false);
        }
    }
}
