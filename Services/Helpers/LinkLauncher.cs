namespace organization_app_starter_maui.Services.Helpers;

/// <summary>Opens external links. URLs come from the CMS and the device may have no app to
/// handle them (e.g. mailto:), so a failure must not crash the app.</summary>
public static class LinkLauncher
{
    public static async Task OpenAsync(string url)
    {
        try
        {
            await Launcher.OpenAsync(url);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Link] Could not open '{url}': {ex.Message}");
        }
    }
}
