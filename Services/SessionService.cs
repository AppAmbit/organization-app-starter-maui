using System.Security.Cryptography;
using System.Text;
using AppAmbit;
using AppAmbit.Attributes;
using Newtonsoft.Json;
using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services;

public class SessionRecord
{
    [DbColumn("token")]
    public string Token { get; set; } = string.Empty;

    [DbColumn("user_id")]
    public int UserId { get; set; }

    [DbColumn("created_at")]
    public string CreatedAt { get; set; } = string.Empty;

    [DbColumn("expires_at")]
    public string ExpiresAt { get; set; } = string.Empty;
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

/// <summary>Ports `src/services/SessionService.ts` — manages session tokens with
/// local secure storage (Keychain/EncryptedSharedPreferences) + remote AppAmbit DB.</summary>
public class SessionService
{
    private const string Table = "sessions";
    private const string SecureStorageKey = "session";
    private const string InstalledKey = "session_installed";
    private const int SessionExpiryDays = 5;
    private bool _initialized;

    private async Task EnsureTableAsync()
    {
        if (_initialized)
            return;

        await AppAmbitDb.Execute(
            "CREATE TABLE IF NOT EXISTS sessions (" +
            "token TEXT PRIMARY KEY, " +
            "user_id INTEGER NOT NULL, " +
            "created_at TEXT NOT NULL, " +
            "expires_at TEXT NOT NULL)");

        _initialized = true;
    }

    private static string GenerateToken()
    {
        var entropy = $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}-{Guid.NewGuid()}-{Guid.NewGuid()}-{Guid.NewGuid()}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(entropy));
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (var b in bytes)
            sb.Append(b.ToString("x2"));
        return sb.ToString();
    }

    public async Task<LocalSession> CreateSessionAsync(AuthUser user)
    {
        await EnsureTableAsync();

        var token = GenerateToken();
        var now = DateTime.UtcNow;
        var expiresAt = now.AddDays(SessionExpiryDays);

        await AppAmbitDb.From<SessionRecord>(Table).Insert(new Dictionary<string, object?>
        {
            ["token"] = token,
            ["user_id"] = user.Id,
            ["created_at"] = now.ToString("o"),
            ["expires_at"] = expiresAt.ToString("o"),
        });

        return new LocalSession
        {
            Token = token,
            UserId = user.Id,
            ExpiresAt = new DateTimeOffset(expiresAt).ToUnixTimeMilliseconds(),
            User = user,
        };
    }

    public async Task<bool> ValidateSessionRemoteAsync(string token, int userId)
    {
        try
        {
            await EnsureTableAsync();

            var session = await AppAmbitDb.From<SessionRecord>(Table)
                .Where("token", token)
                .Where("user_id", userId)
                .First();

            if (session is null)
                return false;

            if (DateTime.Parse(session.ExpiresAt).ToUniversalTime() < DateTime.UtcNow)
            {
                await DeleteSessionAsync(token);
                return false;
            }

            return true;
        }
        catch
        {
            return true;
        }
    }

    public async Task DeleteSessionAsync(string token)
    {
        await EnsureTableAsync();
        await AppAmbitDb.From<SessionRecord>(Table)
            .Where("token", token)
            .Delete();
    }

    public async Task DeleteAllUserSessionsAsync(int userId)
    {
        await EnsureTableAsync();
        await AppAmbitDb.From<SessionRecord>(Table)
            .Where("user_id", userId)
            .Delete();
    }

    public async Task SaveSessionLocallyAsync(LocalSession session)
    {
        var json = JsonConvert.SerializeObject(session);
        await SecureStorage.SetAsync(SecureStorageKey, json);
    }

    public async Task<LocalSession?> GetLocalSessionAsync()
    {
        var json = await SecureStorage.GetAsync(SecureStorageKey);
        if (json is null)
            return null;

        try
        {
            return JsonConvert.DeserializeObject<LocalSession>(json);
        }
        catch
        {
            SecureStorage.Remove(SecureStorageKey);
            return null;
        }
    }

    public void ClearLocalSession()
    {
        SecureStorage.Remove(SecureStorageKey);
    }

    private static void ClearSecureStorageOnFreshInstall()
    {
        var installed = Preferences.Get(InstalledKey, string.Empty);
        if (string.IsNullOrEmpty(installed))
        {
            SecureStorage.Remove(SecureStorageKey);
            Preferences.Set(InstalledKey, "1");
        }
    }

    public async Task<RestoreResult?> RestoreSessionAsync()
    {
        ClearSecureStorageOnFreshInstall();

        var local = await GetLocalSessionAsync();
        if (local is null)
            return null;

        if (DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() > local.ExpiresAt)
        {
            ClearLocalSession();
            _ = DeleteSessionAsync(local.Token);
            return null;
        }

        var onInvalidated = ValidateSessionRemoteAsync(local.Token, local.UserId)
            .ContinueWith(t =>
            {
                if (t.IsCompletedSuccessfully && !t.Result)
                    ClearLocalSession();
                return t.IsCompletedSuccessfully && t.Result;
            });

        return new RestoreResult { User = local.User, OnInvalidated = onInvalidated };
    }
}
