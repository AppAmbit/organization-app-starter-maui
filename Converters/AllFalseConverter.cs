using System.Globalization;

namespace organization_app_starter_maui.Converters;

/// <summary>Returns true only when every bound bool value is false. Used to show the
/// main content only when both `IsLoading` and "has error" are false.</summary>
public class AllFalseConverter : IMultiValueConverter
{
    public object Convert(object?[] values, Type targetType, object? parameter, CultureInfo culture)
        => values.All(v => v is bool b && !b);

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
