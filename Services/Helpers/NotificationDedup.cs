using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services.Helpers;

/// <summary>Decides whether an incoming notification is another report of one that is already
/// stored (the same push can arrive through several listeners) or a new push that happens to
/// have identical content, which must be kept.</summary>
public static class NotificationDedup
{
    /// <summary>Max gap between two listeners reporting the same delivery.</summary>
    public const long SameDeliveryWindowMs = 30_000;

    public static StoredNotification? FindExisting(
        IEnumerable<StoredNotification> stored, string signature, string source, long receivedAt)
    {
        var matches = stored
            .Where(n => n.Signature == signature)
            .OrderByDescending(n => n.ReceivedAt);

        // Tapping a notification always refers to one that was already delivered.
        if (source == NotificationSource.Opened)
            return matches.FirstOrDefault();

        return matches.FirstOrDefault(n =>
            Math.Abs(n.ReceivedAt - receivedAt) <= SameDeliveryWindowMs
            // Opened from a cold start before the delivery record was drained.
            || (n.Source == NotificationSource.Opened && n.ReceivedAt >= receivedAt));
    }
}
