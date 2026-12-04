namespace Atc.Wpf.AppVersion;

/// <summary>
/// Data for <see cref="IApplicationUpdateService.UpdateRequested"/>: the user asked to update.
/// </summary>
public sealed class ApplicationUpdateRequestedEventArgs : EventArgs
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationUpdateRequestedEventArgs"/> class.
    /// </summary>
    /// <param name="release">The release to update to.</param>
    /// <param name="installer">The release's installer asset, if one was found.</param>
    /// <param name="action">The action the service runs unless a handler sets <see cref="Handled"/>.</param>
    public ApplicationUpdateRequestedEventArgs(
        ApplicationRelease release,
        ApplicationReleaseAsset? installer,
        UpdateAction action)
    {
        ArgumentNullException.ThrowIfNull(release);

        Release = release;
        Installer = installer;
        Action = action;
    }

    /// <summary>
    /// Gets the release to update to.
    /// </summary>
    public ApplicationRelease Release { get; }

    /// <summary>
    /// Gets the release's installer asset, or <see langword="null"/> when none matched.
    /// </summary>
    public ApplicationReleaseAsset? Installer { get; }

    /// <summary>
    /// Gets the action the service runs after the event unless <see cref="Handled"/> is set.
    /// </summary>
    public UpdateAction Action { get; }

    /// <summary>
    /// Gets or sets a value indicating whether the application handled the update itself,
    /// so the service does not run <see cref="Action"/>.
    /// </summary>
    public bool Handled { get; set; }
}