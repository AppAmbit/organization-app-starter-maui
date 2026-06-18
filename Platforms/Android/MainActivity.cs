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
        _ = RequestNotificationPermissionAsync();
    }

    // Uses MAUI's built-in Permissions API (guaranteed to surface the system dialog on
    // Android 13+) instead of the SDK wrapper, which requires onRequestPermissionsResult
    // forwarding that may not be wired up. POST_NOTIFICATIONS must also be declared in
    // AndroidManifest.xml or Android silently denies without showing a dialog.
    private async Task RequestNotificationPermissionAsync()
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(33))
            return;

        var status = await Permissions.RequestAsync<Permissions.PostNotifications>();
        if (status == PermissionStatus.Granted)
            PushNotifications.SetNotificationsEnabled(true, this);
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
