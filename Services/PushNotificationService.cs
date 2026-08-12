using AppAmbit.PushNotifications;
using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services;

/// <summary>Wraps `com.AppAmbit.PushNotifications` and persists incoming
/// notifications into <see cref="NotificationStore"/> — ports the listener wiring
/// from `src/context/NotificationsContext.tsx`.</summary>
public partial class PushNotificationService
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

        RegisterPlatformListeners();
    }

    public void NotifyRefresh() => NotificationsChanged?.Invoke();

    public partial void RegisterPlatformListeners();

    public partial Task RequestPermissionAndEnableAsync();

    public partial void ApplyEnabledState(bool enabled);

    /// <summary>Drains notifications the platform stashed outside the normal listener
    /// flow (iOS: pushes captured by the Notification Service Extension while the app
    /// was killed/backgrounded) into <see cref="NotificationStore"/>. No-op on platforms
    /// where the background/opened listeners already persist everything directly.</summary>
    public partial Task DrainPendingNotificationsAsync();

    private void OnPayloadReceived(PushNotificationData payload, string source)
    {
        _ = HandlePayloadAsync(payload, source);
    }

    private async Task HandlePayloadAsync(PushNotificationData payload, string source)
    {
        try
        {
            await _store.SaveAsync(payload.Title, payload.Body, payload.ImageUrl, payload.Data, source);
            NotificationsChanged?.Invoke();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Push] Failed to persist notification: {ex.Message}");
        }
    }
}
