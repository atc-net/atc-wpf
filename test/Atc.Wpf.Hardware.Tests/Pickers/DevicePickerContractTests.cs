namespace Atc.Wpf.Hardware.Tests.Pickers;

/// <summary>
/// The behaviour every hardware picker shares, run against each picker with a substituted service:
/// the load/unload lifecycle, auto-select, selection, a selected device that disconnects, and the
/// <c>DeviceError</c> event when the service fails.
/// </summary>
/// <typeparam name="TPicker">The picker type.</typeparam>
/// <typeparam name="TInfo">The device type the picker selects.</typeparam>
/// <typeparam name="TService">The service interface the picker is built on.</typeparam>
[SuppressMessage("Design", "CA1033:Interface methods should be callable by child types", Justification = "Test base class.")]
public abstract class DevicePickerContractTests<TPicker, TInfo, TService>
    where TPicker : FrameworkElement
    where TInfo : class, IDeviceInfo, INotifyPropertyChanged
    where TService : class, IDisposable
{
    private readonly ObservableCollection<TInfo> items = [];
    private Func<Task> refresh = () => Task.CompletedTask;

    /// <summary>
    /// Gets a value indicating whether the picker watches while it is loaded (false for the pickers that
    /// watch only while their drop-down is open).
    /// </summary>
    protected virtual bool WatchesWhileLoaded => true;

    [WpfFact]
    public void Loaded_RefreshesTheList_AndWatchesUnlessItWatchesOnlyWhileOpen()
    {
        var (picker, service) = CreateSut();

        Load(picker);

        var calls = CallNames(service);
        Assert.Contains("RefreshAsync", calls, StringComparer.Ordinal);
        Assert.Equal(WatchesWhileLoaded, calls.Contains("StartWatching", StringComparer.Ordinal));
        Assert.DoesNotContain("StopWatching", calls, StringComparer.Ordinal);
    }

    [WpfFact]
    public void Unloaded_StopsOnlyAWatchItStarted()
    {
        var (picker, service) = CreateSut();
        Load(picker);

        picker.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));

        Assert.Equal(WatchesWhileLoaded, CallNames(service).Contains("StopWatching", StringComparer.Ordinal));
    }

    [WpfFact]
    public void AutoSelectFirstAvailable_SelectsADeviceThatAppears()
    {
        var (picker, _) = CreateSut();
        picker.SetValue(Property("AutoSelectFirstAvailable"), true);
        Load(picker);

        var item = CreateItem(1);
        SetState(item, DeviceState.Available);
        items.Add(item);

        Assert.Same(item, picker.GetValue(Property("Value")));
    }

    [WpfFact]
    public void WithoutAutoSelect_ADeviceThatAppearsIsNotSelected()
    {
        var (picker, _) = CreateSut();
        Load(picker);

        var item = CreateItem(1);
        SetState(item, DeviceState.Available);
        items.Add(item);

        Assert.Null(picker.GetValue(Property("Value")));
    }

    [WpfFact]
    public void SelectingADevice_RaisesValueChanged()
    {
        var (picker, _) = CreateSut();
        var item = CreateItem(1);
        SetState(item, DeviceState.Available);
        items.Add(item);
        var raised = new List<RoutedEventArgs>();
        picker.AddHandler(RoutedEventField("ValueChanged"), new RoutedPropertyChangedEventHandler<TInfo?>((_, e) => raised.Add(e)));

        picker.SetValue(Property("Value"), item);

        var args = Assert.IsType<RoutedPropertyChangedEventArgs<TInfo?>>(Assert.Single(raised));
        Assert.Null(args.OldValue);
        Assert.Same(item, args.NewValue);
    }

    [WpfFact]
    public void SelectedDeviceId_OfAListedDevice_SelectsIt()
    {
        var (picker, _) = CreateSut();
        var first = CreateItem(1);
        var second = CreateItem(2);
        SetState(first, DeviceState.Available);
        SetState(second, DeviceState.Available);
        items.Add(first);
        items.Add(second);
        Load(picker);

        picker.SetValue(Property("SelectedDeviceId"), second.DeviceId);

        Assert.Same(second, picker.GetValue(Property("Value")));
    }

    [WpfFact]
    public void SelectedDeviceId_OfADeviceNotListedYet_SelectsItWhenItAppears()
    {
        // An application restores the device it saved ("COM5") before the device list has been read.
        var (picker, _) = CreateSut();
        Load(picker);
        var item = CreateItem(2);
        SetState(item, DeviceState.Available);

        picker.SetValue(Property("SelectedDeviceId"), item.DeviceId);
        Assert.Null(picker.GetValue(Property("Value")));

        items.Add(item);

        Assert.Same(item, picker.GetValue(Property("Value")));
        Assert.Equal(item.DeviceId, picker.GetValue(Property("SelectedDeviceId")));
    }

    [WpfFact]
    public void SelectingADevice_SetsSelectedDeviceId_AndClearingTheValueClearsIt()
    {
        var (picker, _) = CreateSut();
        var item = CreateItem(1);
        SetState(item, DeviceState.Available);
        items.Add(item);

        picker.SetValue(Property("Value"), item);
        Assert.Equal(item.DeviceId, picker.GetValue(Property("SelectedDeviceId")));

        picker.SetValue(Property("Value"), null);
        Assert.Null(picker.GetValue(Property("SelectedDeviceId")));
    }

    [WpfFact]
    public void SelectedDeviceId_WaitingForItsDevice_IsNotTakenOverByAutoSelect()
    {
        var (picker, _) = CreateSut();
        picker.SetValue(Property("AutoSelectFirstAvailable"), true);
        Load(picker);
        var other = CreateItem(1);
        var saved = CreateItem(2);
        SetState(other, DeviceState.Available);
        SetState(saved, DeviceState.Available);
        picker.SetValue(Property("SelectedDeviceId"), saved.DeviceId);

        items.Add(other);
        Assert.Null(picker.GetValue(Property("Value")));

        items.Add(saved);
        Assert.Same(saved, picker.GetValue(Property("Value")));
    }

    [WpfFact]
    public void SelectedDeviceId_ADeviceSelectedMeanwhile_WinsOverTheWaitingId()
    {
        var (picker, _) = CreateSut();
        Load(picker);
        var waited = CreateItem(1);
        var chosen = CreateItem(2);
        SetState(waited, DeviceState.Available);
        SetState(chosen, DeviceState.Available);
        items.Add(chosen);
        picker.SetValue(Property("SelectedDeviceId"), waited.DeviceId);

        picker.SetValue(Property("Value"), chosen);
        items.Add(waited);

        Assert.Same(chosen, picker.GetValue(Property("Value")));
        Assert.Equal(chosen.DeviceId, picker.GetValue(Property("SelectedDeviceId")));
    }

    [WpfFact]
    public void ValuePattern_SetValue_SelectsTheDeviceWithThatId()
    {
        var (picker, _) = CreateSut();
        Load(picker);
        var item = CreateItem(1);
        SetState(item, DeviceState.Available);
        items.Add(item);

        GetValuePattern(picker).SetValue(item.DeviceId);

        Assert.Same(item, picker.GetValue(Property("Value")));
    }

    [WpfFact]
    public void ValuePattern_SetValue_UnknownDevice_ThrowsAndKeepsTheValue()
    {
        var (picker, _) = CreateSut();
        Load(picker);
        var item = CreateItem(1);
        SetState(item, DeviceState.Available);
        items.Add(item);
        picker.SetValue(Property("Value"), item);

        var valuePattern = GetValuePattern(picker);

        Assert.False(valuePattern.IsReadOnly);
        Assert.Throws<ArgumentException>(() => valuePattern.SetValue("no-such-device"));
        Assert.Same(item, picker.GetValue(Property("Value")));
    }

    [WpfFact]
    public void ValuePattern_SetValue_DeviceNewerThanTheList_RefreshesSoARetryFindsIt()
    {
        var (picker, _) = CreateSut();
        Load(picker);
        var item = CreateItem(2);
        SetState(item, DeviceState.Available);
        refresh = () =>
        {
            if (!items.Contains(item))
            {
                items.Add(item);
            }

            return Task.CompletedTask;
        };

        var valuePattern = GetValuePattern(picker);

        Assert.Throws<ArgumentException>(() => valuePattern.SetValue(item.DeviceId));
        valuePattern.SetValue(item.DeviceId);
        Assert.Same(item, picker.GetValue(Property("Value")));
    }

    [WpfFact]
    public void SelectedDeviceDisconnects_RaisesDeviceLost_KeepsTheValue_AndShowsTheStateMessage()
    {
        var (picker, _) = CreateSut();
        var item = CreateItem(1);
        SetState(item, DeviceState.Available);
        items.Add(item);
        Load(picker);
        picker.SetValue(Property("Value"), item);
        var lost = 0;
        picker.AddHandler(RoutedEventField("DeviceLost"), new RoutedPropertyChangedEventHandler<TInfo?>((_, _) => lost++));

        SetState(item, DeviceState.Disconnected);

        Assert.Equal(1, lost);
        Assert.Same(item, picker.GetValue(Property("Value")));
        Assert.Equal(Miscellaneous.DeviceDisconnected, picker.GetValue(Property("SelectedStateMessage")));
    }

    [WpfFact]
    public void RefreshFails_RaisesDeviceErrorOnThePickerAndItsAncestors_AndDoesNotThrow()
    {
        var failure = new InvalidOperationException("enumeration failed");
        refresh = () => Task.FromException(failure);
        var (picker, _) = CreateSut();
        var host = new System.Windows.Controls.Border { Child = picker };
        var onPicker = new List<DeviceErrorRoutedEventArgs>();
        var onHost = new List<DeviceErrorRoutedEventArgs>();
        picker.AddHandler(DevicePickerEvents.DeviceErrorEvent, new EventHandler<DeviceErrorRoutedEventArgs>((_, e) => onPicker.Add(e)));
        host.AddHandler(DevicePickerEvents.DeviceErrorEvent, new EventHandler<DeviceErrorRoutedEventArgs>((_, e) => onHost.Add(e)));

        var exception = Record.Exception(() => Load(picker));

        Assert.Null(exception);
        var error = Assert.Single(onPicker);
        Assert.Same(failure, error.Exception);
        Assert.Equal(DevicePickerOperation.Refresh, error.Operation);
        Assert.Same(error, Assert.Single(onHost));
    }

    [WpfFact]
    public void DeviceErrorEvent_IsTheSharedEvent()
        => Assert.Same(DevicePickerEvents.DeviceErrorEvent, RoutedEventField("DeviceError"));

    protected abstract TService CreateService(
        ObservableCollection<TInfo> devices,
        Func<Task> refreshAsync);

    protected abstract TPicker CreatePicker(TService service);

    protected abstract TInfo CreateItem(int id);

    protected abstract void SetState(
        TInfo item,
        DeviceState state);

    private static void Load(TPicker picker)
        => picker.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));

    private static IValueProvider GetValuePattern(TPicker picker)
        => (IValueProvider)UIElementAutomationPeer
            .CreatePeerForElement(picker)
            .GetPattern(PatternInterface.Value);

    private static List<string> CallNames(TService service)
        => service.ReceivedCalls().Select(x => x.GetMethodInfo().Name).ToList();

    private static DependencyProperty Property(string name)
        => (DependencyProperty)typeof(TPicker)
            .GetField(name + "Property", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)!
            .GetValue(null)!;

    private static RoutedEvent RoutedEventField(string name)
        => (RoutedEvent)typeof(TPicker)
            .GetField(name + "Event", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy)!
            .GetValue(null)!;

    private (TPicker Picker, TService Service) CreateSut()
    {
        var service = CreateService(items, () => refresh());
        return (CreatePicker(service), service);
    }
}