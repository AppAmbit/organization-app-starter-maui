using System.Windows.Input;
using organization_app_starter_maui.Theme;

namespace organization_app_starter_maui.Views.Controls.Cards;

public partial class SingleLargeCardView : ContentView
{
    public static readonly BindableProperty TapCommandProperty =
        BindableProperty.Create(nameof(TapCommand), typeof(ICommand), typeof(SingleLargeCardView));

    public ICommand? TapCommand
    {
        get => (ICommand?)GetValue(TapCommandProperty);
        set => SetValue(TapCommandProperty, value);
    }

    public SingleLargeCardView()
    {
        InitializeComponent();

        var screenWidth = DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;
        var cardWidth = screenWidth - Spacing.ScreenPaddingH * 2;
        CardBorder.HeightRequest = cardWidth * 0.6;
    }
}
