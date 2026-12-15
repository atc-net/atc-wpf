namespace Atc.Wpf.Controls.DataDisplay;

/// <content>
/// The lanes of a <see cref="TimeLaneView"/>: what the view gives each one, and what it takes back.
/// </content>
public sealed partial class TimeLaneView
{
    private const string LibraryLaneStyleKey = "AtcApps.Styles.TimeLane";

    private readonly HashSet<TimeLane> lanes = [];
    private bool isAutomationRefreshQueued;

    /// <summary>
    /// Gets the lanes there are now, in the order of their items; with virtualization, the lanes on screen and just
    /// around it.
    /// </summary>
    /// <returns>The lanes.</returns>
    internal IReadOnlyList<TimeLane> RealizedLanes()
        => lanes
            .Select(lane => (Lane: lane, Index: ItemContainerGenerator.IndexFromContainer(lane)))
            .Where(x => x.Index >= 0)
            .OrderBy(x => x.Index)
            .Select(x => x.Lane)
            .ToList();

    /// <inheritdoc />
    protected override bool IsItemItsOwnContainerOverride(object item)
        => item is TimeLane;

    /// <inheritdoc />
    protected override DependencyObject GetContainerForItemOverride()
        => new TimeLane();

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(
        DependencyObject element,
        object item)
    {
        // The item container style is applied first, so its setters are known to be the lane's own.
        base.PrepareContainerForItemOverride(element, item);

        if (element is not TimeLane lane)
        {
            return;
        }

        lanes.Add(lane);
        lane.DrawsOverlay = false;

        Give(lane, TimeLane.ViewportProperty, ViewportProperty);
        Give(lane, TimeLane.PositionProperty, PositionProperty, BindingMode.TwoWay);
        Give(lane, TimeLane.SeekCommandProperty, SeekCommandProperty);
        Give(lane, TimeLane.LabelModeProperty, LabelModeProperty);
        Give(lane, TimeLane.WheelZoomModifiersProperty, WheelZoomModifiersProperty);
        Give(lane, TimeLane.HeaderWidthProperty, HeaderWidthProperty);
        Give(lane, TimeLane.HeaderTemplateProperty, HeaderTemplateProperty);
        Give(lane, HeightProperty, LaneHeightProperty);
        Give(lane, MarginProperty, LaneMarginProperty);
        Give(lane, TimeLane.RangeBrushProperty, RangeBrushProperty);
        Give(lane, TimeLane.BandBrushProperty, BandBrushProperty);
        Give(lane, TimeLane.ValueBrushProperty, ValueBrushProperty);
        Give(lane, TimeLane.MissingValueBrushProperty, MissingValueBrushProperty);
        Give(lane, TimeLane.MarkerBrushProperty, MarkerBrushProperty);
        Give(lane, TimeLane.CategoryBrushesProperty, CategoryBrushesProperty);

        // The view runs the one timer, follows the playhead and takes the keys.
        GiveValue(lane, TimeLane.NowRefreshIntervalProperty, value: null);
        GiveValue(lane, TimeLane.PlayheadFollowProperty, TimePlayheadFollow.None);
        GiveValue(lane, TimeLane.IsKeyboardEnabledProperty, false);

        if (!ReferenceEquals(lane, item))
        {
            GiveHeader(lane, item);
        }

        QueueAutomationRefresh();
    }

    /// <inheritdoc />
    protected override void ClearContainerForItemOverride(
        DependencyObject element,
        object item)
    {
        base.ClearContainerForItemOverride(element, item);

        if (element is not TimeLane lane)
        {
            return;
        }

        lanes.Remove(lane);

        if (ReferenceEquals(lane, item))
        {
            // A lane given as an item leaves the view as it came.
            TakeBack(lane);
        }
        else
        {
            // A lane the view made may be used again for another item; only its header belongs to this one.
            TakeBack(lane, TimeLane.HeaderProperty);
        }

        QueueAutomationRefresh();
    }

    private static void TakeBack(TimeLane lane)
    {
        foreach (var property in lane.ViewValues.ToList())
        {
            TakeBack(lane, property);
        }

        lane.DrawsOverlay = true;
    }

    private static void TakeBack(
        TimeLane lane,
        DependencyProperty property)
    {
        if (lane.ViewValues.Remove(property))
        {
            lane.ClearValue(property);
        }
    }

    /// <summary>
    /// A value set on the lane, by a template, or by a setter of a style other than the library's own lane style (which
    /// the implicit style and an item container style based on it share) is the lane's own and wins over the view's.
    /// </summary>
    private static bool IsSetByApp(
        TimeLane lane,
        DependencyProperty property)
    {
        if (lane.ViewValues.Contains(property))
        {
            return false;
        }

        var source = DependencyPropertyHelper.GetValueSource(lane, property).BaseValueSource;

        return source switch
        {
            BaseValueSource.Unknown or
            BaseValueSource.Default or
            BaseValueSource.Inherited or
            BaseValueSource.DefaultStyle or
            BaseValueSource.DefaultStyleTrigger or
            BaseValueSource.ImplicitStyleReference => false,
            BaseValueSource.Style or
            BaseValueSource.StyleTrigger => StyleSets(lane.Style, property, lane.TryFindResource(LibraryLaneStyleKey) as Style),
            _ => true,
        };
    }

    private static bool StyleSets(
        Style? style,
        DependencyProperty property,
        Style? libraryStyle)
    {
        for (var current = style; current is not null; current = current.BasedOn)
        {
            if (ReferenceEquals(current, libraryStyle))
            {
                return false;
            }

            if (SetsIn(current.Setters, property) ||
                current.Triggers.OfType<Trigger>().Any(t => SetsIn(t.Setters, property)) ||
                current.Triggers.OfType<DataTrigger>().Any(t => SetsIn(t.Setters, property)))
            {
                return true;
            }
        }

        return false;
    }

    private static bool SetsIn(
        SetterBaseCollection setters,
        DependencyProperty property)
        => setters.OfType<Setter>().Any(s => s.Property == property);

    private void Give(
        TimeLane lane,
        DependencyProperty laneProperty,
        DependencyProperty viewProperty,
        BindingMode mode = BindingMode.OneWay)
    {
        if (lane.ViewValues.Contains(laneProperty) ||
            IsSetByApp(lane, laneProperty))
        {
            return;
        }

        BindingOperations.SetBinding(
            lane,
            laneProperty,
            new Binding { Source = this, Path = new PropertyPath(viewProperty), Mode = mode });
        lane.ViewValues.Add(laneProperty);
    }

    private static void GiveValue(
        TimeLane lane,
        DependencyProperty laneProperty,
        object? value)
    {
        if (lane.ViewValues.Contains(laneProperty) ||
            IsSetByApp(lane, laneProperty))
        {
            return;
        }

        lane.SetValue(laneProperty, value);
        lane.ViewValues.Add(laneProperty);
    }

    /// <summary>
    /// The header of a lane the view made: the item's member HeaderMemberPath names, else the item itself.
    /// </summary>
    private void GiveHeader(
        TimeLane lane,
        object item)
    {
        TakeBack(lane, TimeLane.HeaderProperty);

        if (IsSetByApp(lane, TimeLane.HeaderProperty))
        {
            return;
        }

        if (string.IsNullOrEmpty(HeaderMemberPath))
        {
            lane.SetValue(TimeLane.HeaderProperty, item);
        }
        else
        {
            BindingOperations.SetBinding(lane, TimeLane.HeaderProperty, new Binding(HeaderMemberPath) { Source = item });
        }

        lane.ViewValues.Add(TimeLane.HeaderProperty);
    }

    private void GiveHeadersAgain()
    {
        foreach (var lane in lanes)
        {
            var item = ItemContainerGenerator.ItemFromContainer(lane);

            if (!ReferenceEquals(lane, item) &&
                item != DependencyProperty.UnsetValue)
            {
                GiveHeader(lane, item);
            }
        }

        QueueAutomationRefresh();
    }

    /// <summary>
    /// Screen readers see the lanes there are; tell them once per change of the list, not once per lane.
    /// </summary>
    private void QueueAutomationRefresh()
    {
        if (isAutomationRefreshQueued ||
            UIElementAutomationPeer.FromElement(this) is null)
        {
            return;
        }

        isAutomationRefreshQueued = true;
        _ = Dispatcher.BeginInvoke(
            DispatcherPriority.Background,
            () =>
            {
                isAutomationRefreshQueued = false;
                UIElementAutomationPeer.FromElement(this)?.ResetChildrenCache();
            });
    }
}