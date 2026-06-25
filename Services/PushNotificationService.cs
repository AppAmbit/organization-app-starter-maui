using AppAmbit.PushNotifications;
using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services;

/// <summary>Wraps `com.AppAmbit.PushNotifications` and persists incoming
/// notifications into <see cref="NotificationStore"/> — ports the listener wiring
/// from `src/context/NotificationsContext.tsx`.</summary>
public class PushNotificationService
{
    private readonly NotificationStore _store;
    private readonly AnalyticsService _analytics;
    private bool _listenersRegistered;

    public event Action? NotificationsChanged;

    public PushNotificationService(NotificationStore store, AnalyticsService analytics)
    {
        _store = store;
        _analytics = analytics;
    }

    public bool IsNotificationsEnabled(object context) =>
        PushNotifications.IsNotificationsEnabled(context);

    public bool HasNotificationPermission(object context) =>
        PushNotifications.HasNotificationPermission(context);

    public void SetNotificationsEnabled(bool enabled, object context) =>
        PushNotifications.SetNotificationsEnabled(enabled, context);

    public void SetNotificationsEnabled(bool enabled) =>
        PushNotifications.SetNotificationsEnabled(enabled);

    public void RequestNotificationPermission(object context, Action<bool> callback) =>
        PushNotifications.RequestNotificationPermission(context, callback);

    public void RegisterListeners()
    {
        if (_listenersRegistered)
            return;
        _listenersRegistered = true;

        PushNotifications.SetForegroundListener(payload => OnPayloadReceived(payload, NotificationSource.Foreground));

        PushNotifications.SetOpenedListener(payload =>
        {
            _analytics.NotificationOpened(payload.Title ?? string.Empty, payload.Body ?? string.Empty);
            OnPayloadReceived(payload, NotificationSource.Opened);
        });

#if ANDROID
        PushNotifications.Android.SetBackgroundListener(payload => OnPayloadReceived(payload, NotificationSource.Background));
#endif
    }

    public void NotifyRefresh() => NotificationsChanged?.Invoke();

    /// <summary>Ports the permission flow from Flutter's AppShell.initState —
    /// checks existing permission, requests if needed, then enables push.</summary>
    public async Task RequestPermissionAndEnableAsync()
    {
#if ANDROID
        var context = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity!;

        if (PushNotifications.HasNotificationPermission(context))
        {
            await Task.Delay(2000);
            PushNotifications.SetNotificationsEnabled(true, context);
            return;
        }

        if (OperatingSystem.IsAndroidVersionAtLeast(33))
        {
            var status = await Permissions.RequestAsync<Permissions.PostNotifications>();
            if (status == PermissionStatus.Granted)
            {
                await Task.Delay(2000);
                PushNotifications.SetNotificationsEnabled(true, context);
            }
        }
        else
        {
            var tcs = new TaskCompletionSource<bool>();
            PushNotifications.RequestNotificationPermission(context, granted => tcs.TrySetResult(granted));
            var granted = await tcs.Task;
            if (granted)
            {
                await Task.Delay(2000);
                PushNotifications.SetNotificationsEnabled(true, context);
            }
        }
#elif IOS
        if (PushNotifications.HasNotificationPermission())
        {
            await Task.Delay(2000);
            PushNotifications.SetNotificationsEnabled(true);
            return;
        }

        var tcsIos = new TaskCompletionSource<bool>();
        PushNotifications.RequestNotificationPermission(callback: granted => tcsIos.TrySetResult(granted));
        var grantedIos = await tcsIos.Task;
        if (grantedIos)
        {
            await Task.Delay(2000);
            PushNotifications.SetNotificationsEnabled(true);
        }
#endif
    }

    private void OnPayloadReceived(PushNotificationData payload, string source)
    {
        _ = HandlePayloadAsync(payload, source);
    }

    private async Task HandlePayloadAsync(PushNotificationData payload, string source)
    {
        await _store.SaveAsync(payload.Title, payload.Body, payload.ImageUrl, payload.Data, source);
        NotificationsChanged?.Invoke();
    }
}
