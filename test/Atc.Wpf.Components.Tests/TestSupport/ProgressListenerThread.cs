namespace Atc.Wpf.Components.Tests.TestSupport;

/// <summary>
/// One UI thread that lives as long as its tests, for <see cref="Atc.Wpf.DependencyObjects.MessageListener"/> and
/// <see cref="Atc.Wpf.DependencyObjects.PercentListener"/>: they belong to the thread that first uses them, and a
/// StaFact's thread ends with its test.
/// </summary>
public sealed class ProgressListenerThread : IDisposable
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);
    private readonly Thread thread;

    public ProgressListenerThread()
    {
        using var ready = new ManualResetEventSlim();
        Dispatcher? dispatcher = null;
        thread = new Thread(() =>
        {
            dispatcher = Dispatcher.CurrentDispatcher;
            ready.Set();
            Dispatcher.Run();
        })
        {
            IsBackground = true,
            Name = nameof(ProgressListenerThread),
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();

        if (!ready.Wait(Timeout))
        {
            throw new TimeoutException("The UI thread for the progress listener tests did not start.");
        }

        Dispatcher = dispatcher!;
    }

    public Dispatcher Dispatcher { get; }

    /// <summary>
    /// Runs an action on the thread, after the work already posted to it; its exceptions (failed asserts) come back.
    /// </summary>
    /// <param name="action">What to run.</param>
    public void Run(Action action)
        => Dispatcher.Invoke(action, DispatcherPriority.Background, CancellationToken.None, Timeout);

    public T Run<T>(Func<T> function)
        => Dispatcher.Invoke(function, DispatcherPriority.Background, CancellationToken.None, Timeout);

    public void Dispose()
    {
        Dispatcher.InvokeShutdown();
        _ = thread.Join(Timeout);
    }
}