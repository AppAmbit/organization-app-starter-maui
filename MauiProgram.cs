using AppAmbitMaui;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.LifecycleEvents;
using organization_app_starter_maui.Services;
using organization_app_starter_maui.Services.Helpers;
using organization_app_starter_maui.ViewModels;
using organization_app_starter_maui.ViewModels.Auth;
using organization_app_starter_maui.Views;
using organization_app_starter_maui.Views.Auth;

namespace organization_app_starter_maui;

public static class MauiProgram
{
    public static IServiceProvider Services { get; private set; } = null!;

    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseAppAmbit(EnvConfig.AppKey)
            .ConfigureLifecycleEvents(events =>
            {
#if IOS || MACCATALYST
                AppleSceneLifecycle.Register(events);
#endif
            })
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
            });

#if IOS
        // AuthInputView draws its own border; drop the native UITextField one.
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoNativeBorder",
            (handler, _) => handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None);
#endif

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var services = builder.Services;

        // Services
        services.AddSingleton<AuthService>();
        services.AddSingleton<NotificationStore>();
        services.AddSingleton<AnalyticsService>();
        services.AddSingleton<ISessionService, SessionService>();
        services.AddSingleton<PushNotificationService>();
        services.AddSingleton<CmsService>();

        // Infrastructure (AppSession depends on SessionService)
        services.AddSingleton<AppSession>();

        // ViewModels (Auth)
        services.AddTransient<LoginViewModel>();
        services.AddTransient<RegisterViewModel>();
        services.AddTransient<AuthGateViewModel>();

        // ViewModels (Tabs + modal)
        services.AddTransient<HomeViewModel>();
        services.AddTransient<CategoriesViewModel>();
        services.AddTransient<ResourcesViewModel>();
        services.AddTransient<NotificationsViewModel>();
        services.AddTransient<AboutViewModel>();
        services.AddTransient<ProfileViewModel>();
        services.AddTransient<ItemDetailViewModel>();

        // Pages
        services.AddTransient<AuthGatePage>();
        services.AddTransient<MainPage>();
        services.AddTransient<HomePage>();
        services.AddTransient<CategoriesPage>();
        services.AddTransient<ResourcesPage>();
        services.AddTransient<NotificationsPage>();
        services.AddTransient<AboutPage>();
        services.AddTransient<ProfilePage>();
        services.AddTransient<ItemDetailPage>();

        // Shell + App
        services.AddSingleton<AppShell>();
        services.AddSingleton<App>();

        var app = builder.Build();
        Services = app.Services;
        return app;
    }
}
