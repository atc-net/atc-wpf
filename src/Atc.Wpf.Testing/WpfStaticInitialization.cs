namespace Atc.Wpf.Testing;

/// <summary>
/// Runs WPF's type initializers once per process, on a thread of their own, before any test thread loads XAML, and keeps
/// WPF set up on that thread for the rest of the test run.
/// </summary>
/// <remarks>
/// WPF can deadlock when several UI threads start using it at the same time: a thread loading XAML holds the shared
/// BAML schema lock and waits for a type initializer (such as <see cref="ContentPresenter"/>'s), while the thread
/// running that initializer builds a default template and waits for the schema lock. Tests run on many STA threads in
/// parallel, so the first ones would hit this race. The Atc theme provider is registered here too: it registers itself
/// with the process-wide theme manager when its type is first used, which fails when another thread has a view on the
/// theme collections at that moment.
/// <para>
/// The thread then keeps a hidden window and runs its dispatcher until the process ends; it is a background thread, so
/// it never holds the process. Without a thread that keeps a window, a test whose thread's dispatcher shuts down when it
/// ends (<see cref="WpfTestBase"/>, so that the test host does not wait for it when it exits) makes the next test set
/// WPF's rendering up again, about 150 ms a test.
/// </para>
/// <para>
/// <see cref="StaRunner"/> and <see cref="OffScreenHost"/> call <see cref="EnsureInitialized"/> themselves. Tests on
/// threads of the test framework's own (such as xunit's <c>[StaFact]</c>) call it first, or use
/// <see cref="WpfInitializationFixture"/> as an assembly fixture.
/// </para>
/// </remarks>
public static class WpfStaticInitialization
{
    private static readonly Lazy<System.Windows.Interop.HwndSource> Initialized = new(Initialize, LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>
    /// Runs WPF's type initializers, once per process; later calls return at once, and calls from other threads
    /// during the first wait for it.
    /// </summary>
    public static void EnsureInitialized()
        => _ = Initialized.Value;

    /// <summary>
    /// Runs code on the thread that keeps WPF set up for the test run, and waits for it; a failure comes back as
    /// itself. Use it for a library that registers itself with the process-wide theme manager when its type is first
    /// used, such as Fluent.Ribbon's or MahApps' theme provider: the theme manager's lists belong to this thread, so a
    /// registration from a test thread fails, and a failed type initializer stays failed for the whole process.
    /// </summary>
    /// <example>
    /// In the test project's assembly fixture, before any test loads the library's styles:
    /// <code>
    /// WpfStaticInitialization.RunOnInitializationThread(
    ///     () => RuntimeHelpers.RunClassConstructor(typeof(Fluent.Theming.RibbonLibraryThemeProvider).TypeHandle));
    /// </code>
    /// </example>
    /// <param name="action">The code.</param>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Every exception is handed back to the caller's thread and thrown there; the thread must go on for the rest of the test run.")]
    public static void RunOnInitializationThread(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        var dispatcher = KeepAliveDispatcher;

        if (dispatcher.CheckAccess())
        {
            action();
            return;
        }

        ExceptionDispatchInfo? failure = null;
        dispatcher.Invoke(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                failure = ExceptionDispatchInfo.Capture(ex);
            }
        });

        failure?.Throw();
    }

    /// <summary>
    /// Gets the dispatcher of the thread that keeps WPF set up for the test run.
    /// </summary>
    internal static Dispatcher KeepAliveDispatcher
        => Initialized.Value.Dispatcher;

    private static System.Windows.Interop.HwndSource Initialize()
    {
        var started = new TaskCompletionSource<System.Windows.Interop.HwndSource>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() => Run(started))
        {
            IsBackground = true,
            Name = "Atc.Wpf.Testing initialization",
        };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return started.Task.GetAwaiter().GetResult();
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Every exception is handed back to the caller's thread and thrown there.")]
    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "The window lives as long as the process: it keeps WPF set up for the test run.")]
    private static void Run(
        TaskCompletionSource<System.Windows.Interop.HwndSource> started)
    {
        System.Windows.Interop.HwndSource window;

        try
        {
            RunTypeInitializers();
            window = CreateHiddenWindow();
        }
        catch (Exception ex)
        {
            Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
            started.SetException(ex);
            return;
        }

        started.SetResult(window);
        Dispatcher.Run();
    }

    private static System.Windows.Interop.HwndSource CreateHiddenWindow()
    {
        // No WS_VISIBLE in the style: the window is never shown.
        var parameters = new System.Windows.Interop.HwndSourceParameters("Atc.Wpf.Testing")
        {
            WindowStyle = 0,
            Width = 1,
            Height = 1,
        };

        return new System.Windows.Interop.HwndSource(parameters)
        {
            RootVisual = new Border(),
        };
    }

    private static void RunTypeInitializers()
    {
        var frameworkElementTypes = typeof(FrameworkElement).Assembly
            .GetTypes()
            .Where(t => typeof(DependencyObject).IsAssignableFrom(t) && !t.ContainsGenericParameters);

        foreach (var type in frameworkElementTypes)
        {
            RuntimeHelpers.RunClassConstructor(type.TypeHandle);
        }

        // pack://application URIs need the Application type initialized (not an instance), and the theme dictionaries
        // use the StaticResource markup extension from Atc.Wpf.
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(Atc.Wpf.Theming.Theming.AtcAppsLibraryThemeProvider).TypeHandle);
    }
}