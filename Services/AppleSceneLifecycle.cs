#if IOS || MACCATALYST
using AppAmbit;
using Microsoft.Maui.LifecycleEvents;
#if IOS
using AppAmbit.PushNotifications;
using Foundation;
using UIKit;
#endif

namespace organization_app_starter_maui.Services;

/// <summary>With the UIKit scene lifecycle, iOS stops calling the application-level
/// background/foreground callbacks that AppAmbit (as of 4.2.2) uses to end and resume
/// sessions, and stops passing the tapped notification in the launch options. Forward the
/// scene equivalents. Remove this once the SDK handles scenes itself.</summary>
internal static class AppleSceneLifecycle
{
    private static bool _wasInBackground;

    public static void Register(ILifecycleBuilder events) => events.AddiOS(ios =>
    {
        ios.SceneDidEnterBackground(_ =>
        {
            _wasInBackground = true;
            AppAmbitSdk.Sleep();
        });

        // Also raised on a cold launch, where the SDK has already started its session.
        ios.SceneWillEnterForeground(scene =>
        {
            if (!_wasInBackground)
                return;
            _wasInBackground = false;
            _ = AppAmbitSdk.ResumeAsync();
        });

#if IOS
        ios.SceneWillConnect((_, _, options) =>
        {
            var userInfo = options.NotificationResponse?.Notification.Request.Content.UserInfo;
            if (userInfo is not null)
                PushNotifications.HandleLaunchOptions(
                    new NSDictionary(UIApplication.LaunchOptionsRemoteNotificationKey, userInfo));
        });
#endif
    });
}
#endif
