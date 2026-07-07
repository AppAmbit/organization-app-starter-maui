using System.Globalization;

namespace organization_app_starter_maui.Converters;

/// <summary>Returns true when <paramref name="value"/> equals the converter parameter (string, case-insensitive).</summary>
public class StringEqualsConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var text = value as string;
        var expected = parameter as string;
        return string.Equals(text, expected, StringComparison.OrdinalIgnoreCase);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
