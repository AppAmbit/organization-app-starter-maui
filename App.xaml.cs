using Microsoft.Extensions.DependencyInjection;
using organization_app_starter_maui.Services;
#if ANDROID
using AppAmbit.PushNotifications;
#endif

namespace organization_app_starter_maui;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        _services = services;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(_services.GetRequiredService<AppShell>());
        var appSession = _services.GetRequiredService<AppSession>();

        _ = RestoreSessionAsync();
        ProcessLaunchNotification();

        appSession.SessionEvent += evt =>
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
        };

        window.Resumed += (_, _) =>
        {
            _services.GetRequiredService<PushNotificationService>().NotifyRefresh();
            _ = CheckSessionOnResumeAsync(appSession);
        };

        return window;
    }

    private void ProcessLaunchNotification()
    {
#if ANDROID
        var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
        if (activity?.Intent != null)
            PushNotifications.Android.HandleNotificationOpened(activity.Intent);
#endif
    }

    private async Task CheckSessionOnResumeAsync(AppSession session)
    {
        var isValid = await session.CheckSessionOnResumeAsync();
        if (isValid) return;

        var sessionService = _services.GetRequiredService<SessionService>();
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
        var sessionService = _services.GetRequiredService<SessionService>();

        try
        {
            var result = await sessionService.RestoreSessionAsync();
            if (result is not null)
            {
                session.SetUser(result.User);
                session.SetLoading(false);

                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Shell.Current.GoToAsync("//Main");
                });

                var valid = await result.OnInvalidated;
                if (!valid)
                {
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
