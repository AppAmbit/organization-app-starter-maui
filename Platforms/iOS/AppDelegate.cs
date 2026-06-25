using Foundation;
using UIKit;
using AppAmbit.PushNotifications;
using Microsoft.Extensions.DependencyInjection;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui;

[Register("AppDelegate")]
public class AppDelegate : MauiUIApplicationDelegate
{
	protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();

	public override bool FinishedLaunching(UIApplication app, NSDictionary? options)
	{
		var result = base.FinishedLaunching(app, options);

		var capturedOptions = options;
		_ = Task.Run(() =>
		{
			try
			{
				PushNotifications.Start();
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"[Push] iOS Start error: {ex.Message}");
				return;
			}

			MainThread.BeginInvokeOnMainThread(() =>
			{
				try
				{
					MauiProgram.Services.GetRequiredService<PushNotificationService>().RegisterListeners();
					PushNotifications.HandleLaunchOptions(capturedOptions);
				}
				catch (Exception ex)
				{
					System.Diagnostics.Debug.WriteLine($"[Push] iOS listener error: {ex.Message}");
				}
			});
		});

		return result;
	}
}
