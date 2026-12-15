namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// A container control that guides users through multi-step processes with
/// numbered step indicators, completion states, connecting lines, and programmatic navigation.
/// </summary>
[ContentProperty(nameof(Items))]
[DefaultStyleKey]
public sealed partial class Stepper : Control
{
    private readonly List<StepperStepPresenter> stepPresenters = [];

    [TemplatePartField("PART_ItemsHost")]
    private Panel? itemsHost;

    /// <summary>
    /// The orientation of the stepper (Horizontal or Vertical).
    /// </summary>
    [DependencyProperty(
        DefaultValue = Orientation.Horizontal,
        PropertyChangedCallback = nameof(OnOrientationChanged))]
    private Orientation orientation;

    /// <summary>
    /// The zero-based index of the currently active step. Binds two-way by default, so a step chosen by the user
    /// reaches the bound source.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 0,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnActiveStepIndexChanged))]
    private int activeStepIndex;

    /// <summary>
    /// The diameter of the step indicator circle.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 32d,
        PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private double indicatorSize;

    /// <summary>
    /// The brush used for the active step indicator.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private Brush? activeBrush;

    /// <summary>
    /// The brush used for completed step indicators.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private Brush? completedBrush;

    /// <summary>
    /// The brush used for pending step indicators.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private Brush? pendingBrush;

    /// <summary>
    /// The brush used for error step indicators.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private Brush? errorBrush;

    /// <summary>
    /// The brush used for connector lines between steps.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private Brush? lineBrush;

    /// <summary>
    /// The brush used for connector lines between completed steps.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private Brush? completedLineBrush;

    /// <summary>
    /// The thickness of connector lines.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 2d,
        PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private double lineThickness;

    /// <summary>
    /// Additional spacing between steps.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 0d,
        PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private double stepSpacing;

    /// <summary>
    /// Whether the user can go to a step: by clicking its indicator, with the keyboard (the steps are then
    /// focusable) or through UI Automation.
    /// </summary>
    [DependencyProperty(
        DefaultValue = true,
        PropertyChangedCallback = nameof(OnIsClickableChanged))]
    private bool isClickable;

    /// <summary>
    /// Gets the collection of stepper items.
    /// </summary>
    public ObservableCollection<StepperItem> Items { get; } = [];

    /// <summary>
    /// Occurs after the active step has changed.
    /// </summary>
    public event EventHandler<StepperStepChangedEventArgs>? StepChanged;

    /// <summary>
    /// Occurs before the active step changes. Can be canceled.
    /// </summary>
    public event EventHandler<StepperStepChangingEventArgs>? StepChanging;

    static Stepper()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(Stepper));
    }

    /// <summary>Initializes a new instance of the <see cref="Stepper"/> class.</summary>
    public Stepper()
    {
        Items.CollectionChanged += OnItemsCollectionChanged;
        Loaded += OnLoaded;

        CommandBindings.Add(new CommandBinding(
            StepperCommands.StepClickedCommand,
            OnStepClickedExecuted,
            OnStepClickedCanExecute));
    }

    /// <summary>
    /// Navigates to the previous step.
    /// </summary>
    public void Previous()
    {
        GoToStep(ActiveStepIndex - 1);
    }

    /// <summary>
    /// Navigates to the next step.
    /// </summary>
    public void Next()
    {
        GoToStep(ActiveStepIndex + 1);
    }

    /// <summary>
    /// Navigates to a specific step by index.
    /// </summary>
    /// <param name="index">The zero-based step index to navigate to.</param>
    public void GoToStep(int index)
    {
        if (index < 0 || index >= Items.Count || index == ActiveStepIndex)
        {
            return;
        }

        var changingArgs = new StepperStepChangingEventArgs(ActiveStepIndex, index);
        StepChanging?.Invoke(this, changingArgs);

        if (changingArgs.Cancel)
        {
            return;
        }

        var oldIndex = ActiveStepIndex;

        // SetCurrentValue keeps a binding on ActiveStepIndex in place (a two-way binding also gets the new index).
        SetCurrentValue(ActiveStepIndexProperty, index);
        StepChanged?.Invoke(this, new StepperStepChangedEventArgs(oldIndex, index));
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        ResolveTemplateParts();
        RebuildVisualTree();
    }

    /// <summary>
    /// Gets the element that shows the step at the index, or <see langword="null"/> when there is none.
    /// </summary>
    internal StepperStepPresenter? GetStepPresenter(int index)
        => index >= 0 && index < stepPresenters.Count
            ? stepPresenters[index]
            : null;

    /// <summary>
    /// Gets "Step 2 of 4", in the UI culture.
    /// </summary>
    internal string GetStepPositionText(int index)
        => string.Format(
            CultureInfo.CurrentCulture,
            Atc.Wpf.Controls.Resources.Miscellaneous.StepOf2,
            index + 1,
            Items.Count);

    /// <summary>
    /// Gets what a screen reader announces when the step at the index becomes active: "Step 2 of 4: Profile".
    /// </summary>
    internal string GetStepAnnouncement(int index)
    {
        var title = index >= 0 && index < Items.Count
            ? Items[index].Title
            : null;

        return string.IsNullOrEmpty(title)
            ? GetStepPositionText(index)
            : string.Format(
                CultureInfo.CurrentCulture,
                Atc.Wpf.Controls.Resources.Miscellaneous.StepOfTitle3,
                index + 1,
                Items.Count,
                title);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new StepperAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnKeyDown(e);

        // Only keys pressed on a step itself: a vertical step can hold content (a text box, a button) whose keys
        // are its own.
        if (e.Handled ||
            !IsClickable ||
            e.OriginalSource is not StepperStepPresenter step ||
            !ReferenceEquals(step.Owner, this))
        {
            return;
        }

        var index = step.Item.StepIndex;
        var key = FlowDirectionKeyHelper.ToLayoutKey(e.Key, FlowDirection);

        if (key is Key.Enter or Key.Space)
        {
            GoToStep(index);
            e.Handled = true;
            return;
        }

        int? target = (Orientation, key) switch
        {
            (Orientation.Horizontal, Key.Left) or (Orientation.Vertical, Key.Up) => index - 1,
            (Orientation.Horizontal, Key.Right) or (Orientation.Vertical, Key.Down) => index + 1,
            (_, Key.Home) => 0,
            (_, Key.End) => Items.Count - 1,
            _ => null,
        };

        if (target is null)
        {
            return;
        }

        // The arrows move the focus; Enter or Space goes to the focused step (StepChanging can still cancel).
        GetStepPresenter(System.Math.Clamp(target.Value, 0, Items.Count - 1))?.Focus();
        e.Handled = true;
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        RebuildVisualTree();
    }

    private void OnItemsCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        UpdateItemMetadata();
        RebuildVisualTree();
    }

    /// <summary>
    /// A new orientation selects another step template, so the steps are built again.
    /// </summary>
    private static void OnOrientationChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is Stepper stepper)
        {
            stepper.RebuildVisualTree();
        }
    }

    /// <summary>
    /// The step templates bind to the values pushed to the items, so the steps are updated in place.
    /// </summary>
    private static void OnLayoutPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is Stepper stepper)
        {
            stepper.UpdateItemAppearance();
        }
    }

    private static void OnIsClickableChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is Stepper stepper)
        {
            stepper.UpdateItemAppearance();
            stepper.UpdateStepFocusability();
        }
    }

    /// <summary>
    /// Updated in place, not built again: a step that has the keyboard focus keeps it.
    /// </summary>
    private static void OnActiveStepIndexChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not Stepper stepper)
        {
            return;
        }

        stepper.UpdateItemStatuses();
        stepper.UpdateItemAppearance();
        stepper.UpdateStepFocusability();
        stepper.RaiseActiveStepChangedAutomationEvents((int)e.OldValue, (int)e.NewValue);
    }

    private void UpdateItemMetadata()
    {
        for (var i = 0; i < Items.Count; i++)
        {
            Items[i].StepIndex = i;
            Items[i].IsLast = i == Items.Count - 1;
        }
    }

    private void UpdateItemStatuses()
    {
        for (var i = 0; i < Items.Count; i++)
        {
            var item = Items[i];

            // Preserve Error status — do not override it
            if (item.Status == StepperStepStatus.Error)
            {
                continue;
            }

            if (i < ActiveStepIndex)
            {
                item.Status = StepperStepStatus.Completed;
            }
            else if (i == ActiveStepIndex)
            {
                item.Status = StepperStepStatus.Active;
            }
            else
            {
                item.Status = StepperStepStatus.Pending;
            }
        }
    }

    private void UpdateItemAppearance()
    {
        for (var i = 0; i < Items.Count; i++)
        {
            var item = Items[i];

            // Indicator text (skip items with custom icon content)
            if (item.IconContent is null && item.IconTemplate is null)
            {
                item.IndicatorText = item.Status switch
                {
                    StepperStepStatus.Completed => "\u2713",
                    StepperStepStatus.Error => "!",
                    _ => (item.StepIndex + 1).ToString(CultureInfo.InvariantCulture),
                };
            }

            // Push resolved brushes based on status
            item.IndicatorBrush = GetIndicatorBrush(item);
            item.ConnectorBrush = item.Status == StepperStepStatus.Completed
                ? (CompletedLineBrush ?? ActiveBrush)
                : LineBrush;

            // Push layout properties
            item.ResolvedIndicatorSize = IndicatorSize;
            item.ResolvedLineThickness = LineThickness;
            item.ResolvedIsClickable = IsClickable;

            // Compute connector margin: base gap (4px) plus half the step spacing on each side
            var halfSpacing = StepSpacing / 2;
            item.ConnectorMargin = Orientation == Orientation.Horizontal
                ? new Thickness(4 + halfSpacing, 0, 4 + halfSpacing, 0)
                : new Thickness(0, 4 + halfSpacing, 0, 4 + halfSpacing);
        }
    }

    private Brush? GetIndicatorBrush(StepperItem item)
        => item.Status switch
        {
            StepperStepStatus.Active => ActiveBrush,
            StepperStepStatus.Completed => CompletedBrush,
            StepperStepStatus.Error => ErrorBrush,
            _ => PendingBrush,
        };

    private void RebuildVisualTree()
    {
        if (itemsHost is null)
        {
            return;
        }

        var focusedIndex = stepPresenters.FindIndex(x => x.IsKeyboardFocused);

        itemsHost.Children.Clear();
        stepPresenters.Clear();

        if (Items.Count == 0)
        {
            return;
        }

        UpdateItemMetadata();
        UpdateItemStatuses();
        UpdateItemAppearance();

        var templateKey = Orientation == Orientation.Horizontal
            ? "AtcApps.DataTemplate.StepperItemContainer.Horizontal"
            : "AtcApps.DataTemplate.StepperItemContainer.Vertical";

        var template = TryFindResource(templateKey) as DataTemplate;

        foreach (var item in Items)
        {
            var presenter = new StepperStepPresenter(this, item)
            {
                ContentTemplate = template,
            };

            stepPresenters.Add(presenter);
            itemsHost.Children.Add(presenter);
        }

        UpdateStepFocusability();

        if (focusedIndex >= 0)
        {
            GetStepPresenter(System.Math.Min(focusedIndex, stepPresenters.Count - 1))?.Focus();
        }
    }

    /// <summary>
    /// When the steps can be chosen, each is focusable and the active one is the stepper's single tab stop; the
    /// arrow keys move between the steps.
    /// </summary>
    private void UpdateStepFocusability()
    {
        var tabStopIndex = ActiveStepIndex >= 0 && ActiveStepIndex < stepPresenters.Count
            ? ActiveStepIndex
            : 0;

        for (var i = 0; i < stepPresenters.Count; i++)
        {
            stepPresenters[i].Focusable = IsClickable;
            KeyboardNavigation.SetIsTabStop(stepPresenters[i], IsClickable && i == tabStopIndex);
        }
    }

    private void RaiseActiveStepChangedAutomationEvents(
        int oldIndex,
        int newIndex)
    {
        // Only when a UI Automation client has asked for the stepper: no peers are created just to raise events.
        if (UIElementAutomationPeer.FromElement(this) is not { } stepperPeer)
        {
            return;
        }

        if (GetStepPresenter(oldIndex) is { } oldStep &&
            UIElementAutomationPeer.FromElement(oldStep) is { } oldPeer)
        {
            oldPeer.RaisePropertyChangedEvent(SelectionItemPatternIdentifiers.IsSelectedProperty, true, false);
        }

        if (GetStepPresenter(newIndex) is { } newStep &&
            UIElementAutomationPeer.CreatePeerForElement(newStep) is { } newPeer)
        {
            newPeer.RaisePropertyChangedEvent(SelectionItemPatternIdentifiers.IsSelectedProperty, false, true);
            newPeer.RaiseAutomationEvent(AutomationEvents.SelectionItemPatternOnElementSelected);
        }

        stepperPeer.RaiseNotificationEvent(
            AutomationNotificationKind.ActionCompleted,
            AutomationNotificationProcessing.MostRecent,
            GetStepAnnouncement(newIndex),
            "AtcStepperActiveStepChanged");
    }

    private void OnStepClickedExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
    {
        if (e.Parameter is StepperItem item)
        {
            GoToStep(item.StepIndex);
        }
    }

    private void OnStepClickedCanExecute(
        object sender,
        CanExecuteRoutedEventArgs e)
    {
        e.CanExecute = IsClickable;
    }
}