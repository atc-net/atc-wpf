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

    private static readonly DependencyPropertyKey IsActualBusyPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(IsActualBusy),
        typeof(bool),
        typeof(IconButton),
        new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

    private static readonly DependencyPropertyKey IsConfirmingPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(IsConfirming),
        typeof(bool),
        typeof(IconButton),
        new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, OnAppearanceChanged));

    /// <summary>Identifies the <see cref="IsActualBusy"/> property.</summary>
    public static readonly DependencyProperty IsActualBusyProperty = IsActualBusyPropertyKey.DependencyProperty;

    /// <summary>Identifies the <see cref="IsConfirming"/> property.</summary>
    public static readonly DependencyProperty IsConfirmingProperty = IsConfirmingPropertyKey.DependencyProperty;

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

    /// <summary>The width of the icon's lines, in the icon's 24 × 24 box; thinner suits a large icon.</summary>
    [DependencyProperty(DefaultValue = 2d)]
    private double iconStrokeThickness;

    /// <summary>Where the label is shown, seen from the icon.</summary>
    [DependencyProperty(DefaultValue = IconLabelPlacement.Right)]
    private IconLabelPlacement labelPlacement;

    /// <summary>The button's corners.</summary>
    [DependencyProperty(DefaultValue = IconButtonShape.Rounded)]
    private IconButtonShape shape;

    /// <summary>The button's background and frame.</summary>
    [DependencyProperty(DefaultValue = IconButtonAppearance.Ghost)]
    private IconButtonAppearance appearance;

    /// <summary>
    /// A badge at the icon's top-right corner: a count or a short text (e.g. <c>3</c>); an empty text shows a dot;
    /// null shows none.
    /// </summary>
    [DependencyProperty]
    private object? badge;

    /// <summary>The badge's colour.</summary>
    [DependencyProperty]
    private Brush? badgeBrush;

    /// <summary>
    /// Whether the button is busy: a spinner replaces the icon and clicks are ignored. The button is also busy while
    /// its command runs, when the command tells it (the toolkit's async commands do).
    /// </summary>
    [DependencyProperty(
        DefaultValue = false,
        PropertyChangedCallback = nameof(OnBusyChanged))]
    private bool isBusy;

    /// <summary>
    /// Whether a click must be confirmed: the first click turns the button red with "Click again to confirm" (see
    /// <see cref="ConfirmLabel"/>), and only a second click within <see cref="ConfirmTimeout"/> clicks it.
    /// </summary>
    [DependencyProperty(
        DefaultValue = false,
        PropertyChangedCallback = nameof(OnConfirmClickChanged))]
    private bool confirmClick;

    /// <summary>How long, in milliseconds, the button waits for the confirming click.</summary>
    [DependencyProperty(DefaultValue = 3000)]
    private int confirmTimeout;

    /// <summary>A label of the application's own while waiting for the confirming click; wins over the translated one.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private string? confirmLabel;

    /// <summary>
    /// Whether the button clicks again and again while it is held down (it then clicks when pressed, not when
    /// released), like a spin button.
    /// </summary>
    [DependencyProperty(
        DefaultValue = false,
        PropertyChangedCallback = nameof(OnIsRepeatingChanged))]
    private bool isRepeating;

    /// <summary>How long, in milliseconds, the button is held before it starts to repeat.</summary>
    [DependencyProperty(DefaultValue = 500)]
    private int repeatDelay;

    /// <summary>How often, in milliseconds, the button clicks while it repeats.</summary>
    [DependencyProperty(DefaultValue = 100)]
    private int repeatInterval;

    /// <summary>
    /// The tooltip and automation name this control set itself (so ones set by the consumer are left alone).
    /// </summary>
    private string? ownToolTip;
    private string? ownAutomationName;
    private DispatcherTimer? confirmTimer;
    private DispatcherTimer? repeatTimer;

    static IconButton()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(IconButton));
    }

    /// <summary>Initializes a new instance of the <see cref="IconButton"/> class.</summary>
    public IconButton()
    {
        Unloaded += (_, _) => StopTimers();
        Update();
    }

    /// <summary>
    /// Gets a value indicating whether the button is busy now: <see cref="IsBusy"/>, or its command is running.
    /// </summary>
    public bool IsActualBusy
        => (bool)GetValue(IsActualBusyProperty);

    /// <summary>Gets a value indicating whether the button waits for the confirming click.</summary>
    public bool IsConfirming
        => (bool)GetValue(IsConfirmingProperty);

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
        else if (e.Property == CommandProperty)
        {
            if (e.OldValue is ICommand oldCommand)
            {
                CanExecuteChangedEventManager.RemoveHandler(oldCommand, OnCommandCanExecuteChanged);

                if (oldCommand is INotifyPropertyChanged oldNotifier)
                {
                    PropertyChangedEventManager.RemoveHandler(oldNotifier, OnCommandPropertyChanged, "IsExecuting");
                }
            }

            if (e.NewValue is ICommand newCommand)
            {
                CanExecuteChangedEventManager.AddHandler(newCommand, OnCommandCanExecuteChanged);

                if (newCommand is INotifyPropertyChanged newNotifier)
                {
                    PropertyChangedEventManager.AddHandler(newNotifier, OnCommandPropertyChanged, "IsExecuting");
                }
            }

            UpdateBusy();
        }
    }

    /// <inheritdoc />
    protected override void OnClick()
    {
        if (IsActualBusy)
        {
            return;
        }

        if (ConfirmClick && !IsConfirming)
        {
            StartConfirming();
            return;
        }

        StopConfirming();
        base.OnClick();
    }

    /// <inheritdoc />
    protected override void OnIsPressedChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnIsPressedChanged(e);

        if (IsPressed && IsRepeating)
        {
            repeatTimer ??= CreateTimer(OnRepeatTick);
            repeatTimer.Interval = TimeSpan.FromMilliseconds(System.Math.Max(1, RepeatDelay));
            repeatTimer.Start();
        }
        else
        {
            repeatTimer?.Stop();
        }
    }

    private static void OnAppearanceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((IconButton)d).Update();

    private static void OnBusyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((IconButton)d).UpdateBusy();

    private static void OnConfirmClickChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (!(bool)e.NewValue)
        {
            ((IconButton)d).StopConfirming();
        }
    }

    private static void OnIsRepeatingChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var button = (IconButton)d;
        button.SetCurrentValue(ClickModeProperty, (bool)e.NewValue ? ClickMode.Press : ClickMode.Release);

        if (!(bool)e.NewValue)
        {
            button.repeatTimer?.Stop();
        }
    }

    private DispatcherTimer CreateTimer(EventHandler tick)
    {
        var timer = new DispatcherTimer(DispatcherPriority.Input, Dispatcher);
        timer.Tick += tick;
        return timer;
    }

    private void OnRepeatTick(
        object? sender,
        EventArgs e)
    {
        if (!IsPressed || !IsRepeating)
        {
            repeatTimer?.Stop();
            return;
        }

        repeatTimer!.Interval = TimeSpan.FromMilliseconds(System.Math.Max(1, RepeatInterval));
        OnClick();
    }

    private void StartConfirming()
    {
        confirmTimer ??= CreateTimer((_, _) => StopConfirming());
        confirmTimer.Interval = TimeSpan.FromMilliseconds(System.Math.Max(1, ConfirmTimeout));
        confirmTimer.Start();
        SetValue(IsConfirmingPropertyKey, BooleanBoxes.TrueBox);
    }

    private void StopConfirming()
    {
        confirmTimer?.Stop();

        if (IsConfirming)
        {
            SetValue(IsConfirmingPropertyKey, BooleanBoxes.FalseBox);
        }
    }

    private void StopTimers()
    {
        repeatTimer?.Stop();
        StopConfirming();
    }

    private void OnCommandPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
        => OnCommandCanExecuteChanged(sender, e);

    private void OnCommandCanExecuteChanged(
        object? sender,
        EventArgs e)
    {
        if (Dispatcher.CheckAccess())
        {
            UpdateBusy();
        }
        else
        {
            _ = Dispatcher.BeginInvoke(UpdateBusy);
        }
    }

    private void UpdateBusy()
        => SetValue(IsActualBusyPropertyKey, IsBusy || CommandExecution.IsExecuting(Command) ? BooleanBoxes.TrueBox : BooleanBoxes.FalseBox);

    private void Update()
    {
        var builtIn = IconButtonKinds.For(Kind);
        var actualLabel = IsConfirming
            ? ConfirmLabel ?? Atc.Wpf.Controls.Resources.IconLabels.ActionClickAgainToConfirm
            : Label ?? builtIn?.Label ?? string.Empty;
        var brush = IsConfirming
            ? IconBrushes.Bad
            : ColorMode == IconColorMode.Colored
                ? IconBrush ?? (Icon is null ? builtIn?.Brush : null) ?? Foreground
                : Foreground;

        SetValue(ActualIconPropertyKey, Icon ?? builtIn?.Icon);
        SetValue(ActualLabelPropertyKey, actualLabel);
        SetValue(ActualIconBrushPropertyKey, brush);
        SetValue(IsActualIconDirectionalPropertyKey, Icon is null ? builtIn?.IsDirectional == true : IsIconDirectional);
        UpdateToolTipAndName(actualLabel);
    }

    /// <summary>
    /// The label is the tooltip (so an icon that isn't understood can be read) and the screen readers' name; a tooltip
    /// or name set by the consumer is left alone.
    /// </summary>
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