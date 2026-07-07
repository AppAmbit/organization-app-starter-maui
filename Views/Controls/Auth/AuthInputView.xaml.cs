namespace organization_app_starter_maui.Views.Controls.Auth;

/// <summary>Ports `src/components/auth/AuthInput.tsx`.</summary>
public partial class AuthInputView : ContentView
{
    public static readonly BindableProperty LabelTextProperty =
        BindableProperty.Create(nameof(LabelText), typeof(string), typeof(AuthInputView));

    public static readonly BindableProperty IconGlyphProperty =
        BindableProperty.Create(nameof(IconGlyph), typeof(string), typeof(AuthInputView), "✉");

    public static readonly BindableProperty TextProperty =
        BindableProperty.Create(nameof(Text), typeof(string), typeof(AuthInputView), string.Empty, BindingMode.TwoWay);

    public static readonly BindableProperty PlaceholderProperty =
        BindableProperty.Create(nameof(Placeholder), typeof(string), typeof(AuthInputView));

    public static readonly BindableProperty ErrorTextProperty =
        BindableProperty.Create(nameof(ErrorText), typeof(string), typeof(AuthInputView));

    public static readonly BindableProperty IsSecureProperty =
        BindableProperty.Create(nameof(IsSecure), typeof(bool), typeof(AuthInputView), false, propertyChanged: OnIsSecureChanged);

    public static readonly BindableProperty IsHiddenProperty =
        BindableProperty.Create(nameof(IsHidden), typeof(bool), typeof(AuthInputView), false, propertyChanged: OnIsHiddenChanged);

    private const string EyeGlyph = "";
    private const string EyeOffGlyph = "";

    public static readonly BindableProperty EntryKeyboardProperty =
        BindableProperty.Create(nameof(EntryKeyboard), typeof(Keyboard), typeof(AuthInputView), Keyboard.Default);

    public string? LabelText
    {
        get => (string?)GetValue(LabelTextProperty);
        set => SetValue(LabelTextProperty, value);
    }

    public string IconGlyph
    {
        get => (string)GetValue(IconGlyphProperty);
        set => SetValue(IconGlyphProperty, value);
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public string? Placeholder
    {
        get => (string?)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    public bool IsSecure
    {
        get => (bool)GetValue(IsSecureProperty);
        set => SetValue(IsSecureProperty, value);
    }

    public bool IsHidden
    {
        get => (bool)GetValue(IsHiddenProperty);
        set => SetValue(IsHiddenProperty, value);
    }

    public Keyboard EntryKeyboard
    {
        get => (Keyboard)GetValue(EntryKeyboardProperty);
        set => SetValue(EntryKeyboardProperty, value);
    }

    public AuthInputView()
    {
        InitializeComponent();
    }

    private void OnToggleVisibility(object? sender, TappedEventArgs e) => IsHidden = !IsHidden;

    private static void OnIsSecureChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is AuthInputView view && (bool)newValue)
            view.IsHidden = true;
    }

    private static void OnIsHiddenChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is AuthInputView view)
            view.ToggleIcon.Text = (bool)newValue ? EyeOffGlyph : EyeGlyph;
    }
}
