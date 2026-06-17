using organization_app_starter_maui.ViewModels;

namespace organization_app_starter_maui.Views;

/// <summary>Ports `src/screens/ProfileScreen.tsx`.</summary>
public partial class ProfilePage : ContentPage
{
    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
