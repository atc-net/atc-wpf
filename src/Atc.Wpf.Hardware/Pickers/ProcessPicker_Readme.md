# 🔍 ProcessPicker

An inspection-style picker for selecting a running OS process.

## Overview

Enumerates `System.Diagnostics.Process.GetProcesses()` and polls every two seconds (configurable via `IProcessService.PollingInterval`) while the drop-down is open, so the list reflects the current OS state when you look at it. By default the list shows only processes with a main window — flip `IProcessService.OnlyWithMainWindow=false` to surface every running process. Useful for hooking debuggers, automation, capture targets, or "attach to existing" flows.

## Namespace

```xml
xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
```

## Usage

```xml
<atc:ProcessPicker
    AutoRefreshOnDeviceChange="True"
    Value="{Binding SelectedProcess, Mode=TwoWay}" />
```

## Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Value` | `RunningProcessInfo?` | `null` | Selected process (TwoWay) |
| `SelectedDeviceId` | `string?` | `null` | `Value.DeviceId` of the selected device (TwoWay): save it, and set it to select that device again, also before the device is listed (it is selected when it appears) |
| `WatermarkText` | `string` | `""` | Empty-state placeholder |
| `ShowRefreshButton` | `bool` | `true` | Show inline ↻ button |
| `AutoRefreshOnDeviceChange` | `bool` | `true` | Poll while the drop-down is open |
| `PollingInterval` | `TimeSpan?` | `null` | How often the process list is polled; `null` keeps the service setting (2 s) |
| `OnlyWithMainWindow` | `bool?` | `null` | List only processes with a main window; `null` keeps the service setting (`true`) |
| `ClearValueOnDisconnect` | `bool` | `false` | Drop `Value` when the process exits |
| `AutoRebindOnReconnect` | `bool` | `true` | Re-attach by PID (rare; PIDs aren't reused immediately) |
| `AutoSelectFirstAvailable` | `bool` | `false` | Auto-select first process |
| `ItemTemplate` | `DataTemplate?` | default | Override default item visuals |
| `ShowSelectedStateMessage` | `bool` | `true` | Show the selected device's state message under the drop-down |
| `SelectedStateMessage` | `string` | `""` | Read-only: the selected device's state message (for example "In use" or "Disconnected"), or empty |

## Routed Events

| Event | Args | Fires when |
|-------|------|------------|
| `ValueChanged` | `RoutedPropertyChangedEventArgs<RunningProcessInfo?>` | Selected process changed |
| `DeviceLost` | `RoutedPropertyChangedEventArgs<RunningProcessInfo?>` | Bound process exited |
| `DeviceReconnected` | `RoutedPropertyChangedEventArgs<RunningProcessInfo?>` | Same PID reappeared (rare) |
| `DeviceError` | `DeviceErrorRoutedEventArgs` | Watching for device changes could not start, or the device list could not be read (`Operation` says which; `Exception` has the cause) |
| `DeviceStateChanged` | `DeviceStateChangedRoutedEventArgs` | Tracked process state changed |

## Notes

- This is an inspection-style picker, not a hardware picker. It polls; there is no DeviceWatcher.
- Listing every process is expensive, so the list is read once when the picker loads and polled only while the drop-down is open (it refreshes as it opens). A selected process that exits while the drop-down is closed is reported on the next open or *Refresh*.
- With `OnlyWithMainWindow` (the default), a listed process that hides its main window, as a tray application does, stays listed as the same entry with its last window title; it is not reported as disconnected. A process that has never shown a main window is not listed.
- Some processes (system, protected, anti-malware, etc.) deny metadata access — those rows quietly skip module-path lookup.
- `Value.MainModulePath` may be `null` even for surfaced processes; do not assume it's always set.
- `Value.DeviceId` is the PID as an invariant string; consumers should look up the live `Process` via `Process.GetProcessById` rather than holding the cached snapshot.

## Related Controls

- `LabelProcessPicker` — labeled wrapper with mandatory + exit-detection validation
- `WindowPicker` — sibling inspection picker for top-level OS windows

## Sample Application Path

`SamplesWpfHardware → Pickers → ProcessPicker`