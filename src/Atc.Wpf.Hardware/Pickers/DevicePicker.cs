// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers;

/// <summary>
/// The base class of the hardware pickers: the selected device, the routed events and the behaviour every picker shares.
/// </summary>
/// <typeparam name="TInfo">The type of the devices the picker lists.</typeparam>
[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S2743:Static fields should not be used in generic types", Justification = "Dependency properties and routed events are registered per closed type, as WPF needs.")]
[UseDependencyPropertyTemplate(typeof(DevicePickerMembers))]
public abstract partial class DevicePicker<TInfo> : UserControl, IDevicePickerHost<TInfo>
    where TInfo : class, IDeviceInfo, INotifyPropertyChanged
{
    /// <summary>
    /// Identifies the <see cref="ValueChanged"/> routed event.
    /// </summary>
    public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent(
        nameof(ValueChanged),
        RoutingStrategy.Bubble,
        typeof(RoutedPropertyChangedEventHandler<TInfo>),
        typeof(DevicePicker<TInfo>));

    /// <summary>
    /// Identifies the <see cref="DeviceLost"/> routed event.
    /// </summary>
    public static readonly RoutedEvent DeviceLostEvent = EventManager.RegisterRoutedEvent(
        nameof(DeviceLost),
        RoutingStrategy.Bubble,
        typeof(RoutedPropertyChangedEventHandler<TInfo>),
        typeof(DevicePicker<TInfo>));

    /// <summary>
    /// Identifies the <see cref="DeviceReconnected"/> routed event.
    /// </summary>
    public static readonly RoutedEvent DeviceReconnectedEvent = EventManager.RegisterRoutedEvent(
        nameof(DeviceReconnected),
        RoutingStrategy.Bubble,
        typeof(RoutedPropertyChangedEventHandler<TInfo>),
        typeof(DevicePicker<TInfo>));

    /// <summary>
    /// Occurs when the state of any tracked device changes.
    /// </summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(EventHandler<DeviceStateChangedRoutedEventArgs>))]
    private static readonly RoutedEvent deviceStateChanged;

    private DevicePickerController<TInfo>? controller;
    private DevicePickerRoutedEvents<TInfo>? routedEvents;

    /// <summary>
    /// Gets or sets the selected device.
    /// </summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnValuePropertyChanged))]
    private TInfo? value;

    /// <summary>
    /// Gets or sets the template used to display each device; when <see langword="null"/> the default template is used.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnItemTemplateChanged))]
    private DataTemplate? itemTemplate;

    /// <summary>
    /// Gets the state message for the selected device (for example "Disconnected"), or an empty string.
    /// </summary>
    [DependencyProperty(
        DefaultValue = "",
        PropertyChangedCallback = nameof(OnSelectedStateMessageChanged),
        SetterAccessModifier = PropertyAccessModifier.Private)]
    private string selectedStateMessage;

    /// <summary>
    /// Gets or sets a value indicating whether the selected device's state message is shown inline below the drop-down.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool showSelectedStateMessage;

    private protected DevicePickerController<TInfo> Controller
        => controller ?? throw new InvalidOperationException("The picker has not been attached to its service.");

    /// <summary>
    /// Occurs when the selected device changes; the old or the new value is <see langword="null"/> when there was or is
    /// no selection.
    /// </summary>
    public event RoutedPropertyChangedEventHandler<TInfo?> ValueChanged
    {
        add => AddHandler(ValueChangedEvent, value);
        remove => RemoveHandler(ValueChangedEvent, value);
    }

    /// <summary>
    /// Occurs when the selected device is disconnected.
    /// </summary>
    public event RoutedPropertyChangedEventHandler<TInfo?> DeviceLost
    {
        add => AddHandler(DeviceLostEvent, value);
        remove => RemoveHandler(DeviceLostEvent, value);
    }

    /// <summary>
    /// Occurs when a previously lost device reappears; the old value is <see langword="null"/>.
    /// </summary>
    public event RoutedPropertyChangedEventHandler<TInfo?> DeviceReconnected
    {
        add => AddHandler(DeviceReconnectedEvent, value);
        remove => RemoveHandler(DeviceReconnectedEvent, value);
    }

    DevicePickerRoutedEvents<TInfo> IDevicePickerHost<TInfo>.RoutedEvents
        => routedEvents ?? throw new InvalidOperationException("The picker has not been attached to its service.");

    /// <summary>
    /// Refreshes the list; used by the automation peer when a value set through UI Automation matches nothing.
    /// </summary>
    /// <returns>A task that completes when the list has been refreshed.</returns>
    internal Task RefreshListAsync()
        => Controller.RefreshAsync();

    /// <summary>
    /// Called by the picker's constructor before InitializeComponent: a style setter applied during initialization
    /// can already raise property-changed callbacks that use the controller.
    /// </summary>
    private protected void Attach(
        ObservableCollection<TInfo> items,
        Action startWatching,
        Action stopWatching,
        Func<Task> refreshAsync,
        bool watchOnlyWhileOpen = false)
    {
        routedEvents = new DevicePickerRoutedEvents<TInfo>(
            this,
            ValueChangedEvent,
            DeviceLostEvent,
            DeviceReconnectedEvent,
            DeviceStateChangedEvent,
            DeviceErrorEvent);

        controller = new DevicePickerController<TInfo>(
            this,
            items,
            startWatching,
            stopWatching,
            refreshAsync,
            watchOnlyWhileOpen);

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private protected void ApplyResolvedItemTemplate()
        => ResolvedItemTemplate = ItemTemplate ?? (DataTemplate)Resources["DefaultItemTemplate"];

    private protected async void OnRefreshClick(
        object sender,
        RoutedEventArgs e)
        => await Controller.RefreshAsync();

    /// <summary>
    /// Called when the picker is loaded, before it reads and starts watching its list.
    /// </summary>
    private protected virtual void OnLoading()
    {
    }

    private protected virtual void OnValueChanged(
        TInfo? oldValue,
        TInfo? newValue)
        => Controller.ValueChanged(oldValue, newValue);

    partial void OnAutoRefreshOnDeviceChangeChanged(
        bool oldValue,
        bool newValue)
        => controller?.AutoRefreshOnDeviceChangeChanged();

    partial void OnSelectedDeviceIdChanged(
        string? oldValue,
        string? newValue)
        => controller?.SelectedDeviceIdChanged(newValue);

    private static void OnItemTemplateChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is DevicePicker<TInfo> picker)
        {
            picker.ApplyResolvedItemTemplate();
        }
    }

    private static void OnValuePropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue)
        {
            return;
        }

        ((DevicePicker<TInfo>)d).OnValueChanged((TInfo?)e.OldValue, (TInfo?)e.NewValue);
    }

    private static void OnSelectedStateMessageChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is DevicePicker<TInfo> picker)
        {
            picker.HasSelectedStateMessage = !string.IsNullOrEmpty((string?)e.NewValue);
        }
    }

    private async void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        OnLoading();

        await Controller.LoadedAsync();
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
        => Controller.Unloaded();

    void IDevicePickerHost<TInfo>.SetSelectedStateMessage(string message)
        => SelectedStateMessage = message;

    void IDevicePickerHost<TInfo>.SetSelectedDeviceId(string? deviceId)
        => SetCurrentValue(SelectedDeviceIdProperty, deviceId);
}