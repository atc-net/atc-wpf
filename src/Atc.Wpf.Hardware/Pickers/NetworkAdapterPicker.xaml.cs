// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
public partial class NetworkAdapterPicker
{
    private readonly INetworkAdapterService service;

    /// <summary>
    /// Gets or sets how often the adapter list is polled. <see langword="null"/> (default) keeps the service's own setting;
    /// a value is pushed to the service immediately.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnPollingIntervalChanged))]
    private TimeSpan? pollingInterval;

    /// <summary>
    /// Gets or sets whether loopback adapters are listed. <see langword="null"/> (default) keeps the service's own setting;
    /// a value is pushed to the service immediately.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnIncludeLoopbackChanged))]
    private bool? includeLoopback;

    /// <summary>
    /// Initializes a new instance of the <see cref="NetworkAdapterPicker"/> class.
    /// </summary>
    public NetworkAdapterPicker()
        : this(new NetworkAdapterService())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NetworkAdapterPicker"/> class on an existing service,
    /// e.g. to share one device watcher between several pickers or to supply a test double.
    /// The picker does not dispose the service.
    /// </summary>
    public NetworkAdapterPicker(INetworkAdapterService service)
    {
        this.service = service ?? throw new ArgumentNullException(nameof(service));

        Attach(
            service.Adapters,
            service.StartWatching,
            service.StopWatching,
            service.RefreshAsync);

        InitializeComponent();

        Adapters = service.Adapters;
        ApplyResolvedItemTemplate();
    }

    /// <summary>
    /// Gets the network adapters known to the picker's service.
    /// </summary>
    public ObservableCollection<NetworkAdapterInfo> Adapters { get; }

    /// <summary>
    /// Gets the service that enumerates and monitors the network adapters.
    /// </summary>
    public INetworkAdapterService Service => service;

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new NetworkAdapterPickerAutomationPeer(this);

    private static void OnPollingIntervalChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is TimeSpan value)
        {
            ((NetworkAdapterPicker)d).service.PollingInterval = value;
        }
    }

    private static void OnIncludeLoopbackChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is bool value)
        {
            ((NetworkAdapterPicker)d).service.IncludeLoopback = value;
        }
    }
}