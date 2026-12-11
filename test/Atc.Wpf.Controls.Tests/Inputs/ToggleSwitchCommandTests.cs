namespace Atc.Wpf.Controls.Tests.Inputs;

public sealed class ToggleSwitchCommandTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void Toggle_RunsCommandAndOnCommandWhenTurnedOn()
    {
        var command = new TestCommand();
        var onCommand = new TestCommand();
        var offCommand = new TestCommand();
        var sut = new ToggleSwitch { Command = command, OnCommand = onCommand, OffCommand = offCommand };

        sut.AutomationPeerToggle();

        Assert.True(sut.IsOn);
        Assert.Equal(1, command.Runs);
        Assert.Equal(1, onCommand.Runs);
        Assert.Equal(0, offCommand.Runs);

        sut.AutomationPeerToggle();

        Assert.False(sut.IsOn);
        Assert.Equal(2, command.Runs);
        Assert.Equal(1, offCommand.Runs);
    }

    [StaFact]
    public void OnCommand_ThatCannotRun_DisablesTheSwitchWhileItIsOff()
    {
        var onCommand = new TestCommand { CanRun = false };
        var sut = new ToggleSwitch { OnCommand = onCommand };

        Assert.False(sut.IsEnabled);

        sut.AutomationPeerToggle();

        Assert.False(sut.IsOn);
        Assert.Equal(0, onCommand.Runs);

        onCommand.CanRun = true;
        onCommand.RaiseCanExecuteChanged();

        Assert.True(sut.IsEnabled);
    }

    [StaFact]
    public void OffCommand_ThatCannotRun_DisablesTheSwitchOnlyWhileItIsOn()
    {
        var offCommand = new TestCommand { CanRun = false };
        var sut = new ToggleSwitch { OffCommand = offCommand };

        Assert.True(sut.IsEnabled);

        sut.AutomationPeerToggle();

        Assert.True(sut.IsOn);
        Assert.False(sut.IsEnabled);

        sut.AutomationPeerToggle();

        Assert.True(sut.IsOn);
        Assert.Equal(0, offCommand.Runs);
    }

    [StaFact]
    public void AutomationPeer_Toggle_OnCommandThatCannotRun_LeavesTheSwitchOff()
    {
        var onCommand = new TestCommand { CanRun = false };
        var sut = new ToggleSwitch { OnCommand = onCommand };
        var peer = (IToggleProvider)UIElementAutomationPeer.CreatePeerForElement(sut);

        peer.Toggle();

        Assert.False(sut.IsOn);
        Assert.Equal(0, onCommand.Runs);
    }

    private sealed class TestCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanRun { get; set; } = true;

        public int Runs { get; private set; }

        public bool CanExecute(object? parameter)
            => CanRun;

        public void Execute(object? parameter)
            => Runs++;

        public void RaiseCanExecuteChanged()
            => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}