# 🔄 Atc.Wpf.AppVersion

Version and update UI for WPF desktop applications that are released on GitHub (or in an Azure Storage container with [Atc.Wpf.AppVersion.Azure](../Atc.Wpf.AppVersion.Azure/Readme.md)): a background update check, an update notice for the status bar, a Check for updates dialog with the release notes, the installer downloaded in the app with progress, and an About box.

## 🔍 Overview

| Type | What it is |
|---|---|
| `ApplicationUpdateService` | Checks the latest release in the background and exposes the state for bindings. See [ApplicationUpdateService](ApplicationUpdateService_Readme.md). |
| `AppVersionOptions` | Where releases come from, which asset is the installer, when to check and the test hooks. See [AppVersionOptions](AppVersionOptions_Readme.md). |
| `ApplicationUpdateNotice` | The "Update available" item for a status bar, toolbar or as a banner. See [ApplicationUpdateNotice](Controls/ApplicationUpdateNotice_Readme.md). |
| `ApplicationUpdateDialogBox` | The Check for updates dialog: versions, state, release notes and the update button. |
| `AboutDialogBox` / `AboutView` | The About box, and its content for a ribbon backstage or a tab. See [AboutDialogBox](Dialogs/AboutDialogBox_Readme.md). |
| `IAppVersionDialogService` | Opens the two dialogs from a view model (`ShowAbout`, `ShowCheckForUpdates`). |
| `ApplicationUpdateAvailableMessage` / `ApplicationUpdateStateChangedMessage` | Messenger messages (`Atc.XamlToolkit.Messaging`) sent when `AppVersionOptions.Messenger` is set. |
| `ApplicationVersion` | A version parsed from a release tag or an assembly, compared the way Semantic Versioning orders versions. |
| `IApplicationUpdateProvider` / `IApplicationReleaseAssetSource` | Where releases come from, and a provider that also fetches the installer itself (a private container, an own server). |

## 📍 Namespace

```csharp
using Atc.Wpf.AppVersion;
using Atc.Wpf.AppVersion.Controls;
using Atc.Wpf.AppVersion.Dialogs;
using Atc.Wpf.AppVersion.Messages;
using Atc.Wpf.AppVersion.Providers;
```

The controls and dialogs are also in the `atc` XAML namespace.

## 🚀 Usage

### Register the services

```csharp
services.AddAtcAppVersion(options =>
{
    options.UseGitHub("atc-net-apps", "atc-soft-log-viewer");
    options.InstallerAssetPattern = "AtcSoft.Log.Viewer.Installer.msi";
    options.DisableEnvironmentVariable = "ATCSOFT_LOGVIEWER_SKIP_UPDATE_CHECK";
    options.ReleaseSourceEnvironmentVariable = "ATCSOFT_LOGVIEWER_RELEASE_URL";
    options.About.ApplicationName = "Log Viewer";
});
```

`AddAtcAppVersion` registers `AppVersionOptions`, `IApplicationUpdateService` and `IAppVersionDialogService` as singletons.

### Or from appsettings.json

```json
{
  "AppVersion": {
    "GitHub": { "Owner": "atc-net-apps", "Repository": "atc-soft-log-viewer" },
    "InstallerAssetPattern": "AtcSoft.Log.Viewer.Installer.msi",
    "UpdateAction": "DownloadInstaller",
    "CheckOnStartup": true,
    "StartupDelay": "00:00:03",
    "CheckInterval": "06:00:00",
    "IncludePrereleases": false,
    "RequestTimeout": "00:00:10",
    "DisableEnvironmentVariable": "ATCSOFT_LOGVIEWER_SKIP_UPDATE_CHECK",
    "ReleaseSourceEnvironmentVariable": "ATCSOFT_LOGVIEWER_RELEASE_URL",
    "About": {
      "ApplicationName": "Log Viewer",
      "Logo": "pack://application:,,,/AtcSoft.Log.Viewer;component/Assets/logo.png",
      "LogoHeight": 48,
      "ShowIcon": false,
      "AdditionalText": "Licensed to the model railway club.\nSupport: support@example.com",
      "LicenseUrl": "https://github.com/atc-net-apps/atc-soft-log-viewer/blob/main/LICENSE",
      "Links": [ { "Text": "Release notes", "Url": "https://github.com/atc-net-apps/atc-soft-log-viewer/releases" } ]
    }
  }
}
```

```csharp
services.AddAtcAppVersion(
    configuration.GetSection("AppVersion"),
    o => o.Messenger = Messenger.Default);   // optional: what does not come from configuration; code wins
```

See [AppVersionOptions](AppVersionOptions_Readme.md) for every setting.

### Start the background checks

Start them once the main window is shown, so the check never delays startup:

```csharp
mainWindow.Show();
serviceProvider.GetRequiredService<IApplicationUpdateService>().StartBackgroundChecks();
```

### Show the notice and the dialogs

```xml
<StatusBar>
    <StatusBarItem HorizontalAlignment="Right">
        <atc:ApplicationUpdateNotice
            DialogService="{Binding Path=AppVersionDialogService}"
            UpdateService="{Binding Path=UpdateService}" />
    </StatusBarItem>
</StatusBar>
```

```csharp
[RelayCommand]
private void ShowAbout()
    => appVersionDialogService.ShowAbout();

[RelayCommand]
private void CheckForUpdates()
    => appVersionDialogService.ShowCheckForUpdates();
```

## 🧭 How a check works

1. `StartBackgroundChecks` waits `StartupDelay` (3 seconds), checks, then checks again every `CheckInterval` when one is set.
2. The provider fetches the latest release; `GitHubApplicationUpdateProvider` reads `/releases/latest` (or the newest of the last ten releases with `IncludePrereleases`). A repository without releases gives "No release has been published yet", not an error.
3. The release is newer than the installed version: the state becomes `UpdateAvailable`, the notice appears and `UpdateAvailable` is raised once for that version (e.g. for a toast); with a messenger, `ApplicationUpdateAvailableMessage` is sent too, and every state change sends `ApplicationUpdateStateChangedMessage`.
4. Offline, rate-limited or timed out (`RequestTimeout`, 10 seconds): the state becomes `Failed`, the error is logged and nothing is shown, except in the dialog. An update found earlier stays available.
5. The update button raises `UpdateRequested`; unless a handler sets `Handled`, it downloads the installer (the asset matching `InstallerAssetPattern`) or opens the release page. With `UpdateAction.DownloadAndInstall`, or an installer the provider fetches itself, the installer is downloaded in the app instead (see below).

## ⬇️ Download in the app

With `UpdateAction.DownloadAndInstall` the update button downloads the installer (`.msi` or `.exe`) in the app, and the
dialog shows the progress with a Cancel button. An installer without a public link that the provider fetches itself
(`IApplicationReleaseAssetSource`, e.g. the Azure Storage provider) is downloaded the same way under the default
`DownloadInstaller`. Such a provider implements `OpenReadAsync(asset, cancellationToken)` and returns an
`ApplicationReleaseAssetContent`: the stream and its length when known (checked against the size of the release).

```csharp
services.AddAtcAppVersion(options =>
{
    options.UseGitHub("atc-net-apps", "atc-soft-log-viewer");
    options.UpdateAction = UpdateAction.DownloadAndInstall;
    options.InstallerArguments.Add("/passive");   // msiexec /i <file> /passive
});
```

1. The file goes to `%TEMP%\Atc.Wpf.AppVersion\<app>\<version>` (or `DownloadFolder`), first as a `.partial` file.
2. Its size and SHA-256 checksum are checked when the release gives them (GitHub gives every asset's digest); a file
   that does not match is deleted and the download fails. `RequireChecksum` refuses a release without a checksum.
3. A download that sends nothing for `DownloadIdleTimeout` (30 seconds) fails; Cancel deletes the partial file.
4. The dialog then reads "Version 1.4.0 is ready. It is installed when you close Log Viewer." The installer starts when
   the application exits (an `.msi` with `msiexec /i`), after its checksum is checked once more. "Install now" closes
   the application at once (`ExitApplication`, else the main window).
5. The next download of the same version uses the file again; older versions' folders are deleted. A newer release
   found by a later check drops a download that was not installed yet.

The service follows the download for bindings: `DownloadState` (`Downloading`, `ReadyToInstall`, `Failed`,
`Cancelled`), `DownloadedBytes`, `DownloadTotalBytes`, `DownloadErrorMessage` and `DownloadedInstallerPath`;
`CancelDownload()` and `InstallNow()` are the dialog's buttons.

## 📝 Notes

- The installed version comes from `AppVersionOptions.CurrentVersion`, else the entry assembly's informational version (without `+metadata`), else its assembly version.
- GitHub allows 60 unauthenticated requests an hour per IP address; a check is one request. Pass a token to `UseGitHub` only for private repositories.
- Release notes are rendered from markdown (headings, lists, emphasis, code, quotes and links); HTML is dropped.
- Links open in the browser only for http and https addresses.

## 🔗 Related Controls

- `NiceDialogBox` (Atc.Wpf.Theming): the window the dialogs are built on
- `ToastNotificationManager` (Atc.Wpf.Components): for a toast on `UpdateAvailable`

## 🎮 Sample Application

See the **Wpf.AppVersion** tab in the sample application:

- **Released apps (live GitHub)**: checks the real releases of the released applications with a pretended older version
- **Update scenarios (simulated)**: update available, up to date, prerelease, no release yet, offline, rate-limited, slow, timeout and a damaged download, without network access; `DownloadAndInstall` downloads a made-up installer in the app
- **AboutView**: the About content in a backstage tab, and the About box
- **Test hooks**: the environment variables that turn the check off or use a local release file
