using organization_app_starter_maui.ViewModels.Auth;

namespace organization_app_starter_maui.Views.Auth;

/// <summary>Ports `src/screens/auth/AuthGateScreen.tsx`.</summary>
public partial class AuthGatePage : ContentPage
{
    public AuthGatePage(AuthGateViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
