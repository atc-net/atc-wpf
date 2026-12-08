namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// A downloaded and checked installer.
/// </summary>
/// <param name="Path">The file.</param>
/// <param name="Sha256">Its SHA-256 checksum.</param>
/// <param name="Size">Its size in bytes.</param>
internal sealed record InstallerDownloadResult(
    string Path,
    byte[] Sha256,
    long Size);