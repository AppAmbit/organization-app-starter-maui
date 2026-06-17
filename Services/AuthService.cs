using System.Security.Cryptography;
using System.Text;
using AppAmbit;
using AppAmbit.Attributes;
using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services;

public class EmailAlreadyExistsException : Exception
{
    public EmailAlreadyExistsException() : base("Email already exists") { }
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

        await AppAmbitDb.Execute(
            "CREATE TABLE IF NOT EXISTS users (" +
            "id INTEGER PRIMARY KEY AUTOINCREMENT, " +
            "name TEXT NOT NULL, " +
            "email TEXT NOT NULL UNIQUE, " +
            "password_hash TEXT NOT NULL, " +
            "created_at TEXT NOT NULL)");

        _initialized = true;
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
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

        var existing = await AppAmbitDb.From<UserRecord>(Table)
            .Where("email", normalizedEmail)
            .First();
        if (existing is not null)
            throw new EmailAlreadyExistsException();

        await AppAmbitDb.From<UserRecord>(Table).Insert(new Dictionary<string, object>
        {
            ["name"] = name.Trim(),
            ["email"] = normalizedEmail,
            ["password_hash"] = HashPassword(password),
            ["created_at"] = DateTime.UtcNow.ToString("o"),
        });

        var created = await AppAmbitDb.From<UserRecord>(Table)
            .Where("email", normalizedEmail)
            .First();
        if (created is null)
            throw new Exception("Failed to create user");

        return ToAuthUser(created);
    }

    public async Task DeleteUserAsync(int userId)
    {
        await EnsureTableAsync();
        await AppAmbitDb.From<UserRecord>(Table)
            .Where("id", userId)
            .Delete();
    }

    public async Task<AuthUser> LoginAsync(string email, string password)
    {
        await EnsureTableAsync();

        var normalizedEmail = email.Trim().ToLowerInvariant();

        var user = await AppAmbitDb.From<UserRecord>(Table)
            .Where("email", normalizedEmail)
            .First();

        if (user is null || user.PasswordHash != HashPassword(password))
            throw new InvalidCredentialsException();

        return ToAuthUser(user);
    }
}
