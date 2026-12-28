using Microsoft.Extensions.DependencyInjection;
using organization_app_starter_maui.Models;
using organization_app_starter_maui.Services;
using organization_app_starter_maui.Services.Helpers;
using organization_app_starter_maui.Theme;

namespace organization_app_starter_maui.Views.Controls.Common;

/// <summary>Ports `src/components/common/ContentBlock.tsx`.
/// Text blocks render via WebView with inline CSS to match the RN RichTextRenderer styles.
/// Video blocks open in the system browser (no in-app player).</summary>
public partial class ContentBlockView : ContentView
{
    public ContentBlockView()
    {
        InitializeComponent();
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();

        TextWebView.IsVisible = false;
        ButtonBorder.IsVisible = false;
        BlockImage.IsVisible = false;
        VideoPlaceholder.IsVisible = false;

        if (BindingContext is not ContentDetailItem block)
            return;

        switch (block.Type)
        {
            case ContentBlockType.Text:
                ApplyText(block);
                break;
            case ContentBlockType.Button:
                ApplyButton(block);
                break;
            case ContentBlockType.Image:
                ApplyImage(block);
                break;
            case ContentBlockType.Video:
                ApplyVideo(block);
                break;
        }
    }

    private void ApplyText(ContentDetailItem block)
    {
        var html = block.Text ?? string.Empty;
        if (string.IsNullOrWhiteSpace(html))
            return;

        // Strip CMS-added outer quotes and unescape inner quotes
        if (html.Length > 1 && html[0] == '"' && html[^1] == '"')
            html = html[1..^1];
        html = html.Replace("\\\"", "\"");

        var isDark = Application.Current?.RequestedTheme == AppTheme.Dark;
        var bg            = isDark ? "#0D0D0F" : "#FAFAFA";
        var textPrimary   = isDark ? "#F0F0F5" : "#0D0D0F";
        var textSecondary = isDark ? "#9090A0" : "#6B6B80";
        var accent        = "#6C63FF";

        var styledHtml = $$"""
            <!DOCTYPE html><html><head>
            <meta name='viewport' content='width=device-width, initial-scale=1.0, maximum-scale=1.0'>
            <style>
              * { box-sizing: border-box; }
              body { margin:0; padding:8px 0; background:{{bg}}; color:{{textSecondary}};
                     font-family:-apple-system,'Helvetica Neue',sans-serif; font-size:15px; line-height:1.65; }
              h1 { color:{{textPrimary}}; font-size:22px; font-weight:800; letter-spacing:-0.5px; margin:12px 0 8px; }
              h2 { color:{{textPrimary}}; font-size:20px; font-weight:700; letter-spacing:-0.3px; margin:12px 0 8px; }
              h3 { color:{{textPrimary}}; font-size:17px; font-weight:600; letter-spacing:-0.1px; margin:8px 0 4px; }
              p  { margin:0 0 12px; }
              strong,b { color:{{textPrimary}}; font-weight:bold; }
              em,i { font-style:italic; }
              a { color:{{accent}}; text-decoration:underline; }
              ul,ol { padding-left:20px; margin-bottom:12px; }
              li { margin-bottom:4px; }
              blockquote { border-left:3px solid {{accent}}; padding-left:12px; margin:8px 0; font-style:italic; }
              img { max-width:100%; border-radius:8px; margin:8px 0; }
              hr { border:none; border-top:1px solid #E5E5EA; margin:16px 0; }
            </style></head><body>{{html}}</body></html>
            """;

        TextWebView.Source = new HtmlWebViewSource { Html = styledHtml };
        TextWebView.IsVisible = true;
    }

    private async void OnTextWebViewNavigated(object? sender, WebNavigatedEventArgs e)
    {
        var heightStr = await TextWebView.EvaluateJavaScriptAsync("document.body.scrollHeight");
        if (double.TryParse(heightStr, out var height) && height > 0)
            TextWebView.HeightRequest = height + 8;
    }

    private void ApplyButton(ContentDetailItem block)
    {
        ButtonLabel.Text = string.IsNullOrWhiteSpace(block.ButtonText) ? "Tap" : block.ButtonText;

        var color = block.ButtonColor;
        if (!string.IsNullOrEmpty(color) && color.StartsWith('#'))
        {
            ButtonBorder.BackgroundColor = Color.FromArgb(color);
        }
        else if (Application.Current?.Resources.TryGetValue("Accent", out var accentObj) == true && accentObj is Color accentColor)
        {
            ButtonBorder.BackgroundColor = accentColor;
        }

        ButtonBorder.IsVisible = true;
    }

    private void ApplyImage(ContentDetailItem block)
    {
        var uri = !string.IsNullOrWhiteSpace(block.BannerImageUrl)
            ? block.BannerImageUrl
            : ImageUriResolver.Resolve(block.BannerImage);

        if (string.IsNullOrWhiteSpace(uri))
            return;

        var width = DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;
        BlockImage.Source = uri;
        BlockImage.HeightRequest = Math.Round(width * 0.6);
        BlockImage.WidthRequest = width;
        BlockImage.Margin = new Thickness(-Spacing.ScreenPaddingH, Spacing.Sm, -Spacing.ScreenPaddingH, 0);
        BlockImage.IsVisible = true;
    }

    private void ApplyVideo(ContentDetailItem block)
    {
        if (string.IsNullOrWhiteSpace(block.BannerVideo))
            return;

        var width = DeviceDisplay.MainDisplayInfo.Width / DeviceDisplay.MainDisplayInfo.Density;
        var contentWidth = width - (Spacing.ScreenPaddingH * 2);
        VideoPlaceholder.WidthRequest = width;
        VideoPlaceholder.HeightRequest = Math.Round(contentWidth * 9 / 16);
        VideoPlaceholder.Margin = new Thickness(-Spacing.ScreenPaddingH, Spacing.Sm, -Spacing.ScreenPaddingH, 0);
        VideoPlaceholder.IsVisible = true;
    }

    private async void OnButtonTapped(object? sender, TappedEventArgs e)
    {
        if (BindingContext is not ContentDetailItem block)
            return;

        var url = block.ButtonUrl ?? string.Empty;
        if (string.IsNullOrWhiteSpace(url))
            return;

        var label = string.IsNullOrWhiteSpace(block.ButtonText) ? "Tap" : block.ButtonText;
        MauiProgram.Services.GetRequiredService<AnalyticsService>().ResourceOpened(url, label);
        await LinkLauncher.OpenAsync(url);
    }

    private async void OnVideoTapped(object? sender, TappedEventArgs e)
    {
        if (BindingContext is not ContentDetailItem block || string.IsNullOrWhiteSpace(block.BannerVideo))
            return;

        MauiProgram.Services.GetRequiredService<AnalyticsService>().VideoPlayed(block.BannerVideo);
        await LinkLauncher.OpenAsync(block.BannerVideo);
    }
}
