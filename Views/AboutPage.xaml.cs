using organization_app_starter_maui.ViewModels;

namespace organization_app_starter_maui.Views;

/// <summary>Ports `src/screens/AboutScreen.tsx`.</summary>
public partial class AboutPage : ContentPage
{
    public AboutPage(AboutViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
