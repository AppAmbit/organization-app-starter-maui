using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services;

public static class AuthConstants
{
    public const string UsersTable = "users";
    public const int SessionExpiryDays = 30;
    public const string SessionInstalledKey = "session_installed";
}

public class LocalSession
{
    public string Token { get; set; } = string.Empty;
    public int UserId { get; set; }
    public long ExpiresAt { get; set; }
    public AuthUser User { get; set; } = new();
}

public class RestoreResult
{
    public required AuthUser User { get; init; }
    public required Task<bool> OnInvalidated { get; init; }
}
