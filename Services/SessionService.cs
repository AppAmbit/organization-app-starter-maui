using System.Security.Cryptography;
using System.Text;
using AppAmbit;
using Newtonsoft.Json;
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

/// <summary>Ports `session_service.dart` — manages session tokens with
/// local secure storage + remote AppAmbit DB (token hash on users table).</summary>
public class SessionService
{
    private const string SecureStorageKey = "session";
    private const string InstalledKey = AuthConstants.SessionInstalledKey;

    private static string GenerateToken()
    {
        var entropy = $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}-{Guid.NewGuid()}-{Guid.NewGuid()}-{Guid.NewGuid()}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(entropy));
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (var b in bytes)
            sb.Append(b.ToString("x2"));
        return sb.ToString();
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (var b in bytes)
            sb.Append(b.ToString("x2"));
        return sb.ToString();
    }

    public async Task<LocalSession> CreateSessionAsync(AuthUser user)
    {
        var token = GenerateToken();
        var tokenHash = HashToken(token);
        var expiresAt = DateTime.UtcNow.AddDays(AuthConstants.SessionExpiryDays);

        await AppAmbitDb.Execute(
            $"UPDATE {AuthConstants.UsersTable} SET token = ?, expires_at = ? WHERE id = ?",
            new object[] { tokenHash, expiresAt.ToString("o"), user.Id });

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
            var tokenHash = HashToken(token);
            var user = await AppAmbitDb.From<UserRecord>(AuthConstants.UsersTable)
                .Where("id", userId)
                .Where("token", tokenHash)
                .First();

            if (user is null)
                return false;

            if (user.ExpiresAt is null)
                return false;

            if (DateTime.Parse(user.ExpiresAt).ToUniversalTime() < DateTime.UtcNow)
            {
                await ClearTokenInDbAsync(userId);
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
        try
        {
            var tokenHash = HashToken(token);
            await AppAmbitDb.Execute(
                $"UPDATE {AuthConstants.UsersTable} SET token = NULL, expires_at = NULL WHERE token = ?",
                new object[] { tokenHash });
        }
        catch { }
    }

    public async Task DeleteAllUserSessionsAsync(int userId)
    {
        try
        {
            await ClearTokenInDbAsync(userId);
        }
        catch { }
    }

    private static async Task ClearTokenInDbAsync(int userId)
    {
        await AppAmbitDb.Execute(
            $"UPDATE {AuthConstants.UsersTable} SET token = NULL, expires_at = NULL WHERE id = ?",
            new object[] { userId });
    }

    private async Task RejuvenateSessionAsync(LocalSession session)
    {
        try
        {
            var tokenHash = HashToken(session.Token);
            var newExpiresAt = DateTime.UtcNow.AddDays(AuthConstants.SessionExpiryDays);

            await AppAmbitDb.Execute(
                $"UPDATE {AuthConstants.UsersTable} SET expires_at = ? WHERE token = ?",
                new object[] { newExpiresAt.ToString("o"), tokenHash });

            var rejuvenated = new LocalSession
            {
                Token = session.Token,
                UserId = session.UserId,
                ExpiresAt = new DateTimeOffset(newExpiresAt).ToUnixTimeMilliseconds(),
                User = session.User,
            };
            await SaveSessionLocallyAsync(rejuvenated);
        }
        catch { }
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
        try
        {
            SecureStorage.Remove(SecureStorageKey);
        }
        catch { }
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
            _ = ClearTokenInDbAsync(local.UserId);
            return null;
        }

        _ = RejuvenateSessionAsync(local);

        var onInvalidated = ValidateSessionRemoteAsync(local.Token, local.UserId)
            .ContinueWith(t =>
            {
                if (t.IsCompletedSuccessfully && !t.Result)
                    ClearLocalSession();
                return t.IsCompletedSuccessfully && t.Result;
            });

        return new RestoreResult { User = local.User, OnInvalidated = onInvalidated };
    }

    public async Task<bool> ValidateCurrentSessionAsync()
    {
        var local = await GetLocalSessionAsync();
        if (local is null)
            return false;
        return await ValidateSessionRemoteAsync(local.Token, local.UserId);
    }
}
