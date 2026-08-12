using Newtonsoft.Json.Linq;
using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Services.Helpers;

/// <summary>Ports `src/utils/contentBlockParser.ts`.</summary>
public static class ContentBlockParser
{
    public static List<JToken> ToList(JToken? raw)
    {
        if (raw is null)
            return new List<JToken>();

        if (raw.Type == JTokenType.Array)
            return ((JArray)raw).ToList();

        if (raw.Type == JTokenType.Object)
        {
            var obj = (JObject)raw;
            foreach (var key in new[] { "data", "items", "results" })
            {
                if (obj[key] is JArray array)
                    return array.ToList();
            }
        }

        return new List<JToken>();
    }

    public static string ResolveString(JToken? raw)
    {
        if (raw is null || raw.Type == JTokenType.Null)
            return string.Empty;

        var value = raw;

        if (value.Type == JTokenType.Array)
        {
            var array = (JArray)value;
            value = array.Count > 0 ? array[0] : null;
        }

        if (value is JObject obj)
        {
            JToken? resolved = obj["value"] ?? obj["key"] ?? obj["name"]
                ?? obj["title"] ?? obj["label"] ?? obj["id"];
            value = resolved ?? value;
        }

        if (value is null || value.Type == JTokenType.Null)
            return string.Empty;

        return value.Type == JTokenType.Object
            ? string.Empty
            : value.ToString().Trim();
    }

    public static ContentDetailItem? ParseBlock(JToken? raw)
    {
        if (raw is not JObject obj)
            return null;

        var type = ResolveString(obj["type"]);
        if (type != ContentBlockType.Button && type != ContentBlockType.Text
            && type != ContentBlockType.Image && type != ContentBlockType.Video)
            return null;

        return new ContentDetailItem
        {
            Id = obj["id"]?.ToString() ?? Guid.NewGuid().ToString(),
            LookupKey = NullIfEmpty(ResolveString(obj["lookup_key"])),
            Type = type,
            Text = NullIfEmpty(ResolveString(obj["text"])),
            ButtonText = NullIfEmpty(ResolveString(obj["button_text"])),
            ButtonColor = NullIfEmpty(ResolveString(obj["button_color"])),
            ButtonUrl = NullIfEmpty(ResolveString(obj["button_url"])),
            BannerVideo = NullIfEmpty(ResolveString(obj["banner_video"])),
            BannerImage = obj["banner_image"],
            BannerImageUrl = NullIfEmpty(ResolveString(obj["banner_image_url"])),
        };
    }

    public static string? ResolveRelationId(JToken? raw)
    {
        if (raw is null || raw.Type == JTokenType.Null)
            return null;

        if (raw.Type == JTokenType.String)
            return raw.Value<string>();

        var item = raw.Type == JTokenType.Array
            ? (((JArray)raw).Count > 0 ? ((JArray)raw)[0] : null)
            : raw;

        if (item is null || item.Type == JTokenType.Null)
            return null;

        if (item.Type == JTokenType.String)
            return item.Value<string>();

        if (item is JObject obj)
        {
            if (obj["id"] is JToken id && id.Type != JTokenType.Null)
                return id.ToString();

            if (obj["data"] is JObject data && data["id"] is JToken dataId && dataId.Type != JTokenType.Null)
                return dataId.ToString();
        }

        return null;
    }

    public static bool IsRelationId(JToken? raw)
    {
        if (raw is null)
            return false;

        if (raw.Type == JTokenType.String)
            return true;

        var item = raw.Type == JTokenType.Array
            ? (((JArray)raw).Count > 0 ? ((JArray)raw)[0] : null)
            : raw;

        if (item is not JObject obj)
            return false;

        var keys = obj.Properties().Select(p => p.Name).ToList();
        return keys.Count <= 2 && (keys.Contains("id") || keys.Contains("entry_id"));
    }

    private static string? NullIfEmpty(string value) => string.IsNullOrEmpty(value) ? null : value;
}
