using System.Globalization;

namespace organization_app_starter_maui.Converters;

/// <summary>Returns true when the bound string is non-null/non-empty — used to
/// show/hide optional title/subtitle labels.</summary>
public class StringNotEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        !string.IsNullOrEmpty(value as string);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
