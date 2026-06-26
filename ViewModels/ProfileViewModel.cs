using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using organization_app_starter_maui.Models;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui.ViewModels;

/// <summary>Ports `src/screens/ProfileScreen.tsx`.</summary>
public partial class ProfileViewModel : ObservableObject, IDisposable
{
    private readonly AppSession _session;
    private readonly AuthService _authService;
    private readonly ISessionService _sessionService;
    private readonly AnalyticsService _analytics;
    private readonly NotificationStore _notificationStore;
    private readonly Action _onSessionChanged;

    public ProfileViewModel(AppSession session, AuthService authService, ISessionService sessionService, AnalyticsService analytics, NotificationStore notificationStore)
    {
        _session = session;
        _authService = authService;
        _sessionService = sessionService;
        _analytics = analytics;
        _notificationStore = notificationStore;
        _onSessionChanged = () =>
        {
            User = _session.CurrentUser;
            OnPropertyChanged(nameof(Initials));
        };
        _session.Changed += _onSessionChanged;
        User = _session.CurrentUser;
    }

    public void Dispose() => _session.Changed -= _onSessionChanged;

    [ObservableProperty]
    private AuthUser? user;

    public string Initials => GetInitials(User?.Name ?? string.Empty);

    [ObservableProperty]
    private bool isDeleting;

    partial void OnUserChanged(AuthUser? value) => OnPropertyChanged(nameof(Initials));

    [RelayCommand]
    private async Task LogoutAsync()
    {
        var local = await _sessionService.GetLocalSessionAsync();

        await Task.WhenAll(
            Task.Run(() => _sessionService.ClearLocalSession()),
            local is not null
                ? _sessionService.DeleteSessionAsync(local.Token)
                : Task.CompletedTask,
            SafeAsync(() => _notificationStore.ClearAsync()),
            Task.Run(() => _analytics.UserLoggedOut())
        );

        _session.SetUser(null);
        await Shell.Current.GoToAsync($"//{nameof(Views.Auth.AuthGatePage)}");
    }

    [RelayCommand]
    private async Task DeleteAccountAsync()
    {
        var currentUser = User;
        if (currentUser is null)
            return;

        bool confirmed = await Shell.Current.DisplayAlertAsync(
            "Delete Account",
            "This will permanently delete your account and all associated data. This action cannot be undone.",
            "Delete",
            "Cancel");

        if (!confirmed)
            return;

        IsDeleting = true;
        try
        {
            await _sessionService.DeleteAllUserSessionsAsync(currentUser.Id);
            await _authService.DeleteUserAsync(currentUser.Id);

            await Task.WhenAll(
                Task.Run(() => _sessionService.ClearLocalSession()),
                SafeAsync(() => _notificationStore.ClearAsync()),
                Task.Run(() => _analytics.AccountDeleted(currentUser.Email))
            );

            _session.SetUser(null);
            await Shell.Current.GoToAsync($"//{nameof(Views.Auth.AuthGatePage)}");
        }
        catch
        {
            await Shell.Current.DisplayAlertAsync("Error", "Failed to delete account. Please try again.", "OK");
        }
        finally
        {
            IsDeleting = false;
        }
    }

    private static async Task SafeAsync(Func<Task> action)
    {
        try { await action(); } catch { }
    }

    private static string GetInitials(string name)
    {
        var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return "?";
        if (parts.Length == 1)
            return parts[0][..Math.Min(2, parts[0].Length)].ToUpperInvariant();
        return $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant();
    }
}
