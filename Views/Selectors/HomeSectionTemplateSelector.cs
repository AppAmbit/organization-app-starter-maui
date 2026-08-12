using organization_app_starter_maui.Models;

namespace organization_app_starter_maui.Views.Selectors;

/// <summary>Picks the right layout for a `FeedModel` section, mirroring the
/// `renderSection` switch in `src/screens/HomeScreen.tsx`.</summary>
public class HomeSectionTemplateSelector : DataTemplateSelector
{
    public DataTemplate? FeaturedTemplate { get; set; }
    public DataTemplate? SingleLargeTemplate { get; set; }
    public DataTemplate? LargeCarouselTemplate { get; set; }
    public DataTemplate? SmallCarouselTemplate { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        var section = (FeedModel)item;

        if (section.CardType == CardType.Featured)
            return FeaturedTemplate ?? throw new InvalidOperationException($"{nameof(FeaturedTemplate)} not set");

        if (section.CardType == CardType.Large)
            return section.IsCollection == true
                ? LargeCarouselTemplate ?? throw new InvalidOperationException($"{nameof(LargeCarouselTemplate)} not set")
                : SingleLargeTemplate ?? throw new InvalidOperationException($"{nameof(SingleLargeTemplate)} not set");

        return SmallCarouselTemplate ?? throw new InvalidOperationException($"{nameof(SmallCarouselTemplate)} not set");
    }
}
