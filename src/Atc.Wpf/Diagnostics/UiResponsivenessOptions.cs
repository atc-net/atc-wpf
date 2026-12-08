namespace Atc.Wpf.Diagnostics;

/// <summary>
/// Options for a <see cref="UiResponsivenessWatch"/>: how often it asks the UI thread, when a wait counts as a hang,
/// and what to call when it does.
/// </summary>
/// <remarks>
/// The callbacks run on the watch's own thread, never on the UI thread (that is the thread that may hang). Make them
/// thread-safe, and don't wait in them for the UI thread. An exception from a callback is traced and the watch goes on.
/// </remarks>
public sealed class UiResponsivenessOptions
{
    /// <summary>
    /// Gets or sets the time between two answered pings. The default is 1 second.
    /// </summary>
    public TimeSpan PingInterval { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>
    /// Gets or sets how long the UI thread may take to answer before it counts as hung and <see cref="OnFrozen"/> is
    /// called. The default is 2 seconds.
    /// </summary>
    public TimeSpan FrozenAfter { get; set; } = TimeSpan.FromSeconds(2);

    /// <summary>
    /// Gets or sets the times, counted from the start of a hang's ping, at which <see cref="OnStillFrozen"/> is called
    /// while the UI thread still does not answer. The default is 10 seconds, 1 minute and 5 minutes.
    /// </summary>
    public IReadOnlyList<TimeSpan> StillFrozenAfter { get; set; } = [TimeSpan.FromSeconds(10), TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(5)];

    /// <summary>
    /// Gets or sets what to call, once per hang, when the UI thread has not answered within <see cref="FrozenAfter"/>.
    /// It gets how long the UI thread has not answered so far. Runs on the watch's thread.
    /// </summary>
    public Action<TimeSpan>? OnFrozen { get; set; }

    /// <summary>
    /// Gets or sets what to call at each of the <see cref="StillFrozenAfter"/> times while the hang goes on. It gets
    /// how long the UI thread has not answered so far. Runs on the watch's thread.
    /// </summary>
    public Action<TimeSpan>? OnStillFrozen { get; set; }

    /// <summary>
    /// Gets or sets what to call when the UI thread answers again after a hang. It gets how long the hang lasted.
    /// Runs on the watch's thread.
    /// </summary>
    public Action<TimeSpan>? OnRecovered { get; set; }
}