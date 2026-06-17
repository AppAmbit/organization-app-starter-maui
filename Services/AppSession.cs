using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services;

/// <summary>Holds the current authenticated user for the lifetime of the app —
/// ports the in-memory session state from `src/context/AuthContext.tsx`.</summary>
public class AppSession
{
    public AuthUser? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser is not null;

    public bool Loading { get; private set; } = true;

    public event Action? Changed;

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
}
