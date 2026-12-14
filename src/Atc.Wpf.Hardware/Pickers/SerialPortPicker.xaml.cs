// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
public partial class SerialPortPicker
{
    private readonly ISerialPortService service;

    /// <summary>
    /// Counts the picks in the drop-down and the changes of <see cref="Value"/>: a pick whose probe answers after a
    /// later one is dropped.
    /// </summary>
    private int pickVersion;

    /// <summary>
    /// Gets or sets a value indicating whether a port the user picks in the drop-down is opened for a moment, before
    /// it becomes <see cref="Value"/>, to mark it "In use" when another application holds it. A value the application
    /// sets (binding, code, <c>SelectedDeviceId</c>, auto-select, rebinding) is never probed.
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool detectInUseState;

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

        Attach(
            service.Ports,
            service.StartWatching,
            service.StopWatching,
            service.RefreshAsync);

        InitializeComponent();

        Ports = service.Ports;
        ApplyResolvedItemTemplate();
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

    private protected override void OnValueChanged(
        SerialPortInfo? oldValue,
        SerialPortInfo? newValue)
    {
        // A value set by the application wins over a pick whose probe has not answered yet. It is never probed: the
        // application may hold the port itself, and an open it did not ask for can reset a board.
        pickVersion++;
        Controller.ValueChanged(oldValue, newValue);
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
    /// <c>ValueChanged</c> when another application holds it. The probe opens the port once; a probe that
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
}