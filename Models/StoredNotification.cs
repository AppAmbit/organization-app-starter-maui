namespace organization_app_starter_maui.Models;

public static class NotificationSource
{
    public const string Foreground = "foreground";
    public const string Background = "background";
    public const string Opened = "opened";
}

public class StoredNotification
{
    public string Id { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? Body { get; set; }
    public string? ImageUrl { get; set; }
    public Dictionary<string, string> Data { get; set; } = new();
    public long ReceivedAt { get; set; }
    public bool IsRead { get; set; }
    public string Source { get; set; } = NotificationSource.Foreground;
    public string Signature { get; set; } = string.Empty;
}
