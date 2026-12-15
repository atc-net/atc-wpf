namespace Atc.Wpf.Hardware.Tests.Pickers;

/// <summary>
/// <c>DetectInUseState</c> probes a port the user picks in the drop-down, before <c>Value</c> changes, and never a
/// value the application sets: the application may hold that port, and an open it did not ask for can reset a board.
/// </summary>
public sealed class SerialPortPickerTests
{
    private readonly ObservableCollection<SerialPortInfo> ports = [];
    private readonly ISerialPortService service = Substitute.For<ISerialPortService>();

    public SerialPortPickerTests()
    {
        service.Ports.Returns(ports);
        service.RefreshAsync().Returns(Task.CompletedTask);
    }

    [WpfFact]
    public async Task DetectInUseState_AValueChangedHandlerThatOpensThePort_GetsNoInUseMark()
    {
        // Arrange: the application opens the port as soon as it is selected; the port is then in use, by it.
        var port = AvailablePort();
        service.ProbeInUseAsync(port).Returns(false);
        var picker = new SerialPortPicker(service) { DetectInUseState = true };
        Realize(picker);
        picker.ValueChanged += (_, _) => service.ProbeInUseAsync(port).Returns(true);

        // Act
        await PickAsync(picker, port);
        await SettleAsync();

        // Assert
        Assert.Equal(DeviceState.Available, port.State);
        Assert.Equal(string.Empty, picker.SelectedStateMessage);
        _ = service.Received(1).ProbeInUseAsync(port);
    }

    [WpfFact]
    public async Task DetectInUseState_AUserPickOfAPortAnotherApplicationHolds_IsMarkedBeforeValueChanged()
    {
        // Arrange
        var port = AvailablePort();
        service.ProbeInUseAsync(port).Returns(true);
        var picker = new SerialPortPicker(service) { DetectInUseState = true };
        Realize(picker);
        DeviceState? stateAtValueChanged = null;
        string? messageAtValueChanged = null;
        picker.ValueChanged += (_, _) =>
        {
            stateAtValueChanged = port.State;
            messageAtValueChanged = picker.SelectedStateMessage;
        };

        // Act
        await PickAsync(picker, port);

        // Assert
        Assert.Equal(DeviceState.InUse, stateAtValueChanged);
        Assert.Equal(Miscellaneous.DeviceInUse, messageAtValueChanged);
        Assert.Equal(DeviceState.InUse, port.State);
        _ = service.Received(1).ProbeInUseAsync(port);
    }

    [WpfFact]
    public async Task DetectInUseState_AValueSetByCode_IsNotProbed()
    {
        // Arrange
        var port = AvailablePort();
        service.ProbeInUseAsync(port).Returns(true);
        var picker = new SerialPortPicker(service) { DetectInUseState = true };
        Realize(picker);

        // Act
        picker.Value = port;
        await SettleAsync();

        // Assert
        Assert.Same(port, picker.PartComboBox.SelectedItem);
        Assert.Equal(DeviceState.Available, port.State);
        _ = service.DidNotReceive().ProbeInUseAsync(Arg.Any<SerialPortInfo>());
    }

    [WpfFact]
    public async Task DetectInUseState_AValueSelectedBySelectedDeviceId_IsNotProbed()
    {
        // Arrange
        var port = AvailablePort();
        service.ProbeInUseAsync(port).Returns(true);
        var picker = new SerialPortPicker(service) { DetectInUseState = true };
        Realize(picker);

        // Act
        picker.SelectedDeviceId = port.DeviceId;
        await SettleAsync();

        // Assert
        Assert.Same(port, picker.Value);
        Assert.Equal(DeviceState.Available, port.State);
        _ = service.DidNotReceive().ProbeInUseAsync(Arg.Any<SerialPortInfo>());
    }

    [WpfFact]
    public async Task DetectInUseState_Loaded_DoesNotProbeTheValueTheApplicationSet()
    {
        // Arrange
        var port = AvailablePort();
        service.ProbeInUseAsync(port).Returns(true);
        var picker = new SerialPortPicker(service) { Value = port, DetectInUseState = true };
        Realize(picker);

        // Act
        picker.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        await SettleAsync();

        // Assert
        Assert.Equal(DeviceState.Available, port.State);
        _ = service.DidNotReceive().ProbeInUseAsync(Arg.Any<SerialPortInfo>());
    }

    [WpfFact]
    public async Task DetectInUseState_AUserPickProbedFree_StaysAvailable()
    {
        // Arrange
        var port = AvailablePort();
        service.ProbeInUseAsync(port).Returns(false);
        var picker = new SerialPortPicker(service) { DetectInUseState = true };
        Realize(picker);

        // Act
        await PickAsync(picker, port);

        // Assert
        Assert.Equal(DeviceState.Available, port.State);
        _ = service.Received(1).ProbeInUseAsync(port);
    }

    [WpfFact]
    public async Task DetectInUseState_ADisconnectedPortProbedInUse_StaysDisconnected()
    {
        // Arrange
        var port = AvailablePort();
        port.State = DeviceState.Disconnected;
        service.ProbeInUseAsync(port).Returns(true);
        var picker = new SerialPortPicker(service) { DetectInUseState = true };
        Realize(picker);

        // Act
        await PickAsync(picker, port);

        // Assert
        Assert.Equal(DeviceState.Disconnected, port.State);
    }

    [WpfFact]
    public async Task DetectInUseState_AProbeThatFails_SelectsThePortAndKeepsItsState()
    {
        // Arrange
        var port = AvailablePort();
        service.ProbeInUseAsync(port).Returns(Task.FromException<bool>(new UnauthorizedAccessException("denied")));
        var picker = new SerialPortPicker(service) { DetectInUseState = true };
        Realize(picker);

        // Act
        await PickAsync(picker, port);

        // Assert
        Assert.Same(port, picker.Value);
        Assert.Equal(DeviceState.Available, port.State);
    }

    [WpfFact]
    public async Task DetectInUseState_AProbeThatTakesTooLong_SelectsThePortWithoutAMark_AndItsLateAnswerIsIgnored()
    {
        // Arrange
        var port = AvailablePort();
        var answer = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        service.ProbeInUseAsync(port).Returns(answer.Task);
        var picker = new SerialPortPicker(service) { DetectInUseState = true, InUseProbeTimeLimit = TimeSpan.FromMilliseconds(100) };
        Realize(picker);

        // Act
        await PickAsync(picker, port);
        answer.SetResult(true);
        await SettleAsync();

        // Assert: the late "in use" may be this application's own open, made once the port was selected.
        Assert.Same(port, picker.Value);
        Assert.Equal(DeviceState.Available, port.State);
    }

    [WpfFact]
    public async Task DetectInUseState_APickWhileAnotherIsProbed_Wins()
    {
        // Arrange
        var first = AvailablePort(1);
        var second = AvailablePort(2);
        var firstAnswer = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        service.ProbeInUseAsync(first).Returns(firstAnswer.Task);
        service.ProbeInUseAsync(second).Returns(false);
        var picker = new SerialPortPicker(service) { DetectInUseState = true };
        Realize(picker);
        var values = new List<SerialPortInfo?>();
        picker.ValueChanged += (_, e) => values.Add(e.NewValue);

        // Act
        UserPick(picker, first);
        await PickAsync(picker, second);
        firstAnswer.SetResult(true);
        await SettleAsync();

        // Assert
        Assert.Same(second, picker.Value);
        Assert.Equal([second], values);
        Assert.Equal(DeviceState.Available, first.State);
    }

    [WpfFact]
    public async Task DetectInUseState_AValueSetByCodeWhileAPickIsProbed_Wins()
    {
        // Arrange
        var picked = AvailablePort(1);
        var setByCode = AvailablePort(2);
        var answer = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        service.ProbeInUseAsync(picked).Returns(answer.Task);
        var picker = new SerialPortPicker(service) { DetectInUseState = true };
        Realize(picker);

        // Act
        UserPick(picker, picked);
        picker.Value = setByCode;
        answer.SetResult(false);
        await SettleAsync();

        // Assert
        Assert.Same(setByCode, picker.Value);
        Assert.Same(setByCode, picker.PartComboBox.SelectedItem);
    }

    [WpfFact]
    public async Task DetectInUseState_APickThatLeavesTheListWhileItIsProbed_KeepsTheValue_AndTheDropDownShowsItAgain()
    {
        // Arrange
        var current = AvailablePort(1);
        var picked = AvailablePort(2);
        var answer = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        service.ProbeInUseAsync(picked).Returns(answer.Task);
        var picker = new SerialPortPicker(service) { Value = current, DetectInUseState = true };
        Realize(picker);

        // Act
        UserPick(picker, picked);
        ports.Remove(picked);
        answer.SetResult(false);
        await SettleAsync();

        // Assert
        Assert.Same(current, picker.Value);
        Assert.Same(current, picker.PartComboBox.SelectedItem);
    }

    [WpfFact]
    public async Task DetectInUseState_APortMarkedInUseAndPickedAgainLater_IsAvailableOnceProbedFree()
    {
        // Arrange: the other application has closed the port meanwhile; the mark must not stay until the port is unplugged.
        var port = AvailablePort(1);
        var other = AvailablePort(2);
        service.ProbeInUseAsync(port).Returns(true);
        service.ProbeInUseAsync(other).Returns(false);
        var picker = new SerialPortPicker(service) { DetectInUseState = true };
        Realize(picker);
        await PickAsync(picker, port);
        Assert.Equal(DeviceState.InUse, port.State);
        await PickAsync(picker, other);

        // Act
        service.ProbeInUseAsync(port).Returns(false);
        await PickAsync(picker, port);

        // Assert
        Assert.Equal(DeviceState.Available, port.State);
        Assert.Equal(string.Empty, picker.SelectedStateMessage);
    }

    /// <summary>
    /// The drop-down's own selection code makes this pick (a key on the closed drop-down), not the test: it must keep
    /// the binding that makes the drop-down follow Value.
    /// </summary>
    [WpfFact]
    public async Task DetectInUseState_AUserPickWithTheKeyboard_IsMarkedBeforeValueChanged_AndTheDropDownStillFollowsValue()
    {
        // Arrange
        var first = AvailablePort(1);
        var second = AvailablePort(2);
        service.ProbeInUseAsync(second).Returns(true);
        var picker = new SerialPortPicker(service) { Value = first, DetectInUseState = true };
        Realize(picker);
        DeviceState? stateAtValueChanged = null;
        picker.ValueChanged += (_, _) => stateAtValueChanged = second.State;

        // Act
        KeyPress.Send(picker.PartComboBox, System.Windows.Input.Key.Down);
        await WaitForValueAsync(picker, second);
        picker.Value = first;

        // Assert
        Assert.Equal(DeviceState.InUse, stateAtValueChanged);
        Assert.Same(first, picker.PartComboBox.SelectedItem);
        _ = service.Received(1).ProbeInUseAsync(second);
        _ = service.DidNotReceive().ProbeInUseAsync(first);
    }

    [WpfFact]
    [SuppressMessage("Major Code Smell", "S1215:\"GC.Collect\" should not be called", Justification = "Finalizes the faulted probe so an unobserved exception would be raised.")]
    public async Task DetectInUseState_AProbeThatFailsAfterItsTimeLimit_IsNotReportedAsUnobserved()
    {
        // Arrange
        var port = AvailablePort();
        var answer = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        service.ProbeInUseAsync(port).Returns(answer.Task);
        var picker = new SerialPortPicker(service) { DetectInUseState = true, InUseProbeTimeLimit = TimeSpan.FromMilliseconds(100) };
        Realize(picker);
        var unobserved = new List<Exception>();
        EventHandler<UnobservedTaskExceptionEventArgs> onUnobserved = (_, e) =>
        {
            lock (unobserved)
            {
                unobserved.AddRange(e.Exception.Flatten().InnerExceptions.Where(ex => ex.Message == "The port went away."));
            }
        };
        TaskScheduler.UnobservedTaskException += onUnobserved;

        try
        {
            // Act
            await PickAsync(picker, port);
            answer.SetException(new InvalidOperationException("The port went away."));
            await SettleAsync();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            // Assert
            Assert.Same(port, picker.Value);

            lock (unobserved)
            {
                Assert.Empty(unobserved);
            }
        }
        finally
        {
            TaskScheduler.UnobservedTaskException -= onUnobserved;
        }
    }

    [WpfFact]
    public void WithoutDetectInUseState_AUserPick_IsSelectedAtOnceWithoutAProbe()
    {
        // Arrange
        var port = AvailablePort();
        var picker = new SerialPortPicker(service);
        Realize(picker);

        // Act
        UserPick(picker, port);

        // Assert
        Assert.Same(port, picker.Value);
        _ = service.DidNotReceive().ProbeInUseAsync(Arg.Any<SerialPortInfo>());
    }

    [WpfFact]
    public void AValueSetByCode_IsShownInTheDropDown_AndClearingItClearsTheDropDown()
    {
        // Arrange
        var port = AvailablePort();
        var picker = new SerialPortPicker(service);
        Realize(picker);

        // Act & Assert
        picker.Value = port;
        Assert.Same(port, picker.PartComboBox.SelectedItem);
        picker.Value = null;
        Assert.Null(picker.PartComboBox.SelectedItem);
    }

    [WpfFact]
    public async Task AValueSetByCodeThatIsNotListed_IsKept()
    {
        // Arrange
        var listed = AvailablePort(1);
        var unlisted = new SerialPortInfo("port-9", "COM9", "Port 9", vendorId: null, productId: null);
        var picker = new SerialPortPicker(service) { Value = listed };
        Realize(picker);

        // Act
        picker.Value = unlisted;
        await SettleAsync();

        // Assert
        Assert.Same(unlisted, picker.Value);
    }

    [WpfFact]
    public async Task TheSelectedPortTakenOutOfTheList_ClearsTheValue()
    {
        // Arrange
        var port = AvailablePort(1);
        var picker = new SerialPortPicker(service) { Value = port };
        Realize(picker);

        // Act
        ports.Remove(port);
        await SettleAsync();

        // Assert
        Assert.Null(picker.Value);
    }

    /// <summary>
    /// Lays the picker out and lets the dispatcher run, so its drop-down's bindings to the picker are live. Each test
    /// runs on a thread of its own and draws the default template's status dots with the shared, frozen brushes of
    /// <c>DeviceStateToBrushConverter.Instance</c>.
    /// </summary>
    private static void Realize(SerialPortPicker picker)
    {
        picker.Measure(new Size(400, 100));
        picker.Arrange(new Rect(0, 0, 400, 100));
        DispatcherPump.Idle();
        Assert.NotNull(picker.PartComboBox.ItemsSource);
    }

    /// <summary>
    /// Picks a port in the drop-down as a click or a key in it does: the selector sets its selection as a current
    /// value, which keeps the binding that makes it follow <c>Value</c> (the property's setter would replace it).
    /// </summary>
    private static void UserPick(
        SerialPortPicker picker,
        SerialPortInfo port)
        => picker.PartComboBox.SetCurrentValue(System.Windows.Controls.Primitives.Selector.SelectedItemProperty, port);

    /// <summary>
    /// Picks a port in the drop-down, as the user does, and waits until it is the picker's value.
    /// </summary>
    private static Task PickAsync(
        SerialPortPicker picker,
        SerialPortInfo port)
    {
        Assert.Contains(port, picker.PartComboBox.Items.Cast<SerialPortInfo>());
        UserPick(picker, port);
        return WaitForValueAsync(picker, port);
    }

    private static async Task WaitForValueAsync(
        SerialPortPicker picker,
        SerialPortInfo port)
    {
        var deadline = DateTime.UtcNow.AddSeconds(10);

        while (!ReferenceEquals(picker.Value, port))
        {
            Assert.True(DateTime.UtcNow < deadline, "The pick did not reach Value in time.");
            await Task.Delay(10, TestContext.Current.CancellationToken);
        }
    }

    /// <summary>
    /// Lets probes that are still running end, and the dispatcher run what they posted.
    /// </summary>
    private static async Task SettleAsync()
    {
        await Task.Delay(200, TestContext.Current.CancellationToken);
        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
    }

    private SerialPortInfo AvailablePort(int id = 1)
    {
        var port = new SerialPortInfo($"port-{id}", $"COM{id}", $"Port {id}", vendorId: null, productId: null)
        {
            State = DeviceState.Available,
        };
        ports.Add(port);
        return port;
    }
}