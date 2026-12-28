using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Content.Res;
using Android.OS;
using AndroidX.Core.View;
using AppAmbit.PushNotifications;
using Microsoft.Maui.ApplicationModel;

namespace organization_app_starter_maui;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        ApplySystemBarContrast(Resources?.Configuration);
        PushNotifications.Start(this);
        PushNotifications.Android.HandleNotificationOpened(Intent);
    }

    public override void OnConfigurationChanged(Configuration newConfig)
    {
        base.OnConfigurationChanged(newConfig);
        ApplySystemBarContrast(newConfig);
    }

    // The app draws edge-to-edge over its own background, so the status/navigation bar
    // icons must follow the light/dark theme or they become invisible.
    private void ApplySystemBarContrast(Configuration? config)
    {
        if (Window is null || config is null)
            return;

        var isLight = (config.UiMode & UiMode.NightMask) != UiMode.NightYes;
        var controller = WindowCompat.GetInsetsController(Window, Window.DecorView);
        if (controller is null)
            return;

        controller.AppearanceLightStatusBars = isLight;
        controller.AppearanceLightNavigationBars = isLight;
    }

    protected override void OnDestroy()
    {
        // Clear focus from all input views before the DI container is disposed.
        // Without this, Android fires focus-change events during teardown and
        // MAUI's EntryHandler tries to resolve HideSoftInputOnTappedChangedManager
        // from an already-disposed IServiceProvider, causing a crash.
        Window?.DecorView?.ClearFocus();
        base.OnDestroy();
    }

    protected override void OnNewIntent(Intent? intent)
    {
        base.OnNewIntent(intent);
        Intent = intent;
        PushNotifications.Android.HandleNotificationOpened(intent);
    }
}
