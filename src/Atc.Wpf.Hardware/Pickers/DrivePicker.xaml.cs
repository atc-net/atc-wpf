namespace Atc.Wpf.Hardware.Pickers;

public partial class DrivePicker
{
    private readonly IDriveService service;

    /// <summary>
    /// Gets or sets how often the drive list is polled. <see langword="null"/> (default) keeps the service's own setting;
    /// a value is pushed to the service immediately.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnPollingIntervalChanged))]
    private TimeSpan? pollingInterval;

    /// <summary>
    /// Initializes a new instance of the <see cref="DrivePicker"/> class.
    /// </summary>
    public DrivePicker()
        : this(new DriveService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DrivePicker"/> class on an existing service,
    /// e.g. to share one device watcher between several pickers or to supply a test double.
    /// The picker does not dispose the service.
    /// </summary>
    public DrivePicker(IDriveService service)
    {
        this.service = service ?? throw new ArgumentNullException(nameof(service));

        Attach(
            service.Drives,
            service.StartWatching,
            service.StopWatching,
            service.RefreshAsync);

        InitializeComponent();

        Drives = service.Drives;
        ApplyResolvedItemTemplate();
    }

    /// <summary>
    /// Gets the drives known to the picker's service.
    /// </summary>
    public ObservableCollection<DiskDriveInfo> Drives { get; }

    /// <summary>
    /// Gets the service that enumerates and monitors the drives.
    /// </summary>
    public IDriveService Service => service;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new DrivePickerAutomationPeer(this);

    private static void OnPollingIntervalChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is TimeSpan value)
        {
            ((DrivePicker)d).service.PollingInterval = value;
        }
    }
}