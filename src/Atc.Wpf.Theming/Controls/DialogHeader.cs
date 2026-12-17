namespace Atc.Wpf.Theming.Controls;

/// <summary>
/// The header of a dialog box: a bar in the theme's second background with an accent line below, showing an
/// icon, a title (<see cref="TitleFontSize"/>, 20 by default) and a smaller subtitle. Place it with <c>DockPanel.Dock="Top"</c>. Set <see cref="ContentControl.Content"/>
/// instead of the title for a header of your own; the icon stays on the left. In the Fluent look it is the title of a
/// Windows 11 content dialog: no band and no line, the title SemiBold, the subtitle in the secondary text.
/// </summary>
/// <example>
/// <code language="xml">
/// &lt;atc:DialogHeader
///     DockPanel.Dock="Top"
///     Icon="{Binding Icon}"
///     Title="Log Viewer"
///     Subtitle="Check for updates" /&gt;
/// </code>
/// </example>
[DefaultStyleKey]
public sealed partial class DialogHeader : ContentControl
{
    /// <summary>
    /// The automation id of the title text.
    /// </summary>
    public const string TitleAutomationId = "DialogHeaderTitle";

    /// <summary>
    /// The automation id of the subtitle text.
    /// </summary>
    public const string SubtitleAutomationId = "DialogHeaderSubtitle";

    /// <summary>
    /// Gets or sets the icon on the left: a bitmap, a <see cref="DrawingImage"/> or an SVG file through the
    /// <c>SvgIcon</c> markup extension; <see langword="null"/> shows <see cref="IconGeometry"/>, if set, or no icon.
    /// </summary>
    [DependencyProperty]
    private ImageSource? icon;

    /// <summary>
    /// Gets or sets an icon drawn from a geometry, such as a built-in icon (<c>atc:ActionIcons.Edit</c>): outline path
    /// data in a 24 × 24 box, stroked with <see cref="IconBrush"/> and scaled to <see cref="IconSize"/>. Shown when
    /// <see cref="Icon"/> is not set.
    /// </summary>
    [DependencyProperty]
    private Geometry? iconGeometry;

    /// <summary>
    /// Gets or sets the brush <see cref="IconGeometry"/> is drawn with. Default the accent colour.
    /// </summary>
    [DependencyProperty]
    private Brush? iconBrush;

    /// <summary>
    /// Gets or sets the width and height of <see cref="Icon"/> and <see cref="IconGeometry"/>. Default 32.
    /// </summary>
    [DependencyProperty(DefaultValue = 32d)]
    private double iconSize;

    /// <summary>
    /// Gets or sets the title.
    /// </summary>
    [DependencyProperty]
    private string? title;

    /// <summary>
    /// Gets or sets the font size of <see cref="Title"/>. Default 20.
    /// </summary>
    [DependencyProperty(DefaultValue = 20d)]
    private double titleFontSize;

    /// <summary>
    /// Gets or sets the subtitle below the title; <see langword="null"/> or empty shows none.
    /// </summary>
    [DependencyProperty]
    private string? subtitle;

    static DialogHeader()
    {
        OverrideDefaultStyleKey();
        FocusableProperty.OverrideMetadata(typeof(DialogHeader), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));
        IsTabStopProperty.OverrideMetadata(typeof(DialogHeader), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));
    }
}