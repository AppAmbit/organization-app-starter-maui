using organization_app_starter_maui.ViewModels;

namespace organization_app_starter_maui.Views;

/// <summary>Ports `src/screens/ItemDetailScreen.tsx`.</summary>
public partial class ItemDetailPage : ContentPage
{
    private readonly ItemDetailViewModel _viewModel;

    public ItemDetailPage(ItemDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        Unloaded += (_, _) => _viewModel.Dispose();
    }

    private async void OnBackTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
