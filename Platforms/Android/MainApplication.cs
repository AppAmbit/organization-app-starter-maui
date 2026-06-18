using Android.App;
using Android.Runtime;
using Microsoft.Extensions.DependencyInjection;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui;

[Application]
public class MainApplication : MauiApplication
{
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
	}

	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

	public override void OnCreate()
	{
		base.OnCreate();
		// Register push listeners before any Activity or FirebaseMessagingService runs.
		// Without this, killed-app background notifications are lost because the SDK's
		// internal service fires onMessageReceived before AppShell registers listeners.
		MauiProgram.Services.GetRequiredService<PushNotificationService>().RegisterListeners();
	}
}
