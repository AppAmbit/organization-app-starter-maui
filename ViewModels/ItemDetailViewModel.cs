using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls;
using organization_app_starter_maui.Models;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui.ViewModels;

/// <summary>Ports `src/screens/ItemDetailScreen.tsx`.</summary>
public partial class ItemDetailViewModel : ObservableObject, IQueryAttributable
{
    private readonly CmsService _cms;
    private readonly AnalyticsService _analytics;

    public ItemDetailViewModel(CmsService cms, AnalyticsService analytics)
    {
        _cms = cms;
        _analytics = analytics;
    }

    public ObservableCollection<ContentDetailItem> Blocks { get; } = new();

    [ObservableProperty]
    private CollectionItemModel? item;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowLegacyContent))]
    private bool isLoadingBlocks = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowLegacyContent))]
    private string? legacyContent;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowLegacyContent))]
    private bool hasBlocks;

    /// <summary>True when there are no rendered blocks but legacy `body`/`subtitle` text exists.</summary>
    public bool ShowLegacyContent => !HasBlocks && !IsLoadingBlocks && !string.IsNullOrEmpty(LegacyContent);

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("Item", out var value) && value is CollectionItemModel collectionItem)
        {
            Item = collectionItem;
            LegacyContent = collectionItem.Body ?? collectionItem.Subtitle;
            _analytics.ContentOpened(collectionItem.Id, collectionItem.Title ?? string.Empty);
            _ = LoadBlocksAsync(collectionItem);
        }
    }

    private async Task LoadBlocksAsync(CollectionItemModel collectionItem)
    {
        IsLoadingBlocks = true;
        try
        {
            var blocks = await _cms.GetContentBlocksAsync(collectionItem);
            Blocks.Clear();
            foreach (var block in blocks)
                Blocks.Add(block);
            HasBlocks = Blocks.Count > 0;
        }
        catch
        {
            Blocks.Clear();
            HasBlocks = false;
        }
        finally
        {
            IsLoadingBlocks = false;
        }
    }
}
