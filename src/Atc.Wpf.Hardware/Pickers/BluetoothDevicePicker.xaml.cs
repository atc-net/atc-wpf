// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
public partial class BluetoothDevicePicker
{
    private readonly IBluetoothDeviceService service;

    /// <summary>
    /// Initializes a new instance of the <see cref="BluetoothDevicePicker"/> class.
    /// </summary>
    public BluetoothDevicePicker()
        : this(new BluetoothDeviceService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BluetoothDevicePicker"/> class on an existing service,
    /// e.g. to share one device watcher between several pickers or to supply a test double.
    /// The picker does not dispose the service.
    /// </summary>
    public BluetoothDevicePicker(IBluetoothDeviceService service)
    {
        this.service = service ?? throw new ArgumentNullException(nameof(service));

        Attach(
            service.Devices,
            service.StartWatching,
            service.StopWatching,
            service.RefreshAsync);

        InitializeComponent();

        Devices = service.Devices;
        ApplyResolvedItemTemplate();
    }

    /// <summary>
    /// Gets the paired Bluetooth devices known to the picker's service.
    /// </summary>
    public ObservableCollection<BluetoothDeviceInfo> Devices { get; }

    /// <summary>
    /// Gets the service that enumerates and watches the paired Bluetooth devices.
    /// </summary>
    public IBluetoothDeviceService Service => service;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new BluetoothDevicePickerAutomationPeer(this);
}