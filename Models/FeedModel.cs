using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace organization_app_starter_maui.Models;

// CMS collection names used in this app:
//   feed_carousel        -> list of feed sections (top-level)
//   carousel_items       -> individual cards within a section
//   content_details      -> content groups that reference ordered entry_ids
//   content_detail_items -> actual renderable blocks (text / image / video / button)

public static class CardType
{
    public const string Featured = "featured";
    public const string Large = "large";
    public const string Small = "small";
    public const string Showcase = "showcase";
}

public static class ContentBlockType
{
    public const string Button = "button";
    public const string Text = "text";
    public const string Image = "image";
    public const string Video = "video";
}

/// <summary>A single renderable block coming from `content_detail_items`.</summary>
public class ContentDetailItem
{
    [JsonProperty("id")]
    public string Id { get; init; } = string.Empty;

    [JsonProperty("lookup_key")]
    public string? LookupKey { get; init; }

    [JsonProperty("type")]
    public string Type { get; init; } = ContentBlockType.Text;

    [JsonProperty("text")]
    public string? Text { get; init; }

    [JsonProperty("button_text")]
    public string? ButtonText { get; init; }

    [JsonProperty("button_color")]
    public string? ButtonColor { get; init; }

    [JsonProperty("button_url")]
    public string? ButtonUrl { get; init; }

    [JsonProperty("banner_video")]
    public string? BannerVideo { get; init; }

    /// <summary>Raw filename or object - prefer <see cref="BannerImageUrl"/> when available.</summary>
    [JsonProperty("banner_image")]
    public JToken? BannerImage { get; init; }

    /// <summary>Full URL resolved by the CMS.</summary>
    [JsonProperty("banner_image_url")]
    public string? BannerImageUrl { get; init; }
}

/// <summary>
/// Shape of an inline `content_detail` object that may already contain
/// either resolved blocks or a list of {entry_id} references.
/// </summary>
public class ContentDetailRef
{
    [JsonProperty("id")]
    public string Id { get; init; } = string.Empty;

    [JsonProperty("title")]
    public string? Title { get; init; }

    [JsonProperty("content")]
    public JToken? Content { get; init; }
}

/// <summary>An item coming from `carousel_items` (or from a section's `carousel` array).</summary>
public class CollectionItemModel
{
    [JsonProperty("id")]
    public string Id { get; init; } = string.Empty;

    [JsonProperty("lookup_key")]
    public string? LookupKey { get; init; }

    [JsonProperty("title")]
    public string? Title { get; init; }

    [JsonProperty("subtitle")]
    public string? Subtitle { get; init; }

    [JsonProperty("body")]
    public string? Body { get; init; }

    [JsonProperty("image_url")]
    public JToken? ImageUrl { get; init; }

    [JsonProperty("badge")]
    public string? Badge { get; init; }

    /// <summary>Id of the related `content_details` record.</summary>
    [JsonProperty("content_detail_id")]
    public string? ContentDetailId { get; init; }

    /// <summary>Inline `content_detail` object (may be partial / reference list).</summary>
    [JsonProperty("content_detail")]
    public ContentDetailRef? ContentDetail { get; init; }

    [JsonProperty("_raw")]
    public JToken? Raw { get; init; }

    [JsonIgnore]
    public string? SectionTitle { get; set; }
}

/// <summary>A feed section built from `feed_carousel` entries.</summary>
public class FeedModel
{
    [JsonProperty("id")]
    public string Id { get; init; } = string.Empty;

    [JsonProperty("title")]
    public string? Title { get; init; }

    [JsonProperty("subtitle")]
    public string? Subtitle { get; init; }

    [JsonProperty("lookup_key")]
    public string? LookupKey { get; init; }

    [JsonProperty("is_collection")]
    public bool? IsCollection { get; init; }

    [JsonProperty("image")]
    public JToken? Image { get; init; }

    [JsonProperty("badge")]
    public string? Badge { get; init; }

    [JsonProperty("card_type")]
    public string? CardType { get; init; }

    [JsonProperty("collection")]
    public List<CollectionItemModel>? Collection { get; init; }

    [JsonIgnore]
    public CollectionItemModel? FirstItem => Collection is { Count: > 0 } ? Collection[0] : null;
}
