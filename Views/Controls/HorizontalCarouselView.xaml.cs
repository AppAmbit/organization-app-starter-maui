using System.Collections;

namespace organization_app_starter_maui.Views.Controls;

/// <summary>Ports `src/components/carousels/HorizontalCarousel.tsx`.</summary>
public partial class HorizontalCarouselView : ContentView
{
    public static readonly BindableProperty TitleTextProperty =
        BindableProperty.Create(nameof(TitleText), typeof(string), typeof(HorizontalCarouselView));

    public static readonly BindableProperty SubtitleTextProperty =
        BindableProperty.Create(nameof(SubtitleText), typeof(string), typeof(HorizontalCarouselView));

    public static readonly BindableProperty ItemsSourceProperty =
        BindableProperty.Create(nameof(ItemsSource), typeof(IEnumerable), typeof(HorizontalCarouselView));

    public static readonly BindableProperty ItemTemplateProperty =
        BindableProperty.Create(nameof(ItemTemplate), typeof(DataTemplate), typeof(HorizontalCarouselView));

    public static readonly BindableProperty ItemsHeightProperty =
        BindableProperty.Create(nameof(ItemsHeight), typeof(double), typeof(HorizontalCarouselView), 140d);

    public string? TitleText
    {
        get => (string?)GetValue(TitleTextProperty);
        set => SetValue(TitleTextProperty, value);
    }

    public string? SubtitleText
    {
        get => (string?)GetValue(SubtitleTextProperty);
        set => SetValue(SubtitleTextProperty, value);
    }

    public IEnumerable? ItemsSource
    {
        get => (IEnumerable?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public DataTemplate? ItemTemplate
    {
        get => (DataTemplate?)GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public double ItemsHeight
    {
        get => (double)GetValue(ItemsHeightProperty);
        set => SetValue(ItemsHeightProperty, value);
    }

    public HorizontalCarouselView()
    {
        InitializeComponent();
    }
}
