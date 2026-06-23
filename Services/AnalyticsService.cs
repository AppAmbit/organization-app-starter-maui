using AppAmbit;

namespace organization_app_starter_maui.Services;

/// <summary>Wraps `AppAmbit.Analytics.TrackEvent` for the events tracked by the
/// React Native app (via `AppAmbit.trackEvent`).</summary>
public class AnalyticsService
{
    public void UserLoggedIn(string email) =>
        Analytics.TrackEvent("User Logged In", new Dictionary<string, string> { ["email"] = email });

    public void UserRegistered(string email) =>
        Analytics.TrackEvent("User Registered", new Dictionary<string, string> { ["email"] = email });

    public void UserLoggedOut() =>
        Analytics.TrackEvent("User Logged Out", new Dictionary<string, string>());

    public void NotificationOpened(string title, string body) =>
        Analytics.TrackEvent("Notification Opened", new Dictionary<string, string>
        {
            ["title"] = title,
            ["body"] = body,
        });

    public void AccountDeleted(string email) =>
        Analytics.TrackEvent("User Deleted Account", new Dictionary<string, string> { ["email"] = email });

    public void CategorySelected(string category) =>
        Analytics.TrackEvent("Category Selected", new Dictionary<string, string> { ["category"] = category });

    public void ResourceOpened(string url, string label) =>
        Analytics.TrackEvent("Resource Opened", new Dictionary<string, string>
        {
            ["url"] = url,
            ["label"] = label,
        });

    public void ContentOpened(string contentId, string contentTitle) =>
        Analytics.TrackEvent("Content Opened", new Dictionary<string, string>
        {
            ["content_id"] = contentId,
            ["content_title"] = contentTitle,
        });

    public void VideoPlayed(string url) =>
        Analytics.TrackEvent("Video Played", new Dictionary<string, string> { ["url"] = url });
}
