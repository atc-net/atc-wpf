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
| `DetectInUseState` | `bool` | `false` | Opt-in `SerialDevice.FromIdAsync` probe |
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
- `DetectInUseState` opens the selected port for a moment (when it is selected, and when the picker loads with a selection) to see whether another application holds it; a port found free again loses its *In use* mark. The probe runs after the selection reaches `Value` and `ValueChanged`, so an application that opens the port as soon as it is selected sees its own port *In use*, and its open can fail while the probe holds the port: leave `DetectInUseState` off in that case. Opening a port may also reset a board that resets on DTR, as many Arduino boards do.
- `Value.DeviceId` is the WinRT device ID — pass to `SerialDevice.FromIdAsync` to open the port.
- Use `LabelSerialPortPicker` when you need a label, validation, and mandatory marker.

## Related Controls

- `LabelSerialPortPicker` — labeled wrapper with validation
- `UsbPortPicker` — generic USB device picker
- `UsbCameraPicker` — video-capture device picker

## Sample Application Path

`SamplesWpfHardware → Pickers → SerialPortPicker`