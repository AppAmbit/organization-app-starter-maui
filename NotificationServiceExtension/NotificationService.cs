using AppAmbit.PushNotifications;
using Foundation;
using UserNotifications;

namespace organization_app_starter_maui.NotificationServiceExtension;

/// <summary>Persists incoming push payloads to shared App Group storage so the main
/// app can list them in the Notifications tab even when the push arrived while the
/// app was killed/backgrounded (mirrors the Android behaviour where the background
/// listener writes straight to the local notification store).</summary>
[Register("NotificationService")]
public sealed class NotificationService : AppAmbitNotificationServiceExtension
{
    private const string AppGroupId = "group.com.AppAmbit.TestAppSwift";
    private const string PendingNotificationsKey = "com.appambit.pendingNotifications";
    private const int MaxStored = 50;

    protected override void HandlePayload(AppAmbitNotificationData notification, UNMutableNotificationContent content)
    {
        var defaults = new NSUserDefaults(AppGroupId, NSUserDefaultsType.SuiteName);

        var entry = new NSMutableDictionary
        {
            ["receivedAt"] = new NSString(DateTime.UtcNow.ToString("o")),
            ["data"] = StringifyData(notification.Data),
        };
        if (!string.IsNullOrEmpty(notification.Title)) entry["title"] = new NSString(notification.Title);
        if (!string.IsNullOrEmpty(notification.Body)) entry["body"] = new NSString(notification.Body);
        if (!string.IsNullOrEmpty(notification.ImageUrl)) entry["imageUrl"] = new NSString(notification.ImageUrl);

        var list = new NSMutableArray();
        foreach (var existing in defaults.ArrayForKey(PendingNotificationsKey) ?? [])
            list.Add(existing);

        list.Insert(entry, 0);
        while (list.Count > MaxStored)
            list.RemoveLastObject();

        defaults[PendingNotificationsKey] = list;
        defaults.Synchronize();
    }

    private static NSDictionary StringifyData(NSDictionary data)
    {
        var result = new NSMutableDictionary();
        foreach (var pair in data)
        {
            var key = pair.Key.ToString() ?? string.Empty;
            if (key == "aps")
                continue;
            result[key] = new NSString(pair.Value?.ToString() ?? string.Empty);
        }
        return result;
    }
}
