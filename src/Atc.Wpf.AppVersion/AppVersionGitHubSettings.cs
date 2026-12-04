namespace Atc.Wpf.AppVersion;

/// <summary>
/// The GitHub repository whose releases the update service checks, as settings that bind from configuration
/// (the <c>GitHub</c> section of the AppVersion section in appsettings.json). When <see cref="Owner"/> and
/// <see cref="Repository"/> are set and <see cref="AppVersionOptions.Provider"/> is not, the update service uses
/// a <see cref="Providers.GitHubApplicationUpdateProvider"/> for them.
/// </summary>
public sealed class AppVersionGitHubSettings
{
    /// <summary>
    /// Gets or sets the repository owner (user or organization), e.g. <c>atc-net-apps</c>.
    /// </summary>
    public string? Owner { get; set; }

    /// <summary>
    /// Gets or sets the repository name, e.g. <c>atc-soft-log-viewer</c>.
    /// </summary>
    public string? Repository { get; set; }

    /// <summary>
    /// Gets or sets an optional token, only needed for private repositories. Keep it out of files that ship with
    /// the application, e.g. set it from an environment variable.
    /// </summary>
    public string? Token { get; set; }

    /// <summary>
    /// Gets a value indicating whether both <see cref="Owner"/> and <see cref="Repository"/> are set.
    /// </summary>
    public bool IsConfigured
        => !string.IsNullOrWhiteSpace(Owner) &&
           !string.IsNullOrWhiteSpace(Repository);
}