namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// An <see cref="IApplicationReleaseAssetSource"/> that fetches only some files itself; the others are downloaded
/// through their <see cref="ApplicationReleaseAsset.DownloadUrl"/>, as for a provider that fetches nothing.
/// </summary>
/// <remarks>
/// The GitHub provider fetches an asset itself only with a token (a private repository); without one, the
/// installer is downloaded through its browser link as before.
/// </remarks>
internal interface ISelectiveReleaseAssetSource
{
    /// <summary>
    /// Tells whether the provider fetches a file itself.
    /// </summary>
    /// <param name="asset">The file, as the provider returned it.</param>
    /// <returns><see langword="true"/> when the provider fetches it.</returns>
    bool FetchesItself(ApplicationReleaseAsset asset);
}