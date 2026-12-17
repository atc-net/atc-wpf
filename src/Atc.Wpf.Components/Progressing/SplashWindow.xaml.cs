namespace Atc.Wpf.Components.Progressing;

/// <summary>
/// A splash window for an app's start-up. It shows a <see cref="SplashView"/> in one of Atc's looks
/// (<see cref="SplashOptions.Look"/>) or a look of the app's own (<see cref="SplashOptions.LookSource"/>). The
/// message and the bar show what <see cref="SplashProgress.Report(string, double?)"/> reports (through
/// <see cref="MessageListener"/> and <see cref="PercentListener"/>).
/// </summary>
/// <remarks>
/// <para>
/// The splash never becomes <see cref="Application.MainWindow"/>, which WPF makes of the first window an app creates.
/// Otherwise the dialogs opened during start-up would get the splash as their owner and close with it.
/// </para>
/// <para>
/// Closing it fades it out (<see cref="SplashOptions.FadeOutDuration"/>), however it is closed. Close it after the
/// main window is created: with the default <see cref="ShutdownMode.OnLastWindowClose"/>, closing the only window
/// ends the app.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// var splash = SplashWindow.Show(new SplashOptions
/// {
///     Title = "My app",
///     Version = Assembly.GetEntryAssembly()!.GetName().Version,
/// });
///
/// SplashProgress.Report("Loading settings", 10);
/// ...
/// mainWindow.Show();
/// splash.Close();
/// </code>
/// </example>
public sealed partial class SplashWindow
{
    private const string LooksSource = "pack://application:,,,/Atc.Wpf.Components;component/Progressing/SplashView.xaml";
    private const string FluentLooksSource = "pack://application:,,,/Atc.Wpf.Components;component/Styles/Fluent/SplashView.xaml";
    private const string LookKeyPrefix = "AtcApps.Styles.SplashView.";

    private readonly TimeSpan fadeOutDuration;
    private bool isFading;
    private bool isFadedOut;
    private bool isClosed;

    /// <summary>
    /// Initializes a new instance of the <see cref="SplashWindow"/> class, without showing it.
    /// </summary>
    /// <param name="options">What it shows.</param>
    /// <exception cref="ArgumentOutOfRangeException">The size is not positive, or a time is negative.</exception>
    public SplashWindow(SplashOptions options)
        : this(options ?? throw new ArgumentNullException(nameof(options)), ownThread: false)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SplashWindow"/> class, on the app's UI thread or on a thread of
    /// its own (where <see cref="SplashHandle"/> hands it the progress).
    /// </summary>
    internal SplashWindow(
        SplashOptions options,
        bool ownThread)
    {
        ValidateOptions(options);

        // WPF made this window the app's MainWindow if it had none: give that back.
        if (Application.Current is { } application &&
            application.CheckAccess() &&
            ReferenceEquals(application.MainWindow, this))
        {
            application.MainWindow = null;
        }

        InitializeComponent();

        fadeOutDuration = options.FadeOutDuration;
        Topmost = options.Topmost;

        var title = options.Title ?? System.Reflection.Assembly.GetEntryAssembly()?.GetName().Name ?? string.Empty;
        Title = title;
        AutomationProperties.SetName(this, title);

        // The app's look (Classic or Fluent), found on the app's thread: on its own thread the options carry it.
        var appLook = options.AppLook ?? FindAppLook();

        View.Style = ResolveLook(options, Resources, appLook);
        ApplyOptions(View, options, title);
        View.IsHighContrast = SystemParameters.HighContrast;
        SetUpMotion(options, ownThread);

        // On its own thread, the handle hands the progress over (the listeners belong to the app's thread).
        if (ownThread)
        {
            if (appLook == Atc.Wpf.Theming.AtcLook.Fluent)
            {
                UseOwnFluentStyles();
            }
            else
            {
                UseOwnBarStyle();
            }

            View.IsIndeterminate = !options.ShowPercent;
        }
        else
        {
            BindToListeners(options.ShowPercent);
        }
    }

    /// <summary>
    /// Creates a splash, shows it and lets it draw before it returns.
    /// </summary>
    /// <param name="options">What it shows.</param>
    /// <returns>The splash; close it when the main window is up.</returns>
    public static SplashWindow Show(SplashOptions options)
    {
        var splash = new SplashWindow(options);
        splash.Show();
        DispatcherHelper.DoEvents();
        return splash;
    }

    /// <inheritdoc />
    protected override void OnClosing(CancelEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnClosing(e);

        if (e.Cancel)
        {
            return;
        }

        if (HoldsForMinimumTime())
        {
            e.Cancel = true;
            return;
        }

        if (isFadedOut || closeNow || !ShouldFade())
        {
            return;
        }

        // The fade runs first, in front of the app's windows; its end closes the window. Closed when the app shuts
        // down, the window can't wait.
        e.Cancel = true;
        Topmost = true;

        if (isFading)
        {
            return;
        }

        isFading = true;
        var fade = new DoubleAnimation(0, new Duration(fadeOutDuration));
        fade.Completed += OnFadeCompleted;
        BeginAnimation(OpacityProperty, fade);
    }

    /// <inheritdoc />
    protected override void OnClosed(EventArgs e)
    {
        isClosed = true;
        minimumTimer?.Stop();
        base.OnClosed(e);
    }

    /// <summary>
    /// Refuses a size that is set and not positive, and a negative time.
    /// </summary>
    internal static void ValidateOptions(SplashOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (!IsSizeAllowed(options.Width) || !IsSizeAllowed(options.Height))
        {
            throw new ArgumentOutOfRangeException(nameof(options), "The width and height of a splash must be positive.");
        }

        if (options.FadeOutDuration < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(options), options.FadeOutDuration, "The fade-out time can't be negative.");
        }

        if (options.FadeInDuration < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(options), options.FadeInDuration, "The fade-in time can't be negative.");
        }

        if (options.MinimumDisplayTime < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(options), options.MinimumDisplayTime, "The minimum display time can't be negative.");
        }
    }

    /// <summary>
    /// Sets what the options give on the view, as local values, so they win over the look's own.
    /// </summary>
    internal static void ApplyOptions(
        SplashView view,
        SplashOptions options,
        string title)
    {
        view.Title = title;

        // A value that is not given leaves the look's own: a family look can set the overline, say.
        SetIfGiven(view, SplashView.VersionTextProperty, options.VersionText ?? FormatVersion(options.Version));
        SetIfGiven(view, SplashView.LogoProperty, options.Logo);
        SetIfGiven(view, SplashView.OverlineProperty, options.Overline);
        SetIfGiven(view, SplashView.TaglineProperty, options.Tagline);
        SetIfGiven(view, SplashView.BadgeProperty, options.Badge);
        SetIfGiven(view, SplashView.FooterProperty, options.Footer);

        if (options.AnimatePicture)
        {
            view.AnimatePicture = true;
        }

        SetIfGiven(view, SplashView.PictureProperty, options.Picture);
        SetIfGiven(view, BackgroundProperty, options.Background);
        SetIfGiven(view, ForegroundProperty, options.Foreground);
        SetIfGiven(view, SplashView.AccentProperty, options.Accent);
        SetIfGiven(view, SplashView.ScrimProperty, options.Scrim);
        SetIfGiven(view, SplashView.TitleFontFamilyProperty, options.TitleFontFamily);

        if (!double.IsNaN(options.Width))
        {
            view.Width = options.Width;
        }

        if (!double.IsNaN(options.Height))
        {
            view.Height = options.Height;
        }
    }

    /// <summary>
    /// The look: <see cref="SplashOptions.LookSource"/> when it can be used (its dictionary is merged into
    /// <paramref name="windowResources"/>), otherwise Atc's look named by <see cref="SplashOptions.Look"/>, in the
    /// app's look (<paramref name="appLook"/>: Classic, or Fluent's Card, Side and Minimal).
    /// </summary>
    internal static Style ResolveLook(
        SplashOptions options,
        ResourceDictionary windowResources,
        Atc.Wpf.Theming.AtcLook appLook)
    {
        if (options.LookSource is { } source &&
            LoadCustomLook(source) is { } custom)
        {
            windowResources.MergedDictionaries.Add(custom.Dictionary);
            return custom.Style;
        }

        var looksSource = appLook == Atc.Wpf.Theming.AtcLook.Fluent ? FluentLooksSource : LooksSource;
        var looks = new ResourceDictionary { Source = new Uri(looksSource, UriKind.Absolute) };
        if (looks[LookKeyPrefix + options.Look] is Style style)
        {
            return style;
        }

        Trace.TraceWarning($"{nameof(SplashWindow)}: there is no look '{options.Look}', so the splash has the Card look.");
        return (Style)looks[LookKeyPrefix + nameof(SplashLook.Card)];
    }

    /// <summary>
    /// The look of the app on this thread: <see cref="Atc.Wpf.Theming.AtcLook.Fluent"/> when the app's resources hold
    /// Atc's Fluent dictionaries, otherwise (also on another thread, or without an app) Classic.
    /// </summary>
    internal static Atc.Wpf.Theming.AtcLook FindAppLook()
        => Application.Current is { } application && application.CheckAccess()
            ? Atc.Wpf.Theming.Theming.AtcLooks.GetLook(application.Resources)
            : Atc.Wpf.Theming.AtcLook.Classic;

    private static (ResourceDictionary Dictionary, Style Style)? LoadCustomLook(
        Uri source)
    {
        if (!source.IsAbsoluteUri)
        {
            Trace.TraceWarning($"{nameof(SplashWindow)}: the look '{source}' is not an absolute address (such as pack://application:,,,/MyApp;component/SplashLook.xaml), so the splash has its own look.");
            return null;
        }

        ResourceDictionary dictionary;

        try
        {
            dictionary = new ResourceDictionary { Source = source };
        }
        catch (Exception ex) when (ex is IOException or XamlParseException or InvalidOperationException or NotSupportedException or InvalidCastException or ArgumentException or UriFormatException or UnauthorizedAccessException)
        {
            Trace.TraceWarning($"{nameof(SplashWindow)}: the look '{source}' can't be loaded, so the splash has its own look. {ex.Message}");
            return null;
        }

        if (dictionary[typeof(SplashView)] is Style style)
        {
            return (dictionary, style);
        }

        Trace.TraceWarning($"{nameof(SplashWindow)}: the look '{source}' holds no style for {nameof(SplashView)} (a style with TargetType {nameof(SplashView)} and no key), so the splash has its own look.");
        return null;
    }

    private static bool IsSizeAllowed(double size)
        => double.IsNaN(size) || (size > 0 && !double.IsInfinity(size));

    private static void SetIfGiven(
        DependencyObject target,
        DependencyProperty property,
        object? value)
    {
        if (value is not null)
        {
            target.SetValue(property, value);
        }
    }

    private static string? FormatVersion(Version? version)
    {
        if (version is null)
        {
            return null;
        }

        var fields = version.Revision > 0 ? 4 : version.Build >= 0 ? 3 : 2;
        return $"{Word.Version} {version.ToString(fields)}";
    }

    private bool ShouldFade()
        => fadeOutDuration > TimeSpan.Zero &&
           IsVisible &&
           AnimationsAllowed() &&
           !Dispatcher.HasShutdownStarted;

    private void OnFadeCompleted(
        object? sender,
        EventArgs e)
    {
        isFadedOut = true;

        if (!isClosed)
        {
            Close();
        }
    }

    private void BindToListeners(bool showPercent)
    {
        // Touched here first, the listeners are made on this (the UI) thread.
        var messages = MessageListener.Instance;
        var percents = PercentListener.Instance;

        if (!messages.CheckAccess() || !percents.CheckAccess())
        {
            Trace.TraceWarning($"{nameof(SplashWindow)}: the progress listeners belong to another thread, so the splash shows no progress. Report it with {nameof(SplashProgress)}, which makes them on the UI thread.");
            View.IsIndeterminate = true;
            return;
        }

        _ = View.SetBinding(
            SplashView.MessageProperty,
            new Binding(nameof(MessageListener.Message)) { Source = messages, Mode = BindingMode.OneWay });

        if (showPercent)
        {
            _ = View.SetBinding(
                SplashView.PercentProperty,
                new Binding(nameof(PercentListener.Percent)) { Source = percents, Mode = BindingMode.OneWay });
        }
        else
        {
            View.IsIndeterminate = true;
        }
    }
}