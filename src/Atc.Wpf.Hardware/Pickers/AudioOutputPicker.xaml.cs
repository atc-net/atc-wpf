// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
public partial class AudioOutputPicker
{
    private readonly IAudioDeviceService service;

    [DependencyProperty(DefaultValue = false)]
    private bool showLivePreview;

    [DependencyProperty(DefaultValue = 120.0)]
    private double previewHeight;

    /// <summary>
    /// Initializes a new instance of the <see cref="AudioOutputPicker"/> class.
    /// </summary>
    public AudioOutputPicker()
        : this(new AudioDeviceService(AudioDeviceKind.Output))
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AudioOutputPicker"/> class on an existing service,
    /// e.g. to share one device watcher between several pickers or to supply a test double.
    /// The picker does not dispose the service.
    /// </summary>
    public AudioOutputPicker(IAudioDeviceService service)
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
    /// Gets the audio output devices known to the picker's service.
    /// </summary>
    public ObservableCollection<AudioDeviceInfo> Devices { get; }

    /// <summary>
    /// Gets the service that enumerates and watches the audio output devices.
    /// </summary>
    public IAudioDeviceService Service => service;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new AudioOutputPickerAutomationPeer(this);
}