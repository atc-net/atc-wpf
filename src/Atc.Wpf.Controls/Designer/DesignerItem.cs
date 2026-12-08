namespace Atc.Wpf.Controls.Designer;

/// <summary>
/// An item on a <see cref="DesignerCanvas"/>: content at a place, of a size and at an angle, that the user selects,
/// moves, resizes and turns. It turns about its centre.
/// </summary>
/// <remarks>
/// Place it with <see cref="Left"/> and <see cref="Top"/> (they keep <see cref="Canvas.LeftProperty"/> and
/// <see cref="Canvas.TopProperty"/> in step). Give it a <see cref="FrameworkElement.Width"/> and
/// <see cref="FrameworkElement.Height"/>; an item without them takes its laid-out size when it is first resized.
/// The whole box takes clicks through its transparent background; set <see cref="Control.Background"/> to
/// <see langword="null"/> so only what its content draws does.
/// </remarks>
[DefaultStyleKey]
public partial class DesignerItem : ContentControl
{
    /// <summary>
    /// The distance from the left of the canvas, in canvas units. Binds two-way by default.
    /// </summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnLeftChanged))]
    private double left;

    /// <summary>
    /// The distance from the top of the canvas, in canvas units. Binds two-way by default.
    /// </summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnTopChanged))]
    private double top;

    /// <summary>
    /// The angle in degrees the item is turned about its centre, clockwise as WPF turns. Binds two-way by default.
    /// </summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnAngleChanged))]
    private double angle;

    /// <summary>
    /// The item's identity; a new one for each item.
    /// </summary>
    [DependencyProperty]
    private Guid id;

    /// <summary>
    /// Whether the item is selected. Binds two-way by default.
    /// </summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnIsSelectedChanged))]
    private bool isSelected;

    /// <summary>
    /// Whether the item is locked: it is shown, but the user can neither select nor change it.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnEditStateChanged))]
    private bool isLocked;

    /// <summary>
    /// Whether the user may move the item; <see langword="true"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnEditStateChanged))]
    private bool allowMove;

    /// <summary>
    /// Whether the user may resize the item with its handles; <see langword="true"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnEditStateChanged))]
    private bool allowResize;

    /// <summary>
    /// Whether the user may turn the item with its rotate handle; <see langword="true"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnEditStateChanged))]
    private bool allowRotate;

    /// <summary>
    /// Whether the selected item shows its size and angle beside its handles.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnEditStateChanged))]
    private bool showMeasurements;

    /// <summary>
    /// The group the item belongs to; <see cref="Guid.Empty"/> (the default) for none. The items of a group are
    /// selected and moved together.
    /// </summary>
    [DependencyProperty]
    private Guid groupId;

    /// <summary>
    /// The group the item's group belongs to, for a group inside a group; <see cref="Guid.Empty"/> for none. A click
    /// selects the outermost group.
    /// </summary>
    [DependencyProperty]
    private Guid parentGroupId;

    /// <summary>
    /// Whether the item stands for a group (such as a frame drawn round it): its <see cref="Id"/> is the group's id,
    /// so it is selected and moved with the group's items.
    /// </summary>
    [DependencyProperty]
    private bool isGroup;

    static DesignerItem()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(DesignerItem));
        RenderTransformOriginProperty.OverrideMetadata(typeof(DesignerItem), new FrameworkPropertyMetadata(new Point(0.5, 0.5)));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DesignerItem"/> class with a new <see cref="Id"/>.
    /// </summary>
    public DesignerItem()
        => SetCurrentValue(IdProperty, Guid.NewGuid());

    /// <summary>
    /// Gets the canvas the item is on, or <see langword="null"/>.
    /// </summary>
    public DesignerCanvas? OwnerCanvas
        => VisualTreeHelper.GetParent(this) as DesignerCanvas ?? Parent as DesignerCanvas;

    /// <summary>
    /// Gets the item's bounds on its canvas before it is turned: its left, top, width and height (the laid-out size
    /// when it has none of its own).
    /// </summary>
    public Rect Bounds
        => new(Left, Top, SizeOf(Width, ActualWidth), SizeOf(Height, ActualHeight));

    /// <summary>
    /// Gets the group the item is selected with: its parent group, else its group, else itself when it stands for a
    /// group; <see cref="Guid.Empty"/> for none.
    /// </summary>
    public Guid OutermostGroupId
        => ParentGroupId != Guid.Empty
            ? ParentGroupId
            : GroupId != Guid.Empty
                ? GroupId
                : IsGroup
                    ? Id
                    : Guid.Empty;

    /// <summary>
    /// Gets a value indicating whether the item belongs to a group (directly, through its parent group, or as the
    /// group's own item).
    /// </summary>
    /// <param name="group">The group's id.</param>
    /// <returns><see langword="true"/> when the item is selected and moved with the group.</returns>
    public bool IsInGroup(Guid group)
        => group != Guid.Empty &&
           (GroupId == group || ParentGroupId == group || (IsGroup && Id == group));

    /// <inheritdoc />
    public override string ToString()
        => string.Create(
            CultureInfo.InvariantCulture,
            $"{nameof(DesignerItem)} {Id}: {Bounds}, {Angle}°{(IsSelected ? ", selected" : string.Empty)}{(IsLocked ? ", locked" : string.Empty)}");

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new DesignerItemAutomationPeer(this);

    private static double SizeOf(
        double size,
        double actual)
        => double.IsFinite(size) ? size : actual;

    private static void OnLeftChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var item = (DesignerItem)d;
        item.SetCurrentValue(System.Windows.Controls.Canvas.LeftProperty, (double)e.NewValue);
        item.OwnerCanvas?.OnItemPlaced(item);
    }

    private static void OnTopChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var item = (DesignerItem)d;
        item.SetCurrentValue(System.Windows.Controls.Canvas.TopProperty, (double)e.NewValue);
        item.OwnerCanvas?.OnItemPlaced(item);
    }

    private static void OnAngleChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var item = (DesignerItem)d;
        var newAngle = (double)e.NewValue;

        if (item.RenderTransform is RotateTransform { IsFrozen: false } rotation)
        {
            rotation.Angle = newAngle;
        }
        else
        {
            item.SetCurrentValue(RenderTransformProperty, new RotateTransform(newAngle));
        }

        item.OwnerCanvas?.OnItemPlaced(item);
    }

    private static void OnIsSelectedChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((DesignerItem)d).OwnerCanvas?.OnItemSelectionChanged();

    private static void OnEditStateChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((DesignerItem)d).OwnerCanvas?.OnItemEditStateChanged();
}