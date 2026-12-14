// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
public partial class UsbPortPicker
{
    private readonly IUsbDeviceService service;

    [DependencyProperty(DefaultValue = UsbDeviceClassFilter.None, PropertyChangedCallback = nameof(OnClassFilterChanged))]
    private UsbDeviceClassFilter classFilter;

    /// <summary>
    /// Initializes a new instance of the <see cref="UsbPortPicker"/> class.
    /// </summary>
    public UsbPortPicker()
        : this(new UsbDeviceService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UsbPortPicker"/> class on an existing service,
    /// e.g. to share one device watcher between several pickers or to supply a test double.
    /// The picker does not dispose the service.
    /// </summary>
    public UsbPortPicker(IUsbDeviceService service)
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
    /// Gets the USB devices known to the picker's service.
    /// </summary>
    public ObservableCollection<UsbDeviceInfo> Devices { get; }

    /// <summary>
    /// Gets the service that enumerates and watches the USB devices.
    /// </summary>
    public IUsbDeviceService Service => service;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new UsbPortPickerAutomationPeer(this);

    private static void OnClassFilterChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is UsbDeviceClassFilter filter)
        {
            ((UsbPortPicker)d).service.ClassFilter = filter;
        }
    }

    private protected override void OnLoading()
        => service.ClassFilter = ClassFilter;
}