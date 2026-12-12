namespace Atc.Wpf.AppVersion;

/// <summary>
/// A file published with an <see cref="ApplicationRelease"/>, e.g. an installer.
/// </summary>
/// <param name="Name">The file name, e.g. <c>MyApp.Installer.msi</c>.</param>
/// <param name="DownloadUrl">
/// The direct download link; <see langword="null"/> for a file only the provider can fetch (e.g. a private blob).
/// </param>
/// <param name="Size">The size in bytes, if known.</param>
public sealed record ApplicationReleaseAsset(
    string Name,
    Uri? DownloadUrl,
    long? Size)
{
    /// <summary>
    /// Gets the SHA-256 checksum of the file as 64 hexadecimal digits (any case), if the release publishes one,
    /// e.g. a GitHub asset's <c>digest</c>. A download in the app is checked against it.
    /// </summary>
    public string? Sha256 { get; init; }

    /// <summary>
    /// Gets where the provider fetches the file when it is not <see cref="DownloadUrl"/>, e.g. the path of a blob
    /// in its container, or a GitHub asset's REST API address (fetched with the token of a private repository); used
    /// by an <see cref="IApplicationReleaseAssetSource"/>.
    /// </summary>
    public string? Location { get; init; }
}