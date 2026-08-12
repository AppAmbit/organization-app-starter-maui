using System.Globalization;
using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Converters;

/// <summary>Ports `iconForSource` from `src/screens/NotificationsScreen.tsx`.</summary>
public class NotificationIconConverter : IValueConverter
{
    //  = notifications (filled),  = notifications_none (outline) — Material Icons
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value as string == NotificationSource.Opened ? "" : "";

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
