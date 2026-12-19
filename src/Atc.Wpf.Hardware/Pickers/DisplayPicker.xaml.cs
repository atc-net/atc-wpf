// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
public partial class DisplayPicker
{
    private readonly IDisplayService service;

    /// <summary>
    /// Gets or sets how often the display list is polled. <see langword="null"/> (default) keeps the service's own setting;
    /// a value is pushed to the service immediately.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnPollingIntervalChanged))]
    private TimeSpan? pollingInterval;

    /// <summary>
    /// Initializes a new instance of the <see cref="DisplayPicker"/> class.
    /// </summary>
    public DisplayPicker()
        : this(new DisplayService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DisplayPicker"/> class on an existing service,
    /// e.g. to share one device watcher between several pickers or to supply a test double.
    /// The picker does not dispose the service.
    /// </summary>
    public DisplayPicker(IDisplayService service)
    {
        this.service = service ?? throw new ArgumentNullException(nameof(service));

        Attach(
            service.Displays,
            service.StartWatching,
            service.StopWatching,
            service.RefreshAsync);

        InitializeComponent();

        Displays = service.Displays;
        ApplyResolvedItemTemplate();
    }

    /// <summary>
    /// Gets the displays known to the picker's service.
    /// </summary>
    public ObservableCollection<DisplayInfo> Displays { get; }

    /// <summary>
    /// Gets the service that enumerates and monitors the displays.
    /// </summary>
    public IDisplayService Service => service;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new DisplayPickerAutomationPeer(this);

    private static void OnPollingIntervalChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is TimeSpan value)
        {
            ((DisplayPicker)d).service.PollingInterval = value;
        }
    }
}