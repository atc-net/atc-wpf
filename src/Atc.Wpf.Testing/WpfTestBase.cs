namespace Atc.Wpf.Testing;

/// <summary>
/// A base class for test classes whose tests create WPF elements on the test framework's own STA thread (such as
/// xunit's <c>[StaFact]</c>, which makes a test class instance per test and disposes it): when the test is disposed,
/// the thread's dispatcher is shut down. Elements that listen to static events (culture, theme) would otherwise be
/// reached from other tests through a dispatcher whose thread has ended, and the test host would wait for those calls
/// and not exit. Tests in <see cref="StaRunner"/> do not need it.
/// </summary>
public abstract class WpfTestBase : IDisposable
{
    /// <summary>
    /// Shuts down the test thread's dispatcher.
    /// </summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Shuts down the test thread's dispatcher.
    /// </summary>
    /// <param name="disposing">Whether the test is being disposed.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
        }
    }
}