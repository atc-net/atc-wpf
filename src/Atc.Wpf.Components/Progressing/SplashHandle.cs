namespace Atc.Wpf.Components.Progressing;

/// <summary>
/// A splash shown on a thread of its own by <see cref="SplashWindow.ShowOnOwnThread(SplashOptions)"/>. Its methods
/// can be called from any thread; they do nothing once the splash is closed.
/// </summary>
/// <remarks>
/// If the splash could not be started, the handle does nothing and <see cref="Closed"/> is complete; the reason is
/// written as a trace warning. The app starts as it would without a splash.
/// </remarks>
public sealed class SplashHandle : IDisposable
{
    private readonly Lock sync = new();
    private readonly TaskCompletionSource closed = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly Func<ResourceDictionary?> themeSource;
    private SplashProgressForwarder? forwarder;
    private Dispatcher? appDispatcher;
    private bool followsTheme;
    private Dispatcher? dispatcher;
    private SplashWindow? window;
    private PendingAction pending;
    private bool pendingHidden;
    private bool closeAsked;

    internal SplashHandle(Func<ResourceDictionary?> themeSource)
    {
        this.themeSource = themeSource;
    }

    private enum PendingAction
    {
        None,
        Close,
        CloseNow,
    }

    /// <summary>
    /// Gets a value indicating whether the splash is gone (closed, or never started).
    /// </summary>
    public bool IsClosed => closed.Task.IsCompleted;

    /// <summary>
    /// Gets a task that completes when the splash window is closed and its thread has ended.
    /// </summary>
    public Task Closed => closed.Task;

    /// <summary>
    /// Gets the splash's window, for tests; use it on <see cref="Dispatcher"/> only.
    /// </summary>
    internal SplashWindow? Window
    {
        get
        {
            lock (sync)
            {
                return window;
            }
        }
    }

    /// <summary>
    /// Gets the dispatcher of the splash's thread, for tests.
    /// </summary>
    internal Dispatcher? Dispatcher
    {
        get
        {
            lock (sync)
            {
                return dispatcher;
            }
        }
    }

    /// <summary>
    /// Fades the splash out (after <see cref="SplashOptions.MinimumDisplayTime"/>, if it is not up yet) and closes it;
    /// its thread ends afterwards.
    /// </summary>
    public void Close()
    {
        lock (sync)
        {
            closeAsked = true;
        }

        Request(PendingAction.Close, x => x.Close());
    }

    /// <summary>
    /// Hides the splash, for a set-up dialog during start-up. <see cref="Show"/> shows it again with the last report.
    /// </summary>
    public void Hide()
        => OnSplashThread(x => x.Hide(), hidden: true);

    /// <summary>
    /// Shows the splash again after <see cref="Hide"/>.
    /// </summary>
    public void Show()
        => OnSplashThread(x => x.Show(), hidden: false);

    /// <summary>
    /// Closes the splash at once, without a fade, unless <see cref="Close"/> was called: that close goes on as asked
    /// (the minimum display time and the fade), and the splash's thread cleans up when it ends. So a
    /// <see langword="using"/> declaration around a start-up that ends with <see cref="Close"/> keeps the fade, and
    /// closes the splash at once when the start-up fails before it.
    /// </summary>
    public void Dispose()
    {
        lock (sync)
        {
            if (closeAsked)
            {
                return;
            }
        }

        CloseAtOnce();
    }

    /// <summary>
    /// Starts the splash's thread and waits until the splash has drawn its first frame, at most
    /// <paramref name="firstFrameTimeout"/>.
    /// </summary>
    internal void Start(
        SplashOptions options,
        Func<SplashOptions, SplashWindow> createWindow,
        TimeSpan firstFrameTimeout)
    {
        var theme = TakeTheme();
        forwarder = new SplashProgressForwarder();
        HookApp();

        using var ready = new ManualResetEventSlim();
        var thread = new Thread(() => Run(options, theme, createWindow, ready))
        {
            IsBackground = true,
            Name = "Atc splash",
        };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        _ = ready.Wait(firstFrameTimeout);
    }

    /// <summary>
    /// Takes the theme from the theme source again and hands it to the splash.
    /// </summary>
    internal void FollowTheme()
    {
        var theme = TakeTheme();
        OnSplashThread(x => x.ApplyThemeSnapshot(theme), hidden: null);
    }

    private void Run(
        SplashOptions options,
        IReadOnlyList<KeyValuePair<object, object>> theme,
        Func<SplashOptions, SplashWindow> createWindow,
        ManualResetEventSlim ready)
    {
        try
        {
            var splashDispatcher = Dispatcher.CurrentDispatcher;
            splashDispatcher.UnhandledException += OnSplashUnhandledException;

            var splash = createWindow(options);
            splash.ApplyThemeSnapshot(theme);
            splash.ContentRendered += (_, _) => SetQuietly(ready);
            splash.Closed += (_, _) => splashDispatcher.BeginInvokeShutdown(DispatcherPriority.Background);

            PendingAction action;
            bool hidden;

            lock (sync)
            {
                dispatcher = splashDispatcher;
                window = splash;
                action = pending;
                hidden = pendingHidden;
            }

            forwarder?.Attach(splashDispatcher, splash.ShowProgress);

            // Asked to hide or close before it was there: no first frame to wait for.
            if (!ShowAsAsked(splash, action, hidden))
            {
                SetQuietly(ready);
            }

            System.Windows.Threading.Dispatcher.Run();
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            Trace.TraceWarning($"{nameof(SplashWindow)}: the splash on its own thread could not be shown, so the app starts without it. {ex.Message}");
        }
        finally
        {
            Finish();
            SetQuietly(ready);
        }
    }

    /// <summary>
    /// Shows the splash, or does what was asked before it was there. Returns true when it is shown and stays.
    /// </summary>
    private static bool ShowAsAsked(
        SplashWindow splash,
        PendingAction action,
        bool hidden)
    {
        switch (action)
        {
            case PendingAction.CloseNow:
                splash.CloseNow();
                return false;
            case PendingAction.Close:
                if (!hidden)
                {
                    splash.Show();
                }

                splash.Close();
                return false;
            default:
                if (!hidden)
                {
                    splash.Show();
                }

                return !hidden;
        }
    }

    private void Request(
        PendingAction action,
        Action<SplashWindow> onSplash)
    {
        lock (sync)
        {
            if (IsClosed)
            {
                return;
            }

            if (dispatcher is null)
            {
                pending = action > pending ? action : pending;
                return;
            }
        }

        OnSplashThread(onSplash, hidden: null);
    }

    private void OnSplashThread(
        Action<SplashWindow> action,
        bool? hidden)
    {
        Dispatcher? splashDispatcher;
        SplashWindow? splash;

        lock (sync)
        {
            if (IsClosed)
            {
                return;
            }

            if (dispatcher is null)
            {
                if (hidden is { } value)
                {
                    pendingHidden = value;
                }

                return;
            }

            splashDispatcher = dispatcher;
            splash = window;
        }

        if (splash is not null && !splashDispatcher.HasShutdownStarted)
        {
            _ = splashDispatcher.BeginInvoke(() => action(splash));
        }
    }

    private IReadOnlyList<KeyValuePair<object, object>> TakeTheme()
    {
        try
        {
            return SplashThemeSnapshot.Take(themeSource());
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            Trace.TraceWarning($"{nameof(SplashWindow)}: the app's theme can't be read, so the splash on its own thread has the look's own colours. {ex.Message}");
            return [];
        }
    }

    /// <summary>
    /// The splash closes at once when the app's thread shuts down, and follows the app's theme while it shows.
    /// </summary>
    private void HookApp()
    {
        appDispatcher = System.Windows.Threading.Dispatcher.FromThread(Thread.CurrentThread);

        if (appDispatcher is not null)
        {
            appDispatcher.ShutdownStarted += OnAppShutdownStarted;
        }

        if (Application.Current is { } application && application.CheckAccess())
        {
            ThemeManager.Current.ThemeChanged += OnThemeChanged;
            followsTheme = true;
        }
    }

    private void UnhookApp()
    {
        if (appDispatcher is not null)
        {
            appDispatcher.ShutdownStarted -= OnAppShutdownStarted;
        }

        if (followsTheme)
        {
            ThemeManager.Current.ThemeChanged -= OnThemeChanged;
        }
    }

    /// <summary>
    /// The app's thread is going away: the splash goes at once, also during a close that was asked for.
    /// </summary>
    private void OnAppShutdownStarted(
        object? sender,
        EventArgs e)
        => CloseAtOnce();

    private void CloseAtOnce()
    {
        Request(PendingAction.CloseNow, x => x.CloseNow());
        forwarder?.Dispose();
    }

    private void OnThemeChanged(
        object? sender,
        ThemeChangedEventArgs e)
        => FollowTheme();

    private void OnSplashUnhandledException(
        object sender,
        DispatcherUnhandledExceptionEventArgs e)
    {
        // Nothing in the splash may end the app: the splash goes instead.
        e.Handled = true;
        Trace.TraceWarning($"{nameof(SplashWindow)}: the splash on its own thread failed and is closed. {e.Exception.Message}");
        ((Dispatcher)sender).BeginInvokeShutdown(DispatcherPriority.Send);
    }

    private void Finish()
    {
        lock (sync)
        {
            window = null;
        }

        forwarder?.Dispose();
        UnhookApp();
        closed.TrySetResult();
    }

    private static void SetQuietly(ManualResetEventSlim ready)
    {
        try
        {
            ready.Set();
        }
        catch (ObjectDisposedException)
        {
            // The caller stopped waiting.
        }
    }
}