namespace Atc.Wpf.Sample.SamplesWpfAppVersion.Support;

/// <summary>
/// The situations the simulated provider plays.
/// </summary>
public enum SimulatedUpdateScenario
{
    UpdateAvailable,
    UpToDate,
    PrereleaseAvailable,
    NoReleaseYet,
    Offline,
    RateLimited,
    SlowNetwork,
    Timeout,
}

/// <summary>
/// An update provider that plays a chosen scenario without network access.
/// </summary>
public sealed class SimulatedUpdateProvider : IApplicationUpdateProvider
{
    public const string InstalledVersion = "1.3.2";

    private const string ReleaseNotes = """
        ## [1.4.0](https://github.com/atc-net-apps/atc-soft-storage-organizer/compare/v1.3.2...v1.4.0) (2026-12-01)

        ### New features

        * **scan:** find duplicate files across drives ([a1b2c3d](https://github.com/atc-net-apps/atc-soft-storage-organizer/commit/a1b2c3d))
        * **rules:** move files by **size**, *age* and `extension`
        * the dashboard shows the free space per drive

        ### Bug fixes

        * **ui:** keep the window position on a second monitor
        * ~~crash~~ no crash when a drive is removed while scanning

        > Upgrading keeps your rules and settings.

        ```
        msiexec /i AtcSoft.Storage.Organizer.Client.Installer.msi
        ```

        See https://github.com/atc-net-apps/atc-soft-storage-organizer for the full history.
        """;

    public SimulatedUpdateScenario Scenario { get; set; } = SimulatedUpdateScenario.UpdateAvailable;

    public async Task<ApplicationRelease?> GetLatestReleaseAsync(
        bool includePrereleases,
        CancellationToken cancellationToken)
    {
        await Task.Delay(600, cancellationToken).ConfigureAwait(false);

        switch (Scenario)
        {
            case SimulatedUpdateScenario.UpdateAvailable:
                return CreateRelease("1.4.0", ReleaseNotes);
            case SimulatedUpdateScenario.UpToDate:
                return CreateRelease(InstalledVersion, "## 1.3.2\n\n* the version you have");
            case SimulatedUpdateScenario.PrereleaseAvailable:
                return includePrereleases
                    ? CreateRelease("1.5.0-beta.1", "## 1.5.0-beta.1\n\n* **preview:** try the new scanner early")
                    : CreateRelease(InstalledVersion, "## 1.3.2\n\n* the version you have");
            case SimulatedUpdateScenario.NoReleaseYet:
                return null;
            case SimulatedUpdateScenario.Offline:
                throw new System.Net.Http.HttpRequestException("No such host is known. (api.github.com:443)");
            case SimulatedUpdateScenario.RateLimited:
                throw new System.Net.Http.HttpRequestException("Response status code does not indicate success: 403 (rate limit exceeded).");
            case SimulatedUpdateScenario.SlowNetwork:
                await Task.Delay(TimeSpan.FromSeconds(4), cancellationToken).ConfigureAwait(false);
                return CreateRelease("1.4.0", ReleaseNotes);
            case SimulatedUpdateScenario.Timeout:
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken).ConfigureAwait(false);
                return null;
            default:
                return null;
        }
    }

    private static ApplicationRelease CreateRelease(
        string version,
        string notes)
    {
        var tag = $"v{version}";
        var download = $"https://github.com/atc-net-apps/atc-soft-storage-organizer/releases/download/{tag}/";
        return new ApplicationRelease(
            ApplicationVersion.Parse(version),
            new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero),
            notes,
            new Uri($"https://github.com/atc-net-apps/atc-soft-storage-organizer/releases/tag/{tag}"),
            [
                new ApplicationReleaseAsset("AtcSoft.Storage.Organizer.Client.Installer.msi", new Uri(download + "AtcSoft.Storage.Organizer.Client.Installer.msi"), 48_123_456),
                new ApplicationReleaseAsset("AtcSoft.Storage.Organizer.Server.Installer.msi", new Uri(download + "AtcSoft.Storage.Organizer.Server.Installer.msi"), 61_000_000),
            ]);
    }
}