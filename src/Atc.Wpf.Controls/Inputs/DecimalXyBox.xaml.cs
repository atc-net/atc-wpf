// ReSharper disable InconsistentNaming
namespace Atc.Wpf.Controls.Inputs;

public partial class DecimalXyBox
{
    /// <summary>Occurs when the value in the X input box changes.</summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<decimal>))]
    private static readonly RoutedEvent valueXChanged;

    /// <summary>Occurs when the value in the Y input box changes.</summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<decimal>))]
    private static readonly RoutedEvent valueYChanged;

    [DependencyProperty(DefaultValue = false)]
    private bool hideUpDownButtons;

    [DependencyProperty(
        DefaultValue = 2,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)]
    private int decimalPlaces;

    [DependencyProperty(
        DefaultValue = PropertyDefaultValueConstants.MinValue,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private decimal minimum;

    [DependencyProperty(
        DefaultValue = PropertyDefaultValueConstants.MaxValue,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private decimal maximum;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private string prefixTextX;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private string prefixTextY;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal)]
    private string suffixText;

    [DependencyProperty(
        DefaultValue = 0,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private decimal valueX;

    [DependencyProperty(
        DefaultValue = 0,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private decimal valueY;

    /// <summary>Occurs when an edit of <see cref="ValueX"/> ends: focus leaves the input box after the value changed. Carries the control identifier and the value from before and after the edit.</summary>
    public event EventHandler<ValueChangedEventArgs<decimal?>>? ValueXLostFocus;

    /// <summary>Occurs when an edit of <see cref="ValueY"/> ends: focus leaves the input box after the value changed. Carries the control identifier and the value from before and after the edit.</summary>
    public event EventHandler<ValueChangedEventArgs<decimal?>>? ValueYLostFocus;

    static DecimalXyBox()
    {
        // After a box's clear button has run (the box handles the command), pass the cleared value on at once: a
        // click commits, only typed text waits for the focus to leave.
        EventManager.RegisterClassHandler(
            typeof(DecimalXyBox),
            CommandManager.ExecutedEvent,
            new ExecutedRoutedEventHandler(OnCommandExecuted),
            handledEventsToo: true);
    }

    /// <summary>Initializes a new instance of the <see cref="DecimalXyBox"/> class.</summary>
    public DecimalXyBox()
    {
        InitializeComponent();

        _ = new LostFocusValueTracker<decimal>(
            this,
            () => ValueX,
            (oldValue, newValue) => ValueXLostFocus?.Invoke(
                this,
                new ValueChangedEventArgs<decimal?>(ControlHelper.GetIdentifier(this), oldValue, newValue)));

        _ = new LostFocusValueTracker<decimal>(
            this,
            () => ValueY,
            (oldValue, newValue) => ValueYLostFocus?.Invoke(
                this,
                new ValueChangedEventArgs<decimal?>(ControlHelper.GetIdentifier(this), oldValue, newValue)));
    }

    private void OnValueXChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double?> e)
    {
        if (e.OldValue is null || e.NewValue is null)
        {
            return;
        }

        RaiseEvent(
            new RoutedPropertyChangedEventArgs<decimal>(
                (decimal)e.OldValue,
                (decimal)e.NewValue,
                ValueXChangedEvent));
    }

    private void OnValueYChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double?> e)
    {
        if (e.OldValue is null || e.NewValue is null)
        {
            return;
        }

        RaiseEvent(
            new RoutedPropertyChangedEventArgs<decimal>(
                (decimal)e.OldValue,
                (decimal)e.NewValue,
                ValueYChangedEvent));
    }

    private static void OnCommandExecuted(
        object sender,
        ExecutedRoutedEventArgs e)
    {
        if (e.Command != AtcAppsCommands.ClearControlCommand || sender is not DecimalXyBox box)
        {
            return;
        }

        box.GetBindingExpression(ValueXProperty)?.UpdateSource();
        box.GetBindingExpression(ValueYProperty)?.UpdateSource();
    }
}