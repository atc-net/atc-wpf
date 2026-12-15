namespace Atc.Wpf.Translation;

/// <content>
/// Every window's <see cref="FrameworkElement.Language"/> follows the <see cref="FormatCulture"/>.
/// </content>
public static partial class CultureManager
{
    private static readonly Lock WindowLock = new();
    private static readonly List<WeakReference<Window>> LoadedWindows = [];
    private static bool updateWindowLanguage = true;
    private static int isUpdatingWindowLanguage;

    /// <summary>
    /// Gets or sets a value indicating whether every window's <see cref="FrameworkElement.Language"/> follows the
    /// <see cref="FormatCulture"/> once the <see cref="UiCulture"/> has been set. The default is <see langword="true"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// WPF formats a binding's <c>StringFormat</c>, and reads a number or a date typed into a bound box, in the
    /// element's <see cref="FrameworkElement.Language"/>, which is en-US unless it is set: it does not follow
    /// <see cref="CultureInfo.CurrentCulture"/>. So the open windows get the <see cref="FormatCulture"/> when it changes,
    /// and each new window when it is loaded, and their bindings format again. WPF makes a binding's culture from the
    /// language's name, so it has the culture's standard format, without the user's own changes to it in Windows;
    /// a binding with <see cref="FormatCulture"/> as its <c>ConverterCulture</c> has them.
    /// </para>
    /// <para>
    /// A window whose <see cref="FrameworkElement.Language"/> the app set (in XAML, a style or code) is left alone, and
    /// so is every window while <see cref="CultureManager"/> has not set a format culture (a
    /// <see cref="Translation.FormatCulturePolicy.Fixed"/> format without <see cref="SetBackendCulture"/>). Setting it to
    /// <see langword="false"/> leaves the windows as they are.
    /// </para>
    /// </remarks>
    public static bool UpdateWindowLanguage
    {
        get => updateWindowLanguage;
        set
        {
            updateWindowLanguage = value;
            UpdateOpenWindowsLanguage();
        }
    }

    /// <summary>
    /// Called when the UI culture is set: from then on, the windows follow.
    /// </summary>
    private static void StartUpdatingWindowLanguage()
    {
        if (Interlocked.Exchange(ref isUpdatingWindowLanguage, 1) == 0)
        {
            EventManager.RegisterClassHandler(
                typeof(Window),
                FrameworkElement.LoadedEvent,
                new RoutedEventHandler(OnWindowLoaded));
        }

        UpdateOpenWindowsLanguage();
    }

    private static void UpdateOpenWindowsLanguage()
    {
        if (!updateWindowLanguage || Volatile.Read(ref isUpdatingWindowLanguage) == 0)
        {
            return;
        }

        foreach (var window in GetLoadedWindows())
        {
            InvokeOnWindowThread(window, () => ApplyFormatCultureToWindow(window));
        }

        // Windows loaded before the windows were followed: Application.Windows lists them, on the app's thread.
        if (Application.Current is { } application)
        {
            InvokeOnWindowThread(application, () =>
            {
                foreach (var window in application.Windows.OfType<Window>())
                {
                    ApplyFormatCultureToWindow(window);
                }
            });
        }
    }

    private static void OnWindowLoaded(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not Window window)
        {
            return;
        }

        lock (WindowLock)
        {
            LoadedWindows.RemoveAll(x => !x.TryGetTarget(out var target) || ReferenceEquals(target, window));
            LoadedWindows.Add(new WeakReference<Window>(window));
        }

        ApplyFormatCultureToWindow(window);
    }

    private static List<Window> GetLoadedWindows()
    {
        lock (WindowLock)
        {
            var windows = new List<Window>(LoadedWindows.Count);
            LoadedWindows.RemoveAll(x => !x.TryGetTarget(out _));

            foreach (var reference in LoadedWindows)
            {
                if (reference.TryGetTarget(out var window))
                {
                    windows.Add(window);
                }
            }

            return windows;
        }
    }

    private static void InvokeOnWindowThread(
        DispatcherObject owner,
        Action action)
    {
        var dispatcher = owner.Dispatcher;
        if (dispatcher.HasShutdownStarted)
        {
            return;
        }

        if (dispatcher.CheckAccess())
        {
            action();
        }
        else
        {
            _ = dispatcher.BeginInvoke(action);
        }
    }

    /// <summary>
    /// The culture is read when it runs, so the last change wins when several are queued on another thread.
    /// </summary>
    private static void ApplyFormatCultureToWindow(Window window)
    {
        if (!updateWindowLanguage ||
            formatCulture is not { } culture ||
            DependencyPropertyHelper.GetValueSource(window, FrameworkElement.LanguageProperty).BaseValueSource != BaseValueSource.Default)
        {
            return;
        }

        XmlLanguage language;

        try
        {
            language = XmlLanguage.GetLanguage(culture.IetfLanguageTag);
        }
        catch (ArgumentException ex)
        {
            TraceOnce.Warn(
                $"culture:language:{culture.Name}",
                $"CultureManager: the windows' Language can't be '{culture.IetfLanguageTag}' ({ex.Message}); it is left as it is.");
            return;
        }

        if (!Equals(window.Language, language))
        {
            // SetCurrentValue keeps the value source Default, so the next change knows the app did not set it.
            window.SetCurrentValue(FrameworkElement.LanguageProperty, language);
        }
    }
}