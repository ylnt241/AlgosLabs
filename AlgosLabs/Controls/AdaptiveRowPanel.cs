using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;

namespace AlgosLabs.Controls;

/// <summary>
/// Горизонтальный ряд элементов, которые делят между собой доступную ширину.
/// Если элементов слишком много и они становятся уже <see cref="MinItemWidth" />,
/// панель увеличивает свою ширину — тогда родительский ScrollViewer показывает
/// горизонтальную прокрутку. Если места достаточно, таблицы растягиваются
/// на всю доступную область без лишних полос прокрутки.
/// </summary>
public class AdaptiveRowPanel : Panel
{
    public static readonly StyledProperty<double> MinItemWidthProperty =
        AvaloniaProperty.Register<AdaptiveRowPanel, double>(nameof(MinItemWidth), 320d);

    public static readonly StyledProperty<double> SpacingProperty =
        AvaloniaProperty.Register<AdaptiveRowPanel, double>(nameof(Spacing), 12d);

    private ScrollViewer? _scrollViewer;
    private Size _lastViewport;

    static AdaptiveRowPanel()
    {
        AffectsMeasure<AdaptiveRowPanel>(MinItemWidthProperty, SpacingProperty);
    }

    public double MinItemWidth
    {
        get => GetValue(MinItemWidthProperty);
        set => SetValue(MinItemWidthProperty, value);
    }

    public double Spacing
    {
        get => GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        AttachToScrollViewer(FindScrollViewer());
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        AttachToScrollViewer(null);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var scrollViewer = FindScrollViewer();
        if (!ReferenceEquals(scrollViewer, _scrollViewer))
            AttachToScrollViewer(scrollViewer);

        int count = Children.Count;
        if (count == 0) return new Size(0, 0);

        double spacing = Math.Max(0, Spacing);
        var viewport = scrollViewer?.Viewport ?? default;

        double availableWidth = !double.IsInfinity(availableSize.Width)
            ? availableSize.Width
            : viewport.Width > 0
                ? viewport.Width
                : MinItemWidth * count + spacing * (count - 1);

        double availableHeight = !double.IsInfinity(availableSize.Height)
            ? availableSize.Height
            : viewport.Height > 0
                ? viewport.Height
                : double.PositiveInfinity;

        double itemWidth = Math.Max(MinItemWidth, (availableWidth - spacing * (count - 1)) / count);
        double maxChildHeight = 0;

        foreach (var child in Children)
        {
            child.Measure(new Size(itemWidth, availableHeight));
            maxChildHeight = Math.Max(maxChildHeight, child.DesiredSize.Height);
        }

        double totalWidth = itemWidth * count + spacing * (count - 1);
        double finalHeight = double.IsInfinity(availableHeight) ? maxChildHeight : Math.Max(availableHeight, maxChildHeight);

        return new Size(totalWidth, finalHeight);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        int count = Children.Count;
        if (count == 0) return finalSize;

        double spacing = Math.Max(0, Spacing);
        double itemWidth = Math.Max(MinItemWidth, (finalSize.Width - spacing * (count - 1)) / count);
        double x = 0;

        foreach (var child in Children)
        {
            child.Arrange(new Rect(x, 0, itemWidth, finalSize.Height));
            x += itemWidth + spacing;
        }

        double totalWidth = itemWidth * count + spacing * (count - 1);
        return new Size(Math.Max(finalSize.Width, totalWidth), finalSize.Height);
    }

    private ScrollViewer? FindScrollViewer()
    {
        var parent = this.GetVisualParent();
        while (parent != null)
        {
            if (parent is ScrollViewer scrollViewer)
                return scrollViewer;
            parent = parent.GetVisualParent();
        }
        return null;
    }

    private void AttachToScrollViewer(ScrollViewer? scrollViewer)
    {
        if (ReferenceEquals(_scrollViewer, scrollViewer))
            return;

        if (_scrollViewer != null)
            _scrollViewer.SizeChanged -= OnScrollViewerSizeChanged;

        _scrollViewer = scrollViewer;
        _lastViewport = scrollViewer?.Viewport ?? default;

        if (_scrollViewer != null)
            _scrollViewer.SizeChanged += OnScrollViewerSizeChanged;
    }

    private void OnScrollViewerSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        var viewport = _scrollViewer?.Viewport ?? default;
        if (viewport == _lastViewport)
            return;

        _lastViewport = viewport;
        InvalidateMeasure();
    }
}
