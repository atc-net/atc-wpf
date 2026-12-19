namespace Atc.Wpf.Tests.Helpers;

public sealed class IdleAutoHideTests : IDisposable
{
    private static readonly TimeSpan After = TimeSpan.FromMilliseconds(120);

    private readonly List<Window> windows = [];

    public void Dispose()
    {
        foreach (var window in windows)
        {
            window.Close();
        }

        Dispatcher.CurrentDispatcher.InvokeShutdown();
    }

    [StaFact]
    public void Overlay_IsShownAtStart_AndHidesWhenTheUserIsIdle()
    {
        var (window, overlay, _) = ShowOverlay();

        Assert.True(IdleAutoHide.GetIsShown(overlay));
        Assert.Equal(1, overlay.Opacity);

        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));

        Assert.Equal(0, overlay.Opacity);
        Assert.False(overlay.IsHitTestVisible);
        Assert.Equal(Visibility.Visible, overlay.Visibility);
        Assert.NotNull(IdleAutoHideRoot.Find(window));
    }

    [StaFact]
    public void AMouseMoveOverTheWatchedElement_ShowsItAgain_ButAMoveToTheSamePointDoesNot()
    {
        var (window, overlay, watched) = ShowOverlay(watchPart: true);
        var watch = IdleAutoHideRoot.Find(window)!;
        var inside = watched.PointToScreen(new Point(10, 10));
        var outside = window.PointToScreen(new Point(5, 5));

        watch.ReportPointerMove(inside);
        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));

        // The same point again: WPF raises such a move when the layout under a resting mouse changes.
        watch.ReportPointerMove(inside);
        Assert.False(IdleAutoHide.GetIsShown(overlay));

        // Over the window, but not over the watched element.
        watch.ReportPointerMove(outside);
        Assert.False(IdleAutoHide.GetIsShown(overlay));

        watch.ReportPointerMove(inside + new Vector(1, 0));
        Assert.True(IdleAutoHide.GetIsShown(overlay));
        Assert.True(overlay.IsHitTestVisible);

        Pump();
        Assert.Equal(1, overlay.Opacity);
    }

    [StaFact]
    public void AKeyPressThatGetsItsSourceLate_ShowsItAgain_ButNotFromAnotherWindow()
    {
        // WPF's devices give a user's input its source only after it has been pre-processed: the test does the same.
        var (window, overlay, watched) = ShowOverlay(watchPart: true);
        var other = ShowWindow(new Border());
        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));

        ProcessWithLateSource(
            new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(other)!, Environment.TickCount, Key.A)
            {
                RoutedEvent = Keyboard.PreviewKeyDownEvent,
            },
            (UIElement)other.Content);
        Assert.False(IdleAutoHide.GetIsShown(overlay));

        ProcessWithLateSource(
            new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(window)!, Environment.TickCount, Key.A)
            {
                RoutedEvent = Keyboard.PreviewKeyDownEvent,
            },
            watched);
        Assert.True(IdleAutoHide.GetIsShown(overlay));
    }

    [StaFact]
    public void AFingerMovedOverTheWatchedElement_ThatGetsItsSourceLate_ShowsItAgain()
    {
        var (window, overlay, watched) = ShowOverlay(watchPart: true);
        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));

        var device = new TestTouchDevice(PresentationSource.FromVisual(window)!, watched.PointToScreen(new Point(10, 10)));
        ProcessWithLateSource(
            new TouchEventArgs(device, Environment.TickCount) { RoutedEvent = UIElement.PreviewTouchMoveEvent },
            watched);

        Assert.True(IdleAutoHide.GetIsShown(overlay));
    }

    [StaFact]
    public void AKeyPressInTheWindow_ShowsItAgain()
    {
        var (window, overlay, watched) = ShowOverlay(watchPart: true);
        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));

        PressKey(window, watched, Key.A);

        Assert.True(IdleAutoHide.GetIsShown(overlay));
    }

    [StaFact]
    public void AKeyPressInAnotherWindow_DoesNotShowIt()
    {
        var (_, overlay, _) = ShowOverlay();
        var other = ShowWindow(new Border());
        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));

        PressKey(other, (UIElement)other.Content, Key.A);

        Assert.False(IdleAutoHide.GetIsShown(overlay));
    }

    [StaFact]
    public void FocusFromTheKeyboard_KeepsItShown_ButFocusAfterAClickDoesNot()
    {
        var button = new Button { Content = "Play" };
        var (window, overlay, _) = ShowOverlay(content: button);
        var watch = IdleAutoHideRoot.Find(window)!;

        button.Focus();
        PressKey(window, button, Key.Tab);

        WaitFor(After * 2);
        watch.CheckNow();
        Assert.True(IdleAutoHide.GetIsShown(overlay));

        // A click leaves the focus where it was; that does not keep the overlay.
        InputManager.Current.ProcessInput(
            new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Right)
            {
                RoutedEvent = Mouse.PreviewMouseDownEvent,
                Source = overlay,
            });
        Assert.True(button.IsKeyboardFocusWithin);

        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));
    }

    [StaFact]
    public void AnOpenMenuFromIt_KeepsItShown()
    {
        var button = new Button { Content = "More", ContextMenu = new ContextMenu { Items = { new MenuItem { Header = "Item" } } } };
        var (window, overlay, _) = ShowOverlay(content: button);
        var watch = IdleAutoHideRoot.Find(window)!;

        // The user clicks the button that opens the menu: that is activity too.
        button.ContextMenu.PlacementTarget = button;
        button.ContextMenu.IsOpen = true;
        IdleAutoHide.Show(overlay);
        Pump();

        try
        {
            WaitFor(After * 2);
            watch.CheckNow();
            Assert.True(IdleAutoHide.GetIsShown(overlay));
        }
        finally
        {
            button.ContextMenu.IsOpen = false;
        }

        Pump();
        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));
    }

    [StaFact]
    public void HideCursor_HidesTheCursorOverTheWatchedElement_AndGivesItBack()
    {
        var (window, overlay, watched) = ShowOverlay(watchPart: true, watchedCursor: Cursors.Hand, configure: x => IdleAutoHide.SetHideCursor(x, true));
        var watchedElement = (FrameworkElement)watched;

        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));

        Assert.Equal(Cursors.None, watchedElement.Cursor);
        Assert.True(watchedElement.ForceCursor);

        IdleAutoHideRoot.Find(window)!.ReportPointerMove(watched.PointToScreen(new Point(3, 3)));

        Assert.Equal(Cursors.Hand, watchedElement.Cursor);
        Assert.False(watchedElement.ForceCursor);
    }

    /// <summary>
    /// A cursor the app set while the overlay was hidden (a busy cursor) is the app's: it is not put back to the old one.
    /// </summary>
    [StaFact]
    public void HideCursor_LeavesACursorTheAppSetWhileItWasHidden()
    {
        var (window, overlay, watched) = ShowOverlay(watchPart: true, watchedCursor: Cursors.Hand, configure: x => IdleAutoHide.SetHideCursor(x, true));
        var watchedElement = (FrameworkElement)watched;

        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));
        watchedElement.Cursor = Cursors.Wait;

        IdleAutoHideRoot.Find(window)!.ReportPointerMove(watched.PointToScreen(new Point(3, 3)));

        Assert.Equal(Cursors.Wait, watchedElement.Cursor);
        Assert.False(watchedElement.ForceCursor);
    }

    [StaFact]
    public void TwoOverlaysHidingTheSameCursor_GiveItBackWhenTheLastShows()
    {
        var first = new Border { Width = 50, Height = 20 };
        var second = new Border { Width = 50, Height = 20 };
        var panel = new StackPanel { Children = { first, second } };
        IdleAutoHide.SetHideCursor(first, true);
        IdleAutoHide.SetHideCursor(second, true);
        IdleAutoHide.SetFadeDuration(first, TimeSpan.Zero);
        IdleAutoHide.SetFadeDuration(second, TimeSpan.Zero);
        IdleAutoHide.SetAfter(first, After);
        IdleAutoHide.SetAfter(second, After * 2);
        var window = ShowWindow(panel);

        WaitUntil(() => !IdleAutoHide.GetIsShown(second));
        Assert.Equal(Cursors.None, window.Cursor);

        IdleAutoHide.Show(first);
        Assert.Equal(Cursors.None, window.Cursor);

        IdleAutoHide.Show(second);
        Assert.Null(window.Cursor);
        Assert.False(window.ForceCursor);
    }

    [StaFact]
    public void AfterNull_ShowsAHiddenOverlay_AndStopsWatching()
    {
        var (window, overlay, _) = ShowOverlay();
        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));

        IdleAutoHide.SetAfter(overlay, null);
        Pump();

        Assert.True(IdleAutoHide.GetIsShown(overlay));
        Assert.Equal(1, overlay.Opacity);
        Assert.True(overlay.IsHitTestVisible);
        Assert.Null(IdleAutoHideRoot.Find(window));

        WaitFor(After * 2);
        Assert.True(IdleAutoHide.GetIsShown(overlay));
    }

    [StaFact]
    public void AnOverlayTakenOutOfTheWindow_IsShown_AndTheWindowIsNoLongerWatched()
    {
        var (window, overlay, _) = ShowOverlay();
        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));

        ((Grid)window.Content).Children.Remove(overlay);
        Pump();

        Assert.True(IdleAutoHide.GetIsShown(overlay));
        Assert.True(overlay.IsHitTestVisible);
        Assert.Null(IdleAutoHideRoot.Find(window));
    }

    [StaFact]
    public void ReportActivity_ShowsEveryOverlayOfTheWindow_ButNotOfAnotherWindow()
    {
        var (window, overlay, watched) = ShowOverlay(watchPart: true);
        var (_, otherOverlay, _) = ShowOverlay();
        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay) && !IdleAutoHide.GetIsShown(otherOverlay));

        // Activity WPF does not see, such as the mouse over a video surface that is a window of its own.
        IdleAutoHide.ReportActivity(window);

        Assert.True(IdleAutoHide.GetIsShown(overlay));
        Assert.False(IdleAutoHide.GetIsShown(otherOverlay));

        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));
        IdleAutoHide.ReportActivity(watched);
        Assert.True(IdleAutoHide.GetIsShown(overlay));
    }

    [StaFact]
    public void ReportActivity_AtAPoint_ShowsTheOverlaysWhoseWatchedElementIsUnderIt()
    {
        var (window, overlay, watched) = ShowOverlay(watchPart: true);
        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));

        IdleAutoHide.ReportActivity(window, window.PointToScreen(new Point(5, 5)));
        Assert.False(IdleAutoHide.GetIsShown(overlay));

        IdleAutoHide.ReportActivity(window, watched.PointToScreen(new Point(10, 10)));
        Assert.True(IdleAutoHide.GetIsShown(overlay));
    }

    [StaFact]
    public void ReportActivity_WithoutOverlays_OrOutsideAWindow_DoesNothing()
    {
        var window = ShowWindow(new Border());

        IdleAutoHide.ReportActivity(window);
        IdleAutoHide.ReportActivity(new Border(), new Point(1, 1));

        Assert.Null(IdleAutoHideRoot.Find(window));
    }

    [StaFact]
    public void Show_ShowsTheOverlay_AndStartsItsIdleTimeOver()
    {
        var (_, overlay, _) = ShowOverlay();
        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));

        IdleAutoHide.Show(overlay);

        Assert.True(IdleAutoHide.GetIsShown(overlay));
        WaitUntil(() => !IdleAutoHide.GetIsShown(overlay));
    }

    [StaFact]
    public void IsInside_FollowsPopupsAndContextMenusBackToTheirOwner()
    {
        var button = new Button();
        var contextMenu = new ContextMenu { PlacementTarget = button };
        var item = new MenuItem();
        contextMenu.Items.Add(item);
        var popupContent = new Border();
        var popup = new Popup { Child = popupContent };
        var panel = new StackPanel { Children = { button, popup } };

        Assert.True(IdleAutoHideRoot.IsInside(item, panel, out var throughMenu));
        Assert.True(throughMenu);
        Assert.True(IdleAutoHideRoot.IsInside(popupContent, panel, out var throughPopup));
        Assert.True(throughPopup);
        Assert.True(IdleAutoHideRoot.IsInside(button, panel, out var direct));
        Assert.False(direct);
        Assert.False(IdleAutoHideRoot.IsInside(new Border(), panel, out _));
    }

    private (Window Window, FrameworkElement Overlay, UIElement Watched) ShowOverlay(
        bool watchPart = false,
        UIElement? content = null,
        Cursor? watchedCursor = null,
        Action<FrameworkElement>? configure = null)
    {
        var watched = new Border { Background = Brushes.Black, Width = 200, Height = 120, HorizontalAlignment = HorizontalAlignment.Right, Cursor = watchedCursor };
        var overlay = new Border
        {
            Background = Brushes.Gray,
            Height = 40,
            VerticalAlignment = VerticalAlignment.Bottom,
            Child = content,
        };

        IdleAutoHide.SetFadeDuration(overlay, TimeSpan.Zero);

        if (watchPart)
        {
            IdleAutoHide.SetWatchElement(overlay, watched);
        }

        configure?.Invoke(overlay);
        IdleAutoHide.SetAfter(overlay, After);

        var window = ShowWindow(new Grid { Children = { watched, overlay } });
        return (window, overlay, watchPart ? watched : window);
    }

    private Window ShowWindow(UIElement content)
    {
        var window = new Window
        {
            Width = 400,
            Height = 300,
            Left = 50,
            Top = 50,
            WindowStartupLocation = WindowStartupLocation.Manual,
            ShowActivated = false,
            ShowInTaskbar = false,
            Content = content,
        };

        windows.Add(window);
        window.Show();
        Pump();
        return window;
    }

    private static void PressKey(
        Window window,
        UIElement source,
        Key key)
    {
        var presentationSource = PresentationSource.FromVisual(window)!;
        InputManager.Current.ProcessInput(
            new KeyEventArgs(Keyboard.PrimaryDevice, presentationSource, Environment.TickCount, key)
            {
                RoutedEvent = Keyboard.PreviewKeyDownEvent,
                Source = source,
            });
    }

    private static void ProcessWithLateSource(
        InputEventArgs input,
        UIElement source)
    {
        void SetSourceLate(
            object sender,
            NotifyInputEventArgs e)
        {
            if (ReferenceEquals(e.StagingItem.Input, input))
            {
                input.Source ??= source;
            }
        }

        InputManager.Current.PreNotifyInput += SetSourceLate;

        try
        {
            InputManager.Current.ProcessInput(input);
        }
        finally
        {
            InputManager.Current.PreNotifyInput -= SetSourceLate;
        }
    }

    private static void Pump()
        => Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);

    private static void WaitFor(TimeSpan duration)
    {
        var frame = new DispatcherFrame();
        var timer = new DispatcherTimer(duration, DispatcherPriority.Background, (_, _) => frame.Continue = false, Dispatcher.CurrentDispatcher);
        timer.Start();
        Dispatcher.PushFrame(frame);
        timer.Stop();
    }

    private static void WaitUntil(Func<bool> condition)
    {
        var stopwatch = Stopwatch.StartNew();
        Pump();

        while (!condition())
        {
            Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(5), "The condition was not met in time.");
            WaitFor(TimeSpan.FromMilliseconds(20));
        }

        Pump();
    }

    /// <summary>A finger at a fixed point on the screen, over the window it is given.</summary>
    private sealed class TestTouchDevice : TouchDevice
    {
        private readonly Point screenPoint;

        public TestTouchDevice(
            PresentationSource activeSource,
            Point screenPoint)
            : base(deviceId: 1)
        {
            this.screenPoint = screenPoint;
            SetActiveSource(activeSource);
        }

        public override TouchPoint GetTouchPoint(IInputElement relativeTo)
        {
            var position = ((Visual)relativeTo).PointFromScreen(screenPoint);
            return new TouchPoint(this, position, new Rect(position, new Size(1, 1)), TouchAction.Move);
        }

        public override TouchPointCollection GetIntermediateTouchPoints(
            IInputElement relativeTo)
            => [];
    }
}