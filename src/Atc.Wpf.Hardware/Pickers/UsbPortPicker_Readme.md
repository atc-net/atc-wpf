# 🔌 UsbPortPicker

A control for selecting a connected USB device.

## Overview

Enumerates USB devices via the WinRT USB device-interface AQS query and listens for hot-plug events through a WinRT `DeviceWatcher` that its service owns. Maps `InterfaceEnabled=false` to `DeviceState.InUse` so the picker can flag busy devices automatically.

## Namespace

```xml
xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
```

## Usage

```xml
<atc:UsbPortPicker
    Value="{Binding SelectedDevice, Mode=TwoWay}" />

<atc:UsbPortPicker
    ClassFilter="Hid"
    WatermarkText="Select HID device…" />
```

## Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Value` | `UsbDeviceInfo?` | `null` | Selected device (TwoWay) |
| `SelectedDeviceId` | `string?` | `null` | `Value.DeviceId` of the selected device (TwoWay): save it, and set it to select that device again, also before the device is listed (it is selected when it appears) |
| `ClassFilter` | `UsbDeviceClassFilter` | `None` | Optional filter (HID, Audio, Printer, …) |
| `WatermarkText` | `string` | `""` | Empty-state placeholder |
| `ShowRefreshButton` | `bool` | `true` | Show inline ↻ button |
| `AutoRefreshOnDeviceChange` | `bool` | `true` | Subscribe to `DeviceWatcher` |
| `ClearValueOnDisconnect` | `bool` | `false` | Drop `Value` when device unplugs |
| `AutoRebindOnReconnect` | `bool` | `true` | Re-attach on reconnect by `DeviceId` |
| `AutoSelectFirstAvailable` | `bool` | `false` | Auto-select first device on first appear |
| `ItemTemplate` | `DataTemplate?` | default | Override default item visuals |
| `ShowSelectedStateMessage` | `bool` | `true` | Show the selected device's state message under the drop-down |
| `SelectedStateMessage` | `string` | `""` | Read-only: the selected device's state message (for example "In use" or "Disconnected"), or empty |

## Routed Events

| Event | Args | Fires when |
|-------|------|------------|
| `ValueChanged` | `RoutedPropertyChangedEventArgs<UsbDeviceInfo?>` | Selected device changed |
| `DeviceLost` | `RoutedPropertyChangedEventArgs<UsbDeviceInfo?>` | Bound device disconnected |
| `DeviceReconnected` | `RoutedPropertyChangedEventArgs<UsbDeviceInfo?>` | Lost device reappeared |
| `DeviceError` | `DeviceErrorRoutedEventArgs` | Watching for device changes could not start, or the device list could not be read (`Operation` says which; `Exception` has the cause) |

## Notes

- `Value.VendorId` and `Value.ProductId` are 4-character hex strings (e.g. `"046D"`).
- `Value.DeviceId` is the WinRT device ID — usable as a stable identifier for persistence: bind `SelectedDeviceId` to the saved id to select the same device again on the next start.
- `ClassFilter` is currently exposed but applies client-side; AQS-level translation is a v2 enhancement.
- A device is never marked *In use*: Windows has no general way to tell whether another application holds a USB device. For a USB serial adapter, use `SerialPortPicker` with `DetectInUseState`, which probes the port.

## Related Controls

- `LabelUsbPortPicker` — labeled wrapper with validation
- `SerialPortPicker` — serial / COM port picker
- `UsbCameraPicker` — video-capture device picker

## Sample Application Path

`SamplesWpfHardware → Pickers → UsbPortPicker`