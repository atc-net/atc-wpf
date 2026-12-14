// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
public partial class UsbCameraPicker
{
    private readonly IUsbCameraService service;

    [DependencyProperty(DefaultValue = false)]
    private bool showLivePreview;

    [DependencyProperty(DefaultValue = 240.0)]
    private double previewHeight;

    /// <summary>
    /// Gets or sets the preferred resolution and frame rate for the live preview; when no exact match exists the device default is used.
    /// </summary>
    [DependencyProperty(Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)]
    private UsbCameraFormat? preferredFormat;

    /// <summary>
    /// Initializes a new instance of the <see cref="UsbCameraPicker"/> class.
    /// </summary>
    public UsbCameraPicker()
        : this(new UsbCameraService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UsbCameraPicker"/> class on an existing service,
    /// e.g. to share one device watcher between several pickers or to supply a test double.
    /// The picker does not dispose the service.
    /// </summary>
    public UsbCameraPicker(IUsbCameraService service)
    {
        this.service = service ?? throw new ArgumentNullException(nameof(service));

        Attach(
            service.Cameras,
            service.StartWatching,
            service.StopWatching,
            service.RefreshAsync);

        InitializeComponent();

        PartLivePreview.FormatsAvailable += OnPreviewFormatsAvailable;

        Cameras = service.Cameras;
        ApplyResolvedItemTemplate();
    }

    /// <summary>
    /// Gets the cameras known to the picker's service.
    /// </summary>
    public ObservableCollection<UsbCameraInfo> Cameras { get; }

    /// <summary>
    /// Gets the service that enumerates and watches the cameras.
    /// </summary>
    public IUsbCameraService Service => service;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new UsbCameraPickerAutomationPeer(this);

    private void OnPreviewFormatsAvailable(
        object? sender,
        CameraFormatsAvailableEventArgs e)
    {
        if (Value is not null)
        {
            Value.SupportedFormats = e.Formats;
        }
    }
}