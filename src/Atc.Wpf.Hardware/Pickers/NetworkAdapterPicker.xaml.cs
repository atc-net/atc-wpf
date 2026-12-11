// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
[UseDependencyPropertyTemplate(typeof(DevicePickerMembers))]
public partial class NetworkAdapterPicker : IDevicePickerHost<NetworkAdapterInfo>
{
    /// <summary>
    /// Occurs when the selected network adapter changes.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<NetworkAdapterInfo?>))]
    private static readonly RoutedEvent valueChanged;

    /// <summary>
    /// Occurs when the selected network adapter is removed (for example when a VPN disconnects).
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<NetworkAdapterInfo?>))]
    private static readonly RoutedEvent deviceLost;

    /// <summary>
    /// Occurs when a previously removed network adapter reappears.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<NetworkAdapterInfo?>))]
    private static readonly RoutedEvent deviceReconnected;

    /// <summary>
    /// Occurs when the state of any tracked network adapter changes.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(EventHandler<DeviceStateChangedRoutedEventArgs>))]
    private static readonly RoutedEvent deviceStateChanged;

    private readonly INetworkAdapterService service;
    private readonly DevicePickerController<NetworkAdapterInfo> controller;

    /// <summary>
    /// Gets or sets the selected network adapter.
    /// </summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnValuePropertyChanged))]
    private NetworkAdapterInfo? value;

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
    /// Gets or sets the template used to display each adapter; when <see langword="null"/> the default template is used.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemTemplateChanged))]
    private DataTemplate? itemTemplate;

    /// <summary>
    /// Gets the state message for the selected adapter (for example "Disconnected"), or an empty string.
    /// </summary>
    [DependencyProperty(
        DefaultValue = "",
        PropertyChangedCallback = nameof(OnSelectedStateMessageChanged),
        SetterAccessModifier = PropertyAccessModifier.Private)]
    private string selectedStateMessage;

    /// <summary>
    /// Gets or sets a value indicating whether the selected adapter's state message is shown inline below the drop-down.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool showSelectedStateMessage;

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

        // Created before InitializeComponent: a style setter applied during initialization can already
        // raise property-changed callbacks that use the controller.
        controller = new DevicePickerController<NetworkAdapterInfo>(
            this,
            service.Adapters,
            service.StartWatching,
            service.StopWatching,
            service.RefreshAsync);

        InitializeComponent();

        Adapters = service.Adapters;
        ApplyResolvedItemTemplate();

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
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

    private static void OnItemTemplateChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is NetworkAdapterPicker picker)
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

        ((NetworkAdapterPicker)d).OnValueChanged((NetworkAdapterInfo?)e.OldValue, (NetworkAdapterInfo?)e.NewValue);
    }

    private void OnValueChanged(
        NetworkAdapterInfo? oldValue,
        NetworkAdapterInfo? newValue)
        => controller.ValueChanged(oldValue, newValue);

    private static void OnSelectedStateMessageChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is NetworkAdapterPicker picker)
        {
            picker.HasSelectedStateMessage = !string.IsNullOrEmpty((string?)e.NewValue);
        }
    }

    void IDevicePickerHost<NetworkAdapterInfo>.SetSelectedStateMessage(
        string message)
        => SelectedStateMessage = message;

    void IDevicePickerHost<NetworkAdapterInfo>.SetSelectedDeviceId(
        string? deviceId)
        => SetCurrentValue(SelectedDeviceIdProperty, deviceId);

    void IDevicePickerHost<NetworkAdapterInfo>.RaiseValueChanged(
        NetworkAdapterInfo? oldValue,
        NetworkAdapterInfo? newValue)
        => RaiseEvent(new RoutedPropertyChangedEventArgs<NetworkAdapterInfo?>(oldValue, newValue, ValueChangedEvent));

    void IDevicePickerHost<NetworkAdapterInfo>.RaiseDeviceLost(
        NetworkAdapterInfo device)
        => RaiseEvent(new RoutedPropertyChangedEventArgs<NetworkAdapterInfo?>(device, device, DeviceLostEvent));

    void IDevicePickerHost<NetworkAdapterInfo>.RaiseDeviceReconnected(
        NetworkAdapterInfo device)
        => RaiseEvent(new RoutedPropertyChangedEventArgs<NetworkAdapterInfo?>(oldValue: null, device, DeviceReconnectedEvent));

    void IDevicePickerHost<NetworkAdapterInfo>.RaiseDeviceStateChanged(
        string deviceId,
        DeviceState oldState,
        DeviceState newState)
        => RaiseEvent(new DeviceStateChangedRoutedEventArgs(DeviceStateChangedEvent, deviceId, oldState, newState));

    void IDevicePickerHost<NetworkAdapterInfo>.RaiseDeviceError(
        Exception exception,
        DevicePickerOperation operation)
        => RaiseEvent(new DeviceErrorRoutedEventArgs(DeviceErrorEvent, exception, operation));
}