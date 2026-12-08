namespace Atc.Wpf.Testing;

/// <summary>
/// Runs WPF's type initializers once per process, on a thread of their own, before any test thread loads XAML.
/// </summary>
/// <remarks>
/// WPF can deadlock when several UI threads start using it at the same time: a thread loading XAML holds the shared
/// BAML schema lock and waits for a type initializer (such as <see cref="ContentPresenter"/>'s), while the thread
/// running that initializer builds a default template and waits for the schema lock. Tests run on many STA threads in
/// parallel, so the first ones would hit this race. The Atc theme provider is registered here too: it registers itself
/// with the process-wide theme manager when its type is first used, which fails when another thread has a view on the
/// theme collections at that moment.
/// <para>
/// <see cref="StaRunner"/> and <see cref="OffScreenHost"/> call <see cref="EnsureInitialized"/> themselves. Tests on
/// threads of the test framework's own (such as xunit's <c>[StaFact]</c>) call it first, or use
/// <see cref="WpfInitializationFixture"/> as an assembly fixture.
/// </para>
/// </remarks>
public static class WpfStaticInitialization
{
    private static readonly Lazy<bool> Initialized = new(Initialize, LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>
    /// Runs WPF's type initializers, once per process; later calls return at once, and calls from other threads
    /// during the first wait for it.
    /// </summary>
    public static void EnsureInitialized()
        => _ = Initialized.Value;

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Every exception is handed back to the caller's thread and thrown there.")]
    private static bool Initialize()
    {
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                RunTypeInitializers();
            }
            catch (Exception ex)
            {
                failure = ExceptionDispatchInfo.Capture(ex);
            }
            finally
            {
                Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
            }
        })
        {
            IsBackground = true,
            Name = "Atc.Wpf.Testing initialization",
        };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        failure?.Throw();
        return true;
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