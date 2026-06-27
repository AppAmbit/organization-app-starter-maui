using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using organization_app_starter_maui.Services;
using organization_app_starter_maui.Services.Helpers;

namespace organization_app_starter_maui.ViewModels.Auth;

/// <summary>Ports `src/screens/auth/LoginScreen.tsx`.</summary>
public partial class LoginViewModel : ObservableObject
{
    private readonly AuthService _authService;
    private readonly ISessionService _sessionService;
    private readonly AnalyticsService _analytics;
    private readonly AppSession _session;

    public LoginViewModel(AuthService authService, ISessionService sessionService, AnalyticsService analytics, AppSession session)
    {
        _authService = authService;
        _sessionService = sessionService;
        _analytics = analytics;
        _session = session;
    }

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string? emailError;

    [ObservableProperty]
    private string? passwordError;

    [ObservableProperty]
    private bool isLoading;

    public void Reset()
    {
        Email = string.Empty;
        Password = string.Empty;
        EmailError = null;
        PasswordError = null;
        IsLoading = false;
    }

    partial void OnEmailChanged(string value) => EmailError = null;

    partial void OnPasswordChanged(string value) => PasswordError = null;

    [RelayCommand]
    private async Task SubmitAsync()
    {
        var emailValidation = AuthValidation.ValidateEmail(Email);
        var passwordValidation = AuthValidation.ValidatePassword(Password);
        EmailError = emailValidation;
        PasswordError = passwordValidation;
        if (emailValidation is not null || passwordValidation is not null)
            return;

        IsLoading = true;
        try
        {
            var user = await _authService.LoginAsync(Email, Password);
            var session = await _sessionService.CreateSessionAsync(user);
            await _sessionService.SaveSessionLocallyAsync(session);
            try { _analytics.UserLoggedIn(user.Email); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[Analytics] {ex.Message}"); }
            _session.SetUser(user);
            Reset();
            await Shell.Current.GoToAsync("//Main");
        }
        catch (InvalidCredentialsException ex)
        {
            PasswordError = ex.Message;
        }
        catch (Exception)
        {
            PasswordError = "Something went wrong. Please try again.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
