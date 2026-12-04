namespace Atc.Wpf.AppVersion.Messages;

/// <summary>
/// Messenger message sent when a check finds a release newer than the installed version; sent once per version,
/// at the same time as <see cref="IApplicationUpdateService.UpdateAvailable"/>, on the UI thread.
/// Sent only when <see cref="AppVersionOptions.Messenger"/> is set.
/// </summary>
/// <param name="currentVersion">The installed version.</param>
/// <param name="release">The newer release.</param>
/// <param name="installer">The release asset picked as installer; <see langword="null"/> when none matches.</param>
public sealed class ApplicationUpdateAvailableMessage(
    ApplicationVersion currentVersion,
    ApplicationRelease release,
    ApplicationReleaseAsset? installer)
    : MessageBase
{
    /// <summary>
    /// Gets the installed version.
    /// </summary>
    public ApplicationVersion CurrentVersion { get; } = currentVersion;

    /// <summary>
    /// Gets the newer release.
    /// </summary>
    public ApplicationRelease Release { get; } = release ?? throw new ArgumentNullException(nameof(release));

    /// <summary>
    /// Gets the release asset picked as installer; <see langword="null"/> when none matches.
    /// </summary>
    public ApplicationReleaseAsset? Installer { get; } = installer;

    /// <inheritdoc />
    public override string ToString()
        => $"{nameof(CurrentVersion)}: {CurrentVersion}, {nameof(Release)}: {Release.Version}, {nameof(Installer)}: {Installer?.Name}";
}