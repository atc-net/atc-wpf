# Atc.Wpf

> A comprehensive set of modern, enterprise-ready WPF libraries for building professional desktop applications with the MVVM design pattern.

`Atc.Wpf` is a four-tier WPF control library: **Atc.Wpf** (core) → **Atc.Wpf.Controls** (atomic controls) → **Atc.Wpf.Forms** (labelled form fields) → **Atc.Wpf.Components** (composite components). Plus dedicated packages for theming, font icons, hardware display controls, hardware/system pickers, network scanning, undo/redo, update checks and an About box (AppVersion, AppVersion.Azure), testing views without a screen (Testing), and the shell for sample applications (Controls.Sample).

## Get started

- 📦 [Install from NuGet](#installation)
- 🚀 [Quick start guide](https://github.com/atc-net/atc-wpf#-quick-start-guide)
- 🎮 Run the sample app: `dotnet run --project sample/Atc.Wpf.Sample`

## Documentation

| Section | What's inside |
|---|---|
| [📐 Layouts](docs/Layouts/@Readme.md) | `GridEx`, `AutoGrid`, `FlexPanel`, `StaggeredPanel`, `UniformSpacingPanel`, `VirtualizingStaggeredPanel` |
| [🧱 MVVM](docs/Mvvm/@Readme.md) | `ViewModelBase`, `RelayCommand`, source generators via `Atc.XamlToolkit` |
| [🪄 Source generators](docs/SourceGenerators/ViewModel.md) | `[ObservableProperty]`, `[RelayCommand]`, `[DependencyProperty]`, `[AttachedProperty]` |
| [🎨 Theming](docs/Theming/@Readme.md) | Light / Dark + accent color palette, `NiceWindow`, themed standard controls |
| [🔤 Font icons](docs/FontIcons/@Readme.md) | FontAwesome 5/7, Material Design, Weather, IcoFont, Bootstrap |
| [📝 Forms](docs/Forms/@Readme.md) | 25+ labelled form field controls with deferred validation |
| [🧩 Components](docs/Components/@Readme.md) | Dialogs, viewers, monitoring, notifications, settings panels, zoom browser |
| [📊 Data display](docs/DataDisplay/@Readme.md) | `Avatar`, `Badge`, `Breadcrumb`, `Card`, `Carousel`, `Chip`, `Divider`, `Popover`, `Segmented`, `Timeline` |
| [🖥️ Displays](docs/Displays/@Readme.md) | Character LCD, OLED, colour TFT, e-paper, graphic LCD, LED matrix and seven-segment displays drawn dot by dot, chip emulators, display mirroring from ESP32 / Raspberry Pi |
| [⌨️ Hotkeys](docs/Hotkeys/@Readme.md) | `IHotkeyService` / `HotkeyService`: local, global and chord hotkeys |
| [🧭 Navigation](docs/Navigation/@Readme.md) | `INavigationService`: view model navigation with history, guards and parameters |
| [🔌 Hardware](docs/Hardware/@Readme.md) | Serial, USB, camera, audio, Bluetooth, drive, display, printer, network-adapter, process and window pickers with live device state |
| [🌐 Network](docs/Network/@Readme.md) | Network scanner, service discovery, ONVIF cameras, diagnostics, TCP/UDP clients, VNC viewer |
| [↩️ Undo/redo](docs/UndoRedo/@Readme.md) | History view and keyboard behavior for `IUndoRedoService` |
| [🔄 App version](src/Atc.Wpf.AppVersion/Readme.md) | Update checks for apps released on GitHub or to Azure Storage, the update notice, Check for updates and About dialogs |
| [🧪 Testing](src/Atc.Wpf.Testing/Readme.md) | Test WPF views without a screen: `StaRunner`, `OffScreenHost`, `BindingTraceCapture`, XAML rules |
| [♿ Accessibility](docs/Accessibility/@Readme.md) | Screen readers, keyboard, high contrast and right-to-left: what works and what doesn't |
| [📚 Control readmes](docs/Controls/index.md) | The readme of every control, service and helper, by library |
| [🎈 Sample app](docs/sample-app.md) | Search / TreeView / TabControl interaction model |

The full **API reference** (auto-generated from XML docs) is in the **API Reference** tab in the top nav.

## Installation

```xml
<ItemGroup>
  <!-- MVVM base classes and source generators: reference these directly,
       the generators do not flow through package dependencies -->
  <PackageReference Include="Atc.XamlToolkit" Version="4.*" />
  <PackageReference Include="Atc.XamlToolkit.Wpf" Version="4.*" />

  <PackageReference Include="Atc.Wpf" Version="5.*" />
  <PackageReference Include="Atc.Wpf.Theming" Version="5.*" />
  <PackageReference Include="Atc.Wpf.Forms" Version="5.*" />
  <PackageReference Include="Atc.Wpf.Components" Version="5.*" />
  <PackageReference Include="Atc.Wpf.FontIcons" Version="5.*" />
</ItemGroup>
```

## Building this site locally

This site is generated with [DocFX](https://dotnet.github.io/docfx/).

```bash
dotnet tool install -g docfx --version 2.81.0
dotnet build Atc.Wpf.slnx -c Release
docfx docfx.json --serve
```

Use the docfx version the docs workflow uses (`.github/workflows/docs.yml`), and build the libraries first: docfx loads each project on its own and needs the referenced assemblies in `bin/`. Then open <http://localhost:8080>.

> **If you see `IOException: ... _site\toc.html ... being used by another process`** — that's a previous `docfx --serve` still holding files. Stop it (close the previous terminal or `Ctrl+C`), delete the `_site/` directory, and re-run.
>
> **If you see `FailedToLoadAnalyzer: Atc.XamlToolkit.SourceGenerators ... ReferencesNewerCompiler`** — the docfx in use is older than the one above: its Roslyn is older than what the source generators target, so generated members (`[ObservableProperty]`, `[DependencyProperty]`, etc.) are missing from the API pages. docfx 2.81.0 with the .NET 11 SDK loads them.

## Contributing

See [CONTRIBUTING.md](https://github.com/atc-net/atc-wpf/blob/main/CONTRIBUTING.md), [CODE_OF_CONDUCT.md](https://github.com/atc-net/atc-wpf/blob/main/CODE_OF_CONDUCT.md), [SECURITY.md](https://github.com/atc-net/atc-wpf/blob/main/SECURITY.md).
