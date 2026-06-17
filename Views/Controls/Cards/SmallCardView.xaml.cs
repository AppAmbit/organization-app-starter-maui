using System.Windows.Input;

namespace organization_app_starter_maui.Views.Controls.Cards;

public partial class SmallCardView : ContentView
{
    public static readonly BindableProperty TapCommandProperty =
        BindableProperty.Create(nameof(TapCommand), typeof(ICommand), typeof(SmallCardView));

    public ICommand? TapCommand
    {
        get => (ICommand?)GetValue(TapCommandProperty);
        set => SetValue(TapCommandProperty, value);
    }

    public SmallCardView()
    {
        InitializeComponent();
    }
}
