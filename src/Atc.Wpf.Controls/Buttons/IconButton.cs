namespace Atc.Wpf.Controls.Buttons;

/// <summary>
/// A button that shows one icon for an action (where <see cref="IconToggleButton"/> shows a pair, one per state) – add, delete, save, refresh, undo, … (<see cref="Kind"/>) or an icon
/// of the application's own (<see cref="Icon"/>, e.g. one of <see cref="IconGeometries"/>) – drawn in the same line
/// style as <see cref="IconToggleButton"/>, so the two sit side by side in a toolbar. The label (translated for the
/// built-in kinds; an own label wins) is shown beside the icon, and is also the tooltip and the name screen readers say,
/// so an icon-only button (<see cref="ShowLabel"/> off) still tells what it does. In colour mode the icon has the kind's colour (or <see cref="IconBrush"/>); in black and
/// white it takes the foreground.
/// </summary>
[DefaultStyleKey]
public partial class IconButton : Button
{
    private static readonly DependencyPropertyKey ActualIconPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualIcon),
        typeof(Geometry),
        typeof(IconButton),
        new FrameworkPropertyMetadata(defaultValue: null));

    private static readonly DependencyPropertyKey ActualLabelPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualLabel),
        typeof(string),
        typeof(IconButton),
        new FrameworkPropertyMetadata(string.Empty));

    private static readonly DependencyPropertyKey ActualIconBrushPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualIconBrush),
        typeof(Brush),
        typeof(IconButton),
        new FrameworkPropertyMetadata(defaultValue: null));

    private static readonly DependencyPropertyKey IsActualIconDirectionalPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(IsActualIconDirectional),
        typeof(bool),
        typeof(IconButton),
        new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

    /// <summary>Identifies the <see cref="ActualIcon"/> property.</summary>
    public static readonly DependencyProperty ActualIconProperty = ActualIconPropertyKey.DependencyProperty;

    /// <summary>Identifies the <see cref="ActualLabel"/> property.</summary>
    public static readonly DependencyProperty ActualLabelProperty = ActualLabelPropertyKey.DependencyProperty;

    /// <summary>Identifies the <see cref="ActualIconBrush"/> property.</summary>
    public static readonly DependencyProperty ActualIconBrushProperty = ActualIconBrushPropertyKey.DependencyProperty;

    /// <summary>Identifies the <see cref="IsActualIconDirectional"/> property.</summary>
    public static readonly DependencyProperty IsActualIconDirectionalProperty = IsActualIconDirectionalPropertyKey.DependencyProperty;

    /// <summary>Which built-in action icon (and default label) is shown, unless <see cref="Icon"/> is set.</summary>
    [DependencyProperty(
        DefaultValue = IconButtonKind.Custom,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private IconButtonKind kind;

    /// <summary>
    /// An icon of the application's own (a line drawing in a 24 × 24 box, stroked; see
    /// <see cref="IconGeometries.Create"/>); wins over the kind's.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private Geometry? icon;

    /// <summary>A label of the application's own; wins over the kind's translated label.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private string? label;

    /// <summary>The icon's colour in colour mode; wins over the kind's.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private Brush? iconBrush;

    /// <summary>
    /// Whether the own <see cref="Icon"/> points in a direction (an arrow), so it is mirrored right to left; the
    /// built-in kinds know their own.
    /// </summary>
    [DependencyProperty(
        DefaultValue = false,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private bool isIconDirectional;

    /// <summary>How the icon is coloured.</summary>
    [DependencyProperty(
        DefaultValue = IconColorMode.Monochrome,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private IconColorMode colorMode;

    /// <summary>Whether the label is shown beside the icon; off for an icon-only button.</summary>
    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private bool showLabel;

    /// <summary>Whether the label is the tooltip (unless the consumer sets a tooltip of its own).</summary>
    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private bool showToolTip;

    /// <summary>The icon's width and height.</summary>
    [DependencyProperty(DefaultValue = 16d)]
    private double iconSize;

    // The tooltip and automation name this control set itself (so ones set by the consumer are left alone).
    private string? ownToolTip;
    private string? ownAutomationName;

    static IconButton()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(IconButton));
    }

    /// <summary>Initializes a new instance of the <see cref="IconButton"/> class.</summary>
    public IconButton()
        => Update();

    /// <summary>Gets the icon shown.</summary>
    public Geometry? ActualIcon
        => (Geometry?)GetValue(ActualIconProperty);

    /// <summary>Gets the label (shown when <see cref="ShowLabel"/>, the tooltip and the automation name).</summary>
    public string ActualLabel
        => (string)GetValue(ActualLabelProperty);

    /// <summary>Gets the icon's colour.</summary>
    public Brush? ActualIconBrush
        => (Brush?)GetValue(ActualIconBrushProperty);

    /// <summary>Gets a value indicating whether the icon shown points in a direction, so it is mirrored right to left.</summary>
    public bool IsActualIconDirectional
        => (bool)GetValue(IsActualIconDirectionalProperty);

    /// <inheritdoc />
    protected override void OnPropertyChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property == ForegroundProperty)
        {
            Update();
        }
    }

    private static void OnAppearanceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((IconButton)d).Update();

    private void Update()
    {
        var builtIn = IconButtonKinds.For(Kind);
        var actualLabel = Label ?? builtIn?.Label ?? string.Empty;
        var brush = ColorMode == IconColorMode.Colored
            ? IconBrush ?? (Icon is null ? builtIn?.Brush : null) ?? Foreground
            : Foreground;

        SetValue(ActualIconPropertyKey, Icon ?? builtIn?.Icon);
        SetValue(ActualLabelPropertyKey, actualLabel);
        SetValue(ActualIconBrushPropertyKey, brush);
        SetValue(IsActualIconDirectionalPropertyKey, Icon is null ? builtIn?.IsDirectional == true : IsIconDirectional);
        UpdateToolTipAndName(actualLabel);
    }

    // The label is the tooltip (so an icon that isn't understood can be read) and the screen readers' name; a tooltip
    // or name set by the consumer is left alone.
    private void UpdateToolTipAndName(string text)
    {
        var toolTip = ShowToolTip && text.Length > 0 ? text : null;
        if (ToolTip is null || ReferenceEquals(ToolTip, ownToolTip))
        {
            ownToolTip = toolTip;
            SetCurrentValue(ToolTipProperty, toolTip);
        }

        var name = AutomationProperties.GetName(this);
        if (string.IsNullOrEmpty(name) || string.Equals(name, ownAutomationName, StringComparison.Ordinal))
        {
            ownAutomationName = text;
            SetCurrentValue(AutomationProperties.NameProperty, text);
        }
    }
}