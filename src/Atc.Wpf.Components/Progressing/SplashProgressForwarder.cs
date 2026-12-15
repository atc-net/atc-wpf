namespace Atc.Wpf.Components.Progressing;

/// <summary>
/// Hands the start-up progress to a splash on a thread of its own: the reports made with
/// <see cref="SplashProgress.Report(string, double?)"/> from any thread, at once (also while the app's UI thread is
/// busy), and the values written to <see cref="MessageListener"/> and <see cref="PercentListener"/> directly. Each
/// change arrives once and in order.
/// </summary>
internal sealed class SplashProgressForwarder : IDisposable
{
    private static readonly DependencyPropertyDescriptor MessageDescriptor =
        DependencyPropertyDescriptor.FromProperty(MessageListener.MessageProperty, typeof(MessageListener));

    private static readonly DependencyPropertyDescriptor PercentDescriptor =
        DependencyPropertyDescriptor.FromProperty(PercentListener.PercentProperty, typeof(PercentListener));

    private readonly Lock sync = new();
    private readonly MessageListener messages;
    private readonly PercentListener percents;
    private string? message;
    private double? percent;
    private Dispatcher? target;
    private Action<string?, double?>? apply;
    private bool isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="SplashProgressForwarder"/> class: it starts listening and keeps
    /// the last values until <see cref="Attach"/> gives it the splash.
    /// </summary>
    public SplashProgressForwarder()
    {
        messages = MessageListener.Instance;
        percents = PercentListener.Instance;

        SplashProgress.Reported += OnReported;
        OnListenersThread(Hook);
    }

    /// <summary>
    /// Hands the values so far to <paramref name="onProgress"/> on <paramref name="dispatcher"/>, and every change
    /// after them. <paramref name="onProgress"/> gets <see langword="null"/> for a value that did not change.
    /// </summary>
    public void Attach(
        Dispatcher dispatcher,
        Action<string?, double?> onProgress)
    {
        ArgumentNullException.ThrowIfNull(dispatcher);
        ArgumentNullException.ThrowIfNull(onProgress);

        lock (sync)
        {
            if (isDisposed)
            {
                return;
            }

            target = dispatcher;
            apply = onProgress;

            if (message is not null || percent is not null)
            {
                Post(message, percent);
            }
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        lock (sync)
        {
            if (isDisposed)
            {
                return;
            }

            isDisposed = true;
            target = null;
            apply = null;
        }

        SplashProgress.Reported -= OnReported;
        OnListenersThread(Unhook);
    }

    private void Hook()
    {
        lock (sync)
        {
            if (isDisposed)
            {
                return;
            }
        }

        MessageDescriptor.AddValueChanged(messages, OnMessageChanged);
        PercentDescriptor.AddValueChanged(percents, OnPercentChanged);
        Update(messages.Message, percents.Percent);
    }

    private void Unhook()
    {
        MessageDescriptor.RemoveValueChanged(messages, OnMessageChanged);
        PercentDescriptor.RemoveValueChanged(percents, OnPercentChanged);
    }

    /// <summary>
    /// The listeners' changes can only be followed on the thread they belong to.
    /// </summary>
    private void OnListenersThread(Action action)
    {
        if (messages.CheckAccess())
        {
            action();
        }
        else if (!messages.Dispatcher.HasShutdownStarted)
        {
            _ = messages.Dispatcher.BeginInvoke(action);
        }
    }

    private void OnReported(
        object? sender,
        SplashProgressEventArgs e)
        => Update(e.Message, e.Percent);

    /// <summary>
    /// SplashProgress.Report also writes the listeners (from a worker, later, on the listeners' thread): that change
    /// was handed over with Reported already, and handing it over again could bring an older value back.
    /// </summary>
    private void OnMessageChanged(
        object? sender,
        EventArgs e)
    {
        if (!SplashProgress.IsWritingReport)
        {
            Update(messages.Message, newPercent: null);
        }
    }

    private void OnPercentChanged(
        object? sender,
        EventArgs e)
    {
        if (!SplashProgress.IsWritingReport)
        {
            Update(newMessage: null, percents.Percent);
        }
    }

    private void Update(
        string? newMessage,
        double? newPercent)
    {
        lock (sync)
        {
            var messageChanged = newMessage is not null && !string.Equals(newMessage, message, StringComparison.Ordinal);
            var percentChanged = newPercent is { } value && !Equals(value, percent);

            if (!messageChanged && !percentChanged)
            {
                return;
            }

            if (messageChanged)
            {
                message = newMessage;
            }

            if (percentChanged)
            {
                percent = newPercent;
            }

            // Posted under the lock, so the splash gets the changes in the order they were made.
            Post(messageChanged ? newMessage : null, percentChanged ? newPercent : null);
        }
    }

    private void Post(
        string? newMessage,
        double? newPercent)
    {
        if (target is { HasShutdownStarted: false } dispatcher &&
            apply is { } onProgress)
        {
            _ = dispatcher.BeginInvoke(() => onProgress(newMessage, newPercent));
        }
    }
}