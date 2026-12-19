namespace Atc.Wpf.Diagnostics;

/// <summary>
/// Writes WPF's binding errors to a file, as well as to an attached debugger (where WPF otherwise reports them only),
/// so a UI test, or anyone running the app without a debugger, can read them.
/// </summary>
/// <example>
/// In the app's start-up, before the first window:
/// <code>
/// BindingErrorTrace.EnableFromEnvironment("MYAPP_BINDING_TRACE_FILE");
/// </code>
/// A UI test then starts the app with the variable set to a file of its own, and reads it when it is done.
/// </example>
/// <remarks>
/// The file is opened for appending and shared, so it can be read while the app runs; each line is written at once.
/// One file is written at a time: enabling another moves to it.
/// To hand each error to the app's own log instead, use <c>BindingErrorTraceListener</c> in Atc.XamlToolkit.Wpf: its
/// <c>BindingErrorOccurred</c> event is raised once per error. Start it with
/// <c>StartTrace(level, options, showMessageBoxOnError: false)</c>, so it shows no message box for each one whatever
/// the toolkit version's default.
/// </remarks>
public static class BindingErrorTrace
{
    private const string ListenerName = "Atc.Wpf.BindingErrorTrace";

    private static readonly Lock SyncLock = new();
    private static TextWriterTraceListener? listener;
    private static string? filePath;
    private static SourceLevels originalLevel;

    /// <summary>
    /// Gets the full path of the file binding errors are written to, or <see langword="null"/> when they are not.
    /// </summary>
    public static string? FilePath
    {
        get
        {
            lock (SyncLock)
            {
                return filePath;
            }
        }
    }

    /// <summary>
    /// Writes binding errors to the file an environment variable names, when it is set.
    /// </summary>
    /// <param name="variableName">The environment variable.</param>
    /// <returns><see langword="true"/> when binding errors are written to a file now.</returns>
    public static bool EnableFromEnvironment(string variableName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(variableName);

        var path = Environment.GetEnvironmentVariable(variableName);
        return !string.IsNullOrWhiteSpace(path) && Enable(path);
    }

    /// <summary>
    /// Writes binding errors to a file, made with its folder when it is missing; a second call for the same file
    /// changes nothing.
    /// </summary>
    /// <param name="path">The file.</param>
    /// <returns>
    /// <see langword="true"/> when binding errors are written to the file now; <see langword="false"/> when it cannot
    /// be opened (the app goes on without it).
    /// </returns>
    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "The listener owns the writer and disposes it in Disable.")]
    public static bool Enable(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        lock (SyncLock)
        {
            if (TryGetFullPath(path) is not { } fullPath)
            {
                return false;
            }

            if (string.Equals(filePath, fullPath, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (TryOpen(fullPath) is not { } writer)
            {
                return false;
            }

            DisableCore();

            // WPF only traces data binding when a debugger is attached, the registry asks for it, or the trace sources
            // have been refreshed.
            PresentationTraceSources.Refresh();
            var source = PresentationTraceSources.DataBindingSource;
            originalLevel = source.Switch.Level;
            source.Switch.Level = originalLevel | SourceLevels.Warning;

            listener = new TextWriterTraceListener(writer, ListenerName);
            source.Listeners.Add(listener);
            filePath = fullPath;
            return true;
        }
    }

    /// <summary>
    /// Stops writing binding errors to the file.
    /// </summary>
    public static void Disable()
    {
        lock (SyncLock)
        {
            DisableCore();
        }
    }

    private static string? TryGetFullPath(string path)
    {
        try
        {
            return Path.GetFullPath(path);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return null;
        }
    }

    private static StreamWriter? TryOpen(string fullPath)
    {
        try
        {
            var folder = Path.GetDirectoryName(fullPath);
            if (!string.IsNullOrEmpty(folder))
            {
                Directory.CreateDirectory(folder);
            }

            var stream = new FileStream(fullPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
            return new StreamWriter(stream) { AutoFlush = true };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return null;
        }
    }

    private static void DisableCore()
    {
        if (listener is null)
        {
            return;
        }

        var source = PresentationTraceSources.DataBindingSource;
        source.Listeners.Remove(listener);
        source.Switch.Level = originalLevel;
        listener.Dispose();
        listener = null;
        filePath = null;
    }
}