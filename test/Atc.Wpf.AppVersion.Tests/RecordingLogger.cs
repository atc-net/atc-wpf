namespace Atc.Wpf.AppVersion.Tests;

/// <summary>
/// A logger that keeps what is logged, for tests that check a message.
/// </summary>
internal sealed class RecordingLogger : Microsoft.Extensions.Logging.ILogger
{
    private readonly Lock syncLock = new();
    private readonly List<(Microsoft.Extensions.Logging.LogLevel Level, string Message)> entries = [];

    public IReadOnlyList<(Microsoft.Extensions.Logging.LogLevel Level, string Message)> Entries
    {
        get
        {
            lock (syncLock)
            {
                return [.. entries];
            }
        }
    }

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
        => null;

    public bool IsEnabled(Microsoft.Extensions.Logging.LogLevel logLevel)
        => true;

    public void Log<TState>(
        Microsoft.Extensions.Logging.LogLevel logLevel,
        Microsoft.Extensions.Logging.EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        ArgumentNullException.ThrowIfNull(formatter);

        lock (syncLock)
        {
            entries.Add((logLevel, formatter(state, exception)));
        }
    }
}