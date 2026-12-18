namespace Atc.Wpf.Theming.Controls;

/// <summary>
/// Lays out the children of a <see cref="DialogFooter"/> in a row with <see cref="DialogFooter.Spacing"/> between
/// the visible ones; collapsed children take no space. In the Fluent look, in a footer stretched across its width
/// (<see cref="Control.HorizontalContentAlignment"/> <see cref="HorizontalAlignment.Stretch"/>, as the Fluent look sets
/// it), the visible children share that width evenly, as the buttons of a Windows 11 content dialog do: a lone button
/// takes the end half, and a lone child that is no button the whole width, where it keeps its own alignment. In the
/// Classic look a stretched footer's children keep their own widths from the start of the row.
/// </summary>
internal sealed class DialogFooterPanel : Panel
{
    private DialogFooter? Footer
        => ItemsControl.GetItemsOwner(this) as DialogFooter;

    private double Spacing
        => Footer?.Spacing ?? 10;

    private bool SharesWidth
        => Footer is { HorizontalContentAlignment: HorizontalAlignment.Stretch, IsFluentLook: true };

    protected override Size MeasureOverride(Size availableSize)
    {
        var spacing = Spacing;
        var width = 0d;
        var widest = 0d;
        var height = 0d;
        var visible = 0;
        UIElement? last = null;
        var childConstraint = new Size(double.PositiveInfinity, availableSize.Height);

        foreach (UIElement child in InternalChildren)
        {
            child.Measure(childConstraint);

            if (child.Visibility == Visibility.Collapsed)
            {
                continue;
            }

            width += child.DesiredSize.Width;
            widest = System.Math.Max(widest, child.DesiredSize.Width);
            height = System.Math.Max(height, child.DesiredSize.Height);
            visible++;
            last = child;
        }

        if (SharesWidth && visible > 0)
        {
            var shares = Shares(visible, last);
            return new Size((widest * shares) + (spacing * (shares - 1)), height);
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

        if (SharesWidth)
        {
            ArrangeShares(finalSize, spacing);
            return finalSize;
        }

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

    /// <summary>
    /// The number of equal shares the width is cut into: one per visible child, and two for a lone button, which takes
    /// the second.
    /// </summary>
    private static int Shares(
        int visible,
        UIElement? last)
        => visible == 1 && last is ButtonBase
            ? 2
            : visible;

    private void ArrangeShares(
        Size finalSize,
        double spacing)
    {
        var visible = InternalChildren.Cast<UIElement>().Where(child => child.Visibility != Visibility.Collapsed).ToList();
        if (visible.Count == 0)
        {
            return;
        }

        var shares = Shares(visible.Count, visible[^1]);
        var share = System.Math.Max(0, (finalSize.Width - (spacing * (shares - 1))) / shares);

        // A lone button starts after the empty first share; the layout mirrors it to the left right to left.
        var x = (shares - visible.Count) * (share + spacing);

        foreach (var child in visible)
        {
            child.Arrange(new Rect(x, 0, share, finalSize.Height));
            x += share + spacing;
        }
    }
}