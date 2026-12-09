namespace Atc.Wpf.Components.Layers;

/// <summary>
/// The line of a <see cref="LayersPanel"/> row: its parts side by side in their order, the name taking what is left.
/// When the row is too narrow to give the name <see cref="MinNameWidth"/> beside everything, the owner's parts (its
/// switches and its own buttons, marked <see cref="LayerRowPart.Owner"/>) go to a line of their own under the name, so
/// the name, which a user scans for, keeps room. Nothing is hidden or needs a setting.
/// </summary>
internal sealed class LayerRowPanel : Panel
{
    /// <summary>
    /// The width the name keeps before the owner's parts make way for it.
    /// </summary>
    public const double MinNameWidth = 80;

    /// <summary>
    /// The part a child is in the row.
    /// </summary>
    public static readonly DependencyProperty PartProperty = DependencyProperty.RegisterAttached(
        "Part",
        typeof(LayerRowPart),
        typeof(LayerRowPanel),
        new FrameworkPropertyMetadata(LayerRowPart.Fixed, FrameworkPropertyMetadataOptions.AffectsParentMeasure));

    /// <summary>
    /// Gets the part a child is in the row.
    /// </summary>
    /// <param name="element">The child.</param>
    /// <returns>The part.</returns>
    public static LayerRowPart GetPart(UIElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (LayerRowPart)element.GetValue(PartProperty);
    }

    /// <summary>
    /// Sets the part a child is in the row.
    /// </summary>
    /// <param name="element">The child.</param>
    /// <param name="value">The part.</param>
    public static void SetPart(
        UIElement element,
        LayerRowPart value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(PartProperty, value);
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        foreach (UIElement child in InternalChildren)
        {
            child.Measure(new Size(double.PositiveInfinity, availableSize.Height));
        }

        var widths = Widths();
        var layout = Layout(availableSize.Width, widths);

        if (NameChild() is { } name)
        {
            name.Measure(new Size(layout.NameWidth, availableSize.Height));
        }

        var width = double.IsInfinity(availableSize.Width)
            ? widths.Fixed + widths.Owner + (NameChild()?.DesiredSize.Width ?? 0)
            : availableSize.Width;

        return new Size(width, LineHeight(onFirstLine: true, layout.IsNarrow) + LineHeight(onFirstLine: false, layout.IsNarrow));
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var layout = Layout(finalSize.Width, Widths());
        var firstLine = LineHeight(onFirstLine: true, layout.IsNarrow);
        var secondLine = LineHeight(onFirstLine: false, layout.IsNarrow);
        var x = 0.0;
        var nameLeft = 0.0;

        foreach (UIElement child in InternalChildren)
        {
            var part = GetPart(child);

            if (part == LayerRowPart.Owner && layout.IsNarrow)
            {
                continue;
            }

            var width = part == LayerRowPart.Name ? layout.NameWidth : child.DesiredSize.Width;

            if (part == LayerRowPart.Name)
            {
                nameLeft = x;
            }

            child.Arrange(new Rect(x, 0, width, firstLine));
            x += width;
        }

        if (layout.IsNarrow)
        {
            var ownerX = nameLeft;

            foreach (UIElement child in InternalChildren)
            {
                if (GetPart(child) == LayerRowPart.Owner)
                {
                    child.Arrange(new Rect(ownerX, firstLine, child.DesiredSize.Width, secondLine));
                    ownerX += child.DesiredSize.Width;
                }
            }
        }

        return new Size(finalSize.Width, firstLine + secondLine);
    }

    private static (bool IsNarrow, double NameWidth) Layout(
        double available,
        (double Fixed, double Owner) widths)
    {
        if (double.IsInfinity(available))
        {
            return (false, double.PositiveInfinity);
        }

        var isNarrow = widths.Owner > 0 && available - widths.Fixed - widths.Owner < MinNameWidth;
        var nameWidth = System.Math.Max(0, available - widths.Fixed - (isNarrow ? 0 : widths.Owner));
        return (isNarrow, nameWidth);
    }

    private (double Fixed, double Owner) Widths()
    {
        var fixedWidth = 0.0;
        var ownerWidth = 0.0;

        foreach (UIElement child in InternalChildren)
        {
            switch (GetPart(child))
            {
                case LayerRowPart.Owner:
                    ownerWidth += child.DesiredSize.Width;
                    break;
                case LayerRowPart.Fixed:
                    fixedWidth += child.DesiredSize.Width;
                    break;
            }
        }

        return (fixedWidth, ownerWidth);
    }

    private double LineHeight(
        bool onFirstLine,
        bool isNarrow)
    {
        var height = 0.0;

        foreach (UIElement child in InternalChildren)
        {
            var isOnFirstLine = GetPart(child) != LayerRowPart.Owner || !isNarrow;

            if (isOnFirstLine == onFirstLine)
            {
                height = System.Math.Max(height, child.DesiredSize.Height);
            }
        }

        return height;
    }

    private UIElement? NameChild()
        => InternalChildren.OfType<UIElement>().FirstOrDefault(x => GetPart(x) == LayerRowPart.Name);
}

/// <summary>
/// The part a child is in a <see cref="LayerRowPanel"/>.
/// </summary>
internal enum LayerRowPart
{
    /// <summary>
    /// The panel's own: on the name's line, at its own width.
    /// </summary>
    Fixed,

    /// <summary>
    /// The name: what is left of the line.
    /// </summary>
    Name,

    /// <summary>
    /// The owner's: beside the name, or on a line under it when the row is narrow.
    /// </summary>
    Owner,
}