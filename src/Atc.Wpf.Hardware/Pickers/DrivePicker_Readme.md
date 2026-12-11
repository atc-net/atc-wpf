# 💾 DrivePicker

A control for selecting a logical drive (`C:\`, `D:\`, USB sticks, network shares, CD/DVD, etc.).

## Overview

Enumerates drives via `System.IO.DriveInfo.GetDrives()` and polls every two seconds (configurable via `IDriveService.PollingInterval`) to pick up hot-plugged removable drives. The selected `DeviceId` is the drive's root path (e.g. `E:\`), ready to be combined with a relative path or passed to `Path.Combine`.

## Namespace

```xml
xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
```

## Usage

```xml
<atc:DrivePicker
    Value="{Binding SelectedDrive, Mode=TwoWay}" />

<atc:DrivePicker
    AutoSelectFirstAvailable="True"
    WatermarkText="Select drive…" />
```

## Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Value` | `DiskDriveInfo?` | `null` | Selected drive (TwoWay) |
| `SelectedDeviceId` | `string?` | `null` | `Value.DeviceId` of the selected device (TwoWay): save it, and set it to select that device again, also before the device is listed (it is selected when it appears) |
| `WatermarkText` | `string` | `""` | Empty-state placeholder |
| `ShowRefreshButton` | `bool` | `true` | Show inline ↻ button |
| `AutoRefreshOnDeviceChange` | `bool` | `true` | Start the polling loop |
| `PollingInterval` | `TimeSpan?` | `null` | How often the drive list is polled; `null` keeps the service setting (2 s) |
| `ClearValueOnDisconnect` | `bool` | `false` | Drop `Value` when drive unplugs |
| `AutoRebindOnReconnect` | `bool` | `true` | Re-attach on reconnect by drive root |
| `AutoSelectFirstAvailable` | `bool` | `false` | Auto-select first drive on first appear |
| `ItemTemplate` | `DataTemplate?` | default | Override default item visuals |
| `ShowSelectedStateMessage` | `bool` | `true` | Show the selected device's state message under the drop-down |
| `SelectedStateMessage` | `string` | `""` | Read-only: the selected device's state message (for example "In use" or "Disconnected"), or empty |

## Routed Events

| Event | Args | Fires when |
|-------|------|------------|
| `ValueChanged` | `RoutedPropertyChangedEventArgs<DiskDriveInfo?>` | Selected drive changed |
| `DeviceLost` | `RoutedPropertyChangedEventArgs<DiskDriveInfo?>` | Bound drive removed |
| `DeviceReconnected` | `RoutedPropertyChangedEventArgs<DiskDriveInfo?>` | Removed drive reappeared |
| `DeviceError` | `DeviceErrorRoutedEventArgs` | Watching for device changes could not start, or the device list could not be read (`Operation` says which; `Exception` has the cause) |
| `DeviceStateChanged` | `DeviceStateChangedRoutedEventArgs` | Any tracked drive changed state |

## Notes

- `Value.DriveType` exposes the `System.IO.DriveType` (Fixed, Removable, CDRom, Network, Ram).
- `Value.IsReady`, `Value.TotalSize`, `Value.AvailableFreeSpace` are populated only when the drive has media; CD/DVD without media reports `IsReady=false` and null sizes.
- The volume details are read on the thread pool, never on the UI thread, with a limit of 1 s per poll. A drive whose read takes longer (an offline mapped drive, a sleeping USB disk) is listed with `IsReady=false` and filled in by a later poll once its read ends; no second read of it starts meanwhile. Network and CD/DVD drives are read once, when they appear.
- Polling rather than `WqlEventQuery` keeps the service free of WMI dependencies; if you need sub-second hot-plug latency, drop `PollingInterval` to a smaller value.

## Related Controls

- `LabelDrivePicker` — labeled wrapper with validation
- `UsbPortPicker` — generic USB device picker (firmware-level)
- `TimeZonePicker` (in `Atc.Wpf.Forms`) — sibling system-metadata picker

## Sample Application Path

`SamplesWpfHardware → Pickers → DrivePicker`