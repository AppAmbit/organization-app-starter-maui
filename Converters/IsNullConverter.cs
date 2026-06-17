using System.Globalization;

namespace organization_app_starter_maui.Converters;

/// <summary>Returns true when the bound value is null. Pass ConverterParameter="invert" for the opposite.</summary>
public class IsNullConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var isNull = value is null;
        return string.Equals(parameter as string, "invert", StringComparison.OrdinalIgnoreCase) ? !isNull : isNull;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
