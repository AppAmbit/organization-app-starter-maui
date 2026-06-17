namespace organization_app_starter_maui.Views;

/// <summary>
/// Implemented by tab pages that load data on selection.
/// MainPage calls OnTabSelected() instead of SendAppearing() so the load
/// is always triggered regardless of MAUI's _hasAppeared guard.
/// </summary>
public interface ILoadable
{
    void OnTabSelected();
}
