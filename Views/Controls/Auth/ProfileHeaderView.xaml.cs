namespace organization_app_starter_maui.Views.Controls.Auth;

/// <summary>Ports `src/components/auth/ProfileHeader.tsx`.</summary>
public partial class ProfileHeaderView : ContentView
{
    public static readonly BindableProperty NameTextProperty =
        BindableProperty.Create(nameof(NameText), typeof(string), typeof(ProfileHeaderView), string.Empty, propertyChanged: OnNameChanged);

    public static readonly BindableProperty EmailTextProperty =
        BindableProperty.Create(nameof(EmailText), typeof(string), typeof(ProfileHeaderView));

    public static readonly BindableProperty InitialsProperty =
        BindableProperty.Create(nameof(Initials), typeof(string), typeof(ProfileHeaderView), "?");

    public string NameText
    {
        get => (string)GetValue(NameTextProperty);
        set => SetValue(NameTextProperty, value);
    }

    public string? EmailText
    {
        get => (string?)GetValue(EmailTextProperty);
        set => SetValue(EmailTextProperty, value);
    }

    public string Initials
    {
        get => (string)GetValue(InitialsProperty);
        private set => SetValue(InitialsProperty, value);
    }

    public ProfileHeaderView()
    {
        InitializeComponent();
    }

    private static void OnNameChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is ProfileHeaderView view)
            view.Initials = GetInitials((string)newValue);
    }

    private static string GetInitials(string name)
    {
        var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return "?";
        if (parts.Length == 1)
            return parts[0][..Math.Min(2, parts[0].Length)].ToUpperInvariant();
        return $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant();
    }
}
