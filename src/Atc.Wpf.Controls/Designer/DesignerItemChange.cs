namespace Atc.Wpf.Controls.Designer;

/// <summary>
/// How one designer item changed in a move, a resize or a turn: its bounds and angle before and after, so the owner
/// can put the change on an undo stack.
/// </summary>
/// <param name="Item">The item.</param>
/// <param name="OldBounds">The item's left, top, width and height before the change.</param>
/// <param name="NewBounds">The item's left, top, width and height after the change.</param>
/// <param name="OldAngle">The item's angle in degrees before the change.</param>
/// <param name="NewAngle">The item's angle in degrees after the change.</param>
public sealed record DesignerItemChange(
    DesignerItem Item,
    Rect OldBounds,
    Rect NewBounds,
    double OldAngle,
    double NewAngle);