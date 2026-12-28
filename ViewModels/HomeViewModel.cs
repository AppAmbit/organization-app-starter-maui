using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using organization_app_starter_maui.Models;
using organization_app_starter_maui.Services;

namespace organization_app_starter_maui.ViewModels;

/// <summary>Ports `src/screens/HomeScreen.tsx`.</summary>
public partial class HomeViewModel : ObservableObject
{
    private readonly CmsService _cms;
    private readonly AnalyticsService _analytics;

    public HomeViewModel(CmsService cms, AnalyticsService analytics)
    {
        _cms = cms;
        _analytics = analytics;
    }

    public ObservableCollection<FeedModel> Sections { get; } = new();

    [ObservableProperty]
    private bool isLoading = true;

    [ObservableProperty]
    private string? errorMessage;

    [RelayCommand]
    private async Task LoadAsync()
    {
        // Keep showing the current feed while it refreshes.
        IsLoading = Sections.Count == 0;
        ErrorMessage = null;

        try
        {
            var sections = await _cms.GetFeedSectionsAsync();
            Sections.Clear();
            foreach (var section in sections)
                Sections.Add(section);
        }
        catch (Exception ex)
        {
            if (Sections.Count == 0)
                ErrorMessage = ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task SelectItemAsync(CollectionItemModel? item)
    {
        if (item is null)
            return;

        if (item.SectionTitle is not null)
            _analytics.CategorySelected(item.SectionTitle);

        await Shell.Current.GoToAsync(nameof(Views.ItemDetailPage), new Dictionary<string, object>
        {
            ["Item"] = item,
        });
    }
}
