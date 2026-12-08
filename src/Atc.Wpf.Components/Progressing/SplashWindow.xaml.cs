namespace Atc.Wpf.Components.Progressing;

/// <summary>
/// A splash window for an app's start-up: logo, title, version, a message and a progress bar, in the app's theme.
/// The message and the bar show what <see cref="SplashProgress.Report(string, double?)"/> reports (through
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
    private readonly TimeSpan fadeOutDuration;
    private bool isFading;
    private bool isFadedOut;
    private bool isClosed;

    /// <summary>
    /// Initializes a new instance of the <see cref="SplashWindow"/> class, without showing it.
    /// </summary>
    /// <param name="options">What it shows.</param>
    /// <exception cref="ArgumentOutOfRangeException">The size is not positive, or the fade-out time is negative.
    /// </exception>
    public SplashWindow(SplashOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (!(options.Width > 0) || !(options.Height > 0) || double.IsInfinity(options.Width) || double.IsInfinity(options.Height))
        {
            throw new ArgumentOutOfRangeException(nameof(options), "The width and height of a splash must be positive.");
        }

        if (options.FadeOutDuration < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(options), options.FadeOutDuration, "The fade-out time can't be negative.");
        }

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
        CardArea.Width = options.Width;
        CardArea.Height = options.Height;

        var title = options.Title ?? System.Reflection.Assembly.GetEntryAssembly()?.GetName().Name ?? string.Empty;
        Title = title;
        System.Windows.Automation.AutomationProperties.SetName(this, title);
        TitleText.Text = title;
        TitleText.Visibility = title.Length == 0 ? Visibility.Collapsed : Visibility.Visible;

        var version = options.VersionText ?? FormatVersion(options.Version);
        VersionText.Text = version;
        VersionText.Visibility = string.IsNullOrEmpty(version) ? Visibility.Collapsed : Visibility.Visible;

        LogoImage.Source = options.Logo;
        LogoImage.Visibility = options.Logo is null ? Visibility.Collapsed : Visibility.Visible;

        BindToListeners(options.ShowPercent);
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

        if (e.Cancel || isFadedOut || !ShouldFade())
        {
            return;
        }

        // The fade runs first; its end closes the window. Closed when the app shuts down, the window can't wait.
        e.Cancel = true;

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
        base.OnClosed(e);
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
           SystemParameters.ClientAreaAnimation &&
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
            ProgressBar.IsIndeterminate = true;
            return;
        }

        _ = MessageText.SetBinding(
            TextBlock.TextProperty,
            new Binding(nameof(MessageListener.Message)) { Source = messages, Mode = BindingMode.OneWay });

        if (showPercent)
        {
            _ = ProgressBar.SetBinding(
                RangeBase.ValueProperty,
                new Binding(nameof(PercentListener.Percent)) { Source = percents, Mode = BindingMode.OneWay });
        }
        else
        {
            ProgressBar.IsIndeterminate = true;
        }
    }
}