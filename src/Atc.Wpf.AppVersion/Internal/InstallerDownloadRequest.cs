namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// What <see cref="InstallerDownloader"/> downloads, where to, and with which limits.
/// </summary>
/// <param name="Provider">The provider of the release; it fetches the file when it is an <see cref="IApplicationReleaseAssetSource"/>.</param>
/// <param name="Asset">The file.</param>
/// <param name="Folder">The folder of the version.</param>
/// <param name="HttpClient">The client for a file with a web link.</param>
/// <param name="ResponseTimeout">How long the server may take to answer.</param>
/// <param name="IdleTimeout">How long the download may go without data.</param>
/// <param name="RequireChecksum">Whether a file without a published checksum is refused.</param>
internal sealed record InstallerDownloadRequest(
    IApplicationUpdateProvider? Provider,
    ApplicationReleaseAsset Asset,
    string Folder,
    HttpClient HttpClient,
    TimeSpan ResponseTimeout,
    TimeSpan IdleTimeout,
    bool RequireChecksum);