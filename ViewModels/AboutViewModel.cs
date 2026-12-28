using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using organization_app_starter_maui.Services;
using organization_app_starter_maui.Services.Helpers;

namespace organization_app_starter_maui.ViewModels;

public record ExternalLink(string Label, string Url);

/// <summary>Ports `src/screens/AboutScreen.tsx` (static `ORG_INFO`).</summary>
public partial class AboutViewModel : ObservableObject
{
    private readonly AnalyticsService _analytics;

    public AboutViewModel(AnalyticsService analytics)
    {
        _analytics = analytics;
    }

    public string OrgName => "AppAmbit";

    public string OrgDescription =>
        "AppAmbit helps organizations build branded, production-ready apps with analytics, " +
        "content management, and push notifications built in.";

    public string ContactEmail => "hello@appambit.com";

    public string WebsiteUrl => "https://appambit.com";

    public List<ExternalLink> Links { get; } = new()
    {
        new ExternalLink("Documentation", "https://docs.appambit.com"),
        new ExternalLink("Privacy Policy", "https://appambit.com/privacy-policy"),
        new ExternalLink("Terms of Service", "https://appambit.com/terms-of-service"),
        new ExternalLink("Discord", "https://discord.com/invite/nJyetYue2s"),
        new ExternalLink("GitHub", "https://github.com/AppAmbit"),
    };

    [RelayCommand]
    private async Task OpenLinkAsync(ExternalLink? link)
    {
        if (link is null)
            return;

        _analytics.ResourceOpened(link.Url, link.Label);
        await LinkLauncher.OpenAsync(link.Url);
    }

    [RelayCommand]
    private async Task OpenEmailAsync()
    {
        _analytics.ResourceOpened($"mailto:{ContactEmail}", "Email");
        await LinkLauncher.OpenAsync($"mailto:{ContactEmail}");
    }

    [RelayCommand]
    private async Task OpenWebsiteAsync()
    {
        _analytics.ResourceOpened(WebsiteUrl, "Website");
        await LinkLauncher.OpenAsync(WebsiteUrl);
    }
}
