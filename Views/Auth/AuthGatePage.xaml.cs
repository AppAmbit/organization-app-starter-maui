using organization_app_starter_maui.ViewModels.Auth;

namespace organization_app_starter_maui.Views.Auth;

/// <summary>Ports `src/screens/auth/AuthGateScreen.tsx`.</summary>
public partial class AuthGatePage : ContentPage
{
    const double MaxCardWidth = 480;
    const double HorizontalPadding = 24;

    public AuthGatePage(AuthGateViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        SizeChanged += OnPageSizeChanged;
    }

    void OnPageSizeChanged(object? sender, EventArgs e)
    {
        var available = Width - (HorizontalPadding * 2);
        CardWrapper.WidthRequest = Math.Min(available, MaxCardWidth);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ViewModels.Auth.AuthGateViewModel vm)
        {
            vm.IsLoginMode = true;
            vm.Login.Reset();
            vm.Register.Reset();
        }
    }
}
