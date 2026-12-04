# Atc.Wpf.AppVersion

Version and update UI for WPF desktop applications:

- **Update checks** - `ApplicationUpdateService` checks the latest GitHub release in the background (after a startup delay and optionally on an interval), never blocks startup and fails quietly when offline
- **Update notice** - `ApplicationUpdateNotice` for a status bar, toolbar or as a banner: hidden until an update is found, then a pulsing "Update available: 1.4.0" that opens the update dialog
- **Check for updates** - `ApplicationUpdateDialogBox` with the installed and latest versions, the release notes rendered from markdown and a button that downloads the installer or opens the release page
- **About** - `AboutDialogBox`, and `AboutView` to host in a ribbon backstage or a tab
- **Events and messages** - `PropertyChanged` for bindings, the `UpdateAvailable` event, and optional `Atc.XamlToolkit.Messaging` messages (`ApplicationUpdateAvailableMessage`, `ApplicationUpdateStateChangedMessage`)
- **Configuration** - every setting binds from an appsettings.json section (`AddAtcAppVersion(configuration.GetSection("AppVersion"))`)
- **Test hooks** - environment variables that turn the check off or point it at a local release file
- **Translations** - English, Danish and German, following runtime language changes

Part of [ATC.Net WPF](https://github.com/atc-net/atc-wpf), a set of WPF libraries for building MVVM desktop applications on .NET 10 (Windows).

## Installation

```shell
dotnet add package Atc.Wpf.AppVersion
```

## Usage

```csharp
services.AddAtcAppVersion(options =>
{
    options.UseGitHub("my-org", "my-app");
    options.InstallerAssetPattern = "MyApp.Installer*.msi";
    options.About.ApplicationName = "My App";
});

// After the main window is shown:
serviceProvider.GetRequiredService<IApplicationUpdateService>().StartBackgroundChecks();
```

```xml
<StatusBar xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas">
    <StatusBarItem HorizontalAlignment="Right">
        <atc:ApplicationUpdateNotice UpdateService="{Binding UpdateService}" DialogService="{Binding AppVersionDialogService}" />
    </StatusBarItem>
</StatusBar>
```

## Documentation

- [Atc.Wpf.AppVersion overview](https://github.com/atc-net/atc-wpf/blob/main/src/Atc.Wpf.AppVersion/Readme.md)
- [ApplicationUpdateService](https://github.com/atc-net/atc-wpf/blob/main/src/Atc.Wpf.AppVersion/ApplicationUpdateService_Readme.md)
- [ApplicationUpdateNotice](https://github.com/atc-net/atc-wpf/blob/main/src/Atc.Wpf.AppVersion/Controls/ApplicationUpdateNotice_Readme.md)
- [AboutDialogBox](https://github.com/atc-net/atc-wpf/blob/main/src/Atc.Wpf.AppVersion/Dialogs/AboutDialogBox_Readme.md)
