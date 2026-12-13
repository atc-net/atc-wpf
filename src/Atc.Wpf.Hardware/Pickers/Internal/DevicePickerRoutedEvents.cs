namespace Atc.Wpf.Hardware.Pickers.Internal;

/// <summary>
/// Raises the routed events of one picker: the events are declared on each picker class, this class holds
/// them with the picker, so that the pickers need not repeat the code that raises them.
/// </summary>
/// <typeparam name="TInfo">The type of the picker's device.</typeparam>
internal sealed class DevicePickerRoutedEvents<TInfo>
    where TInfo : class, IDeviceInfo, INotifyPropertyChanged
{
    private readonly UIElement owner;
    private readonly RoutedEvent valueChanged;
    private readonly RoutedEvent deviceLost;
    private readonly RoutedEvent deviceReconnected;
    private readonly RoutedEvent deviceStateChanged;
    private readonly RoutedEvent deviceError;

    /// <summary>
    /// Initializes a new instance of the <see cref="DevicePickerRoutedEvents{TInfo}"/> class.
    /// </summary>
    /// <param name="owner">The picker that raises the events.</param>
    /// <param name="valueChanged">The picker's <c>ValueChanged</c> event.</param>
    /// <param name="deviceLost">The picker's <c>DeviceLost</c> event.</param>
    /// <param name="deviceReconnected">The picker's <c>DeviceReconnected</c> event.</param>
    /// <param name="deviceStateChanged">The picker's <c>DeviceStateChanged</c> event.</param>
    /// <param name="deviceError">The picker's <c>DeviceError</c> event.</param>
    public DevicePickerRoutedEvents(
        UIElement owner,
        RoutedEvent valueChanged,
        RoutedEvent deviceLost,
        RoutedEvent deviceReconnected,
        RoutedEvent deviceStateChanged,
        RoutedEvent deviceError)
    {
        this.owner = owner;
        this.valueChanged = valueChanged;
        this.deviceLost = deviceLost;
        this.deviceReconnected = deviceReconnected;
        this.deviceStateChanged = deviceStateChanged;
        this.deviceError = deviceError;
    }

    public void RaiseValueChanged(
        TInfo? oldValue,
        TInfo? newValue)
        => owner.RaiseEvent(new RoutedPropertyChangedEventArgs<TInfo?>(oldValue, newValue, valueChanged));

    public void RaiseDeviceLost(TInfo device)
        => owner.RaiseEvent(new RoutedPropertyChangedEventArgs<TInfo?>(device, device, deviceLost));

    public void RaiseDeviceReconnected(TInfo device)
        => owner.RaiseEvent(new RoutedPropertyChangedEventArgs<TInfo?>(oldValue: null, device, deviceReconnected));

    public void RaiseDeviceStateChanged(
        string deviceId,
        DeviceState oldState,
        DeviceState newState)
        => owner.RaiseEvent(new DeviceStateChangedRoutedEventArgs(deviceStateChanged, deviceId, oldState, newState));

    public void RaiseDeviceError(
        Exception exception,
        DevicePickerOperation operation)
        => owner.RaiseEvent(new DeviceErrorRoutedEventArgs(deviceError, exception, operation));
}