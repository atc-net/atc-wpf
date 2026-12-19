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

    // UI tests: ATCSOFT_LOGVIEWER_SKIP_UPDATE_CHECK=1 turns the check off.
    options.DisableEnvironmentVariable = "ATCSOFT_LOGVIEWER_SKIP_UPDATE_CHECK";
#if DEBUG
    // UI tests: ATCSOFT_LOGVIEWER_RELEASE_URL=<url or file> replaces GitHub. Whoever can set the user's environment
    // can then point the app at any installer, so set it only in builds for tests.
    options.ReleaseSourceEnvironmentVariable = "ATCSOFT_LOGVIEWER_RELEASE_URL";
#endif

    options.About.ApplicationName = "Log Viewer";
    options.About.LicenseUrl = new Uri("https://github.com/atc-net-apps/atc-soft-log-viewer/blob/main/LICENSE");
});
```

### From appsettings.json

Every setting except `Provider`, `Messenger`, `StartInstaller` and `ExitApplication` binds from a configuration section; images (`About.Icon`, `About.Logo`) take a pack URI or a file path:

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

- Timespans are written `hh:mm:ss` (`"06:00:00"` is six hours, `"1.00:00:00"` one day).
- `CurrentVersion` binds from text such as `"1.4.0"`; leave it out to read the entry assembly.
- `GitHub` is used when `Provider` is not set. Keep a token out of files that ship with the application; with
  environment variables in the configuration, `AppVersion__GitHub__Token` sets it. With a token, an installer
  downloaded in the app is fetched through GitHub's REST API, which a private repository needs; the token is sent only
  to `api.github.com`, never to the download address GitHub redirects to.
- The section is bound once, when the services are registered.

## ⚙️ Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Provider` | `IApplicationUpdateProvider?` | `null` | Where releases come from; `null` uses `GitHub` when it is set, else turns checks off |
| `GitHub` | `AppVersionGitHubSettings` | empty | `Owner`, `Repository` and `Token` of the repository to check; set by `UseGitHub`, or from configuration |
| `InstallerAssetPattern` | `string?` | `null` | The installer asset name, `*` and `?` allowed; `null` takes the only `.msi`, else the only `.exe` |
| `UpdateAction` | `UpdateAction` | `DownloadInstaller` | `DownloadInstaller` (opens the installer's link; downloads in the app when the provider fetches it), `DownloadAndInstall` (downloads in the app and installs on exit), `OpenReleasePage` or `None` (handle `UpdateRequested`) |
| `CheckOnStartup` | `bool` | `true` | `StartBackgroundChecks` checks after `StartupDelay` |
| `StartupDelay` | `TimeSpan` | 3 seconds | Wait before the first background check |
| `CheckInterval` | `TimeSpan?` | `null` | Check again on this interval; `null` checks once |
| `IncludePrereleases` | `bool` | `false` | Also offer prereleases |
| `CurrentVersion` | `ApplicationVersion?` | `null` | The installed version; `null` reads the entry assembly |
| `Messenger` | `IMessenger?` | `null` | Sends `ApplicationUpdateAvailableMessage` and `ApplicationUpdateStateChangedMessage` through it, e.g. `Messenger.Default` |
| `RequestTimeout` | `TimeSpan` | 10 seconds | A check that takes longer fails; also how long a download waits for the server's answer |
| `DownloadIdleTimeout` | `TimeSpan` | 30 seconds | A download in the app that sends nothing for this long fails |
| `DownloadFolder` | `string?` | `null` | Where installers are downloaded, in a folder per version; `null` uses `%TEMP%\Atc.Wpf.AppVersion\<app>` |
| `RequireChecksum` | `bool` | `false` | Refuse to download an installer whose release gives no SHA-256 checksum |
| `TrustedSignerThumbprints` | `IList<string>` | empty | The thumbprints (SHA-1 or SHA-256, as Windows shows them) of the certificates a downloaded installer must be signed with; empty does not check the signature |
| `InstallerArguments` | `IList<string>` | empty | Arguments for the downloaded installer, e.g. `/passive`; an `.msi` runs as `msiexec /i <file> <arguments>` |
| `StartInstaller` | `Action<string>?` | `null` | Starts the downloaded installer (its path) instead of the default, from the exit handlers while the application is still ending; for tests and own installers. The default starts a hidden waiter that starts the installer once the application's process has ended (at most 60 seconds later) |
| `ExitApplication` | `Action?` | `null` | What "Install now" does; `null` closes the main window and shuts the application down once it has closed (also a tray app or one with other windows open; nothing when the user keeps the window open), else shuts it down at once |
| `DisableEnvironmentVariable` | `string?` | `null` | When this variable is `1` or `true`, checks are turned off |
| `ReleaseSourceEnvironmentVariable` | `string?` | `null` | A test hook: when the variable is set, releases are read from its URL or file (GitHub release JSON). Set it only in builds for tests, never in a shipped configuration |
| `About` | `AboutDialogBoxSettings` | new | What the About box shows |

## 📝 Notes

- The disable variable wins over the release source variable.
- The release source holds one GitHub release object (as `/releases/latest` returns) or an array of them (as `/releases` returns).
- Each application names its own variables, so tests of one application do not affect another.
- `UseAzureStorage` (package `Atc.Wpf.AppVersion.Azure`) sets an Azure Storage provider; see
  [Atc.Wpf.AppVersion.Azure](../Atc.Wpf.AppVersion.Azure/Readme.md).

## 🔗 Related Controls

- [ApplicationUpdateService](ApplicationUpdateService_Readme.md)
- [AboutDialogBox](Dialogs/AboutDialogBox_Readme.md)

## 🎮 Sample Application

**Wpf.AppVersion > Test hooks**
