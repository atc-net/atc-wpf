namespace Atc.Wpf.Components.Tests.Dialogs;

public sealed class KeyboardShortcutsSheetTests
{
    [StaFact]
    public void The_view_shows_the_shortcuts_without_a_group_first_then_each_group_in_the_order_it_appears()
    {
        var view = new KeyboardShortcutsView
        {
            Shortcuts =
            [
                new KeyboardShortcut("Ctrl+1", "Live view", "Views"),
                new KeyboardShortcut("F5", "Reload", Group: null),
                new KeyboardShortcut("Ctrl+S", "Save", "File"),
                new KeyboardShortcut("Ctrl+2", "Dashboard", "Views"),
            ],
        };

        Assert.Equal("|F5 Reload; Views|Ctrl+1 Live view,Ctrl+2 Dashboard; File|Ctrl+S Save", Describe(view));
        Assert.Equal(Visibility.Collapsed, view.EmptyText.Visibility);

        view.Shortcuts = [];

        Assert.Empty(view.Groups);
        Assert.Equal(Visibility.Visible, view.EmptyText.Visibility);
        Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.NoKeyboardShortcuts, view.EmptyText.Text);
    }

    [StaFact]
    public void ShowCommand_opens_the_sheet_in_the_flyout_host_and_runs_again_to_close_it()
    {
        using var window = FlyoutWindow.Show();
        window.Window.InputBindings.Add(Described(Key.D1, ModifierKeys.Control, "Live view"));

        KeyboardShortcutsSheet.ShowCommand.Execute(parameter: null, window.PageButton);
        FlyoutWindow.Pump();

        var flyout = Assert.Single(window.Host.OpenFlyouts);
        Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.KeyboardShortcuts, flyout.Header);
        Assert.EndsWith("Live view", Describe(Assert.IsType<KeyboardShortcutsView>(flyout.Content)), StringComparison.Ordinal);

        KeyboardShortcutsSheet.ShowCommand.Execute(parameter: null, window.PageButton);

        Assert.True(FlyoutWindow.WaitUntil(() => window.Host.OpenFlyouts.Count == 0));
    }

    [StaFact]
    public void The_sheet_opens_in_the_flyout_host_laid_over_the_content_the_command_came_from()
    {
        using var window = FlyoutWindow.Show();
        var sidePanelButton = new Button { Content = "Side panel" };
        var sidePanelHost = new FlyoutHost();
        var sidePanel = new Grid { Width = 300, HorizontalAlignment = HorizontalAlignment.Right };
        sidePanel.Children.Add(sidePanelButton);
        sidePanel.Children.Add(sidePanelHost);
        ((Grid)window.Window.Content).Children.Add(sidePanel);
        FlyoutWindow.Pump();

        KeyboardShortcutsSheet.ShowCommand.Execute(parameter: null, sidePanelButton);
        FlyoutWindow.Pump();

        Assert.Single(sidePanelHost.OpenFlyouts);
        Assert.Empty(window.Host.OpenFlyouts);

        // Run from inside the open sheet, the command closes it.
        var sheet = Assert.Single(sidePanelHost.OpenFlyouts);
        KeyboardShortcutsSheet.ShowCommand.Execute(parameter: null, sheet);

        Assert.True(FlyoutWindow.WaitUntil(() => sidePanelHost.OpenFlyouts.Count == 0));
    }

    [StaFact]
    public void Escape_closes_the_sheet()
    {
        using var window = FlyoutWindow.Show();
        window.Window.InputBindings.Add(Described(Key.F5, ModifierKeys.None, "Reload"));
        KeyboardShortcutsSheet.ShowCommand.Execute(parameter: null, window.PageButton);
        FlyoutWindow.Pump();
        Assert.Single(window.Host.OpenFlyouts);

        // Escape is left alone while the flyout slides in.
        var opened = DateTime.UtcNow + TimeSpan.FromMilliseconds(600);
        _ = FlyoutWindow.WaitUntil(() => DateTime.UtcNow > opened);

        window.Window.RaiseEvent(
            new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(window.Window)!, timestamp: 0, Key.Escape)
            {
                RoutedEvent = Keyboard.PreviewKeyDownEvent,
            });

        Assert.True(FlyoutWindow.WaitUntil(() => window.Host.OpenFlyouts.Count == 0));
    }

    [StaFact]
    public void The_hotkeys_of_the_command_parameter_or_of_HotkeyService_are_listed_too()
    {
        using var window = FlyoutWindow.Show();
        var fromParameter = Hotkeys(ModifierKeys.Control | ModifierKeys.Alt, Key.S, "Show the app");
        var fromProperty = Hotkeys(ModifierKeys.Control | ModifierKeys.Alt, Key.H, "Hide the app");

        KeyboardShortcutsSheet.ShowCommand.Execute(fromParameter, window.PageButton);
        FlyoutWindow.Pump();
        var view = Assert.IsType<KeyboardShortcutsView>(Assert.Single(window.Host.OpenFlyouts).Content);
        AssertListsOnly(view, "Show the app", "+S");

        KeyboardShortcutsSheet.ShowCommand.Execute(parameter: null, window.PageButton);
        Assert.True(FlyoutWindow.WaitUntil(() => window.Host.OpenFlyouts.Count == 0));

        KeyboardShortcutsSheet.HotkeyService = fromProperty;

        try
        {
            KeyboardShortcutsSheet.ShowCommand.Execute(parameter: null, window.PageButton);
            FlyoutWindow.Pump();
            view = Assert.IsType<KeyboardShortcutsView>(Assert.Single(window.Host.OpenFlyouts).Content);
            AssertListsOnly(view, "Hide the app", "+H");
        }
        finally
        {
            KeyboardShortcutsSheet.HotkeyService = null;
        }
    }

    [StaFact]
    public void An_F1_binding_to_ShowCommand_is_listed_with_Atcs_own_text()
    {
        var window = new Window
        {
            Content = new Grid(),
            Left = -10000,
            Top = -10000,
            Width = 200,
            Height = 100,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };
        window.InputBindings.Add(new KeyBinding(KeyboardShortcutsSheet.ShowCommand, Key.F1, ModifierKeys.None));
        window.Show();

        try
        {
            var shortcut = Assert.Single(KeyboardShortcuts.Collect(window));
            Assert.Equal("F1", shortcut.Keys);
            Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.KeyboardShortcuts, shortcut.Description);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void Without_a_flyout_host_the_sheet_is_a_dialog_box_owned_by_the_window()
    {
        var window = new Window
        {
            Left = -10000,
            Top = -10000,
            Width = 200,
            Height = 100,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };
        window.InputBindings.Add(Described(Key.F5, ModifierKeys.None, "Reload"));
        window.Show();

        try
        {
            var (dialog, listed) = WhileTheDialogBoxIsOpen(() => KeyboardShortcutsSheet.Show(window));

            Assert.NotNull(dialog);
            Assert.Same(window, dialog.Owner);
            Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.KeyboardShortcuts, dialog.Title);
            Assert.Equal("|F5 Reload", listed);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// F1 pressed in a window without a flyout host goes the whole way an app's does: the window's KeyBinding, the
    /// routed command and the class command binding, then the dialog box.
    /// </summary>
    [StaFact]
    public void F1_pressed_in_a_window_without_a_flyout_host_opens_the_sheet_as_a_dialog_box()
    {
        var button = new Button();
        var window = new Window
        {
            Content = button,
            Left = -10000,
            Top = -10000,
            Width = 200,
            Height = 100,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };
        window.InputBindings.Add(new KeyBinding(KeyboardShortcutsSheet.ShowCommand, Key.F1, ModifierKeys.None));
        window.InputBindings.Add(Described(Key.F5, ModifierKeys.None, "Reload"));
        window.Show();

        try
        {
            var isHandled = false;
            var (dialog, listed) = WhileTheDialogBoxIsOpen(() => isHandled = KeyPress.Send(button, Key.F1));

            Assert.True(isHandled);
            Assert.NotNull(dialog);
            Assert.Same(window, dialog.Owner);
            Assert.EndsWith("F5 Reload", listed, StringComparison.Ordinal);
        }
        finally
        {
            window.Close();
        }
    }

    private static KeyBinding Described(
        Key key,
        ModifierKeys modifiers,
        string description)
    {
        var binding = new KeyBinding(ApplicationCommands.NotACommand, key, modifiers);
        KeyboardShortcuts.SetDescription(binding, description);
        return binding;
    }

    private static IHotkeyService Hotkeys(
        ModifierKeys modifiers,
        Key key,
        string description)
    {
        var registration = Substitute.For<IHotkeyRegistration>();
        registration.Modifiers.Returns(modifiers);
        registration.Key.Returns(key);
        registration.Description.Returns(description);

        var hotkeys = Substitute.For<IHotkeyService>();
        hotkeys.Registrations.Returns([registration]);
        return hotkeys;
    }

    /// <summary>
    /// Runs show, which opens the sheet as a modal dialog box: the dialog box is closed once it is there, and comes back
    /// with what it listed. Nothing comes back when none opened within 10 s.
    /// </summary>
    private static (InfoDialogBox? Dialog, string? Listed) WhileTheDialogBoxIsOpen(
        Action show)
    {
        InfoDialogBox? dialog = null;
        string? listed = null;
        var deadline = DateTime.UtcNow + TimeSpan.FromSeconds(10);
        var timer = new DispatcherTimer(DispatcherPriority.ContextIdle) { Interval = TimeSpan.FromMilliseconds(20) };
        timer.Tick += (_, _) =>
        {
            dialog = PresentationSource.CurrentSources
                .OfType<HwndSource>()
                .Select(x => x.RootVisual)
                .OfType<InfoDialogBox>()
                .FirstOrDefault();

            if (dialog is null && DateTime.UtcNow < deadline)
            {
                return;
            }

            timer.Stop();

            if (dialog?.ContentControl?.Content is KeyboardShortcutsView view)
            {
                listed = Describe(view);
            }

            dialog?.Close();
        };
        timer.Start();

        try
        {
            show();
        }
        finally
        {
            timer.Stop();
        }

        return (dialog, listed);
    }

    private static string Describe(KeyboardShortcutsView view)
        => string.Join(
            "; ",
            view.Groups.Select(group => $"{group.Header}|{string.Join(",", group.Shortcuts.Select(x => $"{x.Keys} {x.Description}"))}"));

    /// <summary>
    /// The modifier names follow the UI language, which another test may change meanwhile.
    /// </summary>
    private static void AssertListsOnly(
        KeyboardShortcutsView view,
        string description,
        string keysEnd)
    {
        var shortcut = Assert.Single(Assert.Single(view.Groups).Shortcuts);
        Assert.Equal(description, shortcut.Description);
        Assert.EndsWith(keysEnd, shortcut.Keys, StringComparison.Ordinal);
    }
}