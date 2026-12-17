namespace Atc.Wpf.Controls.Tests.DataDisplay;

/// <summary>
/// The stepper is reached by keyboard and UI Automation: the active step is its single tab stop, the arrow keys move
/// between the steps and Enter or Space goes to one; UI Automation sees a list of steps with their position and
/// status. Changing the active step updates the steps in place, so the keyboard focus stays where it is.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class StepperTests
{
    private const string Dictionary = "DataDisplay/Stepper.xaml";

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ChangingTheActiveStep_UpdatesTheStepsInPlace(AtcLook look)
    {
        var sut = Create("Account", "Profile", "Confirm");
        var window = Show(sut, look);

        try
        {
            var before = Steps(sut);

            sut.GoToStep(2);

            Assert.Equal(before, Steps(sut));
            Assert.Equal(
                [StepperStepStatus.Completed, StepperStepStatus.Completed, StepperStepStatus.Active],
                sut.Items.Select(x => x.Status));
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TheActiveStep_IsTheOnlyTabStop_AndTheStepperIsNone(AtcLook look)
    {
        var sut = Create("Account", "Profile", "Confirm");
        sut.ActiveStepIndex = 1;
        var window = Show(sut, look);

        try
        {
            Assert.False(sut.Focusable);
            Assert.All(Steps(sut), x => Assert.True(x.Focusable));
            Assert.Equal([false, true, false], Steps(sut).Select(KeyboardNavigation.GetIsTabStop));

            sut.GoToStep(2);

            Assert.Equal([false, false, true], Steps(sut).Select(KeyboardNavigation.GetIsTabStop));
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void NotClickable_TheStepsAreNotFocusable_AndTheKeysDoNothing(
        AtcLook look)
    {
        var sut = Create("Account", "Profile", "Confirm");
        var window = Show(sut, look);

        try
        {
            sut.IsClickable = false;

            Assert.All(Steps(sut), x => Assert.False(x.Focusable));
            Assert.All(sut.Items, x => Assert.False(x.ResolvedIsClickable));

            KeyPress.Send(Steps(sut)[1], Key.Enter);

            Assert.Equal(0, sut.ActiveStepIndex);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Keyboard_TheArrowsMoveTheFocus_WithoutChangingTheActiveStep(
        AtcLook look)
    {
        var sut = Create("Account", "Profile", "Confirm");
        var window = Show(sut, look);

        try
        {
            var steps = Steps(sut);
            steps[0].Focus();

            KeyPress.Send(steps[0], Key.Right);

            Assert.True(steps[1].IsFocused);
            Assert.Equal(0, sut.ActiveStepIndex);

            KeyPress.Send(steps[1], Key.End);
            Assert.True(steps[2].IsFocused);

            KeyPress.Send(steps[2], Key.Right);
            Assert.True(steps[2].IsFocused);

            KeyPress.Send(steps[2], Key.Home);
            Assert.True(steps[0].IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic, Key.Enter)]
    [InlineData(AtcLook.Classic, Key.Space)]
    [InlineData(AtcLook.Fluent, Key.Enter)]
    [InlineData(AtcLook.Fluent, Key.Space)]
    public void Keyboard_EnterOrSpaceOnAStep_GoesToIt(
        AtcLook look,
        Key key)
    {
        var sut = Create("Account", "Profile", "Confirm");
        var changed = new List<int>();
        sut.StepChanged += (_, e) => changed.Add(e.NewIndex);
        var window = Show(sut, look);

        try
        {
            var steps = Steps(sut);
            steps[0].Focus();
            KeyPress.Send(steps[0], Key.Right);

            KeyPress.Send(steps[1], key);

            Assert.Equal(1, sut.ActiveStepIndex);
            Assert.Equal([1], changed);
            Assert.True(steps[1].IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Keyboard_RightToLeft_TheArrowsFollowTheLayout(AtcLook look)
    {
        var sut = Create("Account", "Profile", "Confirm");
        sut.FlowDirection = FlowDirection.RightToLeft;
        var window = Show(sut, look);

        try
        {
            var steps = Steps(sut);
            steps[1].Focus();

            KeyPress.Send(steps[1], Key.Left);

            Assert.True(steps[2].IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Keyboard_Vertical_UsesUpAndDown(AtcLook look)
    {
        var sut = Create("Account", "Profile", "Confirm");
        sut.Orientation = Orientation.Vertical;
        var window = Show(sut, look);

        try
        {
            var steps = Steps(sut);
            steps[0].Focus();

            KeyPress.Send(steps[0], Key.Right);
            Assert.True(steps[0].IsFocused);

            KeyPress.Send(steps[0], Key.Down);
            Assert.True(steps[1].IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// A vertical step shows its content; keys pressed there are the content's, even when it leaves them unhandled.
    /// </summary>
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Keyboard_KeysFromAStepsContent_AreLeftToTheContent(AtcLook look)
    {
        var content = new Border { Focusable = true, Height = 20 };
        var sut = Create("Account", "Profile");
        sut.Orientation = Orientation.Vertical;
        sut.Items[1].Content = content;
        var window = Show(sut, look);

        try
        {
            var steps = Steps(sut);
            steps[0].Focus();
            Assert.True(content.IsDescendantOf(steps[1]));

            KeyPress.Send(content, Key.Space);
            KeyPress.Send(content, Key.Enter);
            KeyPress.Send(content, Key.Up);

            Assert.Equal(0, sut.ActiveStepIndex);
            Assert.True(steps[0].IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Rebuilding_KeepsTheFocusOnTheSameStep(AtcLook look)
    {
        var sut = Create("Account", "Profile", "Confirm");
        var window = Show(sut, look);

        try
        {
            window.Activate();
            Steps(sut)[1].Focus();

            if (!Steps(sut)[1].IsKeyboardFocused)
            {
                Assert.Skip("The test window could not get the keyboard focus on this machine.");
            }

            sut.Orientation = Orientation.Vertical;

            Assert.True(Steps(sut)[1].IsKeyboardFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void GoToStep_KeepsAOneWayBinding()
    {
        var source = new StepSource { Index = 0 };
        var sut = Create("Account", "Profile", "Confirm");
        BindingOperations.SetBinding(sut, Stepper.ActiveStepIndexProperty, new Binding(nameof(StepSource.Index)) { Source = source, Mode = BindingMode.OneWay });

        sut.GoToStep(2);
        source.Index = 1;

        Assert.NotNull(BindingOperations.GetBindingExpression(sut, Stepper.ActiveStepIndexProperty));
        Assert.Equal(1, sut.ActiveStepIndex);
    }

    [StaFact]
    public void ActiveStepIndex_BindsTwoWayByDefault()
    {
        var source = new StepSource { Index = 0 };
        var sut = Create("Account", "Profile", "Confirm");
        BindingOperations.SetBinding(sut, Stepper.ActiveStepIndexProperty, new Binding(nameof(StepSource.Index)) { Source = source });

        sut.GoToStep(2);

        Assert.Equal(2, source.Index);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void UiAutomation_IsAListOfSteps_WithTheirPositionStatusAndSubtitle(
        AtcLook look)
    {
        var sut = Create("Account", "Profile", "Confirm");
        sut.Items[0].Subtitle = "Create your account";
        sut.Items[2].Status = StepperStepStatus.Error;
        sut.ActiveStepIndex = 1;
        var window = Show(sut, look);

        try
        {
            var peer = UIElementAutomationPeer.CreatePeerForElement(sut);
            var steps = peer.GetChildren();

            Assert.IsType<StepperAutomationPeer>(peer);
            Assert.Equal(AutomationControlType.List, peer.GetAutomationControlType());
            Assert.All(steps, x => Assert.Equal(AutomationControlType.ListItem, x.GetAutomationControlType()));
            Assert.Equal(["Account", "Profile", "Confirm"], steps.Select(x => x.GetName()), StringComparer.Ordinal);
            Assert.Equal([1, 2, 3], steps.Select(x => x.GetPositionInSet()));
            Assert.All(steps, x => Assert.Equal(3, x.GetSizeOfSet()));
            Assert.Equal(
                [
                    Atc.Wpf.Controls.Resources.Miscellaneous.StepStatusCompleted,
                    Atc.Wpf.Controls.Resources.Miscellaneous.StepStatusActive,
                    Atc.Wpf.Controls.Resources.Miscellaneous.StepStatusError,
                ],
                steps.Select(x => x.GetItemStatus()),
                StringComparer.Ordinal);
            Assert.Equal("Create your account", steps[0].GetHelpText());
            Assert.Equal(
                [false, true, false],
                steps.Select(x => ((ISelectionItemProvider)x.GetPattern(PatternInterface.SelectionItem)).IsSelected));

            // The number, check mark or "!" in the circle repeats the position and the status
            Assert.DoesNotContain(steps.SelectMany(x => x.GetChildren() ?? []), x => x.GetName() is "1" or "2" or "3" or "✓" or "!");

            var selection = (ISelectionProvider)peer.GetPattern(PatternInterface.Selection);
            Assert.False(selection.CanSelectMultiple);
            Assert.Single(selection.GetSelection());
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void UiAutomation_SelectingAStep_GoesToIt_UnlessStepChangingCancels(
        AtcLook look)
    {
        var sut = Create("Account", "Profile", "Confirm");
        var window = Show(sut, look);

        try
        {
            var steps = UIElementAutomationPeer.CreatePeerForElement(sut).GetChildren();

            ((ISelectionItemProvider)steps[2].GetPattern(PatternInterface.SelectionItem)).Select();
            Assert.Equal(2, sut.ActiveStepIndex);

            sut.StepChanging += (_, e) => e.Cancel = true;
            ((ISelectionItemProvider)steps[0].GetPattern(PatternInterface.SelectionItem)).Select();
            Assert.Equal(2, sut.ActiveStepIndex);

            sut.IsClickable = false;
            Assert.Throws<InvalidOperationException>(((ISelectionItemProvider)steps[1].GetPattern(PatternInterface.SelectionItem)).Select);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Announcement_NamesTheStepAndItsPosition()
    {
        var sut = Create("Account", string.Empty);

        Assert.Equal(
            string.Format(CultureInfo.CurrentCulture, Atc.Wpf.Controls.Resources.Miscellaneous.StepOfTitle3, 1, 2, "Account"),
            sut.GetStepAnnouncement(0));
        Assert.Equal(
            string.Format(CultureInfo.CurrentCulture, Atc.Wpf.Controls.Resources.Miscellaneous.StepOf2, 2, 2),
            sut.GetStepAnnouncement(1));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Rendering_AndChangingSteps_LogsNoBindingErrors(AtcLook look)
    {
        using var trace = BindingTraceCapture.Start();
        var sut = Create("Account", "Profile", "Confirm");
        sut.Items[0].IconContent = "A";
        sut.Items[1].Content = "Details";
        sut.Items[2].Status = StepperStepStatus.Error;
        var window = Show(sut, look);

        try
        {
            sut.GoToStep(1);
            sut.Orientation = Orientation.Vertical;
            sut.GoToStep(2);
            ThemedHost.Pump();

            Assert.True(
                trace.Events.Count == 0,
                string.Join(Environment.NewLine, trace.Events.Select(x => $"{x.Id}: {x.Message}")));
        }
        finally
        {
            window.Close();
        }
    }

    private static Stepper Create(params string[] titles)
    {
        var sut = new Stepper();

        foreach (var title in titles)
        {
            sut.Items.Add(new StepperItem { Title = title });
        }

        return sut;
    }

    private static List<StepperStepPresenter> Steps(Stepper sut)
        => Enumerable.Range(0, sut.Items.Count)
            .Select(i => Assert.IsType<StepperStepPresenter>(sut.GetStepPresenter(i)))
            .ToList();

    private static Window Show(
        Stepper sut,
        AtcLook look)
        => ThemedHost.Show(sut, ThemedHost.InLook(Dictionary, look), (typeof(Stepper), "AtcApps.Styles.Stepper"));

    private sealed class StepSource : INotifyPropertyChanged
    {
        private int index;

        public event PropertyChangedEventHandler? PropertyChanged;

        public int Index
        {
            get => index;
            set
            {
                index = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Index)));
            }
        }
    }
}