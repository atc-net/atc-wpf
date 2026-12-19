# Atc.Wpf.Hardware

WPF pickers for hardware devices and system resources, with live device-state detection.

## 🔍 Overview

Each picker lists the current devices or resources, keeps the list up to date while it is loaded, and shows the state of every entry: **Available**, **JustConnected**, **InUse** or **Disconnected**. When the selected device disappears, the picker raises `DeviceLost` and can clear or keep the selection; when it comes back, it can re-select it automatically (`DeviceReconnected`). When the device list cannot be read or watched, the picker raises `DeviceError` instead of failing silently.

| Picker | Selects | Change detection |
|--------|---------|------------------|
| `SerialPortPicker` | Serial (COM) ports, optional in-use probe | `DeviceWatcher` |
| `UsbPortPicker` | USB devices, filterable by device class | `DeviceWatcher` |
| `UsbCameraPicker` | Cameras, optional live preview and format selection | `DeviceWatcher` |
| `AudioInputPicker` | Microphones, optional live level meter | `DeviceWatcher` |
| `AudioOutputPicker` | Speakers, optional test tone | `DeviceWatcher` |
| `BluetoothDevicePicker` | Bluetooth devices | `DeviceWatcher` |
| `DrivePicker` | Drives | Polling |
| `DisplayPicker` | Monitors | Polling |
| `PrinterPicker` | Print queues | Polling |
| `NetworkAdapterPicker` | Network adapters | Polling |
| `ProcessPicker` | Running processes | Polling |
| `WindowPicker` | Top-level windows | Polling |

Every picker derives from `DevicePicker<TInfo>` (`Atc.Wpf.Hardware.Pickers`), which declares what they share: `Value`, `SelectedDeviceId`, the behaviour switches, `ItemTemplate`, the state message and the routed events `ValueChanged`, `DeviceLost`, `DeviceReconnected`, `DeviceStateChanged` and `DeviceError`. Pickers of the same device type share those routed events: `AudioInputPicker` and `AudioOutputPicker` are both `DevicePicker<AudioDeviceInfo>`, so a handler an ancestor adds for one also hears the other. Code that looks up `ValueProperty` by reflection on a picker type needs `BindingFlags.FlattenHierarchy`.

Every picker has a `Label*` wrapper (for example `LabelSerialPortPicker`) with label, mandatory marker and validation text for forms. A wrapper is invalid when it is mandatory and empty, or when the selected device is disconnected; a device in use shows "In use" in the validation slot but keeps the field valid. Like the Forms fields, a wrapper bound to a view model shows the view model's `INotifyDataErrorInfo` error in that slot (in place of the "In use" note) and is invalid while it has one.

## 📦 Installation

```xml
<PackageReference Include="Atc.Wpf.Hardware" Version="5.*" />
```

Requires Windows 10 version 2004 (build 19041) or later - the package targets `net10.0-windows10.0.19041.0`.

## 🚀 Quick Start

```xml
<Window xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas">
    <atc:SerialPortPicker
        Value="{Binding SelectedPort, Mode=TwoWay}"
        WatermarkText="Select a COM port" />
</Window>
```

Polling pickers expose their service tuning, for example:

```xml
<atc:ProcessPicker PollingInterval="00:00:05" OnlyWithMainWindow="True" />
```

To share one watcher between several pickers, or to supply a test double, pass the service to the picker's constructor (`new ProcessPicker(IProcessService service)`). A shared service keeps watching until the last picker using it unloads (`StartWatching`/`StopWatching` calls are counted).

`ProcessPicker` and `WindowPicker` show an exited process or a closed window as **Disconnected** for one poll and then drop it, since a process id or window handle never comes back.

## 📖 Documentation

- **[Hardware guide](../../docs/Hardware/@Readme.md)** - shared properties, device-state behaviour and localization
- One `*_Readme.md` per picker in [`Pickers/`](https://github.com/atc-net/atc-wpf/tree/main/src/Atc.Wpf.Hardware/Pickers)

## 🎮 Sample Application

`sample/Atc.Wpf.Sample` → **Wpf.Hardware** in the sample tree.