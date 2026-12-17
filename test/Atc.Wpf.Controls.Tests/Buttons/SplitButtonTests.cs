namespace Atc.Wpf.Controls.Tests.Buttons;

public sealed class SplitButtonTests : IDisposable
{
    private const string Dictionary = "Buttons/SplitButton.xaml";

    private const string TemplateXaml = """
        <ControlTemplate
            xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
            xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
            xmlns:buttons="clr-namespace:Atc.Wpf.Controls.Buttons;assembly=Atc.Wpf.Controls"
            TargetType="buttons:SplitButton">
            <Grid>
                <StackPanel Orientation="Horizontal">
                    <Button x:Name="PART_ActionButton" Content="{TemplateBinding Content}" />
                    <Button x:Name="PART_DropdownButton" />
                </StackPanel>
                <Popup x:Name="PART_Popup">
                    <ContentPresenter Content="{TemplateBinding DropdownContent}" />
                </Popup>
            </Grid>
        </ControlTemplate>
        """;

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void AltDown_OpensTheDropdown()
    {
        var sut = CreateTemplated();

        var handled = SendSystemKey(sut, Key.Down);

        Assert.True(handled);
        Assert.True(sut.IsDropdownOpen);
    }

    [StaFact]
    public void AltUp_ClosesAnOpenDropdown()
    {
        var sut = CreateTemplated();
        sut.IsDropdownOpen = true;

        SendSystemKey(sut, Key.Up);

        Assert.False(sut.IsDropdownOpen);
    }

    [StaFact]
    public void F4_TogglesTheDropdown()
    {
        var sut = CreateTemplated();

        KeyPress.Send(sut, Key.F4);
        Assert.True(sut.IsDropdownOpen);

        KeyPress.Send(sut, Key.F4);
        Assert.False(sut.IsDropdownOpen);
    }

    [StaFact]
    public void Enter_RunsTheCommandAndRaisesClick()
    {
        var command = new TestCommand { CanRun = true };
        var sut = CreateTemplated(command);
        var clicks = 0;
        sut.Click += (_, _) => clicks++;

        KeyPress.Send(sut, Key.Enter);

        Assert.Equal(1, clicks);
        Assert.Equal(1, command.Runs);
    }

    [StaFact]
    public void Enter_CommandThatCannotRun_RaisesNoClick()
    {
        var command = new TestCommand { CanRun = false };
        var sut = CreateTemplated(command);
        var clicks = 0;
        sut.Click += (_, _) => clicks++;

        KeyPress.Send(sut, Key.Enter);

        Assert.Equal(0, clicks);
        Assert.Equal(0, command.Runs);
    }

    [StaFact]
    public void ActionButton_FollowsTheCommandsCanExecute()
    {
        var command = new TestCommand { CanRun = false };
        var sut = CreateTemplated(command);
        var actionButton = ThemedHost.Part<Button>(sut, "PART_ActionButton");

        Assert.False(actionButton.IsEnabled);

        command.CanRun = true;
        command.RaiseCanExecuteChanged();

        Assert.True(actionButton.IsEnabled);

        sut.Command = null;
        command.CanRun = false;
        command.RaiseCanExecuteChanged();

        Assert.True(actionButton.IsEnabled);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Enter_InTheDropdownContent_DoesNotRunThePrimaryAction(
        AtcLook look)
    {
        var command = new TestCommand { CanRun = true };
        var textBox = new TextBox();
        var sut = new SplitButton
        {
            Content = "Save",
            Command = command,
            DropdownContent = textBox,
        };
        var window = ThemedHost.Show(sut, ThemedHost.InLook(Dictionary, look), (typeof(SplitButton), "AtcApps.Styles.SplitButton"));

        try
        {
            sut.IsDropdownOpen = true;
            ThemedHost.Pump();
            var clicks = 0;
            sut.Click += (_, _) => clicks++;

            // The key reaches the split button through the popup.
            var reachedSplitButton = false;
            sut.AddHandler(Keyboard.KeyDownEvent, new KeyEventHandler((_, _) => reachedSplitButton = true), handledEventsToo: true);

            textBox.RaiseEvent(KeyPress.CreateArgs(Keyboard.KeyDownEvent, Key.Enter, textBox));

            Assert.True(reachedSplitButton);
            Assert.Equal(0, clicks);
            Assert.Equal(0, command.Runs);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void AutomationPeer_IsASplitButtonThatExpandsAndInvokes()
    {
        var command = new TestCommand { CanRun = true };
        var sut = CreateTemplated(command);

        var peer = UIElementAutomationPeer.CreatePeerForElement(sut);

        Assert.Equal(AutomationControlType.SplitButton, peer.GetAutomationControlType());

        var expandCollapse = Assert.IsAssignableFrom<IExpandCollapseProvider>(peer.GetPattern(PatternInterface.ExpandCollapse));
        Assert.Equal(ExpandCollapseState.Collapsed, expandCollapse.ExpandCollapseState);

        expandCollapse.Expand();
        Assert.True(sut.IsDropdownOpen);
        Assert.Equal(ExpandCollapseState.Expanded, expandCollapse.ExpandCollapseState);

        expandCollapse.Collapse();
        Assert.False(sut.IsDropdownOpen);

        var invoke = Assert.IsAssignableFrom<IInvokeProvider>(peer.GetPattern(PatternInterface.Invoke));
        invoke.Invoke();
        Assert.Equal(1, command.Runs);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void DropdownButton_InTheDefaultStyle_HasAName(AtcLook look)
    {
        var sut = new SplitButton { Content = "Save" };
        var window = ThemedHost.Show(sut, ThemedHost.InLook(Dictionary, look), (typeof(SplitButton), "AtcApps.Styles.SplitButton"));

        try
        {
            var dropdownButton = ThemedHost.Part<Button>(sut, "PART_DropdownButton");

            Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetName(dropdownButton)));
            Assert.NotNull(dropdownButton.ToolTip);
        }
        finally
        {
            window.Close();
        }
    }

    private static SplitButton CreateTemplated(ICommand? command = null)
    {
        var splitButton = new SplitButton
        {
            Content = "Save",
            Command = command,
            Template = (ControlTemplate)XamlReader.Parse(TemplateXaml),
        };

        splitButton.ApplyTemplate();
        return splitButton;
    }

    /// <summary>
    /// Sends a key pressed with Alt: WPF reports it as <see cref="Key.System"/> with the real key in
    /// <see cref="KeyEventArgs.SystemKey"/>.
    /// </summary>
    private static bool SendSystemKey(
        UIElement target,
        Key key)
    {
        var args = KeyPress.CreateArgs(Keyboard.KeyDownEvent, key, target);
        typeof(KeyEventArgs)
            .GetMethod("MarkSystem", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(args, parameters: null);

        Assert.Equal(Key.System, args.Key);
        Assert.Equal(key, args.SystemKey);

        target.RaiseEvent(args);
        return args.Handled;
    }

    private sealed class TestCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public bool CanRun { get; set; }

        public int Runs { get; private set; }

        public bool CanExecute(object? parameter)
            => CanRun;

        public void Execute(object? parameter)
            => Runs++;

        public void RaiseCanExecuteChanged()
            => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}