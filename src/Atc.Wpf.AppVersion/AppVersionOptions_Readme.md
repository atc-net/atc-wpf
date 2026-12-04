# ⚙️ AppVersionOptions

Configures the update checks and the About box: where releases come from, which asset is the installer, when to check, and the environment variables tests use.

## 🔍 Overview

`AppVersionOptions` is passed to `ApplicationUpdateService` (or configured through `AddAtcAppVersion`). `UseGitHub` sets the GitHub provider and the About box's repository link.

## 📍 Namespace

```csharp
using Atc.Wpf.AppVersion;
```

## 🚀 Usage

```csharp
services.AddAtcAppVersion(options =>
{
    options.UseGitHub("atc-net-apps", "atc-soft-log-viewer");
    options.InstallerAssetPattern = "AtcSoft.Log.Viewer.Installer.msi";

    // UI tests: ATCSOFT_LOGVIEWER_SKIP_UPDATE_CHECK=1 turns the check off,
    // ATCSOFT_LOGVIEWER_RELEASE_URL=<url or file> replaces GitHub.
    options.DisableEnvironmentVariable = "ATCSOFT_LOGVIEWER_SKIP_UPDATE_CHECK";
    options.ReleaseSourceEnvironmentVariable = "ATCSOFT_LOGVIEWER_RELEASE_URL";

    options.About.ApplicationName = "Log Viewer";
    options.About.LicenseUrl = new Uri("https://github.com/atc-net-apps/atc-soft-log-viewer/blob/main/LICENSE");
});
```

### From appsettings.json

Every setting except `Provider` and `Messenger` binds from a configuration section; images (`About.Icon`, `About.Logo`) take a pack URI or a file path:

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

- Timespans are written `hh:mm:ss` (`"06:00:00"` is six hours, `"1.00:00:00"` one day).
- `CurrentVersion` binds from text such as `"1.4.0"`; leave it out to read the entry assembly.
- `GitHub` is used when `Provider` is not set. Keep a token out of files that ship with the application; with
  environment variables in the configuration, `AppVersion__GitHub__Token` sets it.
- The section is bound once, when the services are registered.

## ⚙️ Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Provider` | `IApplicationUpdateProvider?` | `null` | Where releases come from; `null` uses `GitHub` when it is set, else turns checks off |
| `GitHub` | `AppVersionGitHubSettings` | empty | `Owner`, `Repository` and `Token` of the repository to check; set by `UseGitHub`, or from configuration |
| `InstallerAssetPattern` | `string?` | `null` | The installer asset name, `*` and `?` allowed; `null` takes the only `.msi`, else the only `.exe` |
| `UpdateAction` | `UpdateAction` | `DownloadInstaller` | `DownloadInstaller`, `OpenReleasePage` or `None` (handle `UpdateRequested`) |
| `CheckOnStartup` | `bool` | `true` | `StartBackgroundChecks` checks after `StartupDelay` |
| `StartupDelay` | `TimeSpan` | 3 seconds | Wait before the first background check |
| `CheckInterval` | `TimeSpan?` | `null` | Check again on this interval; `null` checks once |
| `IncludePrereleases` | `bool` | `false` | Also offer prereleases |
| `CurrentVersion` | `ApplicationVersion?` | `null` | The installed version; `null` reads the entry assembly |
| `Messenger` | `IMessenger?` | `null` | Sends `ApplicationUpdateAvailableMessage` and `ApplicationUpdateStateChangedMessage` through it, e.g. `Messenger.Default` |
| `RequestTimeout` | `TimeSpan` | 10 seconds | A check that takes longer fails |
| `DisableEnvironmentVariable` | `string?` | `null` | When this variable is `1` or `true`, checks are turned off |
| `ReleaseSourceEnvironmentVariable` | `string?` | `null` | When set, releases are read from this URL or file (GitHub release JSON) |
| `About` | `AboutDialogBoxSettings` | new | What the About box shows |

## 📝 Notes

- The disable variable wins over the release source variable.
- The release source holds one GitHub release object (as `/releases/latest` returns) or an array of them (as `/releases` returns).
- Each application names its own variables, so tests of one application do not affect another.

## 🔗 Related Controls

- [ApplicationUpdateService](ApplicationUpdateService_Readme.md)
- [AboutDialogBox](Dialogs/AboutDialogBox_Readme.md)

## 🎮 Sample Application

**Wpf.AppVersion > Test hooks**
