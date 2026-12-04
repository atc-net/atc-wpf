namespace Atc.Wpf.AppVersion;

/// <summary>
/// A published release of the application, as an <see cref="IApplicationUpdateProvider"/> reports it.
/// </summary>
/// <param name="Version">The release version.</param>
/// <param name="PublishedAt">When the release was published, if known.</param>
/// <param name="ReleaseNotes">The release notes as published (markdown), if any.</param>
/// <param name="ReleasePageUrl">The web page of the release, if any.</param>
/// <param name="Assets">The files published with the release.</param>
public sealed record ApplicationRelease(
    ApplicationVersion Version,
    DateTimeOffset? PublishedAt,
    string? ReleaseNotes,
    Uri? ReleasePageUrl,
    IReadOnlyList<ApplicationReleaseAsset> Assets);