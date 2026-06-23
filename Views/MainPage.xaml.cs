using Microsoft.Extensions.DependencyInjection;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui.Views;

/// <summary>Custom tab container — shows all 6 sections without platform "More" overflow.</summary>
public partial class MainPage : ContentPage
{
    private readonly IServiceProvider _services;
    private readonly ContentPage?[] _pages = new ContentPage[6];
    private int _selectedIndex = -1;
    private bool _initialized;

    private Label[] _icons = null!;
    private Label[] _labels = null!;

    public MainPage(IServiceProvider services)
    {
        _services = services;
        InitializeComponent();
        _icons  = [Icon0, Icon1, Icon2, Icon3, Icon4, Icon5];
        _labels = [Label0, Label1, Label2, Label3, Label4, Label5];
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!_initialized)
        {
            _initialized = true;
            SelectTab(0);
            _ = _services.GetRequiredService<PushNotificationService>().RequestPermissionAndEnableAsync();
        }
    }

    // --- Tab tap handlers ---

    private void OnTab0Tapped(object? s, EventArgs e) => SelectTab(0);
    private void OnTab1Tapped(object? s, EventArgs e) => SelectTab(1);
    private void OnTab2Tapped(object? s, EventArgs e) => SelectTab(2);
    private void OnTab3Tapped(object? s, EventArgs e) => SelectTab(3);
    private void OnTab4Tapped(object? s, EventArgs e) => SelectTab(4);
    private void OnTab5Tapped(object? s, EventArgs e) => SelectTab(5);

    // --- Core switching logic ---

    private void SelectTab(int index)
    {
        if (_selectedIndex == index) return;
        _selectedIndex = index;

        if (_pages[index] is null)
        {
            _pages[index] = index switch
            {
                0 => _services.GetRequiredService<HomePage>(),
                1 => _services.GetRequiredService<CategoriesPage>(),
                2 => _services.GetRequiredService<ResourcesPage>(),
                3 => _services.GetRequiredService<NotificationsPage>(),
                4 => _services.GetRequiredService<AboutPage>(),
                5 => _services.GetRequiredService<ProfilePage>(),
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        var page = _pages[index]!;
        var content = page.Content;

        if (content is null) return;

        // Set AFTER reparenting: reparenting propagates null (inherited) to content;
        // setting BC here is a real null→viewModel change so MAUI fires BindingContextChanged
        // and re-applies all bindings in the subtree.
        TabContent.Content = content;
        content.BindingContext = page.BindingContext;

        System.Diagnostics.Debug.WriteLine($"[MainPage] SelectTab({index}): content.BC={content.BindingContext?.GetType().Name ?? "null"}, page.BC={page.BindingContext?.GetType().Name ?? "null"}");

        // Direct load trigger — bypasses SendAppearing's _hasAppeared one-shot guard
        (page as ILoadable)?.OnTabSelected();

        UpdateTabColors(index);
    }

    private void UpdateTabColors(int selected)
    {
        if (_icons is null || _labels is null) return;

        Color accent, inactive;
        try
        {
            accent   = (Color)Application.Current!.Resources["Accent"];
            bool dark = Application.Current.RequestedTheme == AppTheme.Dark;
            inactive = dark
                ? (Color)Application.Current.Resources["TextTertiaryDark"]
                : (Color)Application.Current.Resources["TextTertiaryLight"];
        }
        catch
        {
            return;
        }

        for (int i = 0; i < 6; i++)
        {
            var color = i == selected ? accent : inactive;
            _icons[i].TextColor  = color;
            _labels[i].TextColor = color;
            _labels[i].FontAttributes = i == selected ? FontAttributes.Bold : FontAttributes.None;
        }
    }
}
