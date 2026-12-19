# Hardware Pickers

Hardware picker controls for selecting connected serial ports, USB devices, USB cameras and audio endpoints with **live device-state detection** (connect, disconnect, in-use).

## Table of Contents

- [Overview](#overview)
- [Quick Reference](#quick-reference)
- [Device-State UX](#device-state-ux)
- [Common Properties](#common-properties)
- [Localization](#localization)
- [Target Framework](#target-framework)

## Overview

`Atc.Wpf.Hardware` provides twelve picker controls, each with a labeled variant:

- `SerialPortPicker` / `LabelSerialPortPicker` — select a serial / COM port
- `UsbPortPicker` / `LabelUsbPortPicker` — select a connected USB device
- `UsbCameraPicker` / `LabelUsbCameraPicker` — select a video-capture device
- `AudioInputPicker` / `LabelAudioInputPicker` — select a microphone / capture endpoint
- `AudioOutputPicker` / `LabelAudioOutputPicker` — select speakers / a render endpoint
- `BluetoothDevicePicker` / `LabelBluetoothDevicePicker` — select a paired Bluetooth device
- `DrivePicker` / `LabelDrivePicker` — select a logical drive (fixed / removable / network / CD)
- `ProcessPicker` / `LabelProcessPicker` — inspection picker for running OS processes
- `WindowPicker` / `LabelWindowPicker` — inspection picker for top-level OS windows
- `NetworkAdapterPicker` / `LabelNetworkAdapterPicker` — select a NIC / Wi-Fi / VPN / loopback adapter
- `PrinterPicker` / `LabelPrinterPicker` — select an installed printer / print queue
- `DisplayPicker` / `LabelDisplayPicker` — select a connected display / monitor

> The system-locale `TimeZonePicker` / `LabelTimeZonePicker` lives in `Atc.Wpf.Forms` — it has no hardware involvement.

The six WinRT-backed pickers use the same internal watcher host (`DeviceWatcherHost`, one per service) around `Windows.Devices.Enumeration.DeviceWatcher`. `DrivePicker`, `ProcessPicker`, `WindowPicker`, `NetworkAdapterPicker`, `PrinterPicker`, and `DisplayPicker` share a polling host (`PollingServiceHost`): a thread-pool timer (default 2 s, configurable) runs the enumeration off the UI thread and applies the result on the UI dispatcher (`DrivePicker` reads the volume details on the thread pool too, at most 1 s per poll: a drive whose read takes longer, such as an offline mapped drive or a sleeping USB disk, is listed as not ready and filled in by a later poll once its read ends; network and optical drives are read once, when they appear). The consuming app reads the same `DeviceState` shape regardless of source — hot-plug, disconnect and in-use changes update the picker live so the user never has to click *Refresh* and never picks a device that's silently unusable.

## Quick Reference

| Control | Selected Value Type | Source API |
|---------|--------------------|------------|
| `SerialPortPicker` | `SerialPortInfo?` | `Windows.Devices.SerialCommunication.SerialDevice` |
| `UsbPortPicker` | `UsbDeviceInfo?` | `DeviceInformation` filtered by USB device interface class (or `UsbDeviceClassFilter` flags → AQS) |
| `UsbCameraPicker` | `UsbCameraInfo?` | `DeviceInformation.FindAllAsync(DeviceClass.VideoCapture)` |
| `AudioInputPicker` | `AudioDeviceInfo?` | `DeviceInformation.FindAllAsync(DeviceClass.AudioCapture)` |
| `AudioOutputPicker` | `AudioDeviceInfo?` | `DeviceInformation.FindAllAsync(DeviceClass.AudioRender)` |
| `BluetoothDevicePicker` | `BluetoothDeviceInfo?` | `BluetoothDevice.GetDeviceSelectorFromPairingState(true)` (paired classic) |
| `DrivePicker` | `DiskDriveInfo?` | `System.IO.DriveInfo.GetDrives()` + 2 s polling |
| `ProcessPicker` | `RunningProcessInfo?` | `Process.GetProcesses()` + 2 s polling while the drop-down is open |
| `WindowPicker` | `TopLevelWindowInfo?` | `EnumWindows` P/Invoke + 2 s polling while the drop-down is open |
| `NetworkAdapterPicker` | `NetworkAdapterInfo?` | `NetworkInterface.GetAllNetworkInterfaces()` + 2 s polling |
| `PrinterPicker` | `PrinterInfo?` | `LocalPrintServer.GetPrintQueues()` + 2 s polling |
| `DisplayPicker` | `DisplayInfo?` | `EnumDisplayMonitors` + `GetMonitorInfo` P/Invoke + 2 s polling |

## Device-State UX

Each item in a picker dropdown has a coloured status dot:

| State | Dot | Trigger |
|-------|-----|---------|
| `Available` | 🟢 green | enumerated, free to use |
| `JustConnected` | 🟢 green | hot-plugged within last 3 s, briefly highlighted |
| `InUse` | 🟠 amber | held by another process / interface disabled |
| `Disconnected` | 🔴 red | was selected, now physically gone |

When a *bound* `Value` device disconnects:

- An inline warning appears under the dropdown ("Device disconnected").
- The picker raises `DeviceLost`.
- The `Value` is **kept** by default (preserves user intent through USB jiggle); set `ClearValueOnDisconnect="True"` to opt out.
- When the same device reappears, the picker auto-rebinds and raises `DeviceReconnected` (turn off via `AutoRebindOnReconnect="False"`).

### When the picker cannot read devices

If the picker cannot start watching for device changes, or cannot read its device list, it keeps working (the list is just empty or no longer updates live) and raises `DeviceError`. `e.Operation` says what failed (`StartWatching` or `Refresh`) and `e.Exception` why; the failure is also written to `System.Diagnostics.Trace`. The `Label*` wrappers raise the same event, and it bubbles, so one handler on a window covers every picker in it:

```csharp
AddHandler(DevicePickerEvents.DeviceErrorEvent, new EventHandler<DeviceErrorRoutedEventArgs>(OnDeviceError));

private void OnDeviceError(object? sender, DeviceErrorRoutedEventArgs e)
    => logger.LogWarning(e.Exception, "Device picker {Operation} failed", e.Operation);
```

On a single picker, `DeviceError="OnDeviceError"` works in XAML too.

A failed background poll (polling pickers) is written to `Trace` and retried on the next poll.

## Common Properties

These properties exist on every hardware picker (and their `Label*` wrappers):

| Property | Type | Default | Notes |
|----------|------|---------|-------|
| `Value` | `T?` | `null` | The selected device (TwoWay) |
| `SelectedDeviceId` | `string?` | `null` | `Value.DeviceId` (TwoWay): save it and set it to select the same device again, also before it is listed (while it waits, no other device is auto-selected or rebound) |
| `WatermarkText` | `string` | `""` | Empty-state placeholder |
| `ShowRefreshButton` | `bool` | `true` | Always-visible 🔄 button |
| `AutoRefreshOnDeviceChange` | `bool` | `true` | Watch for device changes (`DeviceWatcher` or polling); can be toggled at runtime |
| `DetectInUseState` | `bool` | `false` | Opt-in active probe (`SerialPortPicker` only; Windows has no general way to tell whether a USB device is in use). `SerialPortPicker` probes a port the user picks in the drop-down before `Value` changes, so it is marked *In use* before `ValueChanged`; it never probes a value the application sets |
| `ClearValueOnDisconnect` | `bool` | `false` | Preserve user intent by default |
| `AutoRebindOnReconnect` | `bool` | `true` | Match by `DeviceId` |
| `AutoSelectFirstAvailable` | `bool` | `false` | Avoid surprise rebinding |
| `ItemTemplate` | `DataTemplate?` | default | Override status dot + name layout (picker only, not on the `Label*` wrappers) |

The polling pickers (`ProcessPicker`, `WindowPicker`, `DrivePicker`, `PrinterPicker`, `DisplayPicker`,
`NetworkAdapterPicker`) also expose their service tuning — `PollingInterval`, and `OnlyWithMainWindow`,
`OnlyVisibleWithTitle` or `IncludeLoopback` where relevant. These are nullable: `null` (default) keeps
the service's own setting, a value is pushed to the service immediately. The `Label*` wrappers do not
forward these tuning properties yet.

### Sharing or injecting a service

Every picker has a public constructor that takes its service interface (for example
`new ProcessPicker(IProcessService service)`). Use it to share one watcher between several pickers or to
supply a test double. The picker does not dispose a service passed in this way.

## Localization

User-visible strings ("Refresh", "Available", "In use", "Disconnected", validation messages) ship as `.resx` triplets:

- `en-US` (invariant)
- `da-DK`
- `de-DE`

Set `Thread.CurrentThread.CurrentUICulture` before showing the picker to switch language.

## Target Framework

`Atc.Wpf.Hardware` targets `net10.0-windows10.0.19041.0` (Windows 10 May 2020 / 2004 and later, all Windows 11). This is required for `Windows.Devices.Enumeration.DeviceWatcher` and the WinRT projection. Consumers need the same TFM or higher.