using Microsoft.Maui.Controls.Shapes;

namespace organization_app_starter_maui.Views.Controls.Common;

/// <summary>Ports `src/components/common/Skeleton.tsx` (base `Skeleton`).</summary>
public partial class SkeletonView : Border
{
    public static readonly BindableProperty CornerRadiusProperty =
        BindableProperty.Create(nameof(CornerRadius), typeof(double), typeof(SkeletonView), 12d, propertyChanged: OnCornerRadiusChanged);

    public double CornerRadius
    {
        get => (double)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    private bool _running;

    public SkeletonView()
    {
        InitializeComponent();
        StrokeShape = new RoundRectangle { CornerRadius = CornerRadius };
        Loaded += OnLoaded;
        Unloaded += (_, _) => _running = false;
    }

    private static void OnCornerRadiusChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is SkeletonView view)
            view.StrokeShape = new RoundRectangle { CornerRadius = (double)newValue };
    }

    private async void OnLoaded(object? sender, EventArgs e)
    {
        if (_running)
            return;
        _running = true;
        Opacity = 0.4;
        while (_running)
        {
            await this.FadeToAsync(1, 750, Easing.Linear);
            if (!_running) break;
            await this.FadeToAsync(0.4, 750, Easing.Linear);
        }
    }
}
