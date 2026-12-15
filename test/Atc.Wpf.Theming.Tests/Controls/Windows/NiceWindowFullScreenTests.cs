namespace Atc.Wpf.Theming.Tests.Controls.Windows;

/// <summary>
/// NiceWindow.IsFullScreen: the window covers its whole monitor (the taskbar too) and comes back as it was.
/// The windows are shown on the primary monitor, briefly and without taking the focus.
/// </summary>
[Collection(nameof(DesktopWindowTestGroup))]
public sealed class NiceWindowFullScreenTests : IDisposable
{
    private readonly string folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "atc-wpf-tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

        if (System.IO.Directory.Exists(folder))
        {
            System.IO.Directory.Delete(folder, recursive: true);
        }
    }

    [StaFact]
    public void EnteringFullScreen_CoversTheMonitor_AndLeaving_RestoresANormalWindow()
    {
        var window = ShowNormalWindow();
        var changes = 0;
        window.FullScreenChanged += (_, _) => changes++;

        try
        {
            window.IsFullScreen = true;
            NiceWindowFactory.Pump();

            Assert.Equal(WindowState.Maximized, window.WindowState);
            Assert.False(window.ShowTitleBar);
            AssertCoversThePrimaryMonitor(window);
            Assert.Equal(1, changes);

            window.IsFullScreen = false;
            NiceWindowFactory.Pump();

            Assert.Equal(WindowState.Normal, window.WindowState);
            Assert.True(window.ShowTitleBar);
            Assert.False(window.UseNoneWindowStyle);
            Assert.False(window.IgnoreTaskbarOnMaximize);
            AssertNormalBounds(window);
            Assert.Equal(2, changes);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void LeavingFullScreen_RestoresAMaximizedWindow_AsMaximized()
    {
        var window = ShowNormalWindow();

        try
        {
            window.WindowState = WindowState.Maximized;
            NiceWindowFactory.Pump();

            window.IsFullScreen = true;
            NiceWindowFactory.Pump();
            AssertCoversThePrimaryMonitor(window);

            window.IsFullScreen = false;
            NiceWindowFactory.Pump();

            Assert.Equal(WindowState.Maximized, window.WindowState);
            Assert.True(window.ShowTitleBar);
            Assert.False(window.IgnoreTaskbarOnMaximize);

            window.WindowState = WindowState.Normal;
            NiceWindowFactory.Pump();

            AssertNormalBounds(window);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void NoKeyTurnsFullScreenOn_UntilTheWindowAsksForOne()
    {
        var window = ShowNormalWindow();

        try
        {
            Assert.Equal(Key.None, window.FullScreenKey);

            PressKey(window, Key.F11);
            Assert.False(window.IsFullScreen);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void TheFullScreenKey_Toggles_AndEscapeLeaves()
    {
        var window = ShowNormalWindow();
        window.FullScreenKey = Key.F11;

        try
        {
            PressKey(window, Key.F11);
            Assert.True(window.IsFullScreen);

            PressKey(window, Key.F11);
            Assert.False(window.IsFullScreen);

            PressKey(window, Key.F11);
            PressKey(window, Key.Escape);
            Assert.False(window.IsFullScreen);

            window.LeaveFullScreenOnEscape = false;
            PressKey(window, Key.F11);
            PressKey(window, Key.Escape);
            Assert.True(window.IsFullScreen);

            window.FullScreenKey = Key.None;
            PressKey(window, Key.F11);
            Assert.True(window.IsFullScreen);

            window.FullScreenKey = Key.F12;
            PressKey(window, Key.F12);
            Assert.False(window.IsFullScreen);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ToggleFullScreenCommand_FromAButtonInTheWindow_Toggles()
    {
        var button = new Button { Command = NiceWindow.ToggleFullScreenCommand };
        var window = ShowNormalWindow(button);

        try
        {
            // WPF asks again whether a command can run after input; the test asks for it.
            CommandManager.InvalidateRequerySuggested();
            NiceWindowFactory.Pump();
            Assert.True(button.IsEnabled);

            NiceWindow.ToggleFullScreenCommand.Execute(null, button);
            Assert.True(window.IsFullScreen);

            NiceWindow.ToggleFullScreenCommand.Execute(null, button);
            Assert.False(window.IsFullScreen);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void RestoringTheWindowAnotherWay_LeavesFullScreen()
    {
        var window = ShowNormalWindow();

        try
        {
            window.IsFullScreen = true;
            NiceWindowFactory.Pump();

            window.WindowState = WindowState.Normal;
            NiceWindowFactory.Pump();

            Assert.False(window.IsFullScreen);
            Assert.True(window.ShowTitleBar);
            Assert.False(window.IgnoreTaskbarOnMaximize);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ClosedWhileFullScreen_SavesThePlacementFromBefore()
    {
        var path = System.IO.Path.Combine(folder, "window-placement.json");
        var window = ShowNormalWindow(configure: x =>
        {
            x.SaveWindowPosition = true;
            x.WindowPlacementSettings = new JsonFileWindowPlacementSettings(path);
        });

        try
        {
            window.IsFullScreen = true;
            NiceWindowFactory.Pump();
        }
        finally
        {
            window.Close();
        }

        var saved = new JsonFileWindowPlacementSettings(path);
        saved.Reload();

        var scale = VisualTreeHelper.GetDpi(window).DpiScaleX;
        Assert.NotNull(saved.Placement);
        Assert.Equal(1u, saved.Placement.showCmd);
        Assert.Equal(500 * scale, saved.Placement.normalPosition.Width, precision: 0);
        Assert.Equal(360 * scale, saved.Placement.normalPosition.Height, precision: 0);
    }

    [StaFact]
    public void FullScreenBeforeItIsShown_OpensFullScreen()
    {
        var window = NiceWindowFactory.Create(x =>
        {
            x.Width = 500;
            x.Height = 360;
            x.IsFullScreen = true;

            // WPF shows a maximized window only when it may take the focus.
            x.ShowActivated = true;
        });

        try
        {
            window.Show();
            NiceWindowFactory.Pump();

            Assert.True(window.IsFullScreen);
            AssertCoversThePrimaryMonitor(window);
        }
        finally
        {
            window.Close();
        }
    }

    private static NiceWindow ShowNormalWindow(
        object? content = null,
        Action<NiceWindow>? configure = null)
    {
        var window = NiceWindowFactory.Create(x =>
        {
            x.WindowStartupLocation = WindowStartupLocation.Manual;
            x.Left = 100;
            x.Top = 120;
            x.Width = 500;
            x.Height = 360;
            x.Content = content;
            configure?.Invoke(x);
        });

        window.Show();
        NiceWindowFactory.Pump();
        return window;
    }

    /// <summary>
    /// Full screen covers the whole monitor, not only its work area: the taskbar is covered too.
    /// (Left and Top give a maximized window's restore position, so the place on screen is read from the window.)
    /// </summary>
    private static void AssertCoversThePrimaryMonitor(Window window)
    {
        NiceWindowFactory.PumpUntil(() =>
            System.Math.Abs(window.ActualWidth - SystemParameters.PrimaryScreenWidth) < 1 &&
            System.Math.Abs(window.ActualHeight - SystemParameters.PrimaryScreenHeight) < 1);

        var topLeft = window.PointToScreen(new Point(0, 0));
        Assert.Equal(0, topLeft.X, precision: 0);
        Assert.Equal(0, topLeft.Y, precision: 0);
        Assert.Equal(SystemParameters.PrimaryScreenWidth, window.ActualWidth, precision: 0);
        Assert.Equal(SystemParameters.PrimaryScreenHeight, window.ActualHeight, precision: 0);
    }

    private static void AssertNormalBounds(Window window)
    {
        NiceWindowFactory.PumpUntil(() =>
            System.Math.Abs(window.ActualWidth - 500) < 1 &&
            System.Math.Abs(window.ActualHeight - 360) < 1);

        Assert.Equal(new Rect(100, 120, 500, 360), new Rect(window.Left, window.Top, window.ActualWidth, window.ActualHeight));
    }

    private static void PressKey(
        Window window,
        Key key)
    {
        var source = PresentationSource.FromVisual(window)!;
        window.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, key) { RoutedEvent = Keyboard.KeyDownEvent });
        NiceWindowFactory.Pump();
    }
}