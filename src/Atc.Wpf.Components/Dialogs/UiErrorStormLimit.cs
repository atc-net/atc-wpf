namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// The most UI-thread errors an app takes within a time before it is taken to be stuck in a broken state.
/// </summary>
/// <param name="MaxErrors">The most errors within <paramref name="Window"/>; one more calls <paramref name="OnExceeded"/>.</param>
/// <param name="Window">The time the errors are counted in.</param>
/// <param name="OnExceeded">
/// Called once, on the UI thread, instead of the policy for the error that is one too many; for example, to start the
/// app again.
/// </param>
public sealed record UiErrorStormLimit(
    int MaxErrors,
    TimeSpan Window,
    Action OnExceeded);