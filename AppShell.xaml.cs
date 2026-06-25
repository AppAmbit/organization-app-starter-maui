using Microsoft.Extensions.DependencyInjection;
using organization_app_starter_maui.Services;
using organization_app_starter_maui.Views;
using organization_app_starter_maui.Views.Auth;

namespace organization_app_starter_maui;

public partial class AppShell : Shell
{
    private readonly AppSession _appSession;
    private bool _initialRouteResolved;
    private bool _shellReady;

    public AppShell(IServiceProvider services)
    {
        InitializeComponent();
        _appSession = services.GetRequiredService<AppSession>();

        AuthGateContent.ContentTemplate = new DataTemplate(() => services.GetRequiredService<AuthGatePage>());
        MainContent.ContentTemplate     = new DataTemplate(() => services.GetRequiredService<MainPage>());

        Routing.RegisterRoute(nameof(ItemDetailPage), new ServiceRouteFactory<ItemDetailPage>());

        _appSession.Changed += () => MainThread.BeginInvokeOnMainThread(ResolveInitialRoute);
    }

    protected override void OnNavigated(ShellNavigatedEventArgs args)
    {
        base.OnNavigated(args);
        _shellReady = true;
        ResolveInitialRoute();
    }

    private void ResolveInitialRoute()
    {
        if (_initialRouteResolved || !_shellReady || _appSession.Loading)
            return;

        _initialRouteResolved = true;

        if (_appSession.IsLoggedIn)
            MainThread.BeginInvokeOnMainThread(() => _ = GoToAsync("//Main"));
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
