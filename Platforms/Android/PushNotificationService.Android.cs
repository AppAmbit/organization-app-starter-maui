using AppAmbit.PushNotifications;
using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services;

public partial class PushNotificationService
{
    public partial void RegisterPlatformListeners()
    {
        PushNotifications.Android.SetBackgroundListener(payload => OnPayloadReceived(payload, NotificationSource.Background));
    }

    public partial async Task RequestPermissionAndEnableAsync()
    {
        var context = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity!;

        if (PushNotifications.HasNotificationPermission(context))
        {
            PushNotifications.SetNotificationsEnabled(true, context);
            return;
        }

        if (OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            var status = await Permissions.RequestAsync<Permissions.PostNotifications>();
            if (status == PermissionStatus.Granted)
                PushNotifications.SetNotificationsEnabled(true, context);
        }
        else
        {
            var tcs = new TaskCompletionSource<bool>();
            PushNotifications.RequestNotificationPermission(context, granted => tcs.TrySetResult(granted));
            var granted = await tcs.Task;
            if (granted)
                PushNotifications.SetNotificationsEnabled(true, context);
        }
    }

    public partial void ApplyEnabledState(bool enabled)
    {
        var context = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity!;
        PushNotifications.SetNotificationsEnabled(enabled, context);
    }

    public partial Task DrainPendingNotificationsAsync() => Task.CompletedTask;
}
