using AppAmbit;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using organization_app_starter_maui.Models;
using organization_app_starter_maui.Services.Helpers;

namespace organization_app_starter_maui.Services;

/// <summary>Wraps `AppAmbit.Cms.Content&lt;T&gt;(collection)` and ports the feed-building
/// (`HomeScreen.tsx`) and content-block resolution (`ItemDetailScreen.tsx`) logic.</summary>
public class CmsService
{
    private const int MaxPerPage = 100;
    private static readonly TimeSpan SdkReadyTimeout = TimeSpan.FromSeconds(5);

    public async Task<List<FeedModel>> GetFeedSectionsAsync(CancellationToken cancellationToken = default)
    {
        await WaitForSdkReadyAsync(cancellationToken);
        // Do not add GetPerPage() here: with it the API returned the sections without their
        // `carousel` cards expanded, which leaves every carousel empty.
        var raw = await Cms.Content<JObject>("feed_carousel").GetListAsync(cancellationToken);
        return BuildSections(raw);
    }

    public async Task<List<ContentDetailItem>> GetContentBlocksAsync(CollectionItemModel item, CancellationToken cancellationToken = default)
    {
        await WaitForSdkReadyAsync(cancellationToken);
        var inlineDetail = item.ContentDetail;
        var inlineContent = ContentBlockParser.ToList(inlineDetail?.Content);

        if (inlineContent.Count > 0 && !ContentBlockParser.IsRelationId(inlineContent[0]))
        {
            return inlineContent
                .Select(ContentBlockParser.ParseBlock)
                .Where(b => b is not null)
                .Select(b => b!)
                .ToList();
        }

        if (inlineContent.Count > 0 && ContentBlockParser.IsRelationId(inlineContent[0]))
        {
            var entryIds = inlineContent
                .Select(ExtractEntryId)
                .Where(id => !string.IsNullOrEmpty(id))
                .Select(id => id!)
                .ToList();

            var fetched = await FetchEntriesByIdsAsync("content_detail_items", entryIds, cancellationToken);
            return fetched
                .Select(e => ContentBlockParser.ParseBlock(e))
                .Where(b => b is not null)
                .Select(b => b!)
                .ToList();
        }

        var detailId = item.ContentDetailId ?? inlineDetail?.Id;
        if (!string.IsNullOrEmpty(detailId))
        {
            var detailList = await FetchEntriesByIdsAsync("content_details", new List<string> { detailId }, cancellationToken);
            if (detailList.Count > 0)
            {
                var detail = detailList[0];
                var entryIds = ContentBlockParser.ToList(detail["content"])
                    .Select(ExtractEntryId)
                    .Where(id => !string.IsNullOrEmpty(id))
                    .Select(id => id!)
                    .ToList();

                if (entryIds.Count > 0)
                {
                    var fetched = await FetchEntriesByIdsAsync("content_detail_items", entryIds, cancellationToken);
                    return fetched
                        .Select(e => ContentBlockParser.ParseBlock(e))
                        .Where(b => b is not null)
                        .Select(b => b!)
                        .ToList();
                }
            }
        }

        if (!string.IsNullOrEmpty(item.LookupKey))
        {
            var raw = await Cms.Content<JObject>("content_detail_items")
                .Equals("lookup_key", item.LookupKey)
                .GetListAsync(cancellationToken);

            return raw
                .Select(e => ContentBlockParser.ParseBlock(e))
                .Where(b => b is not null)
                .Select(b => b!)
                .ToList();
        }

        return new List<ContentDetailItem>();
    }

    private static string? ExtractEntryId(JToken entry)
    {
        if (entry.Type == JTokenType.String)
            return entry.Value<string>();

        if (entry is JObject obj)
            return obj["entry_id"]?.ToString() ?? obj["id"]?.ToString();

        return null;
    }

    private static async Task<List<JObject>> FetchEntriesByIdsAsync(string contentType, List<string> ids, CancellationToken cancellationToken)
    {
        var idSet = new HashSet<string>(ids);
        var byId = new Dictionary<string, JObject>();

        var page = 1;
        while (true)
        {
            var pageItems = await Cms.Content<JObject>(contentType)
                .GetPerPage(MaxPerPage)
                .GetPage(page)
                .GetListAsync(cancellationToken);

            foreach (var entry in pageItems)
            {
                var entryId = entry["id"]?.ToString() ?? string.Empty;
                if (idSet.Contains(entryId))
                    byId[entryId] = entry;
            }

            page++;
            if (pageItems.Count < MaxPerPage || byId.Count >= idSet.Count)
                break;
        }

        return ids.Where(byId.ContainsKey).Select(id => byId[id]).ToList();
    }

    private static string ResolveCardType(JToken? rawType)
    {
        var t = ContentBlockParser.ResolveString(rawType).ToLowerInvariant();
        return t is CardType.Featured or CardType.Large or CardType.Small ? t : CardType.Large;
    }

    private static CollectionItemModel ParseCollectionItem(JObject raw)
    {
        var rawDetail = raw["content_detail"] ?? raw["content"];
        var detailId = (rawDetail as JObject)?["id"]?.ToString()
            ?? ContentBlockParser.ResolveRelationId(rawDetail);

        var contentDetail = rawDetail is JObject detailObj
            ? detailObj.ToObject<ContentDetailRef>()
            : null;

        return new CollectionItemModel
        {
            Id = raw["id"]?.ToString() ?? string.Empty,
            LookupKey = NullIfEmpty(ContentBlockParser.ResolveString(raw["lookup_key"])),
            Title = NullIfEmpty(ContentBlockParser.ResolveString(raw["title"])),
            Subtitle = NullIfEmpty(ContentBlockParser.ResolveString(raw["subtitle"])),
            Body = NullIfEmpty(ContentBlockParser.ResolveString(raw["body"])),
            ImageUrl = NullIfJsonNull(raw["image_url"]) ?? raw["image"],
            Badge = NullIfEmpty(ContentBlockParser.ResolveString(raw["badge"])),
            ContentDetailId = NullIfEmpty(detailId ?? string.Empty),
            ContentDetail = contentDetail,
            Raw = raw,
        };
    }

    private static List<FeedModel> BuildSections(List<JObject> raw)
    {
        var entries = raw
            .OrderBy(e => e["display_order"]?.Value<int?>() ?? 0)
            .ToList();

        var featuredItems = new List<CollectionItemModel>();
        var nonFeatured = new List<FeedModel>();

        foreach (var entry in entries)
        {
            var cardType = ResolveCardType(entry["card_type"]);
            var items = ContentBlockParser.ToList(entry["carousel"])
                .OfType<JObject>()
                .Select(ParseCollectionItem)
                .ToList();

            if (cardType == CardType.Featured)
            {
                featuredItems.AddRange(items);
            }
            else
            {
                var isCollection = entry["is_collection"]?.Value<bool?>() ?? false;
                var sectionTitle = NullIfEmpty(ContentBlockParser.ResolveString(entry["title"]));
                var collection = isCollection ? items : new List<CollectionItemModel> { ParseCollectionItem(entry) };
                foreach (var collectionItem in collection)
                    collectionItem.SectionTitle = sectionTitle;

                nonFeatured.Add(new FeedModel
                {
                    Id = entry["id"]?.ToString() ?? string.Empty,
                    Title = sectionTitle,
                    Subtitle = NullIfEmpty(ContentBlockParser.ResolveString(entry["subtitle"])),
                    CardType = cardType,
                    IsCollection = isCollection,
                    Collection = collection,
                });
            }
        }

        var result = new List<FeedModel>();

        if (featuredItems.Count > 0)
        {
            result.Add(new FeedModel
            {
                Id = "featured-merged",
                Title = null,
                Subtitle = null,
                CardType = CardType.Featured,
                IsCollection = true,
                Collection = featuredItems,
            });
        }

        result.AddRange(nonFeatured);
        return result;
    }

    private static JToken? NullIfJsonNull(JToken? token) => token?.Type == JTokenType.Null ? null : token;

    private static string? NullIfEmpty(string value) => string.IsNullOrEmpty(value) ? null : value;

    private static async Task WaitForSdkReadyAsync(CancellationToken cancellationToken)
    {
        var deadline = DateTime.UtcNow.Add(SdkReadyTimeout);
        while (!AppAmbitSdk.IsInitialized && DateTime.UtcNow < deadline)
            await Task.Delay(50, cancellationToken);
    }
}
