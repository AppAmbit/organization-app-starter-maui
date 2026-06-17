using Microsoft.Extensions.DependencyInjection;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        _services = services;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(_services.GetRequiredService<AppShell>());
        _ = RestoreSessionAsync();
        return window;
    }

    private async Task RestoreSessionAsync()
    {
        var session = _services.GetRequiredService<AppSession>();
        var sessionService = _services.GetRequiredService<SessionService>();

        try
        {
            var result = await sessionService.RestoreSessionAsync();
            if (result is not null)
            {
                session.SetUser(result.User);
                session.SetLoading(false);

                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Shell.Current.GoToAsync("//Main");
                });

                var valid = await result.OnInvalidated;
                if (!valid)
                {
                    session.SetUser(null);
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await Shell.Current.GoToAsync($"//{nameof(Views.Auth.AuthGatePage)}");
                    });
                }
            }
            else
            {
                session.SetLoading(false);
            }
        }
        catch
        {
            session.SetLoading(false);
        }
    }
}
