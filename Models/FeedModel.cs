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
    public string Id { get; set; } = string.Empty;

    [JsonProperty("lookup_key")]
    public string? LookupKey { get; set; }

    [JsonProperty("type")]
    public string Type { get; set; } = ContentBlockType.Text;

    [JsonProperty("text")]
    public string? Text { get; set; }

    [JsonProperty("button_text")]
    public string? ButtonText { get; set; }

    [JsonProperty("button_color")]
    public string? ButtonColor { get; set; }

    [JsonProperty("button_url")]
    public string? ButtonUrl { get; set; }

    [JsonProperty("banner_video")]
    public string? BannerVideo { get; set; }

    /// <summary>Raw filename or object - prefer <see cref="BannerImageUrl"/> when available.</summary>
    [JsonProperty("banner_image")]
    public JToken? BannerImage { get; set; }

    /// <summary>Full URL resolved by the CMS.</summary>
    [JsonProperty("banner_image_url")]
    public string? BannerImageUrl { get; set; }
}

/// <summary>
/// Shape of an inline `content_detail` object that may already contain
/// either resolved blocks or a list of {entry_id} references.
/// </summary>
public class ContentDetailRef
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("content")]
    public JToken? Content { get; set; }
}

/// <summary>An item coming from `carousel_items` (or from a section's `carousel` array).</summary>
public class CollectionItemModel
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("lookup_key")]
    public string? LookupKey { get; set; }

    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("subtitle")]
    public string? Subtitle { get; set; }

    [JsonProperty("body")]
    public string? Body { get; set; }

    [JsonProperty("image_url")]
    public JToken? ImageUrl { get; set; }

    [JsonProperty("badge")]
    public string? Badge { get; set; }

    /// <summary>Id of the related `content_details` record.</summary>
    [JsonProperty("content_detail_id")]
    public string? ContentDetailId { get; set; }

    /// <summary>Inline `content_detail` object (may be partial / reference list).</summary>
    [JsonProperty("content_detail")]
    public ContentDetailRef? ContentDetail { get; set; }

    [JsonProperty("_raw")]
    public JToken? Raw { get; set; }

    /// <summary>Title of the section this item belongs to (set by <c>CmsService</c>
    /// when building sections) — used for "Category Selected" analytics.</summary>
    [JsonIgnore]
    public string? SectionTitle { get; set; }
}

/// <summary>A feed section built from `feed_carousel` entries.</summary>
public class FeedModel
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("subtitle")]
    public string? Subtitle { get; set; }

    [JsonProperty("lookup_key")]
    public string? LookupKey { get; set; }

    [JsonProperty("is_collection")]
    public bool? IsCollection { get; set; }

    [JsonProperty("image")]
    public JToken? Image { get; set; }

    [JsonProperty("badge")]
    public string? Badge { get; set; }

    [JsonProperty("card_type")]
    public string? CardType { get; set; }

    [JsonProperty("collection")]
    public List<CollectionItemModel>? Collection { get; set; }

    [JsonIgnore]
    public CollectionItemModel? FirstItem => Collection is { Count: > 0 } ? Collection[0] : null;
}
