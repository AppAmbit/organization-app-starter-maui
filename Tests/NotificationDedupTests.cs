using organization_app_starter_maui.Models;
using organization_app_starter_maui.Services.Helpers;

namespace organization_app_starter_maui.Tests;

public class NotificationDedupTests
{
    private const long T0 = 1_700_000_000_000;
    private const long Hour = 3_600_000;

    private static List<StoredNotification> Stored(string source, long at = T0) =>
        [new() { Id = "a", Signature = "sig", Source = source, ReceivedAt = at }];

    [Fact]
    public void SameDelivery_ReportedByTwoListeners_IsDuplicate() =>
        Assert.NotNull(NotificationDedup.FindExisting(
            Stored(NotificationSource.Foreground), "sig", NotificationSource.Background, T0 + 1_000));

    [Fact]
    public void IdenticalPush_SentLater_IsNew() =>
        Assert.Null(NotificationDedup.FindExisting(
            Stored(NotificationSource.Foreground), "sig", NotificationSource.Foreground, T0 + Hour));

    [Fact]
    public void Opened_MatchesEarlierDelivery() =>
        Assert.NotNull(NotificationDedup.FindExisting(
            Stored(NotificationSource.Background), "sig", NotificationSource.Opened, T0 + Hour));

    [Fact]
    public void Opened_MatchesMostRecentDelivery()
    {
        var stored = Stored(NotificationSource.Background);
        stored.Add(new() { Id = "b", Signature = "sig", Source = NotificationSource.Background, ReceivedAt = T0 + Hour });
        Assert.Equal("b", NotificationDedup.FindExisting(stored, "sig", NotificationSource.Opened, T0 + 2 * Hour)!.Id);
    }

    [Fact]
    public void DrainedDelivery_AlreadyOpened_IsDuplicate() =>
        Assert.NotNull(NotificationDedup.FindExisting(
            Stored(NotificationSource.Opened, T0 + Hour), "sig", NotificationSource.Background, T0));

    [Fact]
    public void DifferentContent_IsNew() =>
        Assert.Null(NotificationDedup.FindExisting(
            Stored(NotificationSource.Foreground), "other", NotificationSource.Opened, T0));
}
