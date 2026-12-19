namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Specifies the per-item position override for a <see cref="TimelineItem"/>.
/// </summary>
public enum TimelineItemPosition
{
    /// <summary>
    /// Uses the position determined by the parent <see cref="Timeline"/> container.
    /// </summary>
    Default,

    /// <summary>
    /// Forces this item to the left side.
    /// </summary>
    Left,

    /// <summary>
    /// Forces this item to the right side.
    /// </summary>
    Right,
}

/// <summary>
/// Represents a single event in a <see cref="Timeline"/> control.
/// </summary>
[ContentProperty(nameof(Content))]
[DefaultStyleKey]
public sealed partial class TimelineItem : ContentControl
{
    /// <summary>
    /// Custom content displayed inside the dot (e.g., an icon or checkmark).
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnShownPropertyChanged))]
    private object? dotContent;

    /// <summary>
    /// An optional template for rendering the <see cref="DotContent"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnShownPropertyChanged))]
    private DataTemplate? dotTemplate;

    /// <summary>
    /// The brush used to fill the dot for this item.
    /// When null, falls back to the parent <see cref="Timeline.DotBrush"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnShownPropertyChanged))]
    private Brush? dotBrush;

    /// <summary>
    /// The diameter of the dot for this item.
    /// When not set, the parent <see cref="Timeline.DotSize"/> is used.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 12d,
        PropertyChangedCallback = nameof(OnShownPropertyChanged))]
    private double dotSize;

    /// <summary>
    /// Content displayed on the opposite side of the main content in Alternate mode.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnShownPropertyChanged))]
    private object? oppositeContent;

    /// <summary>
    /// An optional template for rendering the <see cref="OppositeContent"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnShownPropertyChanged))]
    private DataTemplate? oppositeContentTemplate;

    /// <summary>
    /// Per-item line color override.
    /// When null, falls back to the parent <see cref="Timeline.LineBrush"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnShownPropertyChanged))]
    private Brush? lineStroke;

    /// <summary>
    /// Per-item position override.
    /// </summary>
    [DependencyProperty(
        DefaultValue = TimelineItemPosition.Default,
        PropertyChangedCallback = nameof(OnShownPropertyChanged))]
    private TimelineItemPosition position;

    /// <summary>
    /// Indicates whether this is the last item in the timeline.
    /// When true, the connecting line after this item is hidden.
    /// Set automatically by the parent <see cref="Timeline"/> container.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool isLast;

    static TimelineItem()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(TimelineItem));
    }

    /// <summary>
    /// Gets a value indicating whether the app set <see cref="DotSize"/> (locally, by a binding or in a style), so it
    /// wins over the parent <see cref="Timeline.DotSize"/>.
    /// </summary>
    internal bool HasOwnDotSize
        => DependencyPropertyHelper.GetValueSource(this, DotSizeProperty).BaseValueSource > BaseValueSource.DefaultStyleTrigger;

    /// <inheritdoc />
    protected override void OnContentChanged(
        object oldContent,
        object newContent)
    {
        base.OnContentChanged(oldContent, newContent);
        NotifyTimeline();
    }

    /// <inheritdoc />
    protected override void OnContentTemplateChanged(
        DataTemplate oldContentTemplate,
        DataTemplate newContentTemplate)
    {
        base.OnContentTemplateChanged(oldContentTemplate, newContentTemplate);
        NotifyTimeline();
    }

    private static void OnShownPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((TimelineItem)d).NotifyTimeline();

    /// <summary>
    /// The timeline builds the item's dot, line and presenters from its values, so it builds them again on a change.
    /// </summary>
    private void NotifyTimeline()
    {
        if (Parent is Timeline timeline)
        {
            timeline.OnItemChanged();
        }
    }
}