using Microsoft.Extensions.DependencyInjection;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui;

public partial class App
{
    partial void ProcessLaunchNotification()
    {
        _ = _services.GetRequiredService<PushNotificationService>().DrainPendingNotificationsAsync();
    }
}
