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
        _ = RestoreSessionAsync();

        ProcessLaunchNotification();

        window.Resumed += (_, _) =>
            _services.GetRequiredService<PushNotificationService>().NotifyRefresh();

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
                    session.SetUser(null);
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await Shell.Current.GoToAsync($"//{nameof(Views.Auth.AuthGatePage)}");
                    });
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
