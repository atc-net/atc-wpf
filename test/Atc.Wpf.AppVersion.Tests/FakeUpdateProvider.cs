namespace Atc.Wpf.AppVersion.Tests;

internal sealed class FakeUpdateProvider : IApplicationUpdateProvider
{
    public Func<CancellationToken, Task<ApplicationRelease?>> Handler { get; set; }
        = _ => Task.FromResult<ApplicationRelease?>(null);

    public int CallCount { get; private set; }

    public bool? LastIncludePrereleases { get; private set; }

    public static ApplicationRelease CreateRelease(
        string version,
        params string[] assetNames)
        => new(
            ApplicationVersion.Parse(version),
            new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero),
            "## New features\n\n* something",
            new Uri($"https://github.com/owner/repo/releases/tag/v{version}"),
            assetNames.Select(name => new ApplicationReleaseAsset(name, new Uri($"https://github.com/owner/repo/releases/download/v{version}/{name}"), 1)).ToList());

    public Task<ApplicationRelease?> GetLatestReleaseAsync(
        bool includePrereleases,
        CancellationToken cancellationToken)
    {
        CallCount++;
        LastIncludePrereleases = includePrereleases;
        return Handler(cancellationToken);
    }

    public void Returns(ApplicationRelease? release)
        => Handler = _ => Task.FromResult(release);

    public void Throws(Exception exception)
        => Handler = _ => Task.FromException<ApplicationRelease?>(exception);
}