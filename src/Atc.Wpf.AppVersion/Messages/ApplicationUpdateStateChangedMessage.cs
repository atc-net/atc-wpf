namespace Atc.Wpf.AppVersion.Messages;

/// <summary>
/// Messenger message sent when the state of the update service changes, e.g. from
/// <see cref="ApplicationUpdateState.Checking"/> to <see cref="ApplicationUpdateState.UpToDate"/>; sent on the
/// UI thread. Sent only when <see cref="AppVersionOptions.Messenger"/> is set.
/// </summary>
/// <param name="previousState">The state before the change.</param>
/// <param name="state">The new state.</param>
/// <param name="currentVersion">The installed version.</param>
/// <param name="latestRelease">The latest release found; <see langword="null"/> when none is known.</param>
/// <param name="errorMessage">Why the check failed; <see langword="null"/> unless the state is <see cref="ApplicationUpdateState.Failed"/>.</param>
public sealed class ApplicationUpdateStateChangedMessage(
    ApplicationUpdateState previousState,
    ApplicationUpdateState state,
    ApplicationVersion currentVersion,
    ApplicationRelease? latestRelease,
    string? errorMessage)
    : MessageBase
{
    /// <summary>
    /// Gets the state before the change.
    /// </summary>
    public ApplicationUpdateState PreviousState { get; } = previousState;

    /// <summary>
    /// Gets the new state.
    /// </summary>
    public ApplicationUpdateState State { get; } = state;

    /// <summary>
    /// Gets the installed version.
    /// </summary>
    public ApplicationVersion CurrentVersion { get; } = currentVersion;

    /// <summary>
    /// Gets the latest release found; <see langword="null"/> when none is known.
    /// </summary>
    public ApplicationRelease? LatestRelease { get; } = latestRelease;

    /// <summary>
    /// Gets why the check failed; <see langword="null"/> unless <see cref="State"/> is <see cref="ApplicationUpdateState.Failed"/>.
    /// </summary>
    public string? ErrorMessage { get; } = errorMessage;

    /// <summary>
    /// Gets a value indicating whether the latest release is newer than the installed version.
    /// </summary>
    public bool IsUpdateAvailable
        => LatestRelease is not null && LatestRelease.Version > CurrentVersion;

    /// <inheritdoc />
    public override string ToString()
        => $"{nameof(PreviousState)}: {PreviousState}, {nameof(State)}: {State}, {nameof(LatestRelease)}: {LatestRelease?.Version}";
}