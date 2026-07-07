using System.Windows.Input;

namespace organization_app_starter_maui.Views.Controls.Auth;

/// <summary>Ports `src/components/auth/AuthButton.tsx`.</summary>
public partial class AuthButtonView : ContentView
{
    public static readonly BindableProperty LabelTextProperty =
        BindableProperty.Create(nameof(LabelText), typeof(string), typeof(AuthButtonView));

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(AuthButtonView));

    public static readonly BindableProperty CommandParameterProperty =
        BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(AuthButtonView));

    public static readonly BindableProperty IsLoadingProperty =
        BindableProperty.Create(nameof(IsLoading), typeof(bool), typeof(AuthButtonView));

    public static readonly BindableProperty VariantProperty =
        BindableProperty.Create(nameof(Variant), typeof(string), typeof(AuthButtonView), "primary", propertyChanged: OnVariantChanged);

    public static readonly BindableProperty IsSolidProperty =
        BindableProperty.Create(nameof(IsSolid), typeof(bool), typeof(AuthButtonView), true);

    public string? LabelText
    {
        get => (string?)GetValue(LabelTextProperty);
        set => SetValue(LabelTextProperty, value);
    }

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    public bool IsLoading
    {
        get => (bool)GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }

    /// <summary>"primary" (default), "ghost", or "destructive".</summary>
    public string Variant
    {
        get => (string)GetValue(VariantProperty);
        set => SetValue(VariantProperty, value);
    }

    public bool IsSolid
    {
        get => (bool)GetValue(IsSolidProperty);
        set => SetValue(IsSolidProperty, value);
    }

    public AuthButtonView()
    {
        InitializeComponent();
    }

    private static void OnVariantChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not AuthButtonView view)
            return;

        var variant = (string)newValue;
        view.IsSolid = variant != "ghost";

        var colorKey = variant == "destructive" ? "Error" : "Accent";
        if (Application.Current?.Resources.TryGetValue(colorKey, out var color) == true)
            view.SolidBorder.BackgroundColor = (Color)color;
    }
}
