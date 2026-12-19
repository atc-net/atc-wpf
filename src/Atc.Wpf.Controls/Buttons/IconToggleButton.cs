namespace Atc.Wpf.Controls.Buttons;

/// <summary>
/// A toggle button that shows its state as an icon – a lock closed or open, an eye open or closed, a pin, a star, … or
/// an icon pair of the application's own (<see cref="Preset"/>) – with or without a label beside it. Its value is a
/// plain true or false (<see cref="IsOn"/>; never a third state). The default labels are translated; labels given by
/// the consumer win. In colour mode each state has a colour of its own; in black and white the icon takes the
/// foreground. The label is also the tooltip (so an icon that isn't understood can be read) and the name screen readers
/// say, so an icon-only toggle in a compact panel still says what it does.
/// </summary>
[DefaultStyleKey]
public partial class IconToggleButton : ToggleButton
{
    private static readonly DependencyPropertyKey ActualIconPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualIcon),
        typeof(Geometry),
        typeof(IconToggleButton),
        new FrameworkPropertyMetadata(defaultValue: null));

    private static readonly DependencyPropertyKey ActualLabelPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualLabel),
        typeof(string),
        typeof(IconToggleButton),
        new FrameworkPropertyMetadata(string.Empty));

    private static readonly DependencyPropertyKey ActualIconBrushPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualIconBrush),
        typeof(Brush),
        typeof(IconToggleButton),
        new FrameworkPropertyMetadata(defaultValue: null));

    private static readonly DependencyPropertyKey ActualIconFillPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(ActualIconFill),
        typeof(Brush),
        typeof(IconToggleButton),
        new FrameworkPropertyMetadata(defaultValue: null));

    private static readonly DependencyPropertyKey IsActualIconDirectionalPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(IsActualIconDirectional),
        typeof(bool),
        typeof(IconToggleButton),
        new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

    private static readonly DependencyPropertyKey IsActualBusyPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(IsActualBusy),
        typeof(bool),
        typeof(IconToggleButton),
        new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

    private static readonly DependencyPropertyKey IsConfirmingPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(IsConfirming),
        typeof(bool),
        typeof(IconToggleButton),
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

    /// <summary>Identifies the <see cref="ActualIconFill"/> property.</summary>
    public static readonly DependencyProperty ActualIconFillProperty = ActualIconFillPropertyKey.DependencyProperty;

    /// <summary>Identifies the <see cref="IsActualIconDirectional"/> property.</summary>
    public static readonly DependencyProperty IsActualIconDirectionalProperty = IsActualIconDirectionalPropertyKey.DependencyProperty;

    /// <summary>Whether the toggle is on (true) or off (false); binds both ways by default.</summary>
    [DependencyProperty(
        DefaultValue = false,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnIsOnChanged))]
    private bool isOn;

    /// <summary>Which built-in icon pair (and default labels) is shown, unless <see cref="Preset"/> is set.</summary>
    [DependencyProperty(
        DefaultValue = IconToggleKind.Visibility,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private IconToggleKind kind;

    /// <summary>An icon pair of the application's own; when set, it is used instead of <see cref="Kind"/>.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private IconTogglePreset? preset;

    /// <summary>How the icon is coloured.</summary>
    [DependencyProperty(
        DefaultValue = IconColorMode.Monochrome,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private IconColorMode colorMode;

    /// <summary>Whether the label is shown beside the icon.</summary>
    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private bool showLabel;

    /// <summary>Whether the label is the tooltip (unless the consumer sets a tooltip of its own).</summary>
    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private bool showToolTip;

    /// <summary>
    /// Whether the button gets an accent background and frame while on, for toggles whose icon is the same on and
    /// off (bold, italic, a regex switch); toggles whose icon shows the state don't need it.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool highlightWhenOn;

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
    /// Whether the toggle is busy: a spinner replaces the icon and clicks are ignored. The toggle is also busy while
    /// its command runs, when the command tells it (the toolkit's async commands do).
    /// </summary>
    [DependencyProperty(
        DefaultValue = false,
        PropertyChangedCallback = nameof(OnBusyChanged))]
    private bool isBusy;

    /// <summary>
    /// Which change must be confirmed: the first click turns the label red with "Click again to confirm" (see
    /// <see cref="ConfirmLabel"/>), and only a second click within <see cref="ConfirmTimeout"/> toggles.
    /// </summary>
    [DependencyProperty(
        DefaultValue = IconToggleConfirm.Never,
        PropertyChangedCallback = nameof(OnConfirmWhenChanged))]
    private IconToggleConfirm confirmWhen;

    /// <summary>How long, in milliseconds, the toggle waits for the confirming click.</summary>
    [DependencyProperty(DefaultValue = 3000)]
    private int confirmTimeout;

    /// <summary>A label of the application's own while waiting for the confirming click; wins over the translated one.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private string? confirmLabel;

    /// <summary>
    /// A group of toggles of which only one is on, like radio buttons (e.g. the tools of a palette, or left, centre
    /// and right alignment): turning one on turns the others in the same window off, and clicking the one that is on
    /// leaves it on. Toggles with no group name are independent.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnGroupNameChanged))]
    private string? groupName;

    /// <summary>The icon when on (24 × 24, stroked); wins over the preset's.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private Geometry? checkedIcon;

    /// <summary>The icon when off; wins over the preset's.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private Geometry? uncheckedIcon;

    /// <summary>The label when on; wins over the preset's translated label.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private string? checkedLabel;

    /// <summary>The label when off; wins over the preset's translated label.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private string? uncheckedLabel;

    /// <summary>The icon's colour when on, in colour mode; wins over the preset's.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private Brush? checkedBrush;

    /// <summary>The icon's colour when off, in colour mode; wins over the preset's.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnAppearanceChanged))]
    private Brush? uncheckedBrush;

    /// <summary>
    /// The tooltip and automation name this control set itself (so ones set by the consumer are left alone).
    /// </summary>
    private string? ownToolTip;
    private string? ownAutomationName;
    private bool isSyncing;
    private DispatcherTimer? confirmTimer;

    static IconToggleButton()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(IconToggleButton));
    }

    /// <summary>Initializes a new instance of the <see cref="IconToggleButton"/> class, off.</summary>
    public IconToggleButton()
    {
        SetCurrentValue(IsCheckedProperty, false);
        Unloaded += (_, _) => StopConfirming();
        Update();
    }

    /// <summary>
    /// Gets a value indicating whether the toggle is busy now: <see cref="IsBusy"/>, or its command is running.
    /// </summary>
    public bool IsActualBusy
        => (bool)GetValue(IsActualBusyProperty);

    /// <summary>Gets a value indicating whether the toggle waits for the confirming click.</summary>
    public bool IsConfirming
        => (bool)GetValue(IsConfirmingProperty);

    /// <summary>Gets the icon shown now.</summary>
    public Geometry? ActualIcon
        => (Geometry?)GetValue(ActualIconProperty);

    /// <summary>Gets the label for the state now (shown, the tooltip and the automation name).</summary>
    public string ActualLabel
        => (string)GetValue(ActualLabelProperty);

    /// <summary>Gets the icon's colour now.</summary>
    public Brush? ActualIconBrush
        => (Brush?)GetValue(ActualIconBrushProperty);

    /// <summary>Gets the icon's fill now: its colour for a filled icon (a favorite's star), else null.</summary>
    public Brush? ActualIconFill
        => (Brush?)GetValue(ActualIconFillProperty);

    /// <summary>
    /// Gets a value indicating whether the icon shown points in a direction (the pair's
    /// <see cref="IconTogglePreset.IsDirectional"/>), so it is mirrored right to left; other icons are not.
    /// </summary>
    public bool IsActualIconDirectional
        => (bool)GetValue(IsActualIconDirectionalProperty);

    /// <inheritdoc />
    protected override void OnPropertyChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property == IsCheckedProperty)
        {
            SyncFromIsChecked();
        }
        else if (e.Property == IsThreeStateProperty && IsThreeState)
        {
            // Two states only.
            SetCurrentValue(IsThreeStateProperty, false);
        }
        else if (e.Property == ForegroundProperty)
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
    protected override void OnToggle()
    {
        if (IsActualBusy)
        {
            return;
        }

        var turningOn = !IsOn;
        if (!turningOn && !string.IsNullOrEmpty(GroupName))
        {
            // One of a group stays on, as a radio button does.
            return;
        }

        var mustConfirm = ConfirmWhen switch
        {
            IconToggleConfirm.Always => true,
            IconToggleConfirm.TurningOn => turningOn,
            IconToggleConfirm.TurningOff => !turningOn,
            _ => false,
        };

        if (mustConfirm && !IsConfirming)
        {
            StartConfirming();
            return;
        }

        StopConfirming();
        base.OnToggle();
    }

    private static void OnBusyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((IconToggleButton)d).UpdateBusy();

    private static void OnConfirmWhenChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if ((IconToggleConfirm)e.NewValue == IconToggleConfirm.Never)
        {
            ((IconToggleButton)d).StopConfirming();
        }
    }

    private static void OnGroupNameChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((IconToggleButton)d).TurnOffOthersInGroup();

    private static void OnAppearanceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((IconToggleButton)d).Update();

    private static void OnIsOnChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var toggle = (IconToggleButton)d;
        if (!toggle.isSyncing)
        {
            toggle.isSyncing = true;
            toggle.SetCurrentValue(IsCheckedProperty, (bool)e.NewValue);
            toggle.isSyncing = false;
        }

        if ((bool)e.NewValue)
        {
            toggle.TurnOffOthersInGroup();
        }

        toggle.Update();
    }

    private static DependencyObject FindRoot(DependencyObject element)
    {
        var current = element;

        while (true)
        {
            var parent = current is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(current) ?? LogicalTreeHelper.GetParent(current)
                : LogicalTreeHelper.GetParent(current);
            if (parent is null)
            {
                return current;
            }

            current = parent;
        }
    }

    private static IEnumerable<IconToggleButton> FindToggles(
        DependencyObject root)
    {
        var pending = new Stack<DependencyObject>();
        pending.Push(root);

        while (pending.Count > 0)
        {
            var current = pending.Pop();
            if (current is IconToggleButton toggle)
            {
                yield return toggle;
            }

            if (current is Visual or System.Windows.Media.Media3D.Visual3D)
            {
                for (var i = VisualTreeHelper.GetChildrenCount(current) - 1; i >= 0; i--)
                {
                    pending.Push(VisualTreeHelper.GetChild(current, i));
                }
            }
        }
    }

    /// <summary>
    /// Turning one of a group on turns the others in the same window (or other root) off.
    /// </summary>
    private void TurnOffOthersInGroup()
    {
        if (!IsOn || string.IsNullOrEmpty(GroupName))
        {
            return;
        }

        foreach (var other in FindToggles(FindRoot(this)))
        {
            if (!ReferenceEquals(other, this) && other.IsOn &&
                string.Equals(other.GroupName, GroupName, StringComparison.Ordinal))
            {
                other.SetCurrentValue(IsOnProperty, false);
            }
        }
    }

    private void StartConfirming()
    {
        if (confirmTimer is null)
        {
            confirmTimer = new DispatcherTimer(DispatcherPriority.Input, Dispatcher);
            confirmTimer.Tick += (_, _) => StopConfirming();
        }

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

    /// <summary>
    /// IsChecked (a click, the automation toggle, or a consumer) drives IsOn; null counts as off.
    /// </summary>
    private void SyncFromIsChecked()
    {
        if (isSyncing)
        {
            return;
        }

        isSyncing = true;

        if (IsChecked is null)
        {
            SetCurrentValue(IsCheckedProperty, false);
        }

        SetCurrentValue(IsOnProperty, IsChecked == true);
        isSyncing = false;

        // A binding whose source refuses the change puts IsOn back while it is being set; follow it.
        if (IsChecked != IsOn)
        {
            SetCurrentValue(IsCheckedProperty, IsOn);
        }

        Update();
    }

    private void Update()
    {
        var on = IsOn;
        var pair = Preset ?? IconTogglePresets.For(Kind);
        var icon = on ? CheckedIcon ?? pair?.OnIcon : UncheckedIcon ?? pair?.OffIcon;
        var label = IsConfirming
            ? ConfirmLabel ?? Atc.Wpf.Controls.Resources.IconLabels.ActionClickAgainToConfirm
            : (on ? CheckedLabel ?? pair?.OnLabel : UncheckedLabel ?? pair?.OffLabel) ?? string.Empty;
        var brush = IsConfirming
            ? IconBrushes.Bad
            : ColorMode == IconColorMode.Colored
                ? (on ? CheckedBrush ?? pair?.OnBrush : UncheckedBrush ?? pair?.OffBrush) ?? Foreground
                : Foreground;
        var isFilled = pair is not null &&
                       (on ? CheckedIcon is null && pair.IsOnIconFilled : UncheckedIcon is null && pair.IsOffIconFilled);

        SetValue(ActualIconPropertyKey, icon);
        SetValue(ActualLabelPropertyKey, label);
        SetValue(ActualIconBrushPropertyKey, brush);
        SetValue(ActualIconFillPropertyKey, isFilled ? brush : null);
        SetValue(IsActualIconDirectionalPropertyKey, pair?.IsDirectional == true);
        UpdateToolTipAndName(label);
    }

    /// <summary>
    /// The label is the tooltip (so an icon that isn't understood can be read) and the screen readers' name; a tooltip
    /// or name set by the consumer is left alone.
    /// </summary>
    private void UpdateToolTipAndName(string label)
    {
        var text = ShowToolTip && label.Length > 0 ? label : null;

        if (ToolTip is null || ReferenceEquals(ToolTip, ownToolTip))
        {
            ownToolTip = text;
            SetCurrentValue(ToolTipProperty, text);
        }

        var name = AutomationProperties.GetName(this);
        if (string.IsNullOrEmpty(name) || string.Equals(name, ownAutomationName, StringComparison.Ordinal))
        {
            ownAutomationName = label;
            SetCurrentValue(AutomationProperties.NameProperty, label);
        }
    }
}