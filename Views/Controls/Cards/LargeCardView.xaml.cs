using System.Windows.Input;

namespace organization_app_starter_maui.Views.Controls.Cards;

public partial class LargeCardView : ContentView
{
    public static readonly BindableProperty TapCommandProperty =
        BindableProperty.Create(nameof(TapCommand), typeof(ICommand), typeof(LargeCardView));

    public ICommand? TapCommand
    {
        get => (ICommand?)GetValue(TapCommandProperty);
        set => SetValue(TapCommandProperty, value);
    }

    public LargeCardView()
    {
        InitializeComponent();

        var screenWidth = DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;
        var cardWidth = screenWidth * 0.85;
        CardBorder.WidthRequest = cardWidth;
        CardBorder.HeightRequest = cardWidth * 0.6;
    }
}
