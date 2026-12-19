# 🔌 SerialPortPicker

A control for selecting a serial / COM port from the connected hardware.

## Overview

Enumerates serial devices via WinRT `SerialDevice.GetDeviceSelector()` and listens for hot-plug events through a WinRT `DeviceWatcher` that its service owns. The picker updates live as ports appear, disappear or change state.

## Namespace

```xml
xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
```

## Usage

```xml
<atc:SerialPortPicker
    Value="{Binding SelectedPort, Mode=TwoWay}" />

<atc:SerialPortPicker
    AutoSelectFirstAvailable="True"
    DetectInUseState="True"
    WatermarkText="Select serial port…" />
```

## Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Value` | `SerialPortInfo?` | `null` | Selected port (TwoWay) |
| `SelectedDeviceId` | `string?` | `null` | `Value.DeviceId` of the selected device (TwoWay): save it, and set it to select that device again, also before the device is listed (it is selected when it appears) |
| `WatermarkText` | `string` | `""` | Empty-state placeholder |
| `ShowRefreshButton` | `bool` | `true` | Show inline ↻ button |
| `AutoRefreshOnDeviceChange` | `bool` | `true` | Subscribe to `DeviceWatcher` |
| `DetectInUseState` | `bool` | `false` | Opt-in `SerialDevice.FromIdAsync` probe of a port the user picks in the drop-down, before `Value` changes |
| `ClearValueOnDisconnect` | `bool` | `false` | Drop `Value` when device unplugs |
| `AutoRebindOnReconnect` | `bool` | `true` | Re-attach on reconnect by `DeviceId` |
| `AutoSelectFirstAvailable` | `bool` | `false` | Auto-select first port on first appear |
| `ItemTemplate` | `DataTemplate?` | default | Override default item visuals |
| `ShowSelectedStateMessage` | `bool` | `true` | Show the selected device's state message under the drop-down |
| `SelectedStateMessage` | `string` | `""` | Read-only: the selected device's state message (for example "In use" or "Disconnected"), or empty |

## Routed Events

| Event | Args | Fires when |
|-------|------|------------|
| `ValueChanged` | `RoutedPropertyChangedEventArgs<SerialPortInfo?>` | Selected port changed |
| `DeviceLost` | `RoutedPropertyChangedEventArgs<SerialPortInfo?>` | Bound port disconnected |
| `DeviceReconnected` | `RoutedPropertyChangedEventArgs<SerialPortInfo?>` | Lost port reappeared |
| `DeviceError` | `DeviceErrorRoutedEventArgs` | Watching for device changes could not start, or the device list could not be read (`Operation` says which; `Exception` has the cause) |

## Notes

- `Value.PortName` gives the friendly COM name (e.g. `"COM3"`).
- `DetectInUseState` opens a port the user picks in the drop-down for a moment, off the UI thread, to see whether another application holds it, and only then hands it to `Value`: a port that is held is marked *In use* (and `SelectedStateMessage` says so) before `ValueChanged`, and a port found free again loses its mark. The port is still selected either way. So an application that opens the port in its `ValueChanged` handler, or when its bound property changes, is never probed against its own open, and never sees its own port *In use*. The pick waits for the probe at most 2 seconds; a probe that fails or takes longer selects the port without a mark, and its late answer is dropped. A later pick, or a value set meanwhile, wins over a pick still being probed.
- A value the application sets is never probed: by binding or code (`Value`), with `SelectedDeviceId`, by auto-select or rebinding on reconnect, through UI Automation, or a value already set when the picker loads. The application may hold that port itself. Opening a port may also reset a board that resets on DTR, as many Arduino boards do, so each pick opens the port once and nothing else does.
- `Value.DeviceId` is the WinRT device ID — pass to `SerialDevice.FromIdAsync` to open the port.
- Use `LabelSerialPortPicker` when you need a label, validation, and mandatory marker.

## Related Controls

- `LabelSerialPortPicker` — labeled wrapper with validation
- `UsbPortPicker` — generic USB device picker
- `UsbCameraPicker` — video-capture device picker

## Sample Application Path

`SamplesWpfHardware → Pickers → SerialPortPicker`