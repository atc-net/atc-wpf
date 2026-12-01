namespace Atc.Wpf.Controls.Buttons;

/// <summary>
/// An icon pair for an <see cref="IconToggleButton"/>: the icon, label and colour for on and for off. The icons are
/// line drawings in a 24 × 24 box, drawn with a 2-unit round stroke (see <see cref="IconToggleIcons.Create"/>); a
/// filled icon is also filled. The labels are read when shown, so a translated label follows the UI culture.
/// Applications add their own pairs as presets: <c>Preset="{x:Static my:MyPresets.Turnout}"</c>.
/// </summary>
public sealed class IconTogglePreset
{
    private readonly Func<string> onLabel;
    private readonly Func<string> offLabel;

    /// <summary>Initializes a new instance of the <see cref="IconTogglePreset"/> class.</summary>
    /// <param name="onIcon">The icon when on.</param>
    /// <param name="offIcon">The icon when off.</param>
    /// <param name="onLabel">Gets the label when on (called when it is shown).</param>
    /// <param name="offLabel">Gets the label when off.</param>
    /// <param name="onBrush">The icon's colour when on, in colour mode.</param>
    /// <param name="offBrush">The icon's colour when off, in colour mode.</param>
    /// <param name="isOnIconFilled">True when the icon for on is filled as well as outlined (a filled star).</param>
    /// <param name="isOffIconFilled">True when the icon for off is filled as well as outlined.</param>
    /// <param name="isDirectional">
    /// True when the icons point in a direction (an arrow, a chevron), so they are mirrored right to left; icons
    /// without a direction (a lock, a bell, a play triangle) are not.
    /// </param>
    public IconTogglePreset(
        Geometry onIcon,
        Geometry offIcon,
        Func<string> onLabel,
        Func<string> offLabel,
        Brush onBrush,
        Brush offBrush,
        bool isOnIconFilled = false,
        bool isOffIconFilled = false,
        bool isDirectional = false)
    {
        ArgumentNullException.ThrowIfNull(onIcon);
        ArgumentNullException.ThrowIfNull(offIcon);
        ArgumentNullException.ThrowIfNull(onLabel);
        ArgumentNullException.ThrowIfNull(offLabel);
        ArgumentNullException.ThrowIfNull(onBrush);
        ArgumentNullException.ThrowIfNull(offBrush);

        OnIcon = onIcon;
        OffIcon = offIcon;
        this.onLabel = onLabel;
        this.offLabel = offLabel;
        OnBrush = onBrush;
        OffBrush = offBrush;
        IsOnIconFilled = isOnIconFilled;
        IsOffIconFilled = isOffIconFilled;
        IsDirectional = isDirectional;
    }

    /// <summary>Gets the icon when on.</summary>
    public Geometry OnIcon { get; }

    /// <summary>Gets the icon when off.</summary>
    public Geometry OffIcon { get; }

    /// <summary>Gets the label when on, in the current UI culture.</summary>
    public string OnLabel
        => onLabel();

    /// <summary>Gets the label when off, in the current UI culture.</summary>
    public string OffLabel
        => offLabel();

    /// <summary>Gets the icon's colour when on, in colour mode.</summary>
    public Brush OnBrush { get; }

    /// <summary>Gets the icon's colour when off, in colour mode.</summary>
    public Brush OffBrush { get; }

    /// <summary>Gets a value indicating whether the icon for on is filled as well as outlined.</summary>
    public bool IsOnIconFilled { get; }

    /// <summary>Gets a value indicating whether the icon for off is filled as well as outlined.</summary>
    public bool IsOffIconFilled { get; }

    /// <summary>
    /// Gets a value indicating whether the icons point in a direction, so they are mirrored right to left.
    /// </summary>
    public bool IsDirectional { get; }
}