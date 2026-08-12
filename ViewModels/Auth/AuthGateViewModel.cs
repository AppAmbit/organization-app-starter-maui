using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace organization_app_starter_maui.ViewModels.Auth;

/// <summary>Ports `src/screens/auth/AuthGateScreen.tsx` — toggles between
/// the login and register forms on a single screen.</summary>
public partial class AuthGateViewModel : ObservableObject
{
    public LoginViewModel Login { get; }

    public RegisterViewModel Register { get; }

    [ObservableProperty]
    private bool isLoginMode = true;

    public AuthGateViewModel(LoginViewModel login, RegisterViewModel register)
    {
        Login = login;
        Register = register;
    }

    [RelayCommand]
    private void SwitchToRegister() => IsLoginMode = false;

    [RelayCommand]
    private void SwitchToLogin() => IsLoginMode = true;
}
