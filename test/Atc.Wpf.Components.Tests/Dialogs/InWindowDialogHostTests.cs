namespace Atc.Wpf.Components.Tests.Dialogs;

/// <summary>
/// <see cref="InWindowDialog"/>.Service hands a <see cref="FlyoutHost"/> to an <see cref="InWindowDialogService"/>
/// while the host is loaded, and an input dialog can refuse a text with an error under the box.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class InWindowDialogHostTests
{
    [StaFact]
    public void A_host_with_the_service_attached_shows_its_questions_in_itself()
    {
        using var window = FlyoutWindow.Show();
        var sut = new InWindowDialogService();

        InWindowDialog.SetService(window.Host, sut);
        var task = sut.ShowConfirmation("Users", "Remove Ann?", defaultToNo: true);

        var flyout = TopFlyout(window.Host);
        Assert.Equal("Users", flyout.Header);
        Click(flyout, DialogBoxButton.Affirmative);
        Assert.True(Result(task));
        Assert.Same(window.Host, sut.Host);
    }

    [StaFact]
    public void Until_the_host_loads_the_dialogs_are_shown_by_the_fallback_service()
    {
        var fallback = Substitute.For<IDialogService>();
        fallback.ShowConfirmation("Users", "Remove Ann?", Arg.Any<CancellationToken>()).Returns(true);
        var sut = new InWindowDialogService(new FlyoutService(), fallback);
        var host = new FlyoutHost();

        InWindowDialog.SetService(host, sut);

        Assert.True(sut.ShowConfirmation("Users", "Remove Ann?").Result);
        Assert.Null(sut.Host);

        using var window = FlyoutWindow.Show();
        ((Grid)window.Window.Content).Children.Add(host);
        Assert.True(FlyoutWindow.WaitUntil(() => host.IsLoaded), "The host did not load.");

        var task = sut.ShowConfirmation("Users", "Remove Bo?");
        Click(TopFlyout(host), DialogBoxButton.Negative);

        Assert.False(Result(task));
        Assert.Same(host, sut.Host);
        _ = fallback.Received(1).ShowConfirmation(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [StaFact]
    public void Unloading_the_host_answers_its_open_questions_like_Escape_and_lets_go_of_it()
    {
        var fallback = Substitute.For<IDialogService>();
        fallback.ShowConfirmation("Users", "Remove Cy?", Arg.Any<CancellationToken>()).Returns(true);
        var flyoutService = new FlyoutService();
        var sut = new InWindowDialogService(flyoutService, fallback);
        using var window = FlyoutWindow.Show();
        InWindowDialog.SetService(window.Host, sut);

        var confirmation = sut.ShowConfirmation("Users", "Remove Ann?");
        var input = sut.ShowInput("Users", "Name", "Bo");
        _ = TopFlyout(window.Host);
        Assert.Equal(2, flyoutService.OpenFlyoutCount);

        ((Grid)window.Window.Content).Children.Remove(window.Host);

        Assert.False(Result(confirmation));
        Assert.Null(Result(input));
        Assert.Equal(0, flyoutService.OpenFlyoutCount);
        Assert.Empty(window.Host.Items);
        Assert.Null(sut.Host);

        // The next question goes to the fallback service until a host loads again.
        Assert.True(sut.ShowConfirmation("Users", "Remove Cy?").Result);
    }

    /// <summary>
    /// A tab switched away and back unloads and loads the host: the question on it waits for the user to come back.
    /// </summary>
    [StaFact]
    public void A_question_on_a_tab_switched_away_and_back_stays_open()
    {
        using var window = FlyoutWindow.Show();
        var sut = new InWindowDialogService(new FlyoutService(), Substitute.For<IDialogService>());
        var (tabs, host) = PutHostOnFirstTab(window);
        InWindowDialog.SetService(host, sut);

        var task = sut.ShowConfirmation("Users", "Remove Ann?");
        var flyout = TopFlyout(host);
        tabs.SelectedIndex = 1;
        Assert.True(FlyoutWindow.WaitUntil(() => !host.IsLoaded), "The host on the first tab did not unload.");
        FlyoutWindow.Pump();

        Assert.False(task.IsCompleted);

        tabs.SelectedIndex = 0;
        Assert.True(FlyoutWindow.WaitUntil(() => host.IsLoaded), "The host on the first tab did not load again.");
        Click(flyout, DialogBoxButton.Affirmative);

        Assert.True(Result(task));
        Assert.Same(host, sut.Host);
    }

    /// <summary>
    /// The window closing while the tab is away answers the question like Escape: no Unloaded comes for it then.
    /// </summary>
    [StaFact]
    public void A_question_on_a_tab_switched_away_is_answered_like_Escape_when_its_window_closes()
    {
        using var window = FlyoutWindow.Show();
        var sut = new InWindowDialogService(new FlyoutService(), Substitute.For<IDialogService>());
        var (tabs, host) = PutHostOnFirstTab(window);
        InWindowDialog.SetService(host, sut);

        var task = sut.ShowConfirmation("Users", "Remove Ann?");
        _ = TopFlyout(host);
        tabs.SelectedIndex = 1;
        Assert.True(FlyoutWindow.WaitUntil(() => !host.IsLoaded), "The host on the first tab did not unload.");
        FlyoutWindow.Pump();

        window.Window.Close();

        Assert.False(Result(task));
        Assert.Null(sut.Host);
    }

    /// <summary>
    /// The window closing with its host in sight answers the question like Escape.
    /// </summary>
    [StaFact]
    public void A_question_on_a_shown_host_is_answered_like_Escape_when_its_window_closes()
    {
        using var window = FlyoutWindow.Show();
        var sut = new InWindowDialogService(new FlyoutService(), Substitute.For<IDialogService>());
        InWindowDialog.SetService(window.Host, sut);
        var task = sut.ShowConfirmation("Users", "Remove Ann?");
        _ = TopFlyout(window.Host);

        window.Window.Close();

        Assert.False(Result(task));
        Assert.Null(sut.Host);
    }

    /// <summary>
    /// A host moved to another panel of the window keeps its question.
    /// </summary>
    [StaFact]
    public void A_question_on_a_host_moved_to_another_panel_stays_open()
    {
        using var window = FlyoutWindow.Show();
        var sut = new InWindowDialogService(new FlyoutService(), Substitute.For<IDialogService>());
        InWindowDialog.SetService(window.Host, sut);
        var task = sut.ShowConfirmation("Users", "Remove Ann?");
        var flyout = TopFlyout(window.Host);
        var grid = (Grid)window.Window.Content;
        var border = new Border();
        grid.Children.Add(border);

        grid.Children.Remove(window.Host);
        border.Child = window.Host;
        FlyoutWindow.Pump();

        Assert.False(task.IsCompleted);
        Click(flyout, DialogBoxButton.Affirmative);
        Assert.True(Result(task));
        Assert.Same(window.Host, sut.Host);
    }

    [StaFact]
    public void A_second_window_takes_the_service_and_the_first_one_closing_leaves_it_there()
    {
        using var first = FlyoutWindow.Show();
        using var second = FlyoutWindow.Show();
        var sut = new InWindowDialogService();

        InWindowDialog.SetService(first.Host, sut);
        InWindowDialog.SetService(second.Host, sut);
        Assert.Same(second.Host, sut.Host);

        ((Grid)first.Window.Content).Children.Remove(first.Host);
        Assert.True(FlyoutWindow.WaitUntil(() => !first.Host.IsLoaded), "The first host did not unload.");
        Assert.Same(second.Host, sut.Host);

        var task = sut.ShowOkCancel("Users", "Save?");
        Click(TopFlyout(second.Host), DialogBoxButton.Affirmative);

        Assert.True(Result(task));
        Assert.Empty(first.Host.Items);
    }

    [StaFact]
    public void A_question_open_on_the_first_host_stays_there_when_a_second_host_takes_over()
    {
        using var first = FlyoutWindow.Show();
        using var second = FlyoutWindow.Show();
        var sut = new InWindowDialogService();
        InWindowDialog.SetService(first.Host, sut);

        var task = sut.ShowConfirmation("Users", "Remove Ann?");
        var flyout = TopFlyout(first.Host);
        InWindowDialog.SetService(second.Host, sut);

        Click(flyout, DialogBoxButton.Affirmative);

        Assert.True(Result(task));
        Assert.Empty(first.Host.Items);
        Assert.Empty(second.Host.Items);
    }

    [StaFact]
    public void Another_service_bound_to_the_host_takes_it_from_the_old_one()
    {
        using var window = FlyoutWindow.Show();
        var oldService = new InWindowDialogService();
        var newService = new InWindowDialogService();

        InWindowDialog.SetService(window.Host, oldService);
        InWindowDialog.SetService(window.Host, newService);

        Assert.Null(oldService.Host);
        Assert.Same(window.Host, newService.Host);
    }

    [StaFact]
    public void SetHost_needs_a_FlyoutService()
    {
        var sut = new InWindowDialogService(Substitute.For<IFlyoutService>());

        Assert.Throws<InvalidOperationException>(() => sut.SetHost(new FlyoutHost()));
    }

    [StaFact]
    public void Input_with_validation_shows_the_error_and_refuses_OK_until_the_text_is_accepted()
    {
        using var window = FlyoutWindow.Show();
        var sut = new InWindowDialogService(new FlyoutService(window.Host));

        var task = sut.ShowInput(
            "New layout",
            "Name",
            "Main",
            text => string.Equals(text.Trim(), "Main", StringComparison.OrdinalIgnoreCase) ? "The name is in use." : null);
        var flyout = TopFlyout(window.Host);
        var labelTextBox = Assert.Single(Descendants(flyout).OfType<LabelTextBox>());
        var ok = Content(flyout).ButtonBar.GetButton(DialogBoxButton.Affirmative)!;

        Assert.Equal("The name is in use.", labelTextBox.ValidationText);
        Assert.False(ok.IsEnabled);

        // The box's own check on leaving it does not take the error away.
        Assert.Single(Descendants(flyout).OfType<TextBox>()).RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent));
        Assert.Equal("The name is in use.", labelTextBox.ValidationText);

        // A click that gets through anyway (UI Automation, a test) is refused.
        ok.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        FlyoutWindow.Pump();
        Assert.False(task.IsCompleted);

        labelTextBox.Text = "Second";

        Assert.Equal(string.Empty, labelTextBox.ValidationText);
        Assert.True(ok.IsEnabled);
        Click(flyout, DialogBoxButton.Affirmative);
        Assert.Equal("Second", Result(task));
    }

    [StaFact]
    public void Input_without_validation_answers_as_before()
    {
        using var window = FlyoutWindow.Show();
        var sut = new InWindowDialogService(new FlyoutService(window.Host));

        var task = sut.ShowInput("Rename", "Name", "old.txt", validate: null);
        var flyout = TopFlyout(window.Host);

        Assert.True(Content(flyout).ButtonBar.GetButton(DialogBoxButton.Affirmative)!.IsEnabled);
        Click(flyout, DialogBoxButton.Affirmative);
        Assert.Equal("old.txt", Result(task));
    }

    [StaFact]
    public void Input_with_validation_without_a_host_asks_the_fallback_service_with_the_check()
    {
        var fallback = Substitute.For<IDialogService>();
        Func<string, string?> validate = _ => null;
        fallback.ShowInput("New layout", "Name", "a", validate, Arg.Any<CancellationToken>()).Returns("b");
        var sut = new InWindowDialogService(new FlyoutService(), fallback);

        Assert.Equal("b", sut.ShowInput("New layout", "Name", "a", validate).Result);
    }

    [StaFact]
    public void The_windowed_input_dialog_shows_the_error_and_refuses_OK_until_the_text_is_accepted()
    {
        var labelTextBox = new LabelTextBox { LabelText = "Name", Text = "Main" };
        var dialog = new InputDialogBox(
            owningWindow: null!,
            "New layout",
            labelTextBox,
            text => text == "Main" ? "The name is in use." : null);
        dialog.Left = -10000;
        dialog.ShowActivated = false;
        dialog.Show();

        try
        {
            FlyoutWindow.Pump();
            var ok = dialog.ButtonBar.GetButton(DialogBoxButton.Affirmative)!;

            Assert.Equal("The name is in use.", labelTextBox.ValidationText);
            Assert.False(ok.IsEnabled);

            // Refused: the dialog stays open (a modal dialog would set DialogResult and close).
            ok.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            Assert.True(dialog.IsVisible);

            labelTextBox.Text = "Second";

            Assert.Equal(string.Empty, labelTextBox.ValidationText);
            Assert.True(ok.IsEnabled);
        }
        finally
        {
            dialog.Close();
            dialog.Dispatcher.InvokeShutdown();
        }
    }

    [StaFact]
    public void ShowInputDialog_waits_for_the_answer_and_checks_the_text()
    {
        var owner = new Window { Left = -10000, Width = 400, Height = 300, ShowActivated = false, ShowInTaskbar = false };
        owner.Show();
        var sut = new DialogService(() => owner);
        string? errorWhileInUse = null;
        bool? okWhileInUse = null;

        // The answer is given from inside the dialog's own message loop.
        _ = owner.Dispatcher.BeginInvoke(
            () =>
            {
                var dialog = owner.OwnedWindows.OfType<InputDialogBox>().Single();
                var box = (LabelTextBox)dialog.Data;
                var ok = dialog.ButtonBar.GetButton(DialogBoxButton.Affirmative)!;
                errorWhileInUse = box.ValidationText;
                okWhileInUse = ok.IsEnabled;
                box.Text = "Second";
                ok.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            },
            DispatcherPriority.ContextIdle);

        try
        {
            var answer = sut.ShowInputDialog(
                "New layout",
                "Name",
                "Main",
                text => text == "Main" ? "The name is in use." : null);

            Assert.Equal("The name is in use.", errorWhileInUse);
            Assert.False(okWhileInUse);
            Assert.Equal("Second", answer);
        }
        finally
        {
            owner.Close();
            owner.Dispatcher.InvokeShutdown();
        }
    }

    [StaFact]
    public void ShowInputDialog_without_a_check_and_cancelled_gives_null()
    {
        var owner = new Window { Left = -10000, Width = 400, Height = 300, ShowActivated = false, ShowInTaskbar = false };
        owner.Show();
        var sut = new DialogService(() => owner);

        _ = owner.Dispatcher.BeginInvoke(
            () => owner.OwnedWindows.OfType<InputDialogBox>().Single().ButtonBar.GetButton(DialogBoxButton.Negative)!
                .RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent)),
            DispatcherPriority.ContextIdle);

        try
        {
            Assert.Null(sut.ShowInputDialog("New layout", "Name"));
        }
        finally
        {
            owner.Close();
            owner.Dispatcher.InvokeShutdown();
        }
    }

    /// <summary>
    /// The top flyout once its open animation has finished: a flyout ignores a close while it is animating.
    /// </summary>
    private static Flyout TopFlyout(FlyoutHost host)
    {
        Assert.True(FlyoutWindow.WaitUntil(() => host.Items.Count > 0), "The dialog was not added to the host.");
        var flyout = Assert.IsType<Flyout>(host.Items[^1]);
        var isAnimating = typeof(Flyout).GetField("isAnimating", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.True(
            FlyoutWindow.WaitUntil(() => flyout.IsOpen && !(bool)isAnimating.GetValue(flyout)!),
            "The dialog did not open.");
        return flyout;
    }

    private static InWindowDialogContent Content(Flyout flyout)
        => Assert.IsType<InWindowDialogContent>(flyout.Content);

    private static void Click(
        Flyout flyout,
        DialogBoxButton button)
    {
        var host = (FlyoutHost)ItemsControl.ItemsControlFromItemContainer(flyout)!;
        var count = host.Items.Count;
        Content(flyout).ButtonBar.GetButton(button)!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        Assert.True(FlyoutWindow.WaitUntil(() => host.Items.Count < count), "The dialog did not close.");
    }

    /// <summary>
    /// The window's host on the first of two tabs, the tab content given as it is (not made from a template).
    /// </summary>
    private static (TabControl Tabs, FlyoutHost Host) PutHostOnFirstTab(
        FlyoutWindow window)
    {
        var grid = (Grid)window.Window.Content;
        var host = window.Host;
        grid.Children.Remove(host);
        var tabs = new TabControl
        {
            Items =
            {
                new TabItem { Header = "Users", Content = new Grid { Children = { host } } },
                new TabItem { Header = "Other", Content = new Border() },
            },
        };
        grid.Children.Add(tabs);
        Assert.True(FlyoutWindow.WaitUntil(() => host.IsLoaded), "The host on the first tab did not load.");
        return (tabs, host);
    }

    private static T Result<T>(Task<T> task)
    {
        Assert.True(FlyoutWindow.WaitUntil(() => task.IsCompleted), "The dialog task did not complete.");
        return task.Result;
    }

    private static IEnumerable<DependencyObject> Descendants(
        DependencyObject root)
    {
        yield return root;

        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            foreach (var descendant in Descendants(VisualTreeHelper.GetChild(root, i)))
            {
                yield return descendant;
            }
        }
    }
}