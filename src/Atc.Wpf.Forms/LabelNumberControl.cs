namespace Atc.Wpf.Forms;

/// <summary>
/// Base class for labeled numeric input controls, adding the up/down button settings.
/// </summary>
public partial class LabelNumberControl : LabelControl, ILabelNumberControl
{
    [DependencyProperty(
        DefaultValue = ButtonsAlignmentType.Right,
        Flags = FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsMeasure)]
    private ButtonsAlignmentType buttonsAlignment;

    [DependencyProperty(DefaultValue = false)]
    private bool hideUpDownButtons;

    /// <summary>
    /// Whether an × in the box clears the number (an empty box is 0, as when the text is deleted); in the boxes with
    /// two numbers each box gets its own ×. Off by default.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool showClearTextButton;
}