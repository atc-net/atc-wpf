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
    long? Size);