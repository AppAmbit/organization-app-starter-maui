using AppAmbit.PushNotifications;
using Foundation;
using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services;

public partial class PushNotificationService
{
    private const string AppGroupId = "group.com.AppAmbit.TestAppSwift";
    private const string PendingNotificationsKey = "com.appambit.pendingNotifications";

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

    public partial async Task DrainPendingNotificationsAsync()
    {
        var defaults = new NSUserDefaults(AppGroupId, NSUserDefaultsType.SuiteName);
        var pending = defaults.ArrayForKey(PendingNotificationsKey);
        if (pending is null || pending.Length == 0)
            return;

        defaults.RemoveObject(PendingNotificationsKey);

        foreach (var item in pending)
        {
            if (item is not NSDictionary entry)
                continue;

            var title = (entry["title"] as NSString)?.ToString();
            var body = (entry["body"] as NSString)?.ToString();
            var imageUrl = (entry["imageUrl"] as NSString)?.ToString();

            var data = new Dictionary<string, string>();
            if (entry["data"] is NSDictionary dataDict)
            {
                foreach (var pair in dataDict)
                    data[pair.Key.ToString() ?? string.Empty] = pair.Value?.ToString() ?? string.Empty;
            }

            long? receivedAt = DateTimeOffset.TryParse((entry["receivedAt"] as NSString)?.ToString(), out var parsed)
                ? parsed.ToUnixTimeMilliseconds()
                : null;

            await _store.SaveAsync(title, body, imageUrl, data, NotificationSource.Background, receivedAt);
        }

        NotifyRefresh();
    }
}
