using AppAmbit.PushNotifications;

namespace organization_app_starter_maui;

public partial class App
{
    partial void ProcessLaunchNotification()
    {
        var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
        if (activity?.Intent != null)
            PushNotifications.Android.HandleNotificationOpened(activity.Intent);
    }
}
