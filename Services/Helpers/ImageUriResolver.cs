using Newtonsoft.Json.Linq;

namespace organization_app_starter_maui.Services.Helpers;

/// <summary>Ports `src/utils/image.ts` resolveImageUri: normalizes the many shapes
/// CMS image fields can take into a plain URL string.</summary>
public static class ImageUriResolver
{
    public static string? Resolve(JToken? raw)
    {
        if (raw is null || raw.Type == JTokenType.Null)
            return null;

        if (raw.Type == JTokenType.String)
        {
            var s = raw.Value<string>();
            return string.IsNullOrWhiteSpace(s) ? null : s;
        }

        if (raw.Type == JTokenType.Array)
        {
            var array = (JArray)raw;
            return array.Count > 0 ? Resolve(array[0]) : null;
        }

        if (raw.Type == JTokenType.Object)
        {
            var obj = (JObject)raw;

            var data = obj["data"];
            if (data is not null)
                return Resolve(data);

            var file = obj["file"];
            if (file is not null)
                return Resolve(file);

            foreach (var key in new[] { "url", "uri", "src", "file_url" })
            {
                var value = obj[key];
                if (value is not null)
                {
                    var resolved = Resolve(value);
                    if (resolved is not null)
                        return resolved;
                }
            }
        }

        return null;
    }
}
