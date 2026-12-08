namespace Atc.Wpf.Controls.Designer;

/// <summary>
/// Shows a <see cref="DesignerItem"/> to UI Automation as a list item that can be selected, and moved, resized and
/// turned through the Transform pattern, as far as the item and its canvas allow.
/// </summary>
public sealed class DesignerItemAutomationPeer : FrameworkElementAutomationPeer, ISelectionItemProvider, ITransformProvider
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DesignerItemAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The item.</param>
    public DesignerItemAutomationPeer(DesignerItem owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    public bool IsSelected => Item.IsSelected;

    /// <inheritdoc />
    public IRawElementProviderSimple? SelectionContainer
        => Item.OwnerCanvas is { } canvas && CreatePeerForElement(canvas) is { } peer
            ? ProviderFromPeer(peer)
            : null;

    /// <inheritdoc />
    public bool CanMove => IsEditable && Item.AllowMove;

    /// <inheritdoc />
    public bool CanResize => IsEditable && Item.AllowResize;

    /// <inheritdoc />
    public bool CanRotate => IsEditable && Item.AllowRotate;

    private DesignerItem Item => (DesignerItem)Owner;

    private bool IsEditable
        => Item is { IsLocked: false, OwnerCanvas.IsEditingMode: true };

    /// <inheritdoc />
    public void Select()
    {
        EnsureSelectable();
        Item.OwnerCanvas!.Select(Item);
    }

    /// <inheritdoc />
    public void AddToSelection()
    {
        EnsureSelectable();
        Item.OwnerCanvas!.Select(Item, addToSelection: true);
    }

    /// <inheritdoc />
    public void RemoveFromSelection()
    {
        if (Item.OwnerCanvas is { } canvas)
        {
            canvas.ChangeSelection(() =>
            {
                foreach (var member in canvas.GroupOf(Item))
                {
                    member.SetCurrentValue(DesignerItem.IsSelectedProperty, BooleanBoxes.FalseBox);
                }
            });
        }
    }

    /// <summary>
    /// Moves the item so its turned bounds start at a point on the screen.
    /// </summary>
    /// <param name="x">The left of the item on the screen, in physical pixels.</param>
    /// <param name="y">The top of the item on the screen, in physical pixels.</param>
    public void Move(
        double x,
        double y)
    {
        if (!CanMove)
        {
            throw new InvalidOperationException("The item cannot be moved.");
        }

        var canvas = Item.OwnerCanvas!;
        var target = canvas.PointFromScreen(new Point(x, y));
        var turned = DesignerGeometry.TurnedBounds(Item.Bounds, Item.Angle);
        var bounds = Item.Bounds;
        bounds.Offset(target.X - turned.Left, target.Y - turned.Top);
        canvas.ChangeItem(Item, bounds, Item.Angle, DesignerCanvas.ItemsMovedEvent);
    }

    /// <summary>
    /// Resizes the item to a size on the screen; its top left corner stays where it is.
    /// </summary>
    /// <param name="width">The new width on the screen, in physical pixels.</param>
    /// <param name="height">The new height on the screen, in physical pixels.</param>
    public void Resize(
        double width,
        double height)
    {
        if (!CanResize)
        {
            throw new InvalidOperationException("The item cannot be resized.");
        }

        var canvas = Item.OwnerCanvas!;
        var scale = (canvas.PointToScreen(new Point(1, 0)) - canvas.PointToScreen(new Point(0, 0))).Length;
        if (!(scale > 0))
        {
            return;
        }

        var start = Item.Bounds;
        var local = new Vector((width / scale) - start.Width, (height / scale) - start.Height);
        var bounds = DesignerGeometry.Resize(
            start,
            Item.Angle,
            DesignerHandle.BottomRight,
            DesignerGeometry.Rotate(local, Item.Angle),
            new Size(Item.MinWidth, Item.MinHeight),
            keepAspectRatio: false,
            gridSize: 0);
        canvas.ChangeItem(Item, bounds, Item.Angle, DesignerCanvas.ItemsResizedEvent);
    }

    /// <summary>
    /// Turns the item by an angle about its centre.
    /// </summary>
    /// <param name="degrees">The angle in degrees; positive turns clockwise.</param>
    public void Rotate(double degrees)
    {
        if (!CanRotate)
        {
            throw new InvalidOperationException("The item cannot be turned.");
        }

        Item.OwnerCanvas!.ChangeItem(
            Item,
            Item.Bounds,
            DesignerGeometry.Normalize(Item.Angle + degrees),
            DesignerCanvas.ItemsRotatedEvent);
    }

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface is PatternInterface.SelectionItem or PatternInterface.Transform
            ? this
            : base.GetPattern(patternInterface);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.ListItem;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(DesignerItem);

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();
        return string.IsNullOrEmpty(name) && Item.Content is string text
            ? text
            : name;
    }

    private void EnsureSelectable()
    {
        if (Item is not { IsLocked: false, OwnerCanvas: { IsEditingMode: true, AllowSelection: true } })
        {
            throw new InvalidOperationException("The item cannot be selected.");
        }
    }
}