using organization_app_starter_maui.ViewModels;

namespace organization_app_starter_maui.Views;

/// <summary>Ports `src/screens/ResourcesScreen.tsx` (placeholder).</summary>
public partial class ResourcesPage : ContentPage
{
    public ResourcesPage(ResourcesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
