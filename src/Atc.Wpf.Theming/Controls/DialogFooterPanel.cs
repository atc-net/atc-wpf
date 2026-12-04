namespace Atc.Wpf.Theming.Controls;

/// <summary>
/// Lays out the children of a <see cref="DialogFooter"/> in a row with <see cref="DialogFooter.Spacing"/> between
/// the visible ones; collapsed children take no space.
/// </summary>
internal sealed class DialogFooterPanel : Panel
{
    private double Spacing
        => ItemsControl.GetItemsOwner(this) is DialogFooter footer
            ? footer.Spacing
            : 10;

    protected override Size MeasureOverride(Size availableSize)
    {
        var spacing = Spacing;
        var width = 0d;
        var height = 0d;
        var visible = 0;
        var childConstraint = new Size(double.PositiveInfinity, availableSize.Height);

        foreach (UIElement child in InternalChildren)
        {
            child.Measure(childConstraint);

            if (child.Visibility == Visibility.Collapsed)
            {
                continue;
            }

            width += child.DesiredSize.Width;
            height = System.Math.Max(height, child.DesiredSize.Height);
            visible++;
        }

        if (visible > 1)
        {
            width += spacing * (visible - 1);
        }

        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var spacing = Spacing;
        var x = 0d;

        foreach (UIElement child in InternalChildren)
        {
            if (child.Visibility == Visibility.Collapsed)
            {
                continue;
            }

            child.Arrange(new Rect(x, 0, child.DesiredSize.Width, finalSize.Height));
            x += child.DesiredSize.Width + spacing;
        }

        return finalSize;
    }
}