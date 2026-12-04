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
    /// Gets or sets how long a check may take before it fails. Default 10 seconds.
    /// </summary>
    public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(10);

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