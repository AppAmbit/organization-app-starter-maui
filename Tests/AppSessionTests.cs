using NSubstitute;
using NSubstitute.ExceptionExtensions;
using organization_app_starter_maui.Models;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui.Tests;

public class AppSessionTests
{
    private readonly ISessionService _sessionService = Substitute.For<ISessionService>();
    private readonly AppSession _session;

    public AppSessionTests()
    {
        _session = new AppSession(_sessionService);
    }

    [Fact]
    public void NewSession_StartsInLoadingState()
    {
        Assert.True(_session.Loading);
        Assert.Null(_session.CurrentUser);
        Assert.False(_session.IsLoggedIn);
    }

    [Fact]
    public void SetUser_SetsCurrentUserAndFiresChanged()
    {
        var user = new AuthUser { Id = 1, Name = "Test", Email = "test@test.com" };
        bool changed = false;
        _session.Changed += () => changed = true;

        _session.SetUser(user);

        Assert.Equal(user, _session.CurrentUser);
        Assert.True(_session.IsLoggedIn);
        Assert.True(changed);
    }

    [Fact]
    public void SetUser_ToNull_ClearsSession()
    {
        var user = new AuthUser { Id = 1, Name = "Test", Email = "test@test.com" };
        _session.SetUser(user);

        _session.SetUser(null);

        Assert.Null(_session.CurrentUser);
        Assert.False(_session.IsLoggedIn);
    }

    [Fact]
    public void SetLoading_FiresChanged()
    {
        int changeCount = 0;
        _session.Changed += () => changeCount++;

        _session.SetLoading(false);

        Assert.False(_session.Loading);
        Assert.Equal(1, changeCount);
    }

    [Fact]
    public void EmitSessionEvent_FiresSessionEvent()
    {
        AuthSessionEvent? received = null;
        _session.SessionEvent += evt => received = evt;

        _session.EmitSessionEvent(AuthSessionEvent.RemotelyInvalidated);

        Assert.Equal(AuthSessionEvent.RemotelyInvalidated, received);
    }

    [Fact]
    public async Task CheckSessionOnResume_WhenNoUser_ReturnsTrue()
    {
        var result = await _session.CheckSessionOnResumeAsync();

        Assert.True(result);
        await _sessionService.DidNotReceive().ValidateCurrentSessionAsync();
    }

    [Fact]
    public async Task CheckSessionOnResume_WhenUserAndValidSession_ReturnsTrue()
    {
        _session.SetUser(new AuthUser { Id = 1, Name = "Test", Email = "test@test.com" });
        _sessionService.ValidateCurrentSessionAsync().Returns(true);

        var result = await _session.CheckSessionOnResumeAsync();

        Assert.True(result);
    }

    [Fact]
    public async Task CheckSessionOnResume_WhenUserAndInvalidSession_ReturnsFalse()
    {
        _session.SetUser(new AuthUser { Id = 1, Name = "Test", Email = "test@test.com" });
        _sessionService.ValidateCurrentSessionAsync().Returns(false);

        var result = await _session.CheckSessionOnResumeAsync();

        Assert.False(result);
    }

    [Fact]
    public async Task CheckSessionOnResume_WhenNetworkError_ReturnsTrue_FailOpen()
    {
        _session.SetUser(new AuthUser { Id = 1, Name = "Test", Email = "test@test.com" });
        _sessionService.ValidateCurrentSessionAsync()
            .ThrowsAsync(new HttpRequestException("Network unavailable"));

        var result = await _session.CheckSessionOnResumeAsync();

        Assert.True(result);
    }

    [Fact]
    public async Task CheckSessionOnResume_WhenUnexpectedError_FailsOpen_ReturnsTrue()
    {
        _session.SetUser(new AuthUser { Id = 1, Name = "Test", Email = "test@test.com" });
        _sessionService.ValidateCurrentSessionAsync()
            .ThrowsAsync(new InvalidOperationException("Unexpected"));

        var result = await _session.CheckSessionOnResumeAsync();

        Assert.True(result);
    }
}
