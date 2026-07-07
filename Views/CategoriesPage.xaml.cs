using organization_app_starter_maui.ViewModels;

namespace organization_app_starter_maui.Views;

/// <summary>Ports `src/screens/CategoriesScreen.tsx` (placeholder).</summary>
public partial class CategoriesPage : ContentPage
{
    public CategoriesPage(CategoriesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
