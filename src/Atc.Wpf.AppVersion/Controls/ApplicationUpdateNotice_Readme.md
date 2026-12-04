# 🔔 ApplicationUpdateNotice

The "Update available" item for a status bar, toolbar or the top of a window. It stays hidden until the update service finds a newer release.

## 🔍 Overview

`ApplicationUpdateNotice` binds to an `IApplicationUpdateService`. When an update is available it shows "Update available: 1.4.0" with an icon and pulses gently; clicking it runs `Command`, else opens the Check for updates dialog through `DialogService`, else applies the update. In `StatusBar` mode it is a rounded outline in the surrounding text colour, so it reads on an accent-coloured status bar and on a plain toolbar; in `Banner` mode it is a full-width bar in the accent colour.

## 📍 Namespace

```csharp
using Atc.Wpf.AppVersion.Controls;
```

## 🚀 Usage

### Status bar

```xml
<StatusBar>
    <StatusBarItem Content="Ready" />
    <StatusBarItem HorizontalAlignment="Right">
        <atc:ApplicationUpdateNotice
            DialogService="{Binding Path=AppVersionDialogService}"
            UpdateService="{Binding Path=UpdateService}" />
    </StatusBarItem>
</StatusBar>
```

### Banner

For a window without a status bar:

```xml
<DockPanel>
    <atc:ApplicationUpdateNotice
        DockPanel.Dock="Top"
        Mode="Banner"
        UpdateService="{Binding Path=UpdateService}"
        DialogService="{Binding Path=AppVersionDialogService}" />
    <!-- window content -->
</DockPanel>
```

### Keep an existing UI test id

```xml
<atc:ApplicationUpdateNotice
    AutomationProperties.AutomationId="NewVersionNotice"
    UpdateService="{Binding Path=UpdateService}" />
```

## ⚙️ Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `UpdateService` | `IApplicationUpdateService?` | `null` | The service to follow |
| `DialogService` | `IAppVersionDialogService?` | `null` | Opens the Check for updates dialog on click |
| `Command` | `ICommand?` | `null` | Runs on click instead of the dialog |
| `Mode` | `ApplicationUpdateNoticeMode` | `StatusBar` | `StatusBar` (outline) or `Banner` (full-width accent bar) |
| `IsPulsing` | `bool` | `true` | Pulse while an update is available |
| `IsUpdateAvailable` | `bool` | read-only | An update is available; the notice is visible |
| `IsPulseActive` | `bool` | read-only | The pulse runs: update available, pulsing and loaded |
| `Text` | `string` | read-only | "Update available: 1.4.0", translated |

## 📝 Notes

- The default automation id is `ApplicationUpdateNotice`; UI Automation sees a button with the Invoke pattern, named by `Text`.
- The service is held weakly, so a notice does not keep a window alive.
- The pulse stops when the notice is unloaded.

## 🔗 Related Controls

- [ApplicationUpdateService](../ApplicationUpdateService_Readme.md)
- `ApplicationUpdateDialogBox`

## 🎮 Sample Application

**Wpf.AppVersion > Update scenarios (simulated)**
