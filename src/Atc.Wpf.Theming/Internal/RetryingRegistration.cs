namespace Atc.Wpf.Theming.Internal;

/// <summary>
/// A registration that runs once it has worked: one that fails is reported and tried again on the next use, instead of
/// failing for good (as a registration in a type initializer would, which is never run again).
/// </summary>
internal sealed class RetryingRegistration
{
    private readonly Lock syncLock = new();
    private readonly string name;
    private bool isDone;
    private bool isFailureReported;

    /// <summary>
    /// Initializes a new instance of the <see cref="RetryingRegistration"/> class.
    /// </summary>
    /// <param name="name">What is registered, for the trace of a failure.</param>
    public RetryingRegistration(string name)
        => this.name = name;

    /// <summary>
    /// Gets a value indicating whether the registration has worked.
    /// </summary>
    public bool IsDone
    {
        get
        {
            lock (syncLock)
            {
                return isDone;
            }
        }
    }

    /// <summary>
    /// Runs the registration unless it has worked before, one thread at a time.
    /// </summary>
    /// <param name="register">The registration.</param>
    /// <returns><see langword="true"/> when the registration has worked, now or before.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failed registration is reported and tried again on the next use.")]
    public bool TryRun(Action register)
    {
        ArgumentNullException.ThrowIfNull(register);

        lock (syncLock)
        {
            if (isDone)
            {
                return true;
            }

            try
            {
                register();
                isDone = true;
            }
            catch (Exception ex)
            {
                if (!isFailureReported)
                {
                    isFailureReported = true;
                    Trace.TraceWarning($"Atc.Wpf.Theming: {name} failed and is tried again on the next use: {ex.GetType().Name}: {ex.Message}");
                }
            }

            return isDone;
        }
    }
}