# 🔄 ApplicationUpdateService

Checks for a newer release of the application in the background and exposes the result for bindings.

## 🔍 Overview

`ApplicationUpdateService` implements `IApplicationUpdateService`. It asks an `IApplicationUpdateProvider` (normally `GitHubApplicationUpdateProvider`) for the latest release, compares it with the installed version and raises `PropertyChanged` on the UI thread, so the notice and the dialog follow it. A check never throws: failures become the `Failed` state and are logged.

## 📍 Namespace

```csharp
using Atc.Wpf.AppVersion;
```

## 🚀 Usage

### With dependency injection

```csharp
services.AddAtcAppVersion(options =>
{
    options.UseGitHub("atc-net-apps", "atc-soft-video-surveillance");
    options.InstallerAssetPattern = "AtcSoft.Video.Surveillance.Client.Installer.msi";
    options.CheckInterval = TimeSpan.FromHours(6);
});

// After the main window is shown:
var updateService = serviceProvider.GetRequiredService<IApplicationUpdateService>();
updateService.UpdateAvailable += (_, e) => ShowToast($"Version {e.Release.Version} is available");
updateService.StartBackgroundChecks();
```

### Without dependency injection

```csharp
var options = new AppVersionOptions();
options.UseGitHub("my-org", "my-app");

var updateService = new ApplicationUpdateService(options);
var result = await updateService.CheckAsync();
if (result.IsUpdateAvailable)
{
    updateService.ApplyUpdate();
}
```

### Through the messenger

Set `AppVersionOptions.Messenger` and any view model can follow the service through `Atc.XamlToolkit.Messaging`,
without a reference to it:

```csharp
services.AddAtcAppVersion(options =>
{
    options.UseGitHub("my-org", "my-app");
    options.Messenger = Messenger.Default;
});

// In a view model (MessengerInstance is Messenger.Default):
MessengerInstance.Register<ApplicationUpdateAvailableMessage>(this, m =>
    StatusText = $"Version {m.Release.Version} is available");

MessengerInstance.Register<ApplicationUpdateStateChangedMessage>(this, m =>
    IsChecking = m.State == ApplicationUpdateState.Checking);
```

| Message | Sent when | Carries |
|---|---|---|
| `ApplicationUpdateAvailableMessage` | A newer version is found; once per version, with the `UpdateAvailable` event | `CurrentVersion`, `Release`, `Installer` |
| `ApplicationUpdateStateChangedMessage` | The state changes (`Checking`, `UpToDate`, `UpdateAvailable`, `Failed`, ...) | `PreviousState`, `State`, `CurrentVersion`, `LatestRelease`, `ErrorMessage`, `IsUpdateAvailable` |

Both are sent on the UI thread. Without a messenger no messages are sent.

### Download in the app

Set `UpdateAction.DownloadAndInstall` and `ApplyUpdate` downloads the installer in the app; the dialog shows the
progress. Follow it yourself through the download properties:

```csharp
updateService.PropertyChanged += (_, e) =>
{
    if (e.PropertyName == nameof(IApplicationUpdateService.DownloadState) &&
        updateService.DownloadState == ApplicationUpdateDownloadState.ReadyToInstall)
    {
        ShowToast($"Version {updateService.DownloadVersion} is installed when you close the app");
    }
};

updateService.ApplyUpdate();   // starts the download; again: nothing new while it runs
updateService.InstallNow();    // once ready: closes the app, and the installer starts
```

### Run your own update

Set `UpdateAction.None` (the button then reads "Update") or handle `UpdateRequested`:

```csharp
updateService.UpdateRequested += (_, e) =>
{
    e.Handled = true;
    myUpdater.Start(e.Installer?.DownloadUrl ?? e.Release.ReleasePageUrl);
};
```

## ⚙️ Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `CurrentVersion` | `ApplicationVersion` | from options or the entry assembly | The installed version |
| `State` | `ApplicationUpdateState` | `Unknown` / `Disabled` | `Disabled`, `Checking`, `UpToDate`, `UpdateAvailable` or `Failed` |
| `LatestRelease` | `ApplicationRelease?` | `null` | The latest release found; a later check that reads the same release keeps this instance and raises no change for it |
| `LatestInstaller` | `ApplicationReleaseAsset?` | `null` | The release asset picked as installer |
| `IsUpdateAvailable` | `bool` | `false` | The latest release found is newer than the installed version; stays true when a later check fails |
| `LastErrorMessage` | `string?` | `null` | Why the last check failed |
| `LastCheckedAt` | `DateTimeOffset?` | `null` | When the last check finished |
| `Provider` | `IApplicationUpdateProvider?` | from options | Where releases come from; `null` when checks are turned off |
| `UpdateAction` | `UpdateAction` | `DownloadInstaller` | What `ApplyUpdate` does |
| `DownloadsInApp` | `bool` | `false` | `ApplyUpdate` downloads the latest installer in the app |
| `DownloadState` | `ApplicationUpdateDownloadState` | `None` | `Downloading`, `ReadyToInstall`, `Failed` or `Cancelled` |
| `DownloadVersion` | `ApplicationVersion?` | `null` | The version being downloaded or ready |
| `DownloadedBytes` / `DownloadTotalBytes` | `long` / `long?` | `0` / `null` | The progress; the total is `null` when the size is not known |
| `DownloadErrorMessage` | `string?` | `null` | Why the download failed |
| `DownloadedInstallerPath` | `string?` | `null` | The checked installer, once ready |

| Member | Description |
|---|---|
| `CheckAsync(CancellationToken)` | Checks now; joins a check that is running |
| `StartBackgroundChecks()` | Checks after `StartupDelay`, then every `CheckInterval`; runs once however often it is called |
| `ApplyUpdate()` | Raises `UpdateRequested`, then downloads the installer in the app, opens its link or opens the release page |
| `CancelDownload()` | Stops the download (its partial file is deleted), or drops the installer that is ready |
| `InstallNow()` | Once ready: closes the application; the installer starts once it has ended (the exit handlers, `Application.Exit` else `AppDomain.ProcessExit`, start a waiter that waits for the process to end, at most 60 seconds); the application is not started again afterwards |
| `UpdateAvailable` event | Raised once per newer version found |
| `UpdateRequested` event | Raised by `ApplyUpdate`; set `Handled` to run your own update |

## 📝 Notes

- Three ways to follow the service: bindings (`INotifyPropertyChanged`), the `UpdateAvailable` event, and the
  messenger messages; all arrive on the UI thread.
- Dispose the service (the DI container does) to stop the background checks.
- `CheckAsync` runs the request off the UI thread; properties change on the UI thread.
- A downloaded installer starts once the application has ended, also after the service is disposed; its checksum is
  checked again when the application exits, and the file stays held open, so it can't be changed, until the installer
  has run. Without Windows PowerShell (or when a policy blocks it) the installer starts at once from the exit handlers,
  while the application is still ending.
- The installer is the asset that matches `InstallerAssetPattern` (`*` and `?` wildcards, ignoring case); without a pattern, the only `.msi` asset, else the only `.exe` asset.

## 🔗 Related Controls

- [AppVersionOptions](AppVersionOptions_Readme.md)
- [ApplicationUpdateNotice](Controls/ApplicationUpdateNotice_Readme.md)
- `ApplicationUpdateDialogBox`

## 🎮 Sample Application

**Wpf.AppVersion > Released apps (live GitHub)**
