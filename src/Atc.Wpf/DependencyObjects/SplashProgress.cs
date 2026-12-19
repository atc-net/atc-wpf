namespace Atc.Wpf.DependencyObjects;

/// <summary>
/// Reports start-up progress in one call: the message goes to <see cref="MessageListener"/> and the percent to
/// <see cref="PercentListener"/>, so a splash window bound to them (such as Atc's <c>SplashWindow</c>) shows it.
/// </summary>
/// <remarks>
/// <para>
/// Called on the UI thread while it is busy loading, it lets the window draw before it returns. Called on another
/// thread, it hands the change to the UI thread and returns at once.
/// </para>
/// <para>
/// <see cref="Reported"/> is raised on the thread that reports, before the listeners change, so a handler can log
/// each step in order.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// SplashProgress.Reported += (_, e) =&gt; logger.LogInformation("{Message} ({Percent} %)", e.Message, e.Percent);
///
/// SplashProgress.Report(Translations.LoadingSettings, 10);
/// SplashProgress.Report(Translations.ConnectingToCameras);   // the bar stays at 10
/// </code>
/// </example>
public static class SplashProgress
{
    [ThreadStatic]
    private static bool isWritingReport;

    /// <summary>
    /// Raised for each report, on the thread that reports and before the listeners change.
    /// </summary>
    public static event EventHandler<SplashProgressEventArgs>? Reported;

    /// <summary>
    /// Gets a value indicating whether this thread is writing a report to the listeners: their change then comes from
    /// a report already raised with <see cref="Reported"/>, not from a value written to them directly.
    /// </summary>
    internal static bool IsWritingReport => isWritingReport;

    /// <summary>
    /// Shows a message and, when given, a percent.
    /// </summary>
    /// <param name="message">The message, such as "Loading settings".</param>
    /// <param name="percent">The percent from 0 to 100; <see langword="null"/> keeps the last one.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="percent"/> is not a number from 0 to 100.
    /// Nothing is reported then.</exception>
    public static void Report(
        string message,
        double? percent = null)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (percent is { } value && (double.IsNaN(value) || value is < 0 or > 100))
        {
            throw new ArgumentOutOfRangeException(nameof(percent), value, "The percent must be from 0 to 100.");
        }

        Reported?.Invoke(null, new SplashProgressEventArgs(message, percent));

        // The listeners are made on the UI thread: a report from another thread must not make them on its own.
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is not null && !dispatcher.CheckAccess())
        {
            Post(dispatcher, message, percent);
            return;
        }

        SetListeners(message, percent, letTheWindowDraw: true);
    }

    private static void Post(
        Dispatcher dispatcher,
        string message,
        double? percent)
    {
        if (!dispatcher.HasShutdownStarted)
        {
            _ = dispatcher.BeginInvoke(() => SetListeners(message, percent, letTheWindowDraw: false));
        }
    }

    private static void SetListeners(
        string message,
        double? percent,
        bool letTheWindowDraw)
    {
        var messages = MessageListener.Instance;
        if (!messages.CheckAccess())
        {
            Post(messages.Dispatcher, message, percent);
            return;
        }

        WriteReport(() => messages.SetCurrentValue(MessageListener.MessageProperty, message));

        if (percent is { } value)
        {
            var percents = PercentListener.Instance;
            if (percents.CheckAccess())
            {
                WriteReport(() => percents.SetCurrentValue(PercentListener.PercentProperty, value));
            }
            else
            {
                _ = percents.Dispatcher.BeginInvoke(() => WriteReport(() => percents.SetCurrentValue(PercentListener.PercentProperty, value)));
            }
        }

        if (letTheWindowDraw)
        {
            DispatcherHelper.DoEvents();
        }
    }

    /// <summary>
    /// Only the write itself is marked: the app's own writes that run while the window draws are not a report's.
    /// </summary>
    private static void WriteReport(Action write)
    {
        isWritingReport = true;

        try
        {
            write();
        }
        finally
        {
            isWritingReport = false;
        }
    }
}