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
    options.About.ApplicationName = "Log Viewer";
#if DEBUG
    // A test hook: the variable replaces GitHub with any release file, so set it only in builds for UI tests.
    options.ReleaseSourceEnvironmentVariable = "ATCSOFT_LOGVIEWER_RELEASE_URL";
#endif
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
   The checksum comes from the same server as the file, so it proves the file arrived whole, not who published it:
   name your code-signing certificate in `TrustedSignerThumbprints` and the installer must also have a valid
   Authenticode signature by it, checked when the download ends and again just before it starts (see below).
3. A download that sends nothing for `DownloadIdleTimeout` (30 seconds) fails; Cancel deletes the partial file.
4. The dialog then reads "Version 1.4.0 is ready. It is installed when you close Log Viewer." The installer starts once
   the application has ended (an `.msi` with `msiexec /i`), after its checksum is checked once more. The exit handlers
   (`Application.Exit`, else `AppDomain.ProcessExit`) check it and start a small hidden waiter (Windows PowerShell),
   which waits until the application's process has ended, at most 60 seconds, and then starts the installer, so the
   installer does not find the application's files in use (unless the application takes longer to end). When the waiter can't start (no Windows PowerShell, or a
   policy blocks it), the installer starts at once from the exit handlers, while the process is still ending, and the
   log says so. The application is not started again afterwards. "Install now" closes the application at once
   (`ExitApplication`, else the main window, and the application once it has closed). `StartInstaller` replaces all
   of this: it is called from the exit handlers.
5. The next download of the same version uses the file again; older versions' folders are deleted. A later check that
   finds another latest release drops a download that was not installed yet: a newer release replaces it, and a
   release that was taken down (the latest is older, or there is none) is not installed. A check that fails keeps it.

### Only installers you signed

```csharp
options.UpdateAction = UpdateAction.DownloadAndInstall;
options.TrustedSignerThumbprints.Add("3A9F0C...E1");   // the thumbprint of your code-signing certificate
```

```json
"TrustedSignerThumbprints": [ "3A9F0C...E1" ]
```

With a thumbprint set, an installer that is unsigned, signed by another certificate, or changed after it was signed
is deleted and the download fails ("The installer is not signed by a publisher the application trusts"); the log
says why. The thumbprint is the SHA-1 (or SHA-256) of the certificate as Windows shows it in its details; case,
spaces, colons and the algorithm's name in front (`sha256:`) don't matter. Add the next certificate's thumbprint in a release before you sign with it.
Revocation is not checked online. From the last check on the installer is held open, so it can't be changed or
deleted, until the installer has run: the waiter inherits the handle and keeps it while it waits for the application
and while the installer runs (with `StartInstaller`, until it returns).

The service follows the download for bindings: `DownloadState` (`Downloading`, `ReadyToInstall`, `Failed`,
`Cancelled`), `DownloadedBytes`, `DownloadTotalBytes`, `DownloadErrorMessage` and `DownloadedInstallerPath`;
`CancelDownload()` and `InstallNow()` are the dialog's buttons.

## 📝 Notes

- The installed version comes from `AppVersionOptions.CurrentVersion`, else the entry assembly's informational version (without `+metadata`), else its assembly version.
- GitHub allows 60 unauthenticated requests an hour per IP address; a check is one request. Pass a token to `UseGitHub` only for private repositories.
  With a token, an installer downloaded in the app is fetched through GitHub's REST API (the asset's API address with
  `Accept: application/octet-stream`), as a private repository's browser link works only in a signed-in browser. The
  token goes only to that address on `api.github.com` for the configured repository; the signed download address GitHub
  redirects to gets no token, and a redirect to anything but https is refused. Size and checksum are checked as before.
  Without a token, the browser link is downloaded as before.
- Release notes are rendered from markdown (headings, lists, emphasis, code, quotes and links); HTML is dropped.
- Links open in the browser only for http and https addresses.
- Releases and installers are read over https; plain http only from this computer (`localhost`, `127.0.0.1`), for
  tests and local servers. An installer link over plain http to another computer is not downloaded in the app (it
  opens in the browser instead), and a release source URL like that fails the check.
- The package's own HTTP clients share one connection pool whose connections are renewed every few minutes, so an
  app that checks on an interval for weeks follows DNS changes.

## 🔗 Related Controls

- `NiceDialogBox` (Atc.Wpf.Theming): the window the dialogs are built on
- `ToastNotificationManager` (Atc.Wpf.Components): for a toast on `UpdateAvailable`

## 🎮 Sample Application

See the **Wpf.AppVersion** tab in the sample application:

- **Released apps (live GitHub)**: checks the real releases of the released applications with a pretended older version
- **Update scenarios (simulated)**: update available, up to date, prerelease, no release yet, offline, rate-limited, slow, timeout and a damaged download, without network access; `DownloadAndInstall` downloads a made-up installer in the app
- **AboutView**: the About content in a backstage tab, and the About box
- **Test hooks**: the environment variables that turn the check off or use a local release file
