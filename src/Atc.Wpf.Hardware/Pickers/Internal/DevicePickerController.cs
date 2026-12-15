namespace Atc.Wpf.Hardware.Pickers.Internal;

/// <summary>
/// The behaviour every hardware picker shares: tracking device state changes, handling a selected device
/// that disconnects (DeviceLost, optional clearing, auto-rebind when it returns), auto-selecting the first
/// available device, the selected-state message, and the watch/refresh lifecycle.
/// </summary>
/// <remarks>
/// Each picker keeps its own public dependency properties and routed events (WPF XAML roots cannot be
/// generic) and delegates to one instance of this class through <see cref="IDevicePickerHost{TInfo}"/>.
/// All subscriptions to the service collection and its items are weak, so a picker built on a shared,
/// long-lived service can still be garbage-collected.
/// </remarks>
internal sealed class DevicePickerController<TInfo>
    where TInfo : class, IDeviceInfo, INotifyPropertyChanged
{
    private readonly IDevicePickerHost<TInfo> host;
    private readonly ObservableCollection<TInfo> items;
    private readonly Action startWatching;
    private readonly Action stopWatching;
    private readonly Func<Task> refreshAsync;
    private readonly Dictionary<string, DeviceState> lastKnownStates = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<TInfo> hookedItems = new();
    private readonly bool watchOnlyWhileOpen;
    private string? lostDeviceId;

    /// <summary>
    /// The id set through SelectedDeviceId for a device that is not listed yet; selected when it appears.
    /// </summary>
    private string? pendingDeviceId;

    /// <summary>
    /// Set while the controller itself changes Value or SelectedDeviceId, so the two do not echo each other.
    /// </summary>
    private bool isSyncingDeviceId;
    private bool isLoaded;
    private bool isDropDownOpen;

    /// <summary>
    /// The services count watchers, so a service shared by several pickers keeps watching until the last one
    /// stops. Each controller holds at most one of those counts and only ever releases its own.
    /// </summary>
    private bool holdsWatch;

    public DevicePickerController(
        IDevicePickerHost<TInfo> host,
        ObservableCollection<TInfo> items,
        Action startWatching,
        Action stopWatching,
        Func<Task> refreshAsync,
        bool watchOnlyWhileOpen = false)
    {
        ArgumentNullException.ThrowIfNull(items);

        // For services that sweep the whole system on every poll (processes, windows): watch only while the
        // user is looking at the list, and refresh once when it opens.
        this.watchOnlyWhileOpen = watchOnlyWhileOpen;

        this.host = host;
        this.items = items;
        this.startWatching = startWatching;
        this.stopWatching = stopWatching;
        this.refreshAsync = refreshAsync;

        foreach (var item in items)
        {
            HookItem(item);
        }

        CollectionChangedEventManager.AddHandler(items, OnItemsCollectionChanged);
    }

    /// <summary>
    /// Call from the picker's Loaded handler.
    /// </summary>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "UI initialisation must not crash on hardware probe failure.")]
    public async Task LoadedAsync()
    {
        isLoaded = true;

        if (ShouldWatch())
        {
            TryStartWatchingOnce();
        }

        try
        {
            await refreshAsync().ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            ReportError(ex, DevicePickerOperation.Refresh);
        }

        UpdateSelectedStateMessage();
    }

    /// <summary>
    /// Call from the picker's Unloaded handler.
    /// </summary>
    public void Unloaded()
    {
        isLoaded = false;
        isDropDownOpen = false;
        StopWatchingIfHeld();
    }

    /// <summary>
    /// Call from the picker's drop-down Opened handler. Only acts when the controller watches only while open.
    /// </summary>
    /// <returns>A task that completes when the list has been refreshed.</returns>
    public async Task DropDownOpenedAsync()
    {
        if (!watchOnlyWhileOpen || !isLoaded)
        {
            return;
        }

        isDropDownOpen = true;

        if (ShouldWatch())
        {
            TryStartWatchingOnce();
        }

        await RefreshAsync().ConfigureAwait(true);
    }

    /// <summary>
    /// Call from the picker's drop-down Closed handler. Only acts when the controller watches only while open.
    /// </summary>
    public void DropDownClosed()
    {
        if (!watchOnlyWhileOpen)
        {
            return;
        }

        isDropDownOpen = false;
        StopWatchingIfHeld();
    }

    /// <summary>
    /// Call when the picker's AutoRefreshOnDeviceChange property changes.
    /// </summary>
    public void AutoRefreshOnDeviceChangeChanged()
    {
        if (!isLoaded)
        {
            // Loaded applies the current setting.
            return;
        }

        if (ShouldWatch())
        {
            TryStartWatchingOnce();
        }
        else
        {
            StopWatchingIfHeld();
        }
    }

    private bool ShouldWatch()
        => host.AutoRefreshOnDeviceChange && (!watchOnlyWhileOpen || isDropDownOpen);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A watcher that cannot start is reported through DeviceError; the picker keeps working without live updates.")]
    private void TryStartWatchingOnce()
    {
        try
        {
            StartWatchingOnce();
        }
        catch (Exception ex)
        {
            ReportError(ex, DevicePickerOperation.StartWatching);
        }
    }

    private void ReportError(
        Exception exception,
        DevicePickerOperation operation)
    {
        Trace.TraceWarning($"{typeof(TInfo).Name} picker {operation} failed: {exception.Message}");
        host.RaiseDeviceError(exception, operation);
    }

    private void StartWatchingOnce()
    {
        if (holdsWatch)
        {
            return;
        }

        startWatching();
        holdsWatch = true;
    }

    private void StopWatchingIfHeld()
    {
        if (!holdsWatch)
        {
            return;
        }

        holdsWatch = false;
        stopWatching();
    }

    /// <summary>
    /// Call from the picker's refresh button.
    /// </summary>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "User-initiated refresh must not crash on hardware probe failure.")]
    public async Task RefreshAsync()
    {
        try
        {
            await refreshAsync().ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            ReportError(ex, DevicePickerOperation.Refresh);
        }
    }

    /// <summary>
    /// Call from the picker's SelectedDeviceId property-changed hook.
    /// </summary>
    public void SelectedDeviceIdChanged(string? deviceId)
    {
        if (isSyncingDeviceId)
        {
            return;
        }

        pendingDeviceId = null;
        var value = host.Value;

        if (string.IsNullOrEmpty(deviceId))
        {
            if (value is not null)
            {
                host.Value = null;
            }

            return;
        }

        if (value is not null &&
            string.Equals(value.DeviceId, deviceId, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var match = items.FirstOrDefault(item => string.Equals(item.DeviceId, deviceId, StringComparison.OrdinalIgnoreCase));
        if (match is not null)
        {
            host.Value = match;
            return;
        }

        // Not listed yet: wait for it, with nothing selected meanwhile; the id stays as it was set.
        pendingDeviceId = deviceId;

        if (value is not null)
        {
            SyncDeviceId(() => host.Value = null);
        }
    }

    /// <summary>
    /// Call from the picker's Value property-changed callback.
    /// </summary>
    public void ValueChanged(
        TInfo? oldValue,
        TInfo? newValue)
    {
        if (!isSyncingDeviceId)
        {
            pendingDeviceId = null;
            SyncDeviceId(() => host.SetSelectedDeviceId(newValue?.DeviceId));
        }

        if (oldValue is not null)
        {
            PropertyChangedEventManager.RemoveHandler(oldValue, OnValueStatePropertyChanged, nameof(IDeviceInfo.State));
        }

        if (newValue is not null)
        {
            PropertyChangedEventManager.AddHandler(newValue, OnValueStatePropertyChanged, nameof(IDeviceInfo.State));
            lostDeviceId = null;
        }

        UpdateSelectedStateMessage();
        host.RaiseValueChanged(oldValue, newValue);
    }

    public void UpdateSelectedStateMessage()
    {
        var value = host.Value;
        if (value is null)
        {
            host.SetSelectedStateMessage(string.Empty);
            return;
        }

        host.SetSelectedStateMessage(value.State switch
        {
            DeviceState.Disconnected => Miscellaneous.DeviceDisconnected,
            DeviceState.InUse => Miscellaneous.DeviceInUse,
            _ => string.Empty,
        });
    }

    private void SyncDeviceId(Action change)
    {
        isSyncingDeviceId = true;

        try
        {
            change();
        }
        finally
        {
            isSyncingDeviceId = false;
        }
    }

    private bool TrySelectPending(TInfo item)
    {
        if (pendingDeviceId is null ||
            !string.Equals(item.DeviceId, pendingDeviceId, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        pendingDeviceId = null;
        host.Value = item;
        return true;
    }

    private static bool IsAvailable(TInfo item)
        => item.State is DeviceState.Available or DeviceState.JustConnected;

    private void HookItem(TInfo item)
    {
        lastKnownStates[item.DeviceId] = item.State;
        hookedItems.Add(item);
        PropertyChangedEventManager.AddHandler(item, OnItemPropertyChanged, nameof(IDeviceInfo.State));
    }

    private void UnhookItem(TInfo item)
    {
        PropertyChangedEventManager.RemoveHandler(item, OnItemPropertyChanged, nameof(IDeviceInfo.State));
        hookedItems.Remove(item);
        lastKnownStates.Remove(item.DeviceId);
    }

    private bool IsLostDevice(TInfo item)
        => lostDeviceId is not null &&
           string.Equals(item.DeviceId, lostDeviceId, StringComparison.OrdinalIgnoreCase);

    private void OnItemPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(IDeviceInfo.State) ||
            sender is not TInfo item)
        {
            return;
        }

        var oldState = lastKnownStates.TryGetValue(item.DeviceId, out var previous)
            ? previous
            : DeviceState.Unknown;

        if (oldState == item.State)
        {
            return;
        }

        lastKnownStates[item.DeviceId] = item.State;
        host.RaiseDeviceStateChanged(item.DeviceId, oldState, item.State);

        // The services revive the same item instance on re-plug instead of adding a new one, so a lost
        // device coming back (and a first available device) shows up here, not as a collection Add.
        if (IsAvailable(item))
        {
            TryRebindOrAutoSelect(item);
        }
    }

    private void OnValueStatePropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(IDeviceInfo.State))
        {
            return;
        }

        var value = host.Value;
        if (value is { State: DeviceState.Disconnected })
        {
            HandleSelectedDeviceLost();
            return;
        }

        if (value is not null && IsLostDevice(value) && IsAvailable(value))
        {
            // Still selected (ClearValueOnDisconnect is off) and back again.
            lostDeviceId = null;
            host.RaiseDeviceReconnected(value);
        }

        UpdateSelectedStateMessage();
    }

    private void OnItemsCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        if (e.Action is NotifyCollectionChangedAction.Reset)
        {
            OnItemsReset();
            return;
        }

        if (e.OldItems is not null)
        {
            foreach (var item in e.OldItems)
            {
                if (item is TInfo removed)
                {
                    UnhookItem(removed);
                }
            }
        }

        if (e.NewItems is not null)
        {
            foreach (var item in e.NewItems)
            {
                if (item is not TInfo added)
                {
                    continue;
                }

                if (e.Action is NotifyCollectionChangedAction.Add)
                {
                    OnItemAdded(added);
                }
                else
                {
                    HookItem(added);
                }
            }
        }

        if (host.Value is { State: DeviceState.Disconnected })
        {
            HandleSelectedDeviceLost();
        }
    }

    private void OnItemsReset()
    {
        // Reset carries no OldItems (e.g. Clear when a filter changes), so drop every tracked item and
        // re-hook whatever survived.
        foreach (var hooked in hookedItems.ToArray())
        {
            UnhookItem(hooked);
        }

        foreach (var item in items)
        {
            HookItem(item);
        }

        foreach (var item in items.ToArray())
        {
            if (TrySelectPending(item))
            {
                break;
            }
        }

        var value = host.Value;
        if (value is not null && !items.Contains(value))
        {
            // The selected instance is gone for good; treat it like an unplug so the consumer hears about it
            // and a device with the same id can be rebound when it is listed again.
            HandleSelectedDeviceLost();
        }
    }

    private void OnItemAdded(TInfo item)
    {
        HookItem(item);

        // A device asked for by SelectedDeviceId and not listed yet wins over the rebind and the auto-select.
        if (TrySelectPending(item) ||
            pendingDeviceId is not null ||
            host.Value is not null)
        {
            return;
        }

        if (host.AutoRebindOnReconnect && IsLostDevice(item))
        {
            host.Value = item;
            host.RaiseDeviceReconnected(item);
            lostDeviceId = null;
        }
        else if (host.AutoSelectFirstAvailable && IsAvailable(item))
        {
            host.Value = item;
        }
    }

    private void TryRebindOrAutoSelect(TInfo item)
    {
        // A device asked for by SelectedDeviceId and not listed yet wins over the rebind and the auto-select.
        if (TrySelectPending(item) ||
            pendingDeviceId is not null ||
            host.Value is not null)
        {
            return;
        }

        if (host.AutoRebindOnReconnect && IsLostDevice(item))
        {
            host.Value = item;
            host.RaiseDeviceReconnected(item);
            lostDeviceId = null;
        }
        else if (host.AutoSelectFirstAvailable)
        {
            host.Value = item;
        }
    }

    private void HandleSelectedDeviceLost()
    {
        var lost = host.Value;
        if (lost is null)
        {
            return;
        }

        if (IsLostDevice(lost))
        {
            // Already reported for this device; a later collection change must not raise DeviceLost again.
            UpdateSelectedStateMessage();
            return;
        }

        lostDeviceId = lost.DeviceId;
        host.RaiseDeviceLost(lost);

        if (host.ClearValueOnDisconnect)
        {
            host.Value = null;
        }
        else
        {
            UpdateSelectedStateMessage();
        }
    }
}