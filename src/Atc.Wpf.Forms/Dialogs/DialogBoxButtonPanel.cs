namespace Atc.Wpf.Forms.Dialogs;

/// <summary>
/// Lays out the buttons of a <see cref="DialogBoxButtonBar"/> in the Fluent look, as the buttons of a Windows 11 content
/// dialog: the dialog box buttons (those with a <see cref="DialogBoxButton"/> tag) share the width evenly with
/// <see cref="Spacing"/> between them, and a lone one takes the end half. Other children, such as the copy button, keep
/// their own width before them.
/// </summary>
internal sealed class DialogBoxButtonPanel : Panel
{
    /// <summary>
    /// Identifies the <see cref="Spacing"/> dependency property.
    /// </summary>
    public static readonly DependencyProperty SpacingProperty = DependencyProperty.Register(
        nameof(Spacing),
        typeof(double),
        typeof(DialogBoxButtonPanel),
        new FrameworkPropertyMetadata(
            8d,
            FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange));

    /// <summary>
    /// Gets or sets the room between two buttons.
    /// </summary>
    public double Spacing
    {
        get => (double)GetValue(SpacingProperty);
        set => SetValue(SpacingProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize)
    {
        var spacing = Spacing;
        var ownWidth = 0d;
        var widest = 0d;
        var height = 0d;
        var shared = 0;
        var childConstraint = new Size(double.PositiveInfinity, availableSize.Height);

        foreach (UIElement child in InternalChildren)
        {
            child.Measure(childConstraint);

            if (child.Visibility == Visibility.Collapsed)
            {
                continue;
            }

            height = System.Math.Max(height, child.DesiredSize.Height);

            if (IsShared(child))
            {
                widest = System.Math.Max(widest, child.DesiredSize.Width);
                shared++;
            }
            else
            {
                ownWidth += child.DesiredSize.Width + spacing;
            }
        }

        if (shared == 0)
        {
            return new Size(System.Math.Max(0, ownWidth - spacing), height);
        }

        var shares = Shares(shared);
        return new Size(ownWidth + (widest * shares) + (spacing * (shares - 1)), height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        var spacing = Spacing;
        var x = 0d;
        var shared = new List<UIElement>();

        foreach (UIElement child in InternalChildren)
        {
            if (child.Visibility == Visibility.Collapsed)
            {
                continue;
            }

            if (IsShared(child))
            {
                shared.Add(child);
                continue;
            }

            child.Arrange(new Rect(x, 0, child.DesiredSize.Width, finalSize.Height));
            x += child.DesiredSize.Width + spacing;
        }

        if (shared.Count == 0)
        {
            return finalSize;
        }

        var shares = Shares(shared.Count);
        var share = System.Math.Max(0, (finalSize.Width - x - (spacing * (shares - 1))) / shares);

        // A lone button starts after the empty first share; the layout mirrors it to the left right to left.
        x += (shares - shared.Count) * (share + spacing);

        foreach (var child in shared)
        {
            child.Arrange(new Rect(x, 0, share, finalSize.Height));
            x += share + spacing;
        }

        return finalSize;
    }

    /// <summary>
    /// The number of equal shares the room of the dialog box buttons is cut into: one per button, and two for a lone
    /// button, which takes the second.
    /// </summary>
    private static int Shares(int shared)
        => shared == 1 ? 2 : shared;

    private static bool IsShared(UIElement child)
        => child is FrameworkElement { Tag: DialogBoxButton };
}