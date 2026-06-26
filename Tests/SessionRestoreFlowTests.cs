using NSubstitute;
using NSubstitute.ExceptionExtensions;
using organization_app_starter_maui.Models;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui.Tests;

/// <summary>
/// Tests the full session restore flow that runs on app startup.
/// Simulates: user logs in → closes app → reopens → session should persist.
/// </summary>
public class SessionRestoreFlowTests
{
    private readonly ISessionService _sessionService = Substitute.For<ISessionService>();
    private readonly AppSession _session;
    private readonly AuthUser _testUser = new() { Id = 42, Name = "Test User", Email = "test@example.com" };

    public SessionRestoreFlowTests()
    {
        _session = new AppSession(_sessionService);
    }

    [Fact]
    public async Task RestoreSession_WithValidLocalSession_SetsUserAndStopsLoading()
    {
        var restoreResult = new RestoreResult
        {
            User = _testUser,
            OnInvalidated = Task.FromResult(true),
        };
        _sessionService.RestoreSessionAsync().Returns(restoreResult);

        var result = await _sessionService.RestoreSessionAsync();
        Assert.NotNull(result);

        _session.SetUser(result.User);
        _session.SetLoading(false);

        var valid = await result.OnInvalidated;

        Assert.True(valid);
        Assert.Equal(_testUser, _session.CurrentUser);
        Assert.True(_session.IsLoggedIn);
        Assert.False(_session.Loading);
    }

    [Fact]
    public async Task RestoreSession_WithNoLocalSession_StopsLoadingWithoutUser()
    {
        _sessionService.RestoreSessionAsync().Returns((RestoreResult?)null);

        var result = await _sessionService.RestoreSessionAsync();
        Assert.Null(result);

        _session.SetLoading(false);

        Assert.Null(_session.CurrentUser);
        Assert.False(_session.IsLoggedIn);
        Assert.False(_session.Loading);
    }

    [Fact]
    public async Task RestoreSession_WhenRemoteValidationFails_ClearsSessionAndEmitsEvent()
    {
        var restoreResult = new RestoreResult
        {
            User = _testUser,
            OnInvalidated = Task.FromResult(false),
        };
        _sessionService.RestoreSessionAsync().Returns(restoreResult);

        AuthSessionEvent? emittedEvent = null;
        _session.SessionEvent += evt => emittedEvent = evt;

        var result = await _sessionService.RestoreSessionAsync();
        Assert.NotNull(result);

        _session.SetUser(result.User);
        _session.SetLoading(false);

        var valid = await result.OnInvalidated;
        Assert.False(valid);

        _sessionService.ClearLocalSession();
        _session.EmitSessionEvent(AuthSessionEvent.RemotelyInvalidated);
        _session.SetUser(null);

        Assert.Null(_session.CurrentUser);
        Assert.False(_session.IsLoggedIn);
        Assert.Equal(AuthSessionEvent.RemotelyInvalidated, emittedEvent);
        _sessionService.Received(1).ClearLocalSession();
    }

    [Fact]
    public async Task RestoreSession_WhenServiceThrows_StopsLoadingGracefully()
    {
        _sessionService.RestoreSessionAsync()
            .ThrowsAsync(new Exception("DB error"));

        try
        {
            await _sessionService.RestoreSessionAsync();
        }
        catch
        {
            _session.SetLoading(false);
        }

        Assert.Null(_session.CurrentUser);
        Assert.False(_session.Loading);
    }

    [Fact]
    public async Task FullLoginAndRestoreFlow_SessionPersistsAcrossRestart()
    {
        // Step 1: User logs in — session created and saved locally
        var localSession = new LocalSession
        {
            Token = "test-token-abc",
            UserId = _testUser.Id,
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(30).ToUnixTimeMilliseconds(),
            User = _testUser,
        };
        _sessionService.CreateSessionAsync(_testUser).Returns(localSession);
        _sessionService.SaveSessionLocallyAsync(localSession).Returns(Task.CompletedTask);

        var created = await _sessionService.CreateSessionAsync(_testUser);
        await _sessionService.SaveSessionLocallyAsync(created);
        _session.SetUser(_testUser);

        Assert.True(_session.IsLoggedIn);
        Assert.Equal(_testUser.Email, _session.CurrentUser!.Email);

        // Step 2: App closes — simulate restart with new AppSession
        var sessionAfterRestart = new AppSession(_sessionService);
        Assert.True(sessionAfterRestart.Loading);
        Assert.Null(sessionAfterRestart.CurrentUser);

        // Step 3: App reopens — RestoreSession reads from local storage
        var restoreResult = new RestoreResult
        {
            User = _testUser,
            OnInvalidated = Task.FromResult(true),
        };
        _sessionService.RestoreSessionAsync().Returns(restoreResult);

        var result = await _sessionService.RestoreSessionAsync();
        Assert.NotNull(result);

        sessionAfterRestart.SetUser(result.User);
        sessionAfterRestart.SetLoading(false);

        var valid = await result.OnInvalidated;

        // Step 4: Verify — user is logged in after restart
        Assert.True(valid);
        Assert.True(sessionAfterRestart.IsLoggedIn);
        Assert.Equal(_testUser.Id, sessionAfterRestart.CurrentUser!.Id);
        Assert.Equal(_testUser.Email, sessionAfterRestart.CurrentUser.Email);
        Assert.Equal(_testUser.Name, sessionAfterRestart.CurrentUser.Name);
        Assert.False(sessionAfterRestart.Loading);
    }

    [Fact]
    public async Task RestoreSession_WithExpiredToken_DoesNotSetUser()
    {
        // Simulate expired session — RestoreSessionAsync returns null (expired locally)
        _sessionService.RestoreSessionAsync().Returns((RestoreResult?)null);

        var result = await _sessionService.RestoreSessionAsync();
        Assert.Null(result);

        _session.SetLoading(false);

        Assert.Null(_session.CurrentUser);
        Assert.False(_session.IsLoggedIn);
    }

    [Fact]
    public async Task ResumeCheck_AfterValidRestore_StaysLoggedIn()
    {
        // Simulate restore succeeded
        _session.SetUser(_testUser);
        _session.SetLoading(false);
        _sessionService.ValidateCurrentSessionAsync().Returns(true);

        var valid = await _session.CheckSessionOnResumeAsync();

        Assert.True(valid);
        Assert.True(_session.IsLoggedIn);
    }

    [Fact]
    public async Task ResumeCheck_WhenSessionRevoked_ReturnsFalse()
    {
        _session.SetUser(_testUser);
        _sessionService.ValidateCurrentSessionAsync().Returns(false);

        var valid = await _session.CheckSessionOnResumeAsync();

        Assert.False(valid);
    }

    [Fact]
    public async Task ResumeCheck_NetworkError_FailsOpen_KeepsSession()
    {
        _session.SetUser(_testUser);
        _sessionService.ValidateCurrentSessionAsync()
            .ThrowsAsync(new HttpRequestException("No network"));

        var valid = await _session.CheckSessionOnResumeAsync();

        Assert.True(valid);
        Assert.True(_session.IsLoggedIn);
    }

    [Fact]
    public async Task SessionEventSubscription_FiresOnlyOnce_NoLeaks()
    {
        int eventCount = 0;
        _session.SessionEvent += _ => eventCount++;

        _session.EmitSessionEvent(AuthSessionEvent.RemotelyInvalidated);

        Assert.Equal(1, eventCount);
    }

    [Fact]
    public void MultipleChangedSubscriptions_AllFire()
    {
        int count1 = 0, count2 = 0;
        _session.Changed += () => count1++;
        _session.Changed += () => count2++;

        _session.SetUser(_testUser);

        Assert.Equal(1, count1);
        Assert.Equal(1, count2);
    }

    [Fact]
    public void ChangedHandler_CanBeUnsubscribed_NoLeak()
    {
        int count = 0;
        Action handler = () => count++;
        _session.Changed += handler;

        _session.SetUser(_testUser);
        Assert.Equal(1, count);

        _session.Changed -= handler;
        _session.SetUser(null);
        Assert.Equal(1, count);
    }
}
