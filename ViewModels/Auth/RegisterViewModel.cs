using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using organization_app_starter_maui.Services;
using organization_app_starter_maui.Services.Helpers;

namespace organization_app_starter_maui.ViewModels.Auth;

/// <summary>Ports `src/screens/auth/RegisterScreen.tsx`.</summary>
public partial class RegisterViewModel : ObservableObject
{
    private readonly AuthService _authService;
    private readonly ISessionService _sessionService;
    private readonly AnalyticsService _analytics;
    private readonly AppSession _session;

    public RegisterViewModel(AuthService authService, ISessionService sessionService, AnalyticsService analytics, AppSession session)
    {
        _authService = authService;
        _sessionService = sessionService;
        _analytics = analytics;
        _session = session;
    }

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string email = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private string confirmPassword = string.Empty;

    [ObservableProperty]
    private string? nameError;

    [ObservableProperty]
    private string? emailError;

    [ObservableProperty]
    private string? passwordError;

    [ObservableProperty]
    private string? confirmPasswordError;

    [ObservableProperty]
    private bool isLoading;

    public void Reset()
    {
        Name = string.Empty;
        Email = string.Empty;
        Password = string.Empty;
        ConfirmPassword = string.Empty;
        NameError = null;
        EmailError = null;
        PasswordError = null;
        ConfirmPasswordError = null;
        IsLoading = false;
    }

    partial void OnNameChanged(string value) => NameError = null;

    partial void OnEmailChanged(string value) => EmailError = null;

    partial void OnPasswordChanged(string value) => PasswordError = null;

    partial void OnConfirmPasswordChanged(string value) => ConfirmPasswordError = null;

    [RelayCommand]
    private async Task SubmitAsync()
    {
        var nameValidation = AuthValidation.ValidateName(Name);
        var emailValidation = AuthValidation.ValidateEmail(Email);
        var passwordValidation = AuthValidation.ValidatePassword(Password);
        var confirmPasswordValidation = passwordValidation is null
            ? AuthValidation.ValidateConfirmPassword(Password, ConfirmPassword)
            : null;

        NameError = nameValidation;
        EmailError = emailValidation;
        PasswordError = passwordValidation;
        ConfirmPasswordError = confirmPasswordValidation;

        if (nameValidation is not null || emailValidation is not null
            || passwordValidation is not null || confirmPasswordValidation is not null)
            return;

        IsLoading = true;
        try
        {
            var user = await _authService.RegisterAsync(Name, Email, Password);
            var session = await _sessionService.CreateSessionAsync(user);
            await _sessionService.SaveSessionLocallyAsync(session);
            try { _analytics.UserRegistered(user.Email); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"[Analytics] {ex.Message}"); }
            _session.SetUser(user);
            Reset();
            await Shell.Current.GoToAsync("//Main");
        }
        catch (EmailAlreadyExistsException ex)
        {
            EmailError = ex.Message;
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
