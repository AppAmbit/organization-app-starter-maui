using System.Windows.Input;

namespace organization_app_starter_maui.Views.Controls.Cards;

public partial class FeaturedCardView : ContentView
{
    public static readonly BindableProperty TapCommandProperty =
        BindableProperty.Create(nameof(TapCommand), typeof(ICommand), typeof(FeaturedCardView));

    public ICommand? TapCommand
    {
        get => (ICommand?)GetValue(TapCommandProperty);
        set => SetValue(TapCommandProperty, value);
    }

    public FeaturedCardView()
    {
        InitializeComponent();

        var screenWidth = DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;
        CardGrid.WidthRequest = screenWidth;
    }
}
