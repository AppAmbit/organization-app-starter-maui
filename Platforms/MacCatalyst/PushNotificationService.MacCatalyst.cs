namespace organization_app_starter_maui.Services;

public partial class PushNotificationService
{
    public partial void RegisterPlatformListeners() { }

    public partial Task RequestPermissionAndEnableAsync() => Task.CompletedTask;

    public partial void ApplyEnabledState(bool enabled) { }

    public partial Task DrainPendingNotificationsAsync() => Task.CompletedTask;
}
