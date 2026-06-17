using Microsoft.Extensions.DependencyInjection;
using organization_app_starter_maui.Services;
using organization_app_starter_maui.Views;
using organization_app_starter_maui.Views.Auth;

namespace organization_app_starter_maui;

public partial class AppShell : Shell
{
    public AppShell(IServiceProvider services)
    {
        InitializeComponent();

        AuthGateContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<AuthGatePage>());
        MainContent.ContentTemplate     = new DataTemplate(() => services.GetRequiredService<MainPage>());

        Routing.RegisterRoute(nameof(ItemDetailPage), new ServiceRouteFactory<ItemDetailPage>());

        services.GetRequiredService<PushNotificationService>().RegisterListeners();
    }
}

/// <summary>Resolves modal/pushed pages via the DI container so they can take
/// constructor-injected ViewModels (e.g. <see cref="ItemDetailPage"/>).</summary>
public class ServiceRouteFactory<T> : RouteFactory where T : Element
{
    public override Element GetOrCreate(IServiceProvider services)
        => services.GetRequiredService<T>();

    public override Element GetOrCreate() => throw new NotSupportedException();
}
