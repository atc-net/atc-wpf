namespace Atc.Wpf.Hardware.Pickers.Internal;

/// <summary>
/// The picker-side surface that <see cref="DevicePickerController{TInfo}"/> drives: the selected value,
/// the behaviour switches, and the picker's routed events.
/// </summary>
internal interface IDevicePickerHost<TInfo>
    where TInfo : class, IDeviceInfo, INotifyPropertyChanged
{
    TInfo? Value { get; set; }

    bool AutoRefreshOnDeviceChange { get; }

    bool ClearValueOnDisconnect { get; }

    bool AutoRebindOnReconnect { get; }

    bool AutoSelectFirstAvailable { get; }

    void SetSelectedStateMessage(string message);

    /// <summary>
    /// Sets the picker's <c>SelectedDeviceId</c> without replacing a binding on it.
    /// </summary>
    void SetSelectedDeviceId(string? deviceId);

    /// <summary>
    /// Gets the picker's routed events, which the default implementations of the <c>Raise</c> methods raise.
    /// </summary>
    DevicePickerRoutedEvents<TInfo> RoutedEvents { get; }

    void RaiseValueChanged(
        TInfo? oldValue,
        TInfo? newValue)
        => RoutedEvents.RaiseValueChanged(oldValue, newValue);

    void RaiseDeviceLost(TInfo device)
        => RoutedEvents.RaiseDeviceLost(device);

    void RaiseDeviceReconnected(TInfo device)
        => RoutedEvents.RaiseDeviceReconnected(device);

    void RaiseDeviceStateChanged(
        string deviceId,
        DeviceState oldState,
        DeviceState newState)
        => RoutedEvents.RaiseDeviceStateChanged(deviceId, oldState, newState);

    void RaiseDeviceError(
        Exception exception,
        DevicePickerOperation operation)
        => RoutedEvents.RaiseDeviceError(exception, operation);
}