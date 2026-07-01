using Microsoft.Extensions.DependencyInjection;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui.Views;

/// <summary>Custom tab container — shows all 6 sections without platform "More" overflow.</summary>
public partial class MainPage : ContentPage
{
    private readonly IServiceProvider _services;
    private readonly NotificationStore _notificationStore;
    private readonly PushNotificationService _push;
    private readonly ContentPage?[] _pages = new ContentPage[6];
    private readonly View?[] _tabViews = new View[6];
    private int _selectedIndex = -1;
    private bool _initialized;

    private Label[] _icons = null!;
    private Label[] _labels = null!;

    public MainPage(IServiceProvider services, NotificationStore notificationStore, PushNotificationService push)
    {
        _services = services;
        _notificationStore = notificationStore;
        _push = push;
        InitializeComponent();
        _icons  = [Icon0, Icon1, Icon2, Icon3, Icon4, Icon5];
        _labels = [Label0, Label1, Label2, Label3, Label4, Label5];
        _push.NotificationsChanged += OnNotificationsChanged;
        Unloaded += (_, _) => _push.NotificationsChanged -= OnNotificationsChanged;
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
        _ = RefreshNotificationBadgeAsync();
    }

    private void OnNotificationsChanged() => _ = RefreshNotificationBadgeAsync();

    private async Task RefreshNotificationBadgeAsync()
    {
        var all = await _notificationStore.GetAllAsync();
        var unread = all.Count(n => !n.IsRead);

        NotificationBadge.IsVisible = unread > 0;
        NotificationBadgeLabel.Text = unread > 9 ? "9+" : unread.ToString();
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
            ContentPage page = index switch
            {
                0 => _services.GetRequiredService<HomePage>(),
                1 => _services.GetRequiredService<CategoriesPage>(),
                2 => _services.GetRequiredService<ResourcesPage>(),
                3 => _services.GetRequiredService<NotificationsPage>(),
                4 => _services.GetRequiredService<AboutPage>(),
                5 => _services.GetRequiredService<ProfilePage>(),
                _ => throw new ArgumentOutOfRangeException()
            };
            _pages[index] = page;
            _tabViews[index] = page.Content;
            page.Content = null;
        }

        var content = _tabViews[index];
        if (content is null) return;

        TabContent.Content = content;
        content.BindingContext = _pages[index]!.BindingContext;

        (_pages[index] as ILoadable)?.OnTabSelected();

        UpdateTabColors(index);
    }

    private void UpdateTabColors(int selected)
    {
        if (_icons is null || _labels is null) return;

        var app = Application.Current;
        if (app is null) return;

        var resources = app.Resources;
        if (!resources.TryGetValue("Accent", out var accentObj) || accentObj is not Color accent)
            return;

        bool dark = app.RequestedTheme == AppTheme.Dark;
        var inactiveKey = dark ? "TextTertiaryDark" : "TextTertiaryLight";
        if (!resources.TryGetValue(inactiveKey, out var inactiveObj) || inactiveObj is not Color inactive)
            return;

        for (int i = 0; i < 6; i++)
        {
            var color = i == selected ? accent : inactive;
            _icons[i].TextColor  = color;
            _labels[i].TextColor = color;
            _labels[i].FontAttributes = i == selected ? FontAttributes.Bold : FontAttributes.None;
        }
    }
}
