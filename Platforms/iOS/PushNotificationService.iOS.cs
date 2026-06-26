using AppAmbit.PushNotifications;

namespace organization_app_starter_maui.Services;

public partial class PushNotificationService
{
    public partial void RegisterPlatformListeners() { }

    public partial async Task RequestPermissionAndEnableAsync()
    {
        if (PushNotifications.HasNotificationPermission())
        {
            PushNotifications.SetNotificationsEnabled(true);
            return;
        }

        var tcs = new TaskCompletionSource<bool>();
        PushNotifications.RequestNotificationPermission(callback: granted => tcs.TrySetResult(granted));
        var granted = await tcs.Task;
        if (granted)
            PushNotifications.SetNotificationsEnabled(true);
    }

    public partial void ApplyEnabledState(bool enabled)
    {
        PushNotifications.SetNotificationsEnabled(enabled);
    }
}
