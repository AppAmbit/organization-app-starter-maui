namespace organization_app_starter_maui.Views.Controls.Auth;

/// <summary>Ports the header chrome of `src/components/auth/AuthCard.tsx`
/// (icon circle + title + subtitle). Form fields are placed below it by the page.</summary>
public partial class AuthCardView : ContentView
{
    public static readonly BindableProperty IconProperty =
        BindableProperty.Create(nameof(Icon), typeof(string), typeof(AuthCardView), "👤");

    public static readonly BindableProperty TitleTextProperty =
        BindableProperty.Create(nameof(TitleText), typeof(string), typeof(AuthCardView));

    public static readonly BindableProperty SubtitleTextProperty =
        BindableProperty.Create(nameof(SubtitleText), typeof(string), typeof(AuthCardView));

    public string Icon
    {
        get => (string)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public string? TitleText
    {
        get => (string?)GetValue(TitleTextProperty);
        set => SetValue(TitleTextProperty, value);
    }

    public string? SubtitleText
    {
        get => (string?)GetValue(SubtitleTextProperty);
        set => SetValue(SubtitleTextProperty, value);
    }

    public AuthCardView()
    {
        InitializeComponent();
    }
}
