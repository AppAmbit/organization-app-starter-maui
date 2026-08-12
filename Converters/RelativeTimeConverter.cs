using System.Globalization;

namespace organization_app_starter_maui.Converters;

/// <summary>Ports `formatRelativeTime` from `src/screens/NotificationsScreen.tsx`.
/// Expects a Unix timestamp in milliseconds (long).</summary>
public class RelativeTimeConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not long timestamp)
            return string.Empty;

        var diff = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - timestamp;
        var mins = diff / 60_000;

        if (mins < 1) return "Just now";
        if (mins < 60) return $"{mins} min ago";

        var hours = mins / 60;
        if (hours < 24) return $"{hours}h ago";

        var days = hours / 24;
        return days == 1 ? "Yesterday" : $"{days} days ago";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
