namespace Atc.Wpf.Sample.SamplesWpfAppVersion.Support;

/// <summary>
/// How one released application sets up Atc.Wpf.AppVersion: its GitHub repository, the installer among the
/// release assets, how it shows the notice, and an older version to pretend is installed.
/// </summary>
public sealed record ConsumerAppPreset(
    string Name,
    string Owner,
    string Repository,
    string? InstallerAssetPattern,
    string PretendInstalledVersion,
    ApplicationUpdateNoticeMode NoticeMode,
    string Shell,
    string Notes,
    string? NoticeAutomationId = null,
    bool ShowsToast = false)
{
    public Uri RepositoryUrl
        => new($"https://github.com/{Owner}/{Repository}");

    public Uri ReleasesUrl
        => new($"https://github.com/{Owner}/{Repository}/releases");

    public override string ToString()
        => Name;

    /// <summary>
    /// The released consumer applications, with the installer names of their real GitHub releases.
    /// </summary>
    public static IReadOnlyList<ConsumerAppPreset> All { get; } =
    [
        new(
            "Video Surveillance (client)",
            "atc-net-apps",
            "atc-soft-video-surveillance",
            "AtcSoft.Video.Surveillance.Client.Installer.msi",
            "1.6.0",
            ApplicationUpdateNoticeMode.StatusBar,
            "Fluent ribbon + backstage, WPF StatusBar",
            "One release carries the client, CameraWall and server MSIs: the pattern picks the client installer."),
        new(
            "Video Surveillance (CameraWall)",
            "atc-net-apps",
            "atc-soft-video-surveillance",
            "AtcSoft.Video.Surveillance.CameraWall.Installer.msi",
            "1.6.0",
            ApplicationUpdateNoticeMode.StatusBar,
            "WPF StatusBar (replaces the amber hyperlink), desktop toast on startup",
            "Same repository and tag as the client, another installer. UpdateAvailable raises the app's own toast.",
            ShowsToast: true),
        new(
            "Log Viewer",
            "atc-net-apps",
            "atc-soft-log-viewer",
            "AtcSoft.Log.Viewer.Installer.msi",
            "1.0.0",
            ApplicationUpdateNoticeMode.StatusBar,
            "Fluent ribbon + backstage, fluent:StatusBar",
            "The notice keeps the automation id NewVersionNotice, so the existing E2E tests keep finding it.",
            NoticeAutomationId: "NewVersionNotice"),
        new(
            "Deployment Manager",
            "atc-net-apps",
            "atc-soft-deployment-manager",
            "AtcSoft.Deployment.Manager.Installer.msi",
            "1.9.0",
            ApplicationUpdateNoticeMode.Banner,
            "Classic Menu, no status bar: the notice is a banner",
            "No status bar: the notice is shown as a banner where the DarkOrange banner was."),
        new(
            "Storage Organizer",
            "atc-net-apps",
            "atc-soft-storage-organizer",
            "AtcSoft.Storage.Organizer.Client.Installer.msi",
            "1.0.0",
            ApplicationUpdateNoticeMode.StatusBar,
            "Fluent ribbon (backstage has only Exit today), WPF StatusBar",
            "No release is published yet: the check reports 'No release has been published yet' and no notice appears."),
        new(
            "Atc.Wpf (this repository)",
            "atc-net",
            "atc-wpf",
            null,
            "4.10.0",
            ApplicationUpdateNoticeMode.StatusBar,
            "A library: releases carry no installer",
            "No .msi or .exe in the release: the update button opens the release page instead."),
    ];
}