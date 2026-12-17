namespace Atc.Wpf.Controls.Tests.Buttons;

/// <summary>
/// The look and behaviour options shared by <see cref="IconButton"/> and <see cref="IconToggleButton"/>: where the
/// label is, the shape, the background, a badge, a busy spinner (also while an async command runs), a click that must be
/// confirmed, a button that repeats while held, and toggles grouped like radio buttons.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class IconButtonOptionsTests : IDisposable
{
    public IconButtonOptionsTests()
    {
        // pack://application URIs need the Application type initialized.
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void Defaults_KeepTodaysLookAndBehaviour()
    {
        var button = new IconButton();
        var toggle = new IconToggleButton();

        Assert.Equal(IconLabelPlacement.Right, button.LabelPlacement);
        Assert.Equal(IconButtonShape.Rounded, button.Shape);
        Assert.Equal(IconButtonAppearance.Ghost, button.Appearance);
        Assert.Equal(2d, button.IconStrokeThickness);
        Assert.Null(button.Badge);
        Assert.False(button.IsBusy);
        Assert.False(button.IsActualBusy);
        Assert.False(button.ConfirmClick);
        Assert.Equal(3000, button.ConfirmTimeout);
        Assert.False(button.IsRepeating);
        Assert.Equal(ClickMode.Release, button.ClickMode);

        Assert.Equal(IconLabelPlacement.Right, toggle.LabelPlacement);
        Assert.Equal(IconButtonShape.Rounded, toggle.Shape);
        Assert.Equal(IconButtonAppearance.Ghost, toggle.Appearance);
        Assert.Equal(IconToggleConfirm.Never, toggle.ConfirmWhen);
        Assert.Null(toggle.GroupName);
    }

    [StaFact]
    public void ABusyButton_IgnoresClicks()
    {
        var runs = 0;
        var sut = new IconButton { Kind = IconButtonKind.Save, Command = new Atc.XamlToolkit.Command.RelayCommand(() => runs++), IsBusy = true };

        Click(sut);

        Assert.True(sut.IsActualBusy);
        Assert.Equal(0, runs);

        sut.IsBusy = false;
        Click(sut);

        Assert.False(sut.IsActualBusy);
        Assert.Equal(1, runs);
    }

    [StaFact]
    public void AButton_IsBusyWhileItsAsyncCommandRuns()
    {
        var running = new TaskCompletionSource();
        var sut = new IconButton { Kind = IconButtonKind.Refresh, Command = new Atc.XamlToolkit.Command.RelayCommandAsync(() => running.Task) };

        Click(sut);

        Assert.True(sut.IsActualBusy);

        running.SetResult();
        Pump();

        Assert.False(sut.IsActualBusy);
    }

    [StaFact]
    public void AConfirmedClick_RunsOnlyOnTheSecondClick_AndAsksInRed()
        => InEnglish(() =>
        {
            var runs = 0;
            var sut = new IconButton { Kind = IconButtonKind.Delete, ConfirmClick = true, Command = new Atc.XamlToolkit.Command.RelayCommand(() => runs++) };

            Click(sut);

            Assert.Equal(0, runs);
            Assert.True(sut.IsConfirming);
            Assert.Equal("Click again to confirm", sut.ActualLabel);
            Assert.Same(IconBrushes.Bad, sut.ActualIconBrush);

            Click(sut);

            Assert.Equal(1, runs);
            Assert.False(sut.IsConfirming);
            Assert.Equal("Delete", sut.ActualLabel);
        });

    [StaFact]
    public void AnOwnConfirmLabel_WinsOverTheTranslatedOne()
    {
        var sut = new IconButton { Kind = IconButtonKind.Delete, ConfirmClick = true, ConfirmLabel = "Really delete?" };

        Click(sut);

        Assert.Equal("Really delete?", sut.ActualLabel);
    }

    [StaFact]
    public void AnUnconfirmedClick_IsForgottenAfterTheTimeout()
    {
        var runs = 0;
        var sut = new IconButton { ConfirmClick = true, ConfirmTimeout = 1, Command = new Atc.XamlToolkit.Command.RelayCommand(() => runs++) };

        Click(sut);
        PumpFor(TimeSpan.FromMilliseconds(100));

        Assert.False(sut.IsConfirming);

        Click(sut);

        Assert.Equal(0, runs);
        Assert.True(sut.IsConfirming);
    }

    [StaFact]
    public void ARepeatingButton_ClicksWhenPressed()
    {
        var sut = new IconButton { IsRepeating = true };

        Assert.Equal(ClickMode.Press, sut.ClickMode);

        sut.IsRepeating = false;

        Assert.Equal(ClickMode.Release, sut.ClickMode);
    }

    [StaFact]
    public void TogglesInAGroup_AreOnOneAtATime_AndTheOneOnStaysOn()
    {
        var left = new IconToggleButton { GroupName = "Align" };
        var centre = new IconToggleButton { GroupName = "Align" };
        var other = new IconToggleButton { GroupName = "Tools", IsOn = true };
        var free = new IconToggleButton { IsOn = true };
        _ = new StackPanel { Children = { left, centre, other, free } };

        Toggle(left);

        Assert.True(left.IsOn);

        Toggle(centre);

        Assert.False(left.IsOn);
        Assert.True(centre.IsOn);
        Assert.True(other.IsOn);
        Assert.True(free.IsOn);

        Toggle(centre);

        Assert.True(centre.IsOn);
    }

    [StaFact]
    public void ATurnOffThatMustBeConfirmed_NeedsASecondClick_ButTurningOnDoesNot()
    {
        var sut = new IconToggleButton { Kind = IconToggleKind.Power, ConfirmWhen = IconToggleConfirm.TurningOff };

        Toggle(sut);

        Assert.True(sut.IsOn);
        Assert.False(sut.IsConfirming);

        Toggle(sut);

        Assert.True(sut.IsOn);
        Assert.True(sut.IsConfirming);

        Toggle(sut);

        Assert.False(sut.IsOn);
        Assert.False(sut.IsConfirming);
    }

    [StaFact]
    public void ABusyToggle_IgnoresClicks()
    {
        var sut = new IconToggleButton { IsBusy = true };

        Toggle(sut);

        Assert.True(sut.IsActualBusy);
        Assert.False(sut.IsOn);
    }

    [StaTheory]
    [InlineData(IconButtonAppearance.Ghost, IconButtonShape.Rounded, IconLabelPlacement.Right, AtcLook.Classic)]
    [InlineData(IconButtonAppearance.Subtle, IconButtonShape.Square, IconLabelPlacement.Left, AtcLook.Classic)]
    [InlineData(IconButtonAppearance.Outlined, IconButtonShape.Circle, IconLabelPlacement.Bottom, AtcLook.Classic)]
    [InlineData(IconButtonAppearance.Filled, IconButtonShape.Rounded, IconLabelPlacement.Top, AtcLook.Classic)]
    [InlineData(IconButtonAppearance.Ghost, IconButtonShape.Rounded, IconLabelPlacement.Right, AtcLook.Fluent)]
    [InlineData(IconButtonAppearance.Subtle, IconButtonShape.Square, IconLabelPlacement.Left, AtcLook.Fluent)]
    [InlineData(IconButtonAppearance.Outlined, IconButtonShape.Circle, IconLabelPlacement.Bottom, AtcLook.Fluent)]
    [InlineData(IconButtonAppearance.Filled, IconButtonShape.Rounded, IconLabelPlacement.Top, AtcLook.Fluent)]
    public void EveryLook_HasATemplate_WithTheLabelWhereAsked(
        IconButtonAppearance appearance,
        IconButtonShape shape,
        IconLabelPlacement placement,
        AtcLook look)
    {
        var button = Realize(new IconButton { Kind = IconButtonKind.Save, Appearance = appearance, Shape = shape, LabelPlacement = placement }, "IconButton", look);
        var toggle = Realize(new IconToggleButton { Appearance = appearance, Shape = shape, LabelPlacement = placement }, "IconToggleButton", look);
        var rounded = look == AtcLook.Fluent ? 4 : 3;

        foreach (var control in new Control[] { button, toggle })
        {
            var label = (TextBlock)control.Template.FindName("Label", control);
            Assert.Equal((Dock)Enum.Parse(typeof(Dock), placement.ToString()), DockPanel.GetDock(label));
            var root = (Border)control.Template.FindName("Root", control);
            Assert.Equal(shape == IconButtonShape.Square ? 0 : shape == IconButtonShape.Circle ? 1000 : rounded, root.CornerRadius.TopLeft);
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ABadge_IsShownOnlyWhenSet_AndAnEmptyBadgeIsADot(AtcLook look)
    {
        var sut = Realize(new IconButton { Kind = IconButtonKind.Email }, "IconButton", look);
        var badge = (Border)sut.Template.FindName("Badge", sut);

        Assert.Equal(Visibility.Collapsed, badge.Visibility);

        sut.Badge = 3;

        Assert.Equal(Visibility.Visible, badge.Visibility);
        Assert.Same(IconBrushes.Bad, badge.Background);

        sut.Badge = string.Empty;

        Assert.Equal(Visibility.Visible, badge.Visibility);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void WhileBusy_TheSpinnerReplacesTheIcon(AtcLook look)
    {
        var sut = Realize(new IconButton { Kind = IconButtonKind.Save }, "IconButton", look);
        var icon = (Viewbox)sut.Template.FindName("IconBox", sut);
        var spinner = (Viewbox)sut.Template.FindName("BusyBox", sut);

        Assert.Equal(Visibility.Collapsed, spinner.Visibility);

        sut.IsBusy = true;

        Assert.Equal(Visibility.Visible, spinner.Visibility);
        Assert.Equal(Visibility.Hidden, icon.Visibility);
    }

    private static T Realize<T>(
        T control,
        string name,
        AtcLook look)
        where T : Control
    {
        var dictionary = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/Atc.Wpf.Controls;component/{ThemedHost.InLook($"Buttons/{name}.xaml", look)}", UriKind.Absolute),
        };

        if (look == AtcLook.Fluent)
        {
            // The Fluent corners and paddings come from the Fluent sizes of Atc.Wpf.Theming.
            control.Resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("pack://application:,,,/Atc.Wpf.Theming;component/Styles/Fluent/Sizes.xaml", UriKind.Absolute),
            });
        }

        control.Style = (Style)dictionary[$"AtcApps.Styles.{name}"];
        control.ApplyTemplate();
        control.Measure(new Size(300, 100));
        control.Arrange(new Rect(0, 0, 300, 100));
        control.UpdateLayout();
        return control;
    }

    private static void Click(IconButton button)
    {
        ((IInvokeProvider)new ButtonAutomationPeer(button).GetPattern(PatternInterface.Invoke)!).Invoke();
        Pump();
    }

    private static void Toggle(IconToggleButton toggle)
        => ((IToggleProvider)new ToggleButtonAutomationPeer(toggle).GetPattern(PatternInterface.Toggle)!).Toggle();

    private static void Pump()
        => Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ContextIdle);

    private static void PumpFor(TimeSpan duration)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer { Interval = duration };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            frame.Continue = false;
        };
        timer.Start();
        Dispatcher.PushFrame(frame);
    }

    private static void InEnglish(Action test)
    {
        var culture = CultureInfo.CurrentUICulture;

        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo("en-US");
            test();
        }
        finally
        {
            CultureInfo.CurrentUICulture = culture;
        }
    }
}