namespace Atc.Wpf.Components.Tests.TestSupport;

/// <summary>
/// Shuts down a WPF dispatcher that a test created on its thread, so the test host exits promptly.
/// </summary>
/// <remarks>
/// <para>
/// WPF keeps weak events per thread, and when the process exits it asks each thread whose dispatcher still runs to
/// clean them up, waiting 300 ms for a thread that has ended. A few hundred tests make that longer than the 10 seconds
/// xunit waits ("Waiting 10 seconds for foreground threads to exit"), and the run ends with "[FATAL ERROR] Foreground
/// threads were left running".
/// </para>
/// <para>
/// A dispatcher that already existed when the test started (the one a [WpfFact] runs on) belongs to Xunit.StaFact
/// and is left alone. So is the dispatcher of a disposable test class: xunit calls <see cref="After"/> before the
/// class's Dispose, which cleans up on the dispatcher and shuts it down itself.
/// </para>
/// </remarks>
[AttributeUsage(AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Method)]
public sealed class ShutDownDispatcherAfterTestAttribute : Xunit.v3.BeforeAfterTestAttribute
{
    [ThreadStatic]
    private static bool hadDispatcherBeforeTest;

    public override void Before(
        MethodInfo methodUnderTest,
        Xunit.v3.IXunitTest test)
        => hadDispatcherBeforeTest = Dispatcher.FromThread(Thread.CurrentThread) is not null;

    public override void After(
        MethodInfo methodUnderTest,
        Xunit.v3.IXunitTest test)
    {
        if (hadDispatcherBeforeTest || IsDisposable(methodUnderTest?.ReflectedType))
        {
            return;
        }

        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    private static bool IsDisposable(Type? testClass)
        => testClass is not null &&
           (typeof(IDisposable).IsAssignableFrom(testClass) || typeof(IAsyncDisposable).IsAssignableFrom(testClass));
}