namespace Atc.Wpf.Components.Tests.TestSupport;

/// <summary>
/// A base class for tests that create WPF elements: after each test it shuts down the test thread's dispatcher.
/// Elements that listen to static events (culture, theme) would otherwise be reached from other tests through a
/// dispatcher whose thread has ended, and the test host would wait for those calls and not exit.
/// </summary>
public abstract class WpfTestBase : IDisposable
{
    /// <summary>Shuts down the test thread's dispatcher.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Shuts down the test thread's dispatcher.</summary>
    /// <param name="disposing">Whether the test is being disposed.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
        }
    }
}