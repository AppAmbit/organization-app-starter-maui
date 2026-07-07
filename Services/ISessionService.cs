using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services;

public interface ISessionService
{
    Task<LocalSession> CreateSessionAsync(AuthUser user);
    Task<bool> ValidateSessionRemoteAsync(string token, int userId);
    Task DeleteSessionAsync(string token);
    Task DeleteAllUserSessionsAsync(int userId);
    Task SaveSessionLocallyAsync(LocalSession session);
    Task<LocalSession?> GetLocalSessionAsync();
    void ClearLocalSession();
    Task<RestoreResult?> RestoreSessionAsync();
    Task<bool> ValidateCurrentSessionAsync();
}
