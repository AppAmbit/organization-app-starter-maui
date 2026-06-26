using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services;

public enum AuthSessionEvent { RemotelyInvalidated }

/// <summary>Holds the current authenticated user for the lifetime of the app —
/// ports the in-memory session state from `src/context/AuthContext.tsx`.</summary>
public class AppSession
{
    private readonly ISessionService _sessionService;

    public AppSession(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public AuthUser? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser is not null;

    public bool Loading { get; private set; } = true;

    public event Action? Changed;

    public event Action<AuthSessionEvent>? SessionEvent;

    public void SetUser(AuthUser? user)
    {
        CurrentUser = user;
        Changed?.Invoke();
    }

    public void SetLoading(bool value)
    {
        Loading = value;
        Changed?.Invoke();
    }

    public void EmitSessionEvent(AuthSessionEvent evt)
    {
        SessionEvent?.Invoke(evt);
    }

    public async Task<bool> CheckSessionOnResumeAsync()
    {
        if (CurrentUser is null) return true;

        try
        {
            return await _sessionService.ValidateCurrentSessionAsync();
        }
        catch (HttpRequestException)
        {
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Session] Resume check failed: {ex.Message}");
            return false;
        }
    }
}
