// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
[UseDependencyPropertyTemplate(typeof(DevicePickerMembers))]
public partial class SerialPortPicker : IDevicePickerHost<SerialPortInfo>
{
    /// <summary>
    /// Occurs when the selected serial port changes.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<SerialPortInfo?>))]
    private static readonly RoutedEvent valueChanged;

    /// <summary>
    /// Occurs when the selected serial port is disconnected.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<SerialPortInfo?>))]
    private static readonly RoutedEvent deviceLost;

    /// <summary>
    /// Occurs when a previously lost serial port reappears.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<SerialPortInfo?>))]
    private static readonly RoutedEvent deviceReconnected;

    /// <summary>
    /// Occurs when the state of any tracked serial port changes.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(EventHandler<DeviceStateChangedRoutedEventArgs>))]
    private static readonly RoutedEvent deviceStateChanged;

    private readonly ISerialPortService service;
    private readonly DevicePickerController<SerialPortInfo> controller;

    /// <summary>
    /// Counts the picks in the drop-down and the changes of <see cref="Value"/>: a pick whose probe answers after a
    /// later one is dropped.
    /// </summary>
    private int pickVersion;

    /// <summary>
    /// Gets or sets the selected serial port.
    /// </summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnValuePropertyChanged))]
    private SerialPortInfo? value;

    /// <summary>
    /// Gets or sets a value indicating whether a port the user picks in the drop-down is opened for a moment, before
    /// it becomes <see cref="Value"/>, to mark it "In use" when another application holds it. A value the application
    /// sets (binding, code, <c>SelectedDeviceId</c>, auto-select, rebinding) is never probed.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool detectInUseState;

    /// <summary>
    /// Gets or sets the template used to display each port; when <see langword="null"/> the default template is used.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemTemplateChanged))]
    private DataTemplate? itemTemplate;

    /// <summary>
    /// Gets the state message for the selected port (for example "In use" or "Disconnected"), or an empty string.
    /// </summary>
    [DependencyProperty(
        DefaultValue = "",
        PropertyChangedCallback = nameof(OnSelectedStateMessageChanged),
        SetterAccessModifier = PropertyAccessModifier.Private)]
    private string selectedStateMessage;

    /// <summary>
    /// Gets or sets a value indicating whether the selected port's state message is shown inline below the drop-down.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool showSelectedStateMessage;

    /// <summary>
    /// Initializes a new instance of the <see cref="SerialPortPicker"/> class.
    /// </summary>
    public SerialPortPicker()
        : this(new SerialPortService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SerialPortPicker"/> class on an existing service,
    /// e.g. to share one device watcher between several pickers or to supply a test double.
    /// The picker does not dispose the service.
    /// </summary>
    public SerialPortPicker(ISerialPortService service)
    {
        this.service = service ?? throw new ArgumentNullException(nameof(service));

        // Created before InitializeComponent: a style setter applied during initialization can already
        // raise property-changed callbacks that use the controller.
        controller = new DevicePickerController<SerialPortInfo>(
            this,
            service.Ports,
            service.StartWatching,
            service.StopWatching,
            service.RefreshAsync);

        InitializeComponent();

        Ports = service.Ports;
        ApplyResolvedItemTemplate();

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>
    /// Gets the serial ports known to the picker's service.
    /// </summary>
    public ObservableCollection<SerialPortInfo> Ports { get; }

    /// <summary>
    /// Gets the service that enumerates and watches the serial ports.
    /// </summary>
    public ISerialPortService Service => service;

    /// <summary>
    /// Gets or sets how long a port picked in the drop-down waits for the in-use probe (with
    /// <see cref="DetectInUseState"/>) before it is selected without its answer.
    /// </summary>
    internal TimeSpan InUseProbeTimeLimit { get; set; } = TimeSpan.FromSeconds(2);

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new SerialPortPickerAutomationPeer(this);

    private static void OnItemTemplateChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is SerialPortPicker picker)
        {
            picker.ApplyResolvedItemTemplate();
        }
    }

    partial void OnAutoRefreshOnDeviceChangeChanged(
        bool oldValue,
        bool newValue)
        => controller.AutoRefreshOnDeviceChangeChanged();

    partial void OnSelectedDeviceIdChanged(
        string? oldValue,
        string? newValue)
        => controller.SelectedDeviceIdChanged(newValue);

    private void ApplyResolvedItemTemplate()
        => ResolvedItemTemplate = ItemTemplate ?? (DataTemplate)Resources["DefaultItemTemplate"];

    private async void OnLoaded(
        object sender,
        RoutedEventArgs e)
        => await controller.LoadedAsync();

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
        => controller.Unloaded();

    private async void OnRefreshClick(
        object sender,
        RoutedEventArgs e)
        => await controller.RefreshAsync();

    /// <summary>
    /// Refreshes the list; used by the automation peer when a value set through UI Automation matches nothing.
    /// </summary>
    /// <returns>A task that completes when the list has been refreshed.</returns>
    internal Task RefreshListAsync()
        => controller.RefreshAsync();

    private static void OnValuePropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue)
        {
            return;
        }

        ((SerialPortPicker)d).OnValueChanged((SerialPortInfo?)e.OldValue, (SerialPortInfo?)e.NewValue);
    }

    private void OnValueChanged(
        SerialPortInfo? oldValue,
        SerialPortInfo? newValue)
    {
        // A value set by the application wins over a pick whose probe has not answered yet. It is never probed: the
        // application may hold the port itself, and an open it did not ask for can reset a board.
        pickVersion++;
        controller.ValueChanged(oldValue, newValue);
    }

    /// <summary>
    /// The drop-down's selection follows <see cref="Value"/> (a one-way binding); a selection the user makes there is
    /// handed to <see cref="Value"/> here, after the in-use probe when <see cref="DetectInUseState"/> is on.
    /// </summary>
    private void OnPartComboBoxSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.OriginalSource, PartComboBox))
        {
            // A selector inside an item template; not a pick.
            return;
        }

        var pick = ++pickVersion;
        var picked = PartComboBox.SelectedItem as SerialPortInfo;

        if (ReferenceEquals(picked, Value))
        {
            // The drop-down followed Value, or the user picked the selected port again.
            return;
        }

        if (picked is null)
        {
            var selected = Value;
            if (selected is not null &&
                e.RemovedItems.Contains(selected) &&
                !PartComboBox.Items.Contains(selected))
            {
                // The selected port left the list; Value follows, as it did before.
                SetCurrentValue(ValueProperty, null);
            }
            else
            {
                // A pick still being probed left the list, or Value is a port the list does not have: Value stays,
                // and the drop-down shows it again where it can.
                BindingOperations.GetBindingExpression(PartComboBox, System.Windows.Controls.Primitives.Selector.SelectedItemProperty)?.UpdateTarget();
            }

            return;
        }

        if (!DetectInUseState)
        {
            SetCurrentValue(ValueProperty, picked);
            return;
        }

        _ = SelectAfterProbeAsync(picked, pick);
    }

    /// <summary>
    /// Probes a port the user picked, off the UI thread, and then selects it: marked "In use" before
    /// <see cref="ValueChanged"/> when another application holds it. The probe opens the port once; a probe that
    /// fails or takes longer than <see cref="InUseProbeTimeLimit"/> selects the port without a mark, and its late
    /// answer is dropped (the port may by then be open in this application). A later pick, or a value set meanwhile,
    /// wins.
    /// </summary>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Probing is best-effort and must not crash the picker.")]
    private async Task SelectAfterProbeAsync(
        SerialPortInfo port,
        int pick)
    {
        bool? inUse = null;
        var probe = Task.Run(() => service.ProbeInUseAsync(port));

        try
        {
            inUse = await probe.WaitAsync(InUseProbeTimeLimit);
        }
        catch (TimeoutException)
        {
            // Its answer comes too late to use; a failure then is read, so it is not reported as unobserved.
            _ = probe.ContinueWith(
                static task => _ = task.Exception,
                CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
            Debug.WriteLine($"SerialPortPicker probe of {port.PortName} took longer than {InUseProbeTimeLimit}; selected without it.");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"SerialPortPicker probe failed for {port.PortName}: {ex.Message}");
        }

        if (pick != pickVersion)
        {
            return;
        }

        if (inUse == true && port.State is not DeviceState.Disconnected)
        {
            port.State = DeviceState.InUse;
        }
        else if (inUse == false && port.State is DeviceState.InUse)
        {
            // The application that held the port has closed it since the last probe.
            port.State = DeviceState.Available;
        }

        SetCurrentValue(ValueProperty, port);
    }

    private static void OnSelectedStateMessageChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is SerialPortPicker picker)
        {
            picker.HasSelectedStateMessage = !string.IsNullOrEmpty((string?)e.NewValue);
        }
    }

    void IDevicePickerHost<SerialPortInfo>.SetSelectedStateMessage(
        string message)
        => SelectedStateMessage = message;

    void IDevicePickerHost<SerialPortInfo>.SetSelectedDeviceId(string? deviceId)
        => SetCurrentValue(SelectedDeviceIdProperty, deviceId);

    void IDevicePickerHost<SerialPortInfo>.RaiseValueChanged(
        SerialPortInfo? oldValue,
        SerialPortInfo? newValue)
        => RaiseEvent(new RoutedPropertyChangedEventArgs<SerialPortInfo?>(oldValue, newValue, ValueChangedEvent));

    void IDevicePickerHost<SerialPortInfo>.RaiseDeviceLost(
        SerialPortInfo device)
        => RaiseEvent(new RoutedPropertyChangedEventArgs<SerialPortInfo?>(device, device, DeviceLostEvent));

    void IDevicePickerHost<SerialPortInfo>.RaiseDeviceReconnected(
        SerialPortInfo device)
        => RaiseEvent(new RoutedPropertyChangedEventArgs<SerialPortInfo?>(oldValue: null, device, DeviceReconnectedEvent));

    void IDevicePickerHost<SerialPortInfo>.RaiseDeviceStateChanged(
        string deviceId,
        DeviceState oldState,
        DeviceState newState)
        => RaiseEvent(new DeviceStateChangedRoutedEventArgs(DeviceStateChangedEvent, deviceId, oldState, newState));

    void IDevicePickerHost<SerialPortInfo>.RaiseDeviceError(
        Exception exception,
        DevicePickerOperation operation)
        => RaiseEvent(new DeviceErrorRoutedEventArgs(DeviceErrorEvent, exception, operation));
}