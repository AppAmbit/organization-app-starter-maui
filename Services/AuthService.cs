using System.Security.Cryptography;
using System.Text;
using AppAmbit;
using AppAmbit.Attributes;
using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services;

public class EmailAlreadyExistsException : Exception
{
    public EmailAlreadyExistsException() : base("An account with this email already exists") { }
}

public class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException() : base("Invalid email or password") { }
}

/// <summary>Row shape of the `users` table, stored via AppAmbit DBaaS (same backend the
/// React Native app uses through `db().from('users')`).</summary>
public class UserRecord
{
    [DbColumn("id")]
    public int Id { get; set; }

    [DbColumn("name")]
    public string Name { get; set; } = string.Empty;

    [DbColumn("email")]
    public string Email { get; set; } = string.Empty;

    [DbColumn("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    [DbColumn("created_at")]
    public string CreatedAt { get; set; } = string.Empty;

    [DbColumn("token")]
    public string? Token { get; set; }

    [DbColumn("expires_at")]
    public string? ExpiresAt { get; set; }
}

/// <summary>Ports `src/services/AuthDB.ts`.</summary>
public class AuthService
{
    private const string Table = "users";
    private bool _initialized;

    private async Task EnsureTableAsync()
    {
        if (_initialized)
            return;

        var created = await AppAmbitDb.Execute(
            "CREATE TABLE IF NOT EXISTS users (" +
            "id INTEGER PRIMARY KEY AUTOINCREMENT, " +
            "name TEXT NOT NULL, " +
            "email TEXT NOT NULL UNIQUE, " +
            "password_hash TEXT NOT NULL, " +
            "created_at TEXT NOT NULL, " +
            "token TEXT, " +
            "expires_at TEXT)");

        // The SDK reports failures through HasError instead of throwing.
        if (created.HasError)
            throw new Exception($"Could not prepare users table: {created.Error}");

        try { await AppAmbitDb.Execute("ALTER TABLE users ADD COLUMN token TEXT"); } catch { }
        try { await AppAmbitDb.Execute("ALTER TABLE users ADD COLUMN expires_at TEXT"); } catch { }

        _initialized = true;
    }

    private static string HashPassword(string password, string email)
    {
        var salted = $"{email.Trim().ToLowerInvariant()}:{password}";
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(salted));
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (var b in bytes)
            sb.Append(b.ToString("x2"));
        return sb.ToString();
    }

    private static AuthUser ToAuthUser(UserRecord row) => new()
    {
        Id = row.Id,
        Name = row.Name,
        Email = row.Email,
    };

    public async Task<AuthUser> RegisterAsync(string name, string email, string password)
    {
        await EnsureTableAsync();

        var normalizedEmail = email.Trim().ToLowerInvariant();
        var trimmedName = name.Trim();
        var hash = HashPassword(password, normalizedEmail);
        var createdAt = DateTime.UtcNow.ToString("o");

        var result = await AppAmbitDb.Execute(
            $"INSERT INTO {Table} (name, email, password_hash, created_at) " +
            "SELECT ?, ?, ?, ? WHERE NOT EXISTS " +
            $"(SELECT 1 FROM {Table} WHERE email = ?)",
            new object[] { trimmedName, normalizedEmail, hash, createdAt, normalizedEmail });

        if (result.HasError)
            throw new Exception($"Registration failed: {result.Error}");

        if (result.RowsWritten == 0)
            throw new EmailAlreadyExistsException();

        var created = await AppAmbitDb.From<UserRecord>(Table)
            .Where("email", normalizedEmail)
            .First();

        if (created is null)
            throw new Exception("Registration failed: could not retrieve created user.");

        return ToAuthUser(created);
    }

    public async Task DeleteUserAsync(int userId)
    {
        await EnsureTableAsync();
        var result = await AppAmbitDb.From<UserRecord>(Table)
            .Where("id", userId)
            .Delete();

        if (result.HasError)
            throw new Exception($"Delete failed: {result.Error}");
    }

    public async Task<AuthUser> LoginAsync(string email, string password)
    {
        await EnsureTableAsync();

        var normalizedEmail = email.Trim().ToLowerInvariant();

        // Not From<>().First(): it returns null on a failed request, which would be
        // reported to the user as wrong credentials.
        var result = await AppAmbitDb.Execute(
            $"SELECT * FROM {Table} WHERE email = ? LIMIT 1",
            new object[] { normalizedEmail });

        if (result.HasError)
            throw new Exception($"Login failed: {result.Error}");

        var user = result.MapTo<UserRecord>().FirstOrDefault();

        if (user is null || user.PasswordHash != HashPassword(password, normalizedEmail))
            throw new InvalidCredentialsException();

        return ToAuthUser(user);
    }
}
