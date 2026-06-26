namespace organization_app_starter_maui.Models;

public static class NotificationSource
{
    public const string Foreground = "foreground";
    public const string Background = "background";
    public const string Opened = "opened";
}

public class StoredNotification
{
    public string Id { get; init; } = string.Empty;
    public string? Title { get; init; }
    public string? Body { get; init; }
    public string? ImageUrl { get; init; }
    public Dictionary<string, string> Data { get; init; } = new();
    public long ReceivedAt { get; init; }
    public bool IsRead { get; set; }
    public string Source { get; set; } = NotificationSource.Foreground;
    public string Signature { get; init; } = string.Empty;
}
