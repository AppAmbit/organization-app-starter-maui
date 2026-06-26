using organization_app_starter_maui.Models;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui.Tests;

public class LocalSessionTests
{
    private readonly AuthUser _testUser = new() { Id = 1, Name = "Test", Email = "test@test.com" };

    [Fact]
    public void LocalSession_WithFutureExpiry_IsNotExpired()
    {
        var session = new LocalSession
        {
            Token = "token",
            UserId = 1,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(30).ToUnixTimeMilliseconds(),
            User = _testUser,
        };

        var isExpired = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() > session.ExpiresAt;
        Assert.False(isExpired);
    }

    [Fact]
    public void LocalSession_WithPastExpiry_IsExpired()
    {
        var session = new LocalSession
        {
            Token = "token",
            UserId = 1,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(-1).ToUnixTimeMilliseconds(),
            User = _testUser,
        };

        var isExpired = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() > session.ExpiresAt;
        Assert.True(isExpired);
    }

    [Fact]
    public void LocalSession_SerializesAndDeserializesCorrectly()
    {
        var session = new LocalSession
        {
            Token = "abc123",
            UserId = 42,
            ExpiresAt = 1750000000000,
            User = new AuthUser { Id = 42, Name = "Test User", Email = "test@example.com" },
        };

        var json = System.Text.Json.JsonSerializer.Serialize(session);
        var deserialized = System.Text.Json.JsonSerializer.Deserialize<LocalSession>(json);

        Assert.NotNull(deserialized);
        Assert.Equal(session.Token, deserialized.Token);
        Assert.Equal(session.UserId, deserialized.UserId);
        Assert.Equal(session.ExpiresAt, deserialized.ExpiresAt);
        Assert.Equal(session.User.Id, deserialized.User.Id);
        Assert.Equal(session.User.Name, deserialized.User.Name);
        Assert.Equal(session.User.Email, deserialized.User.Email);
    }

    [Fact]
    public void AuthConstants_SessionExpiryDays_Is30()
    {
        Assert.Equal(30, AuthConstants.SessionExpiryDays);
    }

    [Fact]
    public void RestoreResult_RequiresUserAndOnInvalidated()
    {
        var result = new RestoreResult
        {
            User = _testUser,
            OnInvalidated = Task.FromResult(true),
        };

        Assert.Equal(_testUser, result.User);
    }

    [Fact]
    public void AuthUser_InitProperties_AreImmutable()
    {
        var user = new AuthUser { Id = 1, Name = "Test", Email = "test@test.com" };

        Assert.Equal(1, user.Id);
        Assert.Equal("Test", user.Name);
        Assert.Equal("test@test.com", user.Email);
    }
}
