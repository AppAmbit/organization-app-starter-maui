using System.Globalization;
using Newtonsoft.Json.Linq;
using organization_app_starter_maui.Services.Helpers;

namespace organization_app_starter_maui.Converters;

/// <summary>Converts a CMS image field (string / array / object) into a plain URL
/// string via <see cref="ImageUriResolver"/>.</summary>
public class ImageUrlConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value switch
        {
            JToken token => ImageUriResolver.Resolve(token),
            string s => s,
            _ => null,
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
