namespace Atc.Wpf.AppVersion;

/// <summary>
/// Options for the update service, the About box and the update dialog. Most applications set the provider
/// (<see cref="UseGitHub"/>) and <see cref="InstallerAssetPattern"/>; everything else has a default.
/// </summary>
public sealed class AppVersionOptions
{
    /// <summary>
    /// Gets or sets where releases are found; <see langword="null"/> turns update checks off.
    /// </summary>
    public IApplicationUpdateProvider? Provider { get; set; }

    /// <summary>
    /// Gets or sets the file name of the installer among the release assets, with <c>*</c> and <c>?</c> wildcards
    /// (case-insensitive), e.g. <c>MyApp.Client.Installer.msi</c> or <c>*.Client.Installer.msi</c>.
    /// <see langword="null"/> picks the only <c>.msi</c>, else the only <c>.exe</c>. Set it when a release carries
    /// several installers.
    /// </summary>
    public string? InstallerAssetPattern { get; set; }

    /// <summary>
    /// Gets or sets what <see cref="IApplicationUpdateService.ApplyUpdate"/> does. Default <see cref="AppVersion.UpdateAction.DownloadInstaller"/>.
    /// </summary>
    public UpdateAction UpdateAction { get; set; } = UpdateAction.DownloadInstaller;

    /// <summary>
    /// Gets or sets a value indicating whether <see cref="IApplicationUpdateService.StartBackgroundChecks"/> checks
    /// shortly after startup. Default <see langword="true"/>.
    /// </summary>
    public bool CheckOnStartup { get; set; } = true;

    /// <summary>
    /// Gets or sets how long the startup check waits, so it never competes with the application's own startup.
    /// Default 3 seconds.
    /// </summary>
    public TimeSpan StartupDelay { get; set; } = TimeSpan.FromSeconds(3);

    /// <summary>
    /// Gets or sets how often to check again while the application runs; <see langword="null"/> (default) checks
    /// only at startup.
    /// </summary>
    public TimeSpan? CheckInterval { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether prereleases count as updates. Default <see langword="false"/>.
    /// </summary>
    public bool IncludePrereleases { get; set; }

    /// <summary>
    /// Gets or sets the installed version; <see langword="null"/> (default) reads the entry assembly's
    /// informational version (without <c>+commit</c> metadata), else its assembly version.
    /// </summary>
    public ApplicationVersion? CurrentVersion { get; set; }

    /// <summary>
    /// Gets or sets the messenger the update service sends <see cref="Messages.ApplicationUpdateAvailableMessage"/>
    /// and <see cref="Messages.ApplicationUpdateStateChangedMessage"/> through, e.g. <c>Messenger.Default</c>.
    /// Default <see langword="null"/>: no messages are sent.
    /// </summary>
    public IMessenger? Messenger { get; set; }

    /// <summary>
    /// Gets or sets how long a check may take before it fails, and how long a download in the app may wait for
    /// the server to answer. Default 10 seconds.
    /// </summary>
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Gets or sets how long a download in the app may go without receiving data before it fails; the download
    /// as a whole has no time limit. Default 30 seconds.
    /// </summary>
    public TimeSpan DownloadIdleTimeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Gets or sets the folder installers are downloaded to (<see cref="AppVersion.UpdateAction.DownloadAndInstall"/>);
    /// <see langword="null"/> (default) uses <c>Atc.Wpf.AppVersion</c> in the user's temporary folder. The
    /// application gets a folder of its own in it, with a folder per version; the folders of other versions are
    /// deleted when a new version is downloaded.
    /// </summary>
    public string? DownloadFolder { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether a download in the app needs a SHA-256 checksum from the release
    /// (<see cref="ApplicationReleaseAsset.Sha256"/>). Default <see langword="false"/>: a published checksum is
    /// always checked, and a release without one is installed after its size is checked.
    /// </summary>
    public bool RequireChecksum { get; set; }

    /// <summary>
    /// Gets the thumbprints of the certificates a downloaded installer must be signed with (Authenticode), as Windows
    /// shows them in the certificate's details: SHA-1 or SHA-256, in hexadecimal; case, spaces, colons and the
    /// algorithm's name in front (<c>sha256:</c>) don't matter. Empty (default): the signature is not checked.
    /// </summary>
    /// <remarks>
    /// The checksum of a release comes from the same server as the installer, so it can't tell who published it. With
    /// signers named here, an installer downloaded in the app (<see cref="AppVersion.UpdateAction.DownloadAndInstall"/>)
    /// must have a valid signature by one of them: it is checked when the download ends, and again just before the
    /// installer starts. An installer that fails is deleted and the download fails. Revocation is not checked online,
    /// so the check never waits for the network.
    /// </remarks>
    public IList<string> TrustedSignerThumbprints { get; } = new List<string>();

    /// <summary>
    /// Gets the arguments the downloaded installer runs with, e.g. <c>/passive</c>. An <c>.msi</c> runs as
    /// <c>msiexec /i &lt;file&gt;</c> followed by these; an <c>.exe</c> gets them as they are.
    /// </summary>
    public IList<string> InstallerArguments { get; } = new List<string>();

    /// <summary>
    /// Gets or sets how the downloaded installer starts when the application exits; it receives the installer's
    /// path, checked against its checksum again just before, and is called from the exit handlers while the
    /// application is still ending. <see langword="null"/> (default) starts a hidden waiter (Windows PowerShell) that
    /// waits for the application's process to end, at most 60 seconds, and then runs an <c>.msi</c> with
    /// <c>msiexec</c> and an <c>.exe</c> as it is, with <see cref="InstallerArguments"/>; without the waiter it runs
    /// the installer at once.
    /// </summary>
    public Action<string>? StartInstaller { get; set; }

    /// <summary>
    /// Gets or sets how <see cref="IApplicationUpdateService.InstallNow"/> ends the application, on the UI thread.
    /// <see langword="null"/> (default) closes the main window, so the application can ask about unsaved work, and
    /// shuts the application down once it has closed (also with other windows open, or
    /// <see cref="ShutdownMode.OnExplicitShutdown"/>); without a main window it shuts the application down at once.
    /// </summary>
    public Action? ExitApplication { get; set; }

    /// <summary>
    /// Gets or sets the name of an environment variable that turns update checks off when it is <c>1</c> or
    /// <c>true</c>, e.g. for UI tests. <see langword="null"/> (default): no such variable.
    /// </summary>
    public string? DisableEnvironmentVariable { get; set; }

    /// <summary>
    /// Gets or sets the name of an environment variable whose value replaces the provider: a URL or a local file
    /// path holding a GitHub release JSON (one release or an array of releases), e.g. for UI tests.
    /// <see langword="null"/> (default): no such variable.
    /// </summary>
    public string? ReleaseSourceEnvironmentVariable { get; set; }

    /// <summary>
    /// Gets the GitHub repository to check, for configuration; <see cref="UseGitHub"/> sets it too. Used when
    /// <see cref="Provider"/> is not set.
    /// </summary>
    public AppVersionGitHubSettings GitHub { get; } = new();

    /// <summary>
    /// Gets the settings of the About box.
    /// </summary>
    public AboutDialogBoxSettings About { get; } = new();

    /// <summary>
    /// Uses the GitHub releases of a repository as the provider.
    /// </summary>
    /// <param name="owner">The repository owner (user or organization), e.g. <c>atc-net</c>.</param>
    /// <param name="repository">The repository name, e.g. <c>atc-wpf</c>.</param>
    /// <param name="token">An optional token, for private repositories or a higher rate limit.</param>
    /// <returns>These options, for chaining.</returns>
    public AppVersionOptions UseGitHub(
        string owner,
        string repository,
        string? token = null)
    {
        Provider = new GitHubApplicationUpdateProvider(owner, repository, token);
        GitHub.Owner = owner;
        GitHub.Repository = repository;
        GitHub.Token = token;
        About.RepositoryUrl ??= new Uri($"https://github.com/{owner.Trim()}/{repository.Trim()}");
        return this;
    }

    /// <summary>
    /// Uses <see cref="GitHub"/> as the provider when it is configured and no provider is set.
    /// </summary>
    internal void ApplyGitHubSettings()
    {
        if (Provider is null && GitHub.IsConfigured)
        {
            UseGitHub(GitHub.Owner!, GitHub.Repository!, string.IsNullOrWhiteSpace(GitHub.Token) ? null : GitHub.Token);
        }
    }
}