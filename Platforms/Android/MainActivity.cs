using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using AppAmbit.PushNotifications;
using Microsoft.Maui.ApplicationModel;

namespace organization_app_starter_maui;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        PushNotifications.Start(this);
        PushNotifications.Android.HandleNotificationOpened(Intent);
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
