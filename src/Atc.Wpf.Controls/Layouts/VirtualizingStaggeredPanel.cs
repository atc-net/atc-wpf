// ReSharper disable InvertIf
namespace Atc.Wpf.Controls.Layouts;

using Math = System.Math;

/// <summary>
/// A virtualizing panel that arranges items in a staggered/masonry layout.
/// Items are placed in the column with the least height, creating a waterfall effect.
/// Supports virtualization for large item collections through IScrollInfo.
/// </summary>
/// <remarks>
/// Use this panel inside an ItemsControl with VirtualizingPanel.IsVirtualizing="True"
/// for best performance with large collections.
/// </remarks>
public sealed partial class VirtualizingStaggeredPanel : VirtualizingPanel, IScrollInfo
{
    private const double ScrollLineSize = 16;
    private const double ScrollWheelSize = 48;

    /// <summary>
    /// The height used for an item that has not been measured yet, until one has.
    /// </summary>
    private const double DefaultEstimatedItemHeight = 100;

    /// <summary>
    /// Measure passes that realize the items an estimate made visible, before the layout settles.
    /// </summary>
    private const int MaxRealizePasses = 4;

    /// <summary>
    /// Measured heights by item index; kept in step with inserts, removals and moves of the items.
    /// </summary>
    private readonly Dictionary<int, double> itemHeightCache = [];
    private readonly List<double> columnHeights = [];

    /// <summary>Gets or sets the target width of each column.</summary>
    [DependencyProperty(DefaultValue = 250d, PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private double desiredItemWidth;

    /// <summary>Gets or sets the padding around the panel content.</summary>
    [DependencyProperty(DefaultValueExpression = "default(Thickness)", PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private Thickness padding;

    /// <summary>Gets or sets the horizontal gap between columns.</summary>
    [DependencyProperty(DefaultValue = 0d, PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private double horizontalSpacing;

    /// <summary>Gets or sets the vertical gap between items within a column.</summary>
    [DependencyProperty(DefaultValue = 0d, PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private double verticalSpacing;

    private double itemWidth;
    private int columnCount;
    private double totalHeight;
    private Size extent;
    private Size viewport;
    private Point offset;
    private double estimatedItemHeight = DefaultEstimatedItemHeight;
    private ItemCollection? observedItems;

    /// <summary>Gets the measured heights of realized items, keyed by item index.</summary>
    internal IReadOnlyDictionary<int, double> CachedItemHeights
        => itemHeightCache;

    private static void OnLayoutPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var panel = (VirtualizingStaggeredPanel)d;
        panel.itemHeightCache.Clear();
        panel.InvalidateMeasure();
    }

    /// <inheritdoc />
    public bool CanHorizontallyScroll { get; set; }

    /// <inheritdoc />
    public bool CanVerticallyScroll { get; set; }

    /// <inheritdoc />
    public double ExtentHeight => extent.Height;

    /// <inheritdoc />
    public double ExtentWidth => extent.Width;

    /// <inheritdoc />
    public double HorizontalOffset => offset.X;

    /// <inheritdoc />
    public double VerticalOffset => offset.Y;

    /// <inheritdoc />
    public double ViewportHeight => viewport.Height;

    /// <inheritdoc />
    public double ViewportWidth => viewport.Width;

    /// <inheritdoc />
    public ScrollViewer? ScrollOwner { get; set; }

    /// <inheritdoc />
    public void LineUp()
        => SetVerticalOffset(offset.Y - ScrollLineSize);

    /// <inheritdoc />
    public void LineDown()
        => SetVerticalOffset(offset.Y + ScrollLineSize);

    /// <inheritdoc />
    public void LineLeft()
        => SetHorizontalOffset(offset.X - ScrollLineSize);

    /// <inheritdoc />
    public void LineRight()
        => SetHorizontalOffset(offset.X + ScrollLineSize);

    /// <inheritdoc />
    public void PageUp()
        => SetVerticalOffset(offset.Y - viewport.Height);

    /// <inheritdoc />
    public void PageDown()
        => SetVerticalOffset(offset.Y + viewport.Height);

    /// <inheritdoc />
    public void PageLeft()
        => SetHorizontalOffset(offset.X - viewport.Width);

    /// <inheritdoc />
    public void PageRight()
        => SetHorizontalOffset(offset.X + viewport.Width);

    /// <inheritdoc />
    public void MouseWheelUp()
        => SetVerticalOffset(offset.Y - ScrollWheelSize);

    /// <inheritdoc />
    public void MouseWheelDown()
        => SetVerticalOffset(offset.Y + ScrollWheelSize);

    /// <inheritdoc />
    public void MouseWheelLeft()
        => SetHorizontalOffset(offset.X - ScrollWheelSize);

    /// <inheritdoc />
    public void MouseWheelRight()
        => SetHorizontalOffset(offset.X + ScrollWheelSize);

    /// <inheritdoc />
    public void SetHorizontalOffset(double offset)
    {
        var clampedOffset = Math.Max(
            0,
            Math.Min(offset, extent.Width - viewport.Width));
        if (Math.Abs(this.offset.X - clampedOffset) > 0.001)
        {
            this.offset.X = clampedOffset;
            InvalidateMeasure();
            ScrollOwner?.InvalidateScrollInfo();
        }
    }

    /// <inheritdoc />
    public void SetVerticalOffset(double offset)
    {
        var clampedOffset = Math.Max(
            0,
            Math.Min(offset, extent.Height - viewport.Height));
        if (Math.Abs(this.offset.Y - clampedOffset) > 0.001)
        {
            this.offset.Y = clampedOffset;
            InvalidateMeasure();
            ScrollOwner?.InvalidateScrollInfo();
        }
    }

    /// <inheritdoc />
    public Rect MakeVisible(
        Visual visual,
        Rect rectangle)
    {
        ArgumentNullException.ThrowIfNull(visual);

        if (visual is not UIElement)
        {
            return Rect.Empty;
        }

        var transform = visual.TransformToAncestor(this);
        var elementBounds = transform.TransformBounds(rectangle);

        if (elementBounds.Top < offset.Y)
        {
            SetVerticalOffset(elementBounds.Top);
        }
        else if (elementBounds.Bottom > offset.Y + viewport.Height)
        {
            SetVerticalOffset(elementBounds.Bottom - viewport.Height);
        }

        return rectangle;
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size availableSize)
    {
        var itemsControl = ItemsControl.GetItemsOwner(this);
        if (itemsControl is null)
        {
            return MeasureNonVirtualized(availableSize);
        }

        var itemCount = itemsControl.Items.Count;
        if (itemCount == 0)
        {
            UpdateScrollInfo(
                availableSize,
                new Size(0, 0));
            return new Size(0, 0);
        }

        // Touching InternalChildren connects the panel to its ItemContainerGenerator; without it the
        // generator is still null on the first measure pass and no items are realized.
        _ = InternalChildren;

        var generator = ItemContainerGenerator;
        if (generator is null)
        {
            return MeasureNonVirtualized(availableSize);
        }

        ObserveItems(itemsControl.Items);
        CalculateLayout(availableSize, itemCount);

        RealizeVisibleItems(
            generator,
            itemCount,
            availableSize);

        var extentSize = new Size(
            availableSize.Width,
            totalHeight + Padding.Top + Padding.Bottom);

        UpdateScrollInfo(
            availableSize,
            extentSize);

        // Never report an infinite desired size (WPF throws); fall back to the content extent.
        return new Size(
            double.IsInfinity(availableSize.Width) ? GetContentWidth() + Padding.Left + Padding.Right : availableSize.Width,
            double.IsInfinity(availableSize.Height) ? extentSize.Height : availableSize.Height);
    }

    /// <summary>
    /// Realizes and measures the items in the viewport. Items not measured yet are laid out with an estimated height,
    /// and only those the estimate puts in the viewport are realized. Measuring them can move the others, so this
    /// realizes again until the heights hold.
    /// </summary>
    private void RealizeVisibleItems(
        IItemContainerGenerator generator,
        int itemCount,
        Size availableSize)
    {
        for (var pass = 0; pass < MaxRealizePasses; pass++)
        {
            estimatedItemHeight = GetEstimatedItemHeight();
            ResetColumnHeights();

            var positions = CalculateVisibleItemPositions(
                itemCount,
                availableSize.Height);
            UpdateTotalHeight();

            // The visible set can have gaps (a tall item in one column stays visible while the
            // following short items in another column have scrolled out), but the generator only
            // hands out consecutive items. Realize the contiguous range from the lowest to the
            // highest needed index so every container is cached and arranged under its own index.
            // The containers outside the range go first, so a recycling generator can hand them out again.
            var (firstIndex, lastIndex) = GetIndexRange(positions);
            CleanupUnusedContainers(
                firstIndex,
                lastIndex);
            var heightsChanged = GenerateAndMeasureItems(
                generator,
                firstIndex,
                lastIndex);

            if (!heightsChanged)
            {
                return;
            }
        }

        // Report the extent of the heights now known.
        estimatedItemHeight = GetEstimatedItemHeight();
        ResetColumnHeights();
        _ = CalculateVisibleItemPositions(
            itemCount,
            availableSize.Height);
        UpdateTotalHeight();
    }

    private void ResetColumnHeights()
    {
        columnHeights.Clear();

        for (var i = 0; i < columnCount; i++)
        {
            columnHeights.Add(0);
        }
    }

    private List<(int Index, int Column, double Top)> CalculateVisibleItemPositions(
        int itemCount,
        double viewportHeight)
    {
        var visibleStart = offset.Y;
        var visibleEnd = offset.Y + viewportHeight;
        var positions = new List<(int Index, int Column, double Top)>();

        for (var i = 0; i < itemCount; i++)
        {
            var columnIndex = GetShortestColumnIndex();
            var top = columnHeights[columnIndex];

            if (!itemHeightCache.TryGetValue(
                    i,
                    out var itemHeight))
            {
                itemHeight = estimatedItemHeight;
            }

            var bottom = top + itemHeight;
            var isVisible = bottom >= visibleStart && top <= visibleEnd;

            if (isVisible)
            {
                positions.Add((
                    i,
                    columnIndex,
                    top));
            }

            columnHeights[columnIndex] = bottom + VerticalSpacing;
        }

        return positions;
    }

    private void UpdateTotalHeight()
    {
        var max = 0d;

        for (var i = 0; i < columnHeights.Count; i++)
        {
            if (columnHeights[i] > max)
            {
                max = columnHeights[i];
            }
        }

        totalHeight = max;
        if (totalHeight > VerticalSpacing)
        {
            totalHeight -= VerticalSpacing;
        }
    }

    private static (int FirstIndex, int LastIndex) GetIndexRange(
        List<(int Index, int Column, double Top)> positions)
    {
        if (positions.Count == 0)
        {
            return (0, -1);
        }

        var firstIndex = int.MaxValue;
        var lastIndex = int.MinValue;

        foreach (var (index, _, _) in positions)
        {
            firstIndex = Math.Min(firstIndex, index);
            lastIndex = Math.Max(lastIndex, index);
        }

        return (firstIndex, lastIndex);
    }

    /// <summary>
    /// Realizes and measures the items from <paramref name="firstIndex"/> to <paramref name="lastIndex"/>.
    /// </summary>
    /// <returns><see langword="true"/> when a measured height differs from the height the layout used for it.</returns>
    private bool GenerateAndMeasureItems(
        IItemContainerGenerator generator,
        int firstIndex,
        int lastIndex)
    {
        if (lastIndex < firstIndex)
        {
            return false;
        }

        var heightsChanged = false;

        var children = InternalChildren;
        var startPos = generator.GeneratorPositionFromIndex(firstIndex);

        using (generator.StartAt(
            startPos,
            GeneratorDirection.Forward,
            allowStartAtRealizedItem: true))
        {
            var childIndex = startPos.Offset == 0 ? startPos.Index : startPos.Index + 1;

            for (var itemIndex = firstIndex; itemIndex <= lastIndex; itemIndex++)
            {
                var child = (UIElement)generator.GenerateNext(out var isNewlyRealized);

                // A recycled container comes back as not newly realized, but it is no longer a child.
                if (isNewlyRealized || !ReferenceEquals(VisualTreeHelper.GetParent(child), this))
                {
                    if (childIndex >= children.Count)
                    {
                        AddInternalChild(child);
                    }
                    else
                    {
                        InsertInternalChild(
                            childIndex,
                            child);
                    }

                    generator.PrepareItemContainer(child);
                }

                // An item is as tall as it wants: the panel scrolls, so the viewport height is no limit.
                child.Measure(new Size(
                    itemWidth,
                    double.PositiveInfinity));

                var usedHeight = itemHeightCache.TryGetValue(itemIndex, out var cachedHeight)
                    ? cachedHeight
                    : estimatedItemHeight;

                if (Math.Abs(usedHeight - child.DesiredSize.Height) > 0.001)
                {
                    heightsChanged = true;
                }

                itemHeightCache[itemIndex] = child.DesiredSize.Height;
                childIndex++;
            }
        }

        return heightsChanged;
    }

    private double GetEstimatedItemHeight()
    {
        if (itemHeightCache.Count == 0)
        {
            return DefaultEstimatedItemHeight;
        }

        var sum = 0d;

        foreach (var height in itemHeightCache.Values)
        {
            sum += height;
        }

        return sum / itemHeightCache.Count;
    }

    /// <inheritdoc />
    protected override void OnItemsChanged(
        object sender,
        ItemsChangedEventArgs args)
    {
        ArgumentNullException.ThrowIfNull(args);

        base.OnItemsChanged(sender, args);

        // A virtualizing panel removes the containers of removed, replaced and moved items itself.
        switch (args.Action)
        {
            case NotifyCollectionChangedAction.Remove:
            case NotifyCollectionChangedAction.Replace:
                RemoveInternalChildRange(args.Position.Index, args.ItemUICount);
                break;
            case NotifyCollectionChangedAction.Move:
                RemoveInternalChildRange(args.OldPosition.Index, args.ItemUICount);
                break;
        }
    }

    private void ObserveItems(ItemCollection items)
    {
        if (ReferenceEquals(observedItems, items))
        {
            return;
        }

        if (observedItems is not null)
        {
            CollectionChangedEventManager.RemoveHandler(observedItems, OnObservedItemsChanged);
        }

        observedItems = items;
        itemHeightCache.Clear();
        CollectionChangedEventManager.AddHandler(items, OnObservedItemsChanged);
    }

    private void OnObservedItemsChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Add when e.NewStartingIndex >= 0 && e.NewItems is not null:
                ShiftCachedHeights(e.NewStartingIndex, e.NewItems.Count);
                break;
            case NotifyCollectionChangedAction.Remove when e.OldStartingIndex >= 0 && e.OldItems is not null:
                RemoveCachedHeights(e.OldStartingIndex, e.OldItems.Count);
                break;
            case NotifyCollectionChangedAction.Replace when e.OldStartingIndex >= 0 && e.OldItems is not null:
                for (var i = 0; i < e.OldItems.Count; i++)
                {
                    itemHeightCache.Remove(e.OldStartingIndex + i);
                }

                break;
            case NotifyCollectionChangedAction.Move when e.OldStartingIndex >= 0 && e.NewStartingIndex >= 0 && e.OldItems is not null:
                MoveCachedHeights(e.OldStartingIndex, e.NewStartingIndex, e.OldItems.Count);
                break;
            default:
                itemHeightCache.Clear();
                break;
        }
    }

    /// <summary>
    /// Makes room for count items inserted at index: the heights from index on move up by count.
    /// </summary>
    private void ShiftCachedHeights(
        int index,
        int count)
    {
        var moved = itemHeightCache
            .Where(x => x.Key >= index)
            .OrderByDescending(x => x.Key)
            .ToList();

        foreach (var (key, height) in moved)
        {
            itemHeightCache.Remove(key);
            itemHeightCache[key + count] = height;
        }
    }

    /// <summary>
    /// Drops the heights of count items removed at index: the heights after them move down by count.
    /// </summary>
    private void RemoveCachedHeights(
        int index,
        int count)
    {
        for (var i = 0; i < count; i++)
        {
            itemHeightCache.Remove(index + i);
        }

        var moved = itemHeightCache
            .Where(x => x.Key >= index + count)
            .OrderBy(x => x.Key)
            .ToList();

        foreach (var (key, height) in moved)
        {
            itemHeightCache.Remove(key);
            itemHeightCache[key - count] = height;
        }
    }

    private void MoveCachedHeights(
        int oldIndex,
        int newIndex,
        int count)
    {
        var heights = new double?[count];

        for (var i = 0; i < count; i++)
        {
            if (itemHeightCache.TryGetValue(oldIndex + i, out var height))
            {
                heights[i] = height;
            }
        }

        RemoveCachedHeights(oldIndex, count);
        ShiftCachedHeights(newIndex, count);

        for (var i = 0; i < count; i++)
        {
            if (heights[i] is { } height)
            {
                itemHeightCache[newIndex + i] = height;
            }
        }
    }

    /// <inheritdoc />
    protected override Size ArrangeOverride(Size finalSize)
    {
        var itemsControl = ItemsControl.GetItemsOwner(this);
        if (itemsControl is null)
        {
            return ArrangeNonVirtualized(finalSize);
        }

        var itemCount = itemsControl.Items.Count;
        if (itemCount == 0)
        {
            return finalSize;
        }

        CalculateLayout(finalSize, itemCount);
        ResetColumnHeights();

        var horizontalOffset = CalculateHorizontalOffset(finalSize.Width);
        var itemPositions = CalculateAllItemPositions(itemCount);

        var generator = ItemContainerGenerator;
        if (generator is null)
        {
            return ArrangeNonVirtualized(finalSize);
        }

        ArrangeChildren(
            generator,
            itemPositions,
            horizontalOffset);

        return finalSize;
    }

    private double CalculateHorizontalOffset(double finalWidth)
    {
        var horizontalOffset = Padding.Left;
        var totalContentWidth = (itemWidth * columnCount) + (HorizontalSpacing * (columnCount - 1));

        switch (HorizontalAlignment)
        {
            case HorizontalAlignment.Right:
                horizontalOffset += finalWidth - totalContentWidth - Padding.Right;
                break;
            case HorizontalAlignment.Center:
                horizontalOffset += (finalWidth - totalContentWidth) / 2;
                break;
        }

        return horizontalOffset;
    }

    private Dictionary<int, (int Column, double Top)> CalculateAllItemPositions(
        int itemCount)
    {
        var itemPositions = new Dictionary<int, (int Column, double Top)>();

        for (var i = 0; i < itemCount; i++)
        {
            var columnIndex = GetShortestColumnIndex();
            var top = columnHeights[columnIndex];

            itemPositions[i] = (
                columnIndex,
                top);

            if (itemHeightCache.TryGetValue(
                    i,
                    out var cachedHeight))
            {
                columnHeights[columnIndex] = top + cachedHeight + VerticalSpacing;
            }
            else
            {
                columnHeights[columnIndex] = top + estimatedItemHeight + VerticalSpacing;
            }
        }

        return itemPositions;
    }

    private void ArrangeChildren(
        IItemContainerGenerator generator,
        Dictionary<int, (int Column, double Top)> itemPositions,
        double horizontalOffset)
    {
        var children = InternalChildren;

        for (var childIndex = 0; childIndex < children.Count; childIndex++)
        {
            var child = children[childIndex];
            var itemIndex = generator.IndexFromGeneratorPosition(new GeneratorPosition(
                childIndex,
                0));

            if (itemIndex < 0 || !itemPositions.TryGetValue(
                    itemIndex,
                    out var position))
            {
                continue;
            }

            var (columnIndex, top) = position;
            var left = horizontalOffset + (columnIndex * (itemWidth + HorizontalSpacing));
            var adjustedTop = Padding.Top + top - offset.Y;

            child.Arrange(new Rect(
                left,
                adjustedTop,
                itemWidth,
                child.DesiredSize.Height));
        }
    }

    private void CalculateLayout(
        Size availableSize,
        int itemCount)
    {
        var availableWidth = availableSize.Width - Padding.Left - Padding.Right;

        if (double.IsInfinity(availableWidth))
        {
            // Unconstrained width: give every item its own column instead of saturating to int.MaxValue.
            itemWidth = DesiredItemWidth;
            columnCount = Math.Max(1, itemCount);
            return;
        }

        itemWidth = Math.Min(
            DesiredItemWidth,
            availableWidth);
        columnCount = Math.Max(
            1,
            (int)Math.Floor((availableWidth + HorizontalSpacing) / (itemWidth + HorizontalSpacing)));

        var totalWidth = (itemWidth * columnCount) + (HorizontalSpacing * (columnCount - 1));
        if (totalWidth > availableWidth && columnCount > 1)
        {
            columnCount--;
        }

        if (HorizontalAlignment == HorizontalAlignment.Stretch && columnCount > 0)
        {
            var occupiedSpacing = (columnCount - 1) * HorizontalSpacing;
            itemWidth = (availableWidth - occupiedSpacing) / columnCount;
        }
    }

    private int GetShortestColumnIndex()
    {
        if (columnHeights.Count == 0)
        {
            return 0;
        }

        var minIndex = 0;
        var minHeight = columnHeights[0];

        for (var i = 1; i < columnHeights.Count; i++)
        {
            if (columnHeights[i] < minHeight)
            {
                minIndex = i;
                minHeight = columnHeights[i];
            }
        }

        return minIndex;
    }

    private void CleanupUnusedContainers(
        int firstIndex,
        int lastIndex)
    {
        var generator = ItemContainerGenerator;
        var children = InternalChildren;

        // With VirtualizingPanel.VirtualizationMode="Recycling" on the items control, containers that leave the
        // viewport are handed back to the generator to be used for the items that come into it.
        var owner = ItemsControl.GetItemsOwner(this);
        var isRecycling = owner is not null && GetVirtualizationMode(owner) == VirtualizationMode.Recycling;
        var recyclingGenerator = isRecycling ? generator as IRecyclingItemContainerGenerator : null;

        for (var i = children.Count - 1; i >= 0; i--)
        {
            var position = new GeneratorPosition(
                i,
                0);
            var itemIndex = generator.IndexFromGeneratorPosition(position);

            if (itemIndex < firstIndex || itemIndex > lastIndex)
            {
                if (recyclingGenerator is not null)
                {
                    recyclingGenerator.Recycle(
                        position,
                        1);
                }
                else
                {
                    generator.Remove(
                        position,
                        1);
                }

                RemoveInternalChildRange(
                    i,
                    1);
            }
        }
    }

    private void UpdateScrollInfo(
        Size viewportSize,
        Size extentSize)
    {
        var changed = false;

        if (Math.Abs(viewport.Width - viewportSize.Width) > 0.001 ||
            Math.Abs(viewport.Height - viewportSize.Height) > 0.001)
        {
            viewport = viewportSize;
            changed = true;
        }

        if (Math.Abs(extent.Width - extentSize.Width) > 0.001 ||
            Math.Abs(extent.Height - extentSize.Height) > 0.001)
        {
            extent = extentSize;
            changed = true;
        }

        if (offset.Y > extent.Height - viewport.Height)
        {
            offset.Y = Math.Max(
                0,
                extent.Height - viewport.Height);
            changed = true;
        }

        if (changed)
        {
            ScrollOwner?.InvalidateScrollInfo();
        }
    }

    private Size MeasureNonVirtualized(Size availableSize)
    {
        if (InternalChildren.Count == 0)
        {
            return new Size(0, 0);
        }

        CalculateLayout(availableSize, InternalChildren.Count);

        columnHeights.Clear();

        for (var i = 0; i < columnCount; i++)
        {
            columnHeights.Add(0);
        }

        foreach (UIElement child in InternalChildren)
        {
            var columnIndex = GetShortestColumnIndex();
            child.Measure(new Size(
                itemWidth,
                availableSize.Height));
            columnHeights[columnIndex] += child.DesiredSize.Height + VerticalSpacing;
        }

        var maxHeight = 0d;

        for (var i = 0; i < columnHeights.Count; i++)
        {
            if (columnHeights[i] > maxHeight)
            {
                maxHeight = columnHeights[i];
            }
        }

        if (maxHeight > VerticalSpacing)
        {
            maxHeight -= VerticalSpacing;
        }

        return new Size(
            double.IsInfinity(availableSize.Width) ? GetContentWidth() + Padding.Left + Padding.Right : availableSize.Width,
            maxHeight + Padding.Top + Padding.Bottom);
    }

    private double GetContentWidth()
        => (columnCount * itemWidth) + ((columnCount - 1) * HorizontalSpacing);

    private Size ArrangeNonVirtualized(Size finalSize)
    {
        CalculateLayout(finalSize, InternalChildren.Count);

        columnHeights.Clear();

        for (var i = 0; i < columnCount; i++)
        {
            columnHeights.Add(0);
        }

        var horizontalOffset = Padding.Left;
        var totalContentWidth = (itemWidth * columnCount) + (HorizontalSpacing * (columnCount - 1));

        switch (HorizontalAlignment)
        {
            case HorizontalAlignment.Right:
                horizontalOffset += finalSize.Width - totalContentWidth - Padding.Right;
                break;
            case HorizontalAlignment.Center:
                horizontalOffset += (finalSize.Width - totalContentWidth) / 2;
                break;
        }

        foreach (UIElement child in InternalChildren)
        {
            var columnIndex = GetShortestColumnIndex();
            var left = horizontalOffset + (columnIndex * (itemWidth + HorizontalSpacing));
            var top = Padding.Top + columnHeights[columnIndex];

            child.Arrange(new Rect(
                left,
                top,
                itemWidth,
                child.DesiredSize.Height));

            columnHeights[columnIndex] += child.DesiredSize.Height + VerticalSpacing;
        }

        return finalSize;
    }
}