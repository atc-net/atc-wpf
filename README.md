# ATC.Net WPF

A comprehensive set of modern, enterprise-ready WPF libraries for building professional desktop applications with the MVVM design pattern.
This framework provides a rich collection of reusable controls, theming support, font icons, and MVVM infrastructure to accelerate WPF application development.

📖 **Documentation site:** [atc-net.github.io/atc-wpf](https://atc-net.github.io/atc-wpf/): guides, every control readme and the API reference.

## ✨ Key Features

- 🎨 **Rich Control Library** - 160+ controls including labeled form controls, flyouts, color pickers, selectors, and specialized input controls
- 🏛️ **Four-Tier Architecture** - Clear separation: Base → Controls → Forms → Components
- 🌓 **Light/Dark Theming** - Built-in theme support for all controls with easy customization
- 🎯 **MVVM Ready** - Complete MVVM infrastructure with observable properties and relay commands
- 🔤 **Font Icon Support** - Render SVG and image resources based on fonts
- ✅ **Smart Validation** - Deferred validation pattern for better user experience
- 📐 **Advanced Layouts** - FlexPanel, AutoGrid, StaggeredPanel, Card, Badge and more
- 🌍 **Localization** - Built-in translation and localization support
- 🎭 **Value Converters** - Extensive collection of XAML value converters

## Requirements

- [.NET 10 - Desktop Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- Windows 10 or later (`Atc.Wpf.Hardware` requires Windows 10 version 2004 / build 19041 or later)

## NuGet Packages Provided in this Repository

| Nuget package                                                                                                                                                                                       | Description                                         | Dependencies                                 |
|-----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------|----------------------------------------------|
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.svg?label=Atc.Wpf&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf)                                                 | Core library: MVVM, layouts, value converters       | <ul><li>Atc</li><li>Microsoft.Xaml.Behaviors.Wpf</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.Controls.svg?label=Atc.Wpf.Controls&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.Controls)                      | Atomic controls: base inputs, buttons, colors       | <ul><li>Atc</li><li>Atc.UndoRedo</li><li>Atc.Wpf</li><li>Atc.Wpf.FontIcons</li><li>Atc.Wpf.Theming</li><li>Atc.XamlToolkit</li><li>Atc.XamlToolkit.Wpf</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.AppVersion.svg?label=Atc.Wpf.AppVersion&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.AppVersion) | Version and update UI: background GitHub release checks, update notice, Check for updates dialog with the installer downloaded in the app, About box | <ul><li>Atc</li><li>Atc.Wpf</li><li>Atc.Wpf.Controls</li><li>Atc.Wpf.Theming</li><li>Atc.XamlToolkit</li><li>Atc.XamlToolkit.Wpf</li><li>Markdig</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.AppVersion.Azure.svg?label=Atc.Wpf.AppVersion.Azure&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.AppVersion.Azure) | Azure Storage provider for Atc.Wpf.AppVersion: `latest.json` in a blob container, the installer downloaded from the private container | <ul><li>Atc.Wpf.AppVersion</li><li>Azure.Storage.Blobs</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.Displays.svg?label=Atc.Wpf.Displays&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.Displays)                      | Hardware display controls (character LCD, OLED, TFT, e-paper, LED matrix, seven-segment), chip emulators and display mirroring | <ul><li>Atc</li><li>Atc.Wpf</li><li>Atc.Wpf.Controls</li><li>Atc.Wpf.Theming</li><li>Atc.XamlToolkit</li><li>Atc.XamlToolkit.Wpf</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.Forms.svg?label=Atc.Wpf.Forms&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.Forms)                               | Form field controls: 25+ labeled controls with validation | <ul><li>Atc</li><li>Atc.Wpf.Controls</li><li>Atc.XamlToolkit</li><li>Atc.XamlToolkit.Wpf</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.Components.svg?label=Atc.Wpf.Components&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.Components)                | Composite components: dialogs, viewers, settings    | <ul><li>Atc</li><li>Atc.Wpf</li><li>Atc.Wpf.Controls</li><li>Atc.Wpf.FontIcons</li><li>Atc.Wpf.Forms</li><li>Atc.Wpf.Theming</li><li>Atc.XamlToolkit</li><li>Atc.XamlToolkit.Wpf</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.FontIcons.svg?label=Atc.Wpf.FontIcons&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.FontIcons)                   | Font-based icon rendering                           | <ul><li>Atc.Wpf</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.Theming.svg?label=Atc.Wpf.Theming&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.Theming)                         | Light & Dark mode theming infrastructure, dialog header and footer | <ul><li>Atc</li><li>Atc.Wpf</li><li>Atc.XamlToolkit</li><li>Atc.XamlToolkit.Wpf</li><li>ControlzEx</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.Network.svg?label=Atc.Wpf.Network&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.Network)                         | Network scanning and discovery controls             | <ul><li>Atc</li><li>Atc.Network</li><li>Atc.Wpf</li><li>Atc.Wpf.Components</li><li>Atc.Wpf.Controls</li><li>Atc.Wpf.Forms</li><li>Atc.XamlToolkit</li><li>Atc.XamlToolkit.Wpf</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.Hardware.svg?label=Atc.Wpf.Hardware&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.Hardware)                      | Hardware, system and inspection pickers (serial, USB, camera, audio, Bluetooth, drives, displays, printers, network adapters, processes, windows) | <ul><li>Atc</li><li>Atc.Wpf</li><li>Atc.Wpf.Components</li><li>Atc.Wpf.Controls</li><li>Atc.Wpf.Forms</li><li>Atc.XamlToolkit</li><li>Atc.XamlToolkit.Wpf</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.UndoRedo.svg?label=Atc.Wpf.UndoRedo&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.UndoRedo)                      | Undo/redo history view and keyboard behavior        | <ul><li>Atc</li><li>Atc.UndoRedo</li><li>Atc.Wpf</li><li>Atc.Wpf.Controls</li><li>Atc.Wpf.FontIcons</li><li>Atc.Wpf.Theming</li><li>Atc.XamlToolkit</li><li>Atc.XamlToolkit.Wpf</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.Testing.svg?label=Atc.Wpf.Testing&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.Testing) | Test WPF views without a screen: STA runner, themed off-screen host (settle, find parts, UI Automation ids, pictures), binding error capture, key presses, leak probe; XAML rule checks (literal texts, missing translation keys, nested group boxes, oversized dialogs); any test framework | <ul><li>Atc.Wpf</li><li>Atc.Wpf.Theming</li></ul> |
| [![NuGet Version](https://img.shields.io/nuget/v/Atc.Wpf.Controls.Sample.svg?label=Atc.Wpf.Controls.Sample&logo=nuget&style=for-the-badge)](https://www.nuget.org/packages/Atc.Wpf.Controls.Sample) | Controls for building sample apps (not for production UI) | <ul><li>Atc</li><li>Atc.Wpf</li><li>Atc.Wpf.Controls</li><li>Atc.Wpf.Theming</li><li>Atc.XamlToolkit</li><li>Atc.XamlToolkit.Wpf</li><li>Markdig</li></ul> |

## 🔎 Demonstration Application

The demonstration application, `Atc.Wpf.Sample`, functions as a control explorer.
It provides quick visualization of a given control, along with options for
copying and pasting the XAML markup and/or the C# code for how to use it.

## 🎈 Playground and Viewer for a Given Control or Functionality

The following example is taken from the ReplayCommandAsync which illustrates its usage:

- The `Sample` tab shows how to use the control or feature.
- The `XAML` tab displays the corresponding XAML markup.
- The `CodeBehind` tab reveals the underlying code-behind.
- The `ViewModel` tab displays the associated ViewModel, if used.
- The `Readme` tab displays the associated [control]_Readme.md, if exist.

|                                                                         |                                                                       |
|-------------------------------------------------------------------------|-----------------------------------------------------------------------|
| Sample ![Img](docs/images/lm-wpf-replaycommandasync-sample.png)         | XAML ![Img](docs/images/lm-wpf-replaycommandasync-xaml.png)           |
| CodeBehind ![Img](docs/images/lm-wpf-replaycommandasync-codebehind.png) | ViewModel ![Img](docs/images/lm-wpf-replaycommandasync-viewmodel.png) |

### 🔦 Initial glimpse at the demonstration application

| Light-Mode                                                                   | Dark-Mode                                                                    |
|------------------------------------------------------------------------------|------------------------------------------------------------------------------|
| Wpf - AutoGrid ![Img](docs/images/lm-wpf-autogrid.png)                       | Wpf - AutoGrid ![Img](docs/images/dm-wpf-autogrid.png)                       |
| Wpf.Controls - Label MIX ![Img](docs/images/lm-wpf-controls-label-mix.png)   | Wpf.Controls - Label MIX ![Img](docs/images/dm-wpf-controls-label-mix.png)   |
| Wpf.Theming - ImageButton ![Img](docs/images/lm-wpf-theming-imagebutton.png) | Wpf.Theming - ImageButton ![Img](docs/images/dm-wpf-theming-imagebutton.png) |
| Wpf.FontIcons - Viewer ![Img](docs/images/lm-wpf-fonicons-viewer.png)        | Wpf.FontIcons - Viewer ![Img](docs/images/dm-wpf-fonicons-viewer.png)        |

# 🚀 Quick Start Guide

## Installation

Add the NuGet packages to your `.csproj` file:

```xml
<ItemGroup>
  <!-- MVVM base classes and source generators: reference these directly,
       the generators do not flow through package dependencies -->
  <PackageReference Include="Atc.XamlToolkit" Version="5.*" />
  <PackageReference Include="Atc.XamlToolkit.Wpf" Version="5.*" />

  <!-- Core packages -->
  <PackageReference Include="Atc.Wpf" Version="5.*" />
  <PackageReference Include="Atc.Wpf.Theming" Version="5.*" />

  <!-- For form controls (LabelTextBox, LabelComboBox, etc.) -->
  <PackageReference Include="Atc.Wpf.Forms" Version="5.*" />

  <!-- For composite components (dialogs, viewers) -->
  <PackageReference Include="Atc.Wpf.Components" Version="5.*" />

  <!-- Optional: Font icons -->
  <PackageReference Include="Atc.Wpf.FontIcons" Version="5.*" />

  <!-- Optional: update checks, update notice and About box for apps released on GitHub -->
  <PackageReference Include="Atc.Wpf.AppVersion" Version="5.*" />

  <!-- Optional: the same for apps released to an Azure Storage blob container -->
  <PackageReference Include="Atc.Wpf.AppVersion.Azure" Version="5.*" />

  <!-- Optional: hardware display controls and display mirroring (LCD, OLED, TFT, e-paper, ...) -->
  <PackageReference Include="Atc.Wpf.Displays" Version="5.*" />

  <!-- Optional: hardware / system pickers (serial, USB, camera, audio, drives, displays, ...) -->
  <PackageReference Include="Atc.Wpf.Hardware" Version="5.*" />

  <!-- Optional: network scanning controls -->
  <PackageReference Include="Atc.Wpf.Network" Version="5.*" />

  <!-- Optional: undo/redo history view -->
  <PackageReference Include="Atc.Wpf.UndoRedo" Version="5.*" />
</ItemGroup>

<!-- In a test project: test WPF views without a screen -->
<ItemGroup>
  <PackageReference Include="Atc.Wpf.Testing" Version="5.*" />
</ItemGroup>
```

## Configuration

### 1. Update App.xaml

Add the required resource dictionaries to enable theming and control styles:

```xml
<Application
    x:Class="YourApp.App"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas">
    <Application.Resources>
        <ResourceDictionary>
            <ResourceDictionary.MergedDictionaries>

                <!-- Base theming styles for Light/Dark mode -->
                <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml" />

                <!-- Control library styles -->
                <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Controls;component/Styles/Controls.xaml" />

                <!-- Component styles (dialogs, notifications, viewers) -->
                <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Components;component/Styles/Controls.xaml" />

            </ResourceDictionary.MergedDictionaries>
        </ResourceDictionary>
    </Application.Resources>
</Application>
```

Both the Theming `Default.xaml` and the Controls `Controls.xaml` dictionaries are required: the Atc controls get their templates from `Controls.xaml`, and those templates use the theme brushes from `Default.xaml`. Without `Controls.xaml` the Atc controls render nothing; each such control writes one warning to `System.Diagnostics.Trace` (visible in the debugger output) naming the dictionary to merge. Add the Components dictionary when you use dialogs, notifications or viewers.

#### XAML namespaces

| Prefix | Namespace | Contains |
|--------|-----------|----------|
| `atc` | `https://github.com/atc-net/atc-wpf/tree/main/schemas` | Controls, form fields, components, layouts and theming (one URI for all packages) |
| `atcValueConverters` | `https://github.com/atc-net/atc-wpf/tree/main/schemas/value-converters` | Value converters |
| `atcTranslation` | `https://github.com/atc-net/atc-wpf/tree/main/schemas/translations` | `Resx` markup extension and translation helpers |
| any | `clr-namespace:Atc.Wpf.Network.Scanner;assembly=Atc.Wpf.Network` (and the other `Atc.Wpf.Network.*` namespaces) | Network controls, which have no XAML namespace mapping |

### 2. Use Controls in XAML

Now you can use all controls with full theming support:

```xml
<Window
    xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
    ...>

    <!-- Labeled controls with validation -->
    <atc:LabelTextBox
        LabelText="User Name"
        Text="{Binding UserName}"
        IsMandatory="True" />

    <!-- Network endpoint input -->
    <atc:LabelEndpointBox
        LabelText="API Endpoint"
        NetworkProtocol="Https"
        Value="{Binding EndpointUri}" />

    <!-- Standard WPF controls automatically themed -->
    <Button Content="Save" Command="{Binding SaveCommand}" />
    <TextBox Text="{Binding Notes}" />
</Window>
```

All standard WPF controls (Button, TextBox, ComboBox, etc.) are automatically styled with Light/Dark theme support.

## 🎯 Four-Tier Architecture

Understanding the package hierarchy and when to use each:

| Tier | Package | Purpose | Example Controls |
|------|---------|---------|------------------|
| **1. Base** | `Atc.Wpf` | MVVM helpers, GridEx, converters - no UI controls | GridEx, CultureManager, DragDropAttach |
| **2. Controls** | `Atc.Wpf.Controls` | Atomic/primitive controls | IntegerBox, ToggleSwitch, Carousel, CountrySelector |
| **3. Forms** | `Atc.Wpf.Forms` | Labeled form fields with validation | LabelTextBox, LabelComboBox, LabelDatePicker |
| **4. Components** | `Atc.Wpf.Components` | Composite high-level components | InfoDialogBox, Flyout, DualListSelector, JsonViewer |

**Quick Guidelines:**

- Use **Form Controls** (`Atc.Wpf.Forms`) for standard forms - they include labels, validation, and mandatory indicators
- Use **Base Controls** (`Atc.Wpf.Controls`) when you need custom layouts or are building composite controls
- Use **Components** (`Atc.Wpf.Components`) for dialogs, viewers, and settings panels

### Package dependency graph

```mermaid
graph TD
    Atc[Atc<br/><sub>upstream NuGet</sub>]
    XamlToolkit[Atc.XamlToolkit<br/><sub>MVVM + source generators</sub>]

    AtcWpf[Atc.Wpf<br/><b>Core</b>]
    Theming[Atc.Wpf.Theming]
    FontIcons[Atc.Wpf.FontIcons]
    Controls[Atc.Wpf.Controls]
    Forms[Atc.Wpf.Forms]
    Components[Atc.Wpf.Components]

    AppVersion[Atc.Wpf.AppVersion]
    AppVersionAzure[Atc.Wpf.AppVersion.Azure]
    Displays[Atc.Wpf.Displays]
    Network[Atc.Wpf.Network]
    Hardware[Atc.Wpf.Hardware]
    UndoRedo[Atc.Wpf.UndoRedo]
    Testing[Atc.Wpf.Testing]

    Atc --> AtcWpf
    XamlToolkit --> AtcWpf

    AtcWpf --> Theming
    AtcWpf --> FontIcons
    AtcWpf --> Controls
    Theming --> Controls
    FontIcons --> Controls

    Controls --> Forms
    Theming --> Forms

    Forms --> Components
    FontIcons --> Components

    Controls --> AppVersion
    Theming --> AppVersion
    AppVersion --> AppVersionAzure

    Controls --> Displays
    Theming --> Displays

    Controls --> Network
    Forms --> Network

    Controls --> Hardware
    Forms --> Hardware
    Components --> Hardware

    Controls --> UndoRedo
    Theming --> UndoRedo
    FontIcons --> UndoRedo

    Theming --> Testing

    classDef core fill:#1e88e5,stroke:#0d47a1,color:#fff
    classDef tier fill:#43a047,stroke:#1b5e20,color:#fff
    classDef side fill:#fb8c00,stroke:#e65100,color:#fff
    classDef ext fill:#757575,stroke:#212121,color:#fff
    class AtcWpf core
    class Controls,Forms,Components tier
    class Theming,FontIcons,AppVersion,AppVersionAzure,Displays,Network,Hardware,UndoRedo,Testing side
    class Atc,XamlToolkit ext
```

The four-tier core (blue → green) is the spine; theming/font-icons/network/hardware/undo-redo (orange) plug into it. Upstream NuGet dependencies (gray) are shown for context.

## 📋 Control Catalog at a Glance

A quick reference of all controls organized by category:

| Category | Controls | Package |
|----------|----------|---------|
| **Layout Panels** | GridEx (sizes as text, with `Min`, `Max` and `SharedSizeGroup` options), AutoGrid, FlexPanel, StaggeredPanel, UniformSpacingPanel, ResponsivePanel, DockPanelPro | Atc.Wpf / Atc.Wpf.Controls |
| **Data Display** | Alert, Card, Badge, Chip, ChipGroup, Avatar, AvatarGroup, Divider, EmptyState, Carousel, Breadcrumb, Stepper, Segmented (single or multiple), Sparkline, Timeline, TimeLane / TimeLaneView (time lanes with a ruler and a playhead), Popover | Atc.Wpf.Controls |
| **App Version** | ApplicationUpdateService, ApplicationUpdateNotice, ApplicationUpdateDialogBox, AboutDialogBox, AboutView | Atc.Wpf.AppVersion |
| **Displays** | CharacterDisplay, OledDisplay, GrayscaleOledDisplay, ColorGraphicDisplay, EPaperDisplay, GraphicLcdDisplay, LedMatrixDisplay, SevenSegmentDisplay, chip emulators and decoders, DisplayMirrorReceiver | Atc.Wpf.Displays |
| **Flyouts** | Flyout, FlyoutHost, FlyoutService | Atc.Wpf.Components |
| **Input Controls** | NumericBox, IntegerBox, DecimalBox, CurrencyBox, ToggleSwitch, RangeSlider, Rating, FilePicker, DirectoryPicker (both with recent paths) | Atc.Wpf.Controls |
| **Color Controls** | HueSlider, SaturationBrightnessPicker, TransparencySlider, WellKnownColorPicker | Atc.Wpf.Controls |
| **Buttons** | ImageButton, SplitButton, AuthenticationButton, ConnectivityButton | Atc.Wpf.Controls |
| **Icons** | ActionIcons, NavigationIcons and 33 more categories (over 1,400 icons), CountryFlags / FlagImage | Atc.Wpf.Controls |
| **Progress** | BusyOverlay, LoadingIndicator, Overlay, Skeleton | Atc.Wpf.Controls |
| **Clocks** | AnalogClock, DigitalClock, SevenSegment | Atc.Wpf.Controls |
| **Drag & Drop** | DragDropAttach | Atc.Wpf |
| **Selectors** | CountrySelector, LanguageSelector (also the app's own languages), FontFamilySelector | Atc.Wpf.Controls |
| **DataGrid** | DataGridFilter (Excel-style column filters, search by a phrase or every word, column chooser and layout persistence for the stock DataGrid), DataGridBehaviors (Enter and a double-click run a command for the row) | Atc.Wpf.Controls |
| **Designer** | DesignerCanvas, DesignerItem (select, move, resize and turn items, groups, a rubber band, in a ZoomBox; items from an ItemsSource) | Atc.Wpf.Controls |
| **Multi-Select** | CheckListBox, MultiSelectComboBox, TokenBox, CheckTreeView, TreeSelectComboBox, CascaderComboBox, MultiColumnComboBox, CardSelector (see [Which control when](#-which-multi-select-control-when)) | Atc.Wpf.Controls |
| **Selectors** | DualListSelector (check boxes, one-way mode, locked items, limit, grouping, virtualization) | Atc.Wpf.Components |
| **Toolbox** | Toolbox, ToolboxViewModel, ToolboxDragSession (icon tabs, categories, one filter, groups; drag onto a DesignerCanvas) | Atc.Wpf.Components |
| **Layers** | LayersPanel, LayersPanelViewModel (show/hide, lock, rename and elevation on the row, the owner's switches, drag or Alt+Up/Down to reorder) | Atc.Wpf.Components |
| **Labeled Form Controls** | LabelTextBox, LabelIntegerBox, LabelComboBox, LabelDatePicker, LabelColorPicker, + 20 more | Atc.Wpf.Forms |
| **Labeled Multi-Select** | LabelCheckListBox, LabelMultiSelectComboBox, LabelChipGroup, LabelTokenBox, LabelTreeSelectComboBox, LabelCascaderComboBox, LabelMultiColumnComboBox | Atc.Wpf.Forms |
| **Dialogs** | InfoDialogBox, QuestionDialogBox, InputDialogBox, InputFormDialogBox, ColorPickerDialogBox, FontPickerDialogBox, ExceptionDialog (unhandled exceptions, copyable report), UnhandledExceptions.Install, ExceptionReport, DialogService, IDialogBoxService with ConfirmAction, InWindowDialogService (the same dialogs as modal flyouts inside the window), KeyboardShortcutsSheet | Atc.Wpf / Atc.Wpf.Forms / Components |
| **Viewers** | JsonViewer, TerminalViewer | Atc.Wpf.Components |
| **Notifications** | ToastNotification, ToastNotificationManager, IToastNotificationService, ToastNotificationHistoryView (history and burst limit) | Atc.Wpf.Components |
| **Printing** | IPrintService, PrintService, PrintPreviewWindow | Atc.Wpf / Atc.Wpf.Components |
| **Undo/Redo** | IUndoRedoService, UndoRedoService (from the Atc.UndoRedo NuGet), UndoRedoHistoryView | Atc.Wpf.UndoRedo |
| **Animation** | AnimationExtensions, AnimateAttach, AnimationParameters | Atc.Wpf |
| **Clipboard** | IClipboardService, ClipboardService | Atc.Wpf |
| **Hotkeys** | IHotkeyService, HotkeyService | Atc.Wpf |
| **Navigation** | INavigationService, INavigationGuard | Atc.Wpf |
| **Screen Capture** | ICaptureService, CaptureService | Atc.Wpf.Components |
| **Busy Indicator** | IBusyIndicatorService, BusyIndicatorService | Atc.Wpf.Components |
| **Start-up** | SplashWindow, SplashView, SplashProgress | Atc.Wpf / Atc.Wpf.Components |
| **Diagnostics** | UiResponsivenessWatch (a hanging UI thread), BindingErrorTrace (binding errors to a file), ApplicationRestart | Atc.Wpf |
| **Helpers** | IdleAutoHide (overlays that hide when the user is idle), RecentItemsStore (recent paths), DurationFormatter, CultureManager (the app's language and format culture everywhere) | Atc.Wpf |
| **Theming** | NiceWindow (full screen, closed by its view model, placement in a JSON file), ThemeSelector, AccentColorSelector, TransitioningContentControl | Atc.Wpf.Theming |
| **Font Icons** | FontAwesome 5 (3 variants), FontAwesome 7 (3 variants), Bootstrap, MaterialDesign, Weather, IcoFont | Atc.Wpf.FontIcons |
| **Network** | NetworkScannerView, ServiceDiscoveryView, OnvifCameraView, TracerouteView, WakeOnLanView / WakeOnLanButton, NtpTimeView, TcpClientView / UdpClientView, VncViewerView | Atc.Wpf.Network |
| **Hardware** | SerialPortPicker, UsbPortPicker, UsbCameraPicker, AudioInputPicker, AudioOutputPicker, BluetoothDevicePicker, DrivePicker, DisplayPicker, PrinterPicker, NetworkAdapterPicker, ProcessPicker, WindowPicker (+ Label* wrappers) | Atc.Wpf.Hardware |

## 💝 MVVM Made Easy

For MVVM infrastructure, add the [Atc.XamlToolkit](https://github.com/atc-net/atc-xaml-toolkit) package to your project. This provides powerful source generators and base classes for clean MVVM architecture.

> **Note:** As of version 4.x, `Atc.Wpf` no longer directly depends on `Atc.XamlToolkit` to optimize build performance. Add `Atc.XamlToolkit` directly to your project to use source generators and MVVM base classes.

### Key MVVM Features (from Atc.XamlToolkit)

- **Observable Properties** - Automatic `INotifyPropertyChanged` implementation via `[ObservableProperty]` attribute
- **Relay Commands** - Simple command implementation with `CanExecute` support via `[RelayCommand]` attribute
- **Async Commands** - Built-in support for async/await patterns
- **Source Generators** - Automatic code generation for ViewModels, DependencyProperties, and AttachedProperties

### MVVM Components

| Component | Source | Description |
|-----------|--------|-------------|
| `ViewModelBase` | Atc.XamlToolkit.Mvvm | Base class for ViewModels |
| `ObservableObject` | Atc.XamlToolkit.Mvvm | Base class implementing `INotifyPropertyChanged` |
| `RelayCommand<T>` | Atc.XamlToolkit.Command | Command with `CanExecute` support |
| `RelayCommandAsync<T>` | Atc.XamlToolkit.Command | Async command with `CanExecute` support |
| `[ObservableProperty]` | Atc.XamlToolkit | Source generator for properties |
| `[RelayCommand]` | Atc.XamlToolkit | Source generator for commands |
| `[DependencyProperty]` | Atc.XamlToolkit.Wpf | Source generator for WPF dependency properties |
| `[AttachedProperty]` | Atc.XamlToolkit.Wpf | Source generator for WPF attached properties |

### Learn More

- [MVVM Framework Documentation](docs/Mvvm/@Readme.md)
- [Source Generators Documentation](docs/SourceGenerators/ViewModel.md)
- [Atc.XamlToolkit GitHub Repository](https://github.com/atc-net/atc-xaml-toolkit)

### Quick MVVM Example

```csharp
public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string userName = string.Empty;

    [ObservableProperty]
    private bool isEnabled = true;

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        await SaveUserDataAsync(UserName);
    }

    private bool CanSave() => !string.IsNullOrEmpty(UserName);
}
```

---

# 📚 Comprehensive Documentation

> **Note:** While this README provides an overview, the best way to explore all controls and components is to run the **`Atc.Wpf.Sample`** application,
> which includes interactive examples with XAML and code-behind for every control!

## 💟 Atc.Wpf - Core WPF Library

The foundation library providing essential WPF controls, layouts, and utilities.

### Layout Controls

Modern layout panels and containers for advanced UI composition. See the **[complete Layout Controls documentation](docs/Layouts/@Readme.md)** for detailed usage.

| Control | Description | Key Features | Documentation |
|---------|-------------|--------------|---------------|
| **GridEx** | Enhanced Grid | String-based row/column definitions | [Readme](src/Atc.Wpf/Controls/Layouts/GridEx_Readme.md) |
| **AutoGrid** | Auto-indexed Grid | Automatic child positioning | [Readme](src/Atc.Wpf.Controls/Layouts/AutoGrid_Readme.md) |
| **FlexPanel** | CSS Flexbox panel | Grow/shrink, justify, align | [Readme](src/Atc.Wpf.Controls/Layouts/FlexPanel_Readme.md) |
| **StaggeredPanel** | Masonry layout | Pinterest-style waterfall | [Readme](src/Atc.Wpf.Controls/Layouts/StaggeredPanel_Readme.md) |
| **UniformSpacingPanel** | Uniform spacing | Consistent gaps + wrapping | [Readme](src/Atc.Wpf.Controls/Layouts/UniformSpacingPanel_Readme.md) |
| **ResponsivePanel** | Responsive layout | Breakpoint-based responsive design | [Readme](src/Atc.Wpf.Controls/Layouts/ResponsivePanel_Readme.md) |
| **DockPanelPro** | IDE-style docking | Resizable regions, tabbed and floating panes | [Readme](src/Atc.Wpf.Controls/Layouts/DockPanelPro_Readme.md) |

### Data Display Controls

| Control | Description | Key Features | Documentation |
|---------|-------------|--------------|---------------|
| **Alert** | Inline message | Severity levels, variants, dismissible | [Readme](src/Atc.Wpf.Controls/DataDisplay/Alert_Readme.md) |
| **Card** | Content container | Elevation, header/footer, expand | [Readme](src/Atc.Wpf.Controls/DataDisplay/Card_Readme.md) |
| **Badge** | Status indicator | Notification counts, dots | [Readme](src/Atc.Wpf.Controls/DataDisplay/Badge_Readme.md) |
| **Chip** | Tag/filter control | Selectable, removable | [Readme](src/Atc.Wpf.Controls/DataDisplay/Chip_Readme.md) |
| **Avatar** | User profile picture | Initials fallback, status indicator | [Readme](src/Atc.Wpf.Controls/DataDisplay/Avatar_Readme.md) |
| **Divider** | Visual separator | Horizontal/vertical | [Readme](src/Atc.Wpf.Controls/DataDisplay/Divider_Readme.md) |
| **EmptyState** | Empty list or grid | Nothing yet or nothing matches, icon, button | [Readme](src/Atc.Wpf.Controls/DataDisplay/EmptyState_Readme.md) |
| **Carousel** | Image carousel | Navigation, auto-play, swipe | [Readme](src/Atc.Wpf.Controls/DataDisplay/Carousel_Readme.md) |
| **Breadcrumb** | Navigation path | Overflow, custom separators | [Readme](src/Atc.Wpf.Controls/DataDisplay/Breadcrumb_Readme.md) |
| **Popover** | Positioned popup | Placement modes, triggers, light dismiss | [Readme](src/Atc.Wpf.Controls/DataDisplay/Popover_Readme.md) |
| **Stepper** | Step-by-step progress | Cancelable transitions | [Readme](src/Atc.Wpf.Controls/DataDisplay/Stepper_Readme.md) |
| **Segmented** | Segment selector | Single, single-or-none or multiple selection (weekdays, B/I/U), vertical or separate pills | [Readme](src/Atc.Wpf.Controls/DataDisplay/Segmented_Readme.md) |
| **Sparkline** | Small bar chart | A list cell or a card, gaps, highlight above a threshold, square-root scale | [Readme](src/Atc.Wpf.Controls/DataDisplay/Sparkline_Readme.md) |
| **Timeline** | Timeline display | Vertical/horizontal, alternate mode, items from an ItemsSource | [Readme](src/Atc.Wpf.Controls/DataDisplay/Timeline_Readme.md) |
| **TimeLaneView** | Lanes of time over one scale | A lane per camera or machine: ranges, values, bands, markers; one ruler, playhead and now line; zoom, pan, keys, virtualization | [Readme](src/Atc.Wpf.Controls/DataDisplay/TimeLanes/TimeLaneView_Readme.md) |
| **TimeLane** | One lane of time | A recording's activity strip with hover content and a menu per point | [Readme](src/Atc.Wpf.Controls/DataDisplay/TimeLanes/TimeLane_Readme.md) |
| **TimeRuler** | Time labels of a viewport | Clock or elapsed time, whole local units, the app's language | [Readme](src/Atc.Wpf.Controls/DataDisplay/TimeLanes/TimeRuler_Readme.md) |

### App Version (Atc.Wpf.AppVersion)

| Control | Description | Key Features | Documentation |
|---------|-------------|--------------|---------------|
| **ApplicationUpdateService** | Background update check | GitHub releases, startup delay and interval, offline-safe, installer asset pattern, download in the app (progress, checksum, installed on exit), test hooks | [Readme](src/Atc.Wpf.AppVersion/ApplicationUpdateService_Readme.md) |
| **ApplicationUpdateNotice** | "Update available" item | Status bar, toolbar or banner, pulse, opens the update dialog | [Readme](src/Atc.Wpf.AppVersion/Controls/ApplicationUpdateNotice_Readme.md) |
| **ApplicationUpdateDialogBox** | Check for updates dialog | Versions, release notes from markdown, download installer (in the app with progress and Cancel, then Install now) or open release page | [Readme](src/Atc.Wpf.AppVersion/Readme.md) |
| **AzureStorageApplicationUpdateProvider** | Releases in an Azure Storage container | `latest.json` per product folder, private container, Entra ID / SAS / connection string, `UseAzureStorage` | [Readme](src/Atc.Wpf.AppVersion.Azure/Readme.md) |
| **AboutDialogBox** / **AboutView** | About box | Name, version, description, copyright, links, backstage-hostable view | [Readme](src/Atc.Wpf.AppVersion/Dialogs/AboutDialogBox_Readme.md) |

### Display Controls (Atc.Wpf.Displays)

| Control | Description | Key Features | Documentation |
|---------|-------------|--------------|---------------|
| **CharacterDisplay** | Character LCD/VFD module | 1-40 x 1-4 HD44780 dot matrix, A00/A02 ROMs, custom glyphs, cursor, HD44780 emulator and PCF8574 I2C decoder for mirroring ESP32/Raspberry Pi displays | [Readme](src/Atc.Wpf.Displays/CharacterDisplay_Readme.md) |
| **OledDisplay** | Monochrome OLED module | SSD1306, SSD1309, SH1106 up to 132 x 64, SH1107 up to 128 x 128, colour zones, chip emulators and I2C decoder | [Readme](src/Atc.Wpf.Displays/OledDisplay_Readme.md) |
| **GrayscaleOledDisplay** | Greyscale OLED module | 16 levels, SSD1322 256 x 64, SSD1327 128 x 128 and 96 x 96, whole frames or parts of them, chip emulators | [Readme](src/Atc.Wpf.Displays/GrayscaleOledDisplay_Readme.md) |
| **ColorGraphicDisplay** | Colour TFT/OLED module | ST7735, ST7789, ILI9341, GC9A01, ST7796S, ILI9488, SSD1331, SSD1351, RGB565 frames and chip emulators | [Readme](src/Atc.Wpf.Displays/ColorGraphicDisplay_Readme.md) |
| **EPaperDisplay** | E-paper module | SSD1680 black/white or black/white/red, refresh flash, emulator | [Readme](src/Atc.Wpf.Displays/EPaperDisplay_Readme.md) |
| **GraphicLcdDisplay** | Graphic LCD module | ST7920 128 x 64, text and graphic layers, serial decoder | [Readme](src/Atc.Wpf.Displays/GraphicLcdDisplay_Readme.md) |
| **LedMatrixDisplay** | LED matrix chain | 1-8 MAX7219 8 x 8 modules, module wirings, emulator | [Readme](src/Atc.Wpf.Displays/LedMatrixDisplay_Readme.md) |
| **SevenSegmentDisplay** | Seven-segment module | MAX7219, 1-8 digits, Code B or raw segments | [Readme](src/Atc.Wpf.Displays/SevenSegmentDisplay_Readme.md) |
| **DisplayMirrorReceiver** | Display mirroring | Protocol v1 over serial, TCP, UDP or MQTT from ESP32 / Raspberry Pi | [Readme](src/Atc.Wpf.Displays/DisplayMirror_Readme.md) |

### Media Controls

- **[SvgImage](src/Atc.Wpf/Controls/Media/SvgImage_Readme.md)** - SVG image rendering control

### Helpers & Utilities

- **[PanelHelper](src/Atc.Wpf/Helpers/PanelHelper_Readme.md)** - Helper methods for panel layout calculations

### Services

| Service | Description | Documentation |
|---------|-------------|---------------|
| **IClipboardService** | MVVM-friendly clipboard operations with history | [Readme](src/Atc.Wpf/Clipboard/ClipboardService_Readme.md) |
| **IUndoRedoService** | Undo/redo with command grouping and history limits (external `Atc.UndoRedo` package) | [Repo](https://github.com/atc-net/atc-undoredo) |
| **IHotkeyService** | Global and local keyboard shortcut management | - |
| **INavigationService** | View navigation with guards and history | - |
| **IPrintService** | Print and print-preview service interface | [Readme](src/Atc.Wpf.Components/Printing/PrintService_Readme.md) |

### Animation Library

Reusable animation utilities for fade, slide, and scale effects — both async code-behind and XAML-only attached properties.

| Component | Description | Documentation |
|-----------|-------------|---------------|
| **AnimationExtensions** | Async extension methods (FadeIn/Out, SlideIn/Out, ScaleIn/Out) | [Readme](src/Atc.Wpf/Animation/@Readme.md) |
| **AnimateAttach** | XAML attached properties for declarative animations | [Readme](src/Atc.Wpf/Animation/@Readme.md#animateattach-properties) |
| **AnimationParameters** | Configuration with presets (Fast, Default, Slow) | [Readme](src/Atc.Wpf/Animation/@Readme.md#animationparameters-properties) |

### Drag & Drop Framework

| Component | Description | Documentation |
|-----------|-------------|---------------|
| **DragDropAttach** | XAML attached properties for declarative drag-and-drop | [Readme](src/Atc.Wpf/DragDrop/DragDropAttach_Readme.md) |

Infrastructure framework providing reusable drag-and-drop behavior via attached properties, interfaces (`IDragHandler`, `IDropHandler`), and adorners.

### Additional Features

- **[ShaderEffects](src/Atc.Wpf/Media/ShaderEffects/@Readme.md)** - HLSL-based visual effects
  - [HLSL Shader Compiler Guide](src/Atc.Wpf/Media/ShaderEffects/Shaders/@Readme.md)
- **[Translation & Localization](src/Atc.Wpf/Translation/@Readme.md)** - Multi-language support
- **[ValueConverters](src/Atc.Wpf/ValueConverters/@Readme.md)** - Collection of XAML value converters, each with a shared `Instance` to use with `x:Static`

## 💟 Atc.Wpf.Controls - Atomic Control Library

A collection of primitive/atomic WPF controls - single-purpose building blocks.

### ⭐ Input Controls

Unlabeled input controls that provide core functionality:

| Category | Controls |
|----------|----------|
| **Number Input** | NumericBox, IntegerBox, DecimalBox, CurrencyBox, IntegerXyBox, DecimalXyBox, PixelSizeBox, DecimalSizeBox |
| **Toggle & Slider** | ToggleSwitch, RangeSlider, [Rating](src/Atc.Wpf.Controls/Inputs/Readme.md) |
| **Pickers** | [DirectoryPicker, FilePicker](src/Atc.Wpf.Controls/Pickers/Readme.md) |
| **Text Input** | RichTextBoxEx |

### Button Controls

| Control | Description | Documentation |
|---------|-------------|---------------|
| **ImageButton** | Button with bitmap/SVG image | [Readme](src/Atc.Wpf.Controls/Buttons/ImageButton_Readme.md) |
| **ImageToggledButton** | Two-state toggle button | [Readme](src/Atc.Wpf.Controls/Buttons/ImageToggledButton_Readme.md) |
| **SplitButton** | Primary action + dropdown menu | [Readme](src/Atc.Wpf.Controls/Buttons/SplitButton_Readme.md) |
| **AuthenticationButton** | Login/logout toggle | [Readme](src/Atc.Wpf.Controls/Buttons/AuthenticationButton_Readme.md) |
| **ConnectivityButton** | Connect/disconnect toggle | [Readme](src/Atc.Wpf.Controls/Buttons/ConnectivityButton_Readme.md) |

### Clock Controls

| Control | Description | Documentation |
|---------|-------------|---------------|
| **AnalogClock** | Themed analog clock face that follows the current time (or a bound time) | [Readme](src/Atc.Wpf.Controls/Clocks/AnalogClock_Readme.md) |
| **DigitalClock** | Seven-segment `HH:MM:SS` clock with blinking colons and glow | [Readme](src/Atc.Wpf.Controls/Clocks/DigitalClock_Readme.md) |
| **SevenSegment** | Single seven-segment digit with colon, dot and animated change | [Readme](src/Atc.Wpf.Controls/Clocks/SevenSegment_Readme.md) |

### Color Controls

| Control | Description | Documentation |
|---------|-------------|---------------|
| **WellKnownColorPicker** | Named color palette picker | [Readme](src/Atc.Wpf.Controls/ColorEditing/WellKnownColorPicker_Readme.md) |
| **HueSlider** | Hue selection slider | [Readme](src/Atc.Wpf.Controls/ColorEditing/HueSlider_Readme.md) |
| **SaturationBrightnessPicker** | 2D saturation/brightness picker | [Readme](src/Atc.Wpf.Controls/ColorEditing/SaturationBrightnessPicker_Readme.md) |
| **TransparencySlider** | Alpha channel slider | [Readme](src/Atc.Wpf.Controls/ColorEditing/TransparencySlider_Readme.md) |

### Layout Controls

| Control | Description | Documentation |
|---------|-------------|---------------|
| **DockPanelPro** | IDE-style docking panel | [Readme](src/Atc.Wpf.Controls/Layouts/DockPanelPro_Readme.md) |
| **GridLines** | Grid overlay for debugging | [Readme](src/Atc.Wpf.Controls/Layouts/GridLines_Readme.md) |
| **GroupBoxExpander** | Collapsible group box | [Readme](src/Atc.Wpf.Controls/Layouts/GroupBoxExpander_Readme.md) |

### Data Display Controls

| Control | Description | Documentation |
|---------|-------------|---------------|
| **Alert** | Inline message with severity levels and variants | [Readme](src/Atc.Wpf.Controls/DataDisplay/Alert_Readme.md) |
| **Avatar** | User profile pictures with initials fallback | [Readme](src/Atc.Wpf.Controls/DataDisplay/Avatar_Readme.md) |
| **Carousel** | Image carousel/slideshow with navigation | [Readme](src/Atc.Wpf.Controls/DataDisplay/Carousel_Readme.md) |
| **Badge** | Status indicator overlay | [Readme](src/Atc.Wpf.Controls/DataDisplay/Badge_Readme.md) |
| **Card** | Elevated container with header/footer | [Readme](src/Atc.Wpf.Controls/DataDisplay/Card_Readme.md) |
| **Chip** | Tag/filter interactive elements | [Readme](src/Atc.Wpf.Controls/DataDisplay/Chip_Readme.md) |
| **ChipGroup** | Row of toggle chips bound to `Items` / `SelectedKeys`: single, single-or-none or multiple selection, optional **All** chip | [Readme](src/Atc.Wpf.Controls/DataDisplay/ChipGroup_Readme.md) |
| **Divider** | Visual separator (horizontal/vertical) | [Readme](src/Atc.Wpf.Controls/DataDisplay/Divider_Readme.md) |
| **EmptyState** | What an empty `DataGrid` / `ListBox` shows: nothing yet, or nothing that matches the filter, with the ready `EmptyStateMessage` | [Readme](src/Atc.Wpf.Controls/DataDisplay/EmptyState_Readme.md) |
| **Breadcrumb** | Navigation path with overflow | [Readme](src/Atc.Wpf.Controls/DataDisplay/Breadcrumb_Readme.md) |
| **Popover** | Positioned popup with placement and triggers | [Readme](src/Atc.Wpf.Controls/DataDisplay/Popover_Readme.md) |
| **Segmented** | Segment selector: single or multiple selection, vertical, separate pills, icon only | [Readme](src/Atc.Wpf.Controls/DataDisplay/Segmented_Readme.md) |
| **Sparkline** | Small bar chart for a list cell or a card, with a highlight above a threshold | [Readme](src/Atc.Wpf.Controls/DataDisplay/Sparkline_Readme.md) |
| **Stepper** | Step-by-step progress indicator | [Readme](src/Atc.Wpf.Controls/DataDisplay/Stepper_Readme.md) |
| **Timeline** | Vertical/horizontal timeline display | [Readme](src/Atc.Wpf.Controls/DataDisplay/Timeline_Readme.md) |
| **TimeLaneView** | Time lanes (a lane per camera or machine) over one zoomable scale, with a ruler, a playhead and a now line | [Readme](src/Atc.Wpf.Controls/DataDisplay/TimeLanes/TimeLaneView_Readme.md) |
| **TimeLane** | One lane of time: ranges, values, bands and markers, on its own or in a `TimeLaneView` | [Readme](src/Atc.Wpf.Controls/DataDisplay/TimeLanes/TimeLane_Readme.md) |

### Drag & Drop

| Control | Description | Documentation |
|---------|-------------|---------------|
| **DragDropAttach** | XAML-driven drag-and-drop framework | [Readme](src/Atc.Wpf/DragDrop/DragDropAttach_Readme.md) |

> **Note:** DragDrop is infrastructure in `Atc.Wpf` (core), not in Controls.

### Selector Controls

| Control | Description | Documentation |
|---------|-------------|---------------|
| **CountrySelector** | Country dropdown with flags | [Readme](src/Atc.Wpf.Controls/Selectors/CountrySelector_Readme.md) |
| **LanguageSelector** | Language dropdown with flags | [Readme](src/Atc.Wpf.Controls/Selectors/LanguageSelector_Readme.md) |
| **FontFamilySelector** | Font family dropdown with previews | [Readme](src/Atc.Wpf.Controls/Selectors/FontFamilySelector_Readme.md) |

### Multi-Select Controls

A family of multi-select controls sharing one contract: bind `Items` (or `ItemsSource`) and a `SelectedKeys` collection, get one `SelectedKeysChanged` per user action, an optional selection limit, disabled keys, keyboard support and UI Automation.

| Control | Description | Documentation |
|---------|-------------|---------------|
| **CheckListBox** | Always-visible check list with tri-state **Select all**, filter, groups, limit and virtualization | [Readme](src/Atc.Wpf.Controls/Selectors/CheckListBox_Readme.md) |
| **MultiSelectComboBox** | Drop-down check list; closed it shows names, removable chips or a count | [Readme](src/Atc.Wpf.Controls/Selectors/MultiSelectComboBox_Readme.md) |
| **TokenBox** | Text field where each pick becomes a removable token; suggestions, paste a list, optional free values | [Readme](src/Atc.Wpf.Controls/Selectors/TokenBox_Readme.md) |
| **CheckTreeView** | Inline tree with tri-state check boxes, filter, lazy loading and a choice of which keys are reported | [Readme](src/Atc.Wpf.Controls/Selectors/CheckTreeView_Readme.md) |
| **TreeSelectComboBox** | The tri-state check tree in a drop-down | [Readme](src/Atc.Wpf.Controls/Selectors/TreeSelectComboBox_Readme.md) |
| **CascaderComboBox** | Drop-down with one column per level for deep, uniform hierarchies | [Readme](src/Atc.Wpf.Controls/Selectors/CascaderComboBox_Readme.md) |
| **MultiColumnComboBox** | Drop-down with a sortable grid and a check-box column, for comparing items on several attributes | [Readme](src/Atc.Wpf.Controls/Selectors/MultiColumnComboBox_Readme.md) |
| **CardSelector** | Wrapping grid of cards for picking one or several visual options | [Readme](src/Atc.Wpf.Controls/Selectors/CardSelector_Readme.md) |
| **ChipGroup** | Row of toggle chips for a handful of options | [Readme](src/Atc.Wpf.Controls/DataDisplay/ChipGroup_Readme.md) |
| **Segmented** | Joined button row; `SelectionMode="Multiple"` for weekdays or B / I / U | [Readme](src/Atc.Wpf.Controls/DataDisplay/Segmented_Readme.md) |
| **DualListSelector** | Two lists with transfer buttons (in Atc.Wpf.Components) | [Readme](src/Atc.Wpf.Components/Selectors/DualListSelector_Readme.md) |

### 🧭 Which Multi-Select Control When

| Situation | Control |
|-----------|---------|
| 2–6 very short options or icons (weekdays, B / I / U) | **Segmented** (`SelectionMode="Multiple"`) |
| 2–15 short options, all visible (quick filters, facets) | **ChipGroup** |
| 3–1,000 known items, little space (toolbar filter, form row) | **MultiSelectComboBox** |
| 5–1,000 items in a settings page or side panel | **CheckListBox** |
| Large or open-ended sets; typing is the main way in (users, tags, e-mail addresses) | **TokenBox** |
| A hierarchy, always visible (permissions, folders) | **CheckTreeView** |
| A hierarchy, little space | **TreeSelectComboBox** |
| A deep, uniform hierarchy (Country › Region › City) | **CascaderComboBox** |
| Items you compare on several attributes (number + name + city) | **MultiColumnComboBox** |
| Few, visual choices (plans, templates, devices) | **CardSelector** |
| Building an ordered list out of a pool | **DualListSelector** |

For a labeled form field with a mandatory marker and validation, use the `Label*` wrapper (see [Multi-select form fields](#-label-controls-25-controls)).

### DataGrid Behaviours

| Control | Description | Documentation |
|---------|-------------|---------------|
| **DataGridFilter** | Attached behaviours for the stock `DataGrid`: Excel-style column filter drop-downs (distinct values, text and range filters), a debounced search, a column chooser and saving/restoring the column layout and filters | [Readme](src/Atc.Wpf.Controls/DataGrids/DataGridFilter_Readme.md) |

### Designer Controls

| Control | Description | Documentation |
|---------|-------------|---------------|
| **DesignerCanvas** | A surface of `DesignerItem`s to select (click, Shift/Ctrl, a rubber band), move, resize and turn with handles: groups, locked items, grid and own snapping, arrow keys, undo-ready events, handles that keep their size in a `ZoomBox` (the one it sits in, or its `ZoomBox` property), items made from a view model's list (`ItemsSource`) | [Readme](src/Atc.Wpf.Controls/Designer/DesignerCanvas_Readme.md) |

### Progress Controls

| Control | Description | Documentation |
|---------|-------------|---------------|
| **BusyOverlay** | Dimming overlay with loading indicator | [Readme](src/Atc.Wpf.Controls/Progressing/BusyOverlay_Readme.md) |
| **LoadingIndicator** | Animated loading indicator | [Readme](src/Atc.Wpf.Controls/Progressing/LoadingIndicator_Readme.md) |
| **Overlay** | Content dimming with fade animations | [Readme](src/Atc.Wpf.Controls/Progressing/Overlay_Readme.md) |
| **Skeleton** | Loading placeholder with shimmer effect | [Readme](src/Atc.Wpf.Controls/Progressing/Skeleton_Readme.md) |

## 💟 Atc.Wpf.Forms - Form Field Library

Form field components with labels, validation, and mandatory indicators for building data entry forms.

### ⭐ Label Controls (25+ Controls)

Labeled input controls with built-in validation and consistent styling:

- **Text Input**: LabelTextBox, LabelPasswordBox
- **Number Input**: LabelIntegerBox, LabelDecimalBox, LabelIntegerXyBox, LabelDecimalXyBox, LabelPixelSizeBox, LabelDecimalSizeBox
- **Date/Time**: LabelDatePicker, LabelTimePicker, LabelDateTimePicker
- **Selection**: LabelCheckBox, LabelComboBox, LabelToggleSwitch, LabelSlider
- **Selectors**: LabelAccentColorSelector, LabelCountrySelector, LabelFontFamilySelector, LabelLanguageSelector, LabelThemeSelector, LabelWellKnownColorSelector
- **Pickers**: LabelColorPicker, LabelDirectoryPicker, LabelFilePicker
- **Multi-Select**: [LabelCheckListBox](src/Atc.Wpf.Forms/LabelCheckListBox_Readme.md), [LabelMultiSelectComboBox](src/Atc.Wpf.Forms/LabelMultiSelectComboBox_Readme.md), [LabelChipGroup](src/Atc.Wpf.Forms/LabelChipGroup_Readme.md), [LabelTokenBox](src/Atc.Wpf.Forms/LabelTokenBox_Readme.md), [LabelTreeSelectComboBox](src/Atc.Wpf.Forms/LabelTreeSelectComboBox_Readme.md), [LabelCascaderComboBox](src/Atc.Wpf.Forms/LabelCascaderComboBox_Readme.md), [LabelMultiColumnComboBox](src/Atc.Wpf.Forms/LabelMultiColumnComboBox_Readme.md)
- **Network**: LabelEndpointBox (protocol + host + port with validation)
- **Display**: LabelContent, LabelTextInfo

All label controls support:

- ✅ Deferred validation (shows errors only after user interaction)
- ✅ Mandatory field indicators
- ✅ Consistent styling and theming
- ✅ MVVM-friendly data binding

### Form Infrastructure

- **Abstractions**: ILabelControl, ILabelControlsForm
- **Extractors**: Form data extraction utilities
- **Factories**: LabelControlFactory, LabelControlsFormFactory
- **Writers**: Form rendering utilities

## 💟 Atc.Wpf.Components - Composite Components

Higher-level composite components combining multiple controls for business-ready UI.

### Dialogs

| Control | Description | Documentation |
|---------|-------------|---------------|
| **InfoDialogBox** | Information/warning/error dialog; long text wraps and the dialog grows to fit; optional details area, copy button and Ctrl+C | [Readme](src/Atc.Wpf.Components/Dialogs/InfoDialogBox_Readme.md) |
| **QuestionDialogBox** | Yes/No and Yes/No/Cancel question; choose the default button (e.g. No for destructive questions); optional "Don't ask again" | [Readme](src/Atc.Wpf.Components/Dialogs/QuestionDialogBox_Readme.md) |
| **InputDialogBox** | Single input dialog | [Readme](src/Atc.Wpf.Components/Dialogs/InputDialogBox_Readme.md) |
| **InputFormDialogBox** | Multi-field form dialog | [Readme](src/Atc.Wpf.Components/Dialogs/InputFormDialogBox_Readme.md) |
| **BasicApplicationSettingsDialogBox** | Settings dialog | [Readme](src/Atc.Wpf.Components/Dialogs/BasicApplicationSettingsDialogBox_Readme.md) |
| **ExceptionDialog** | Shows an (unhandled) exception with a copyable report (stack traces, app/OS/.NET versions) for bug reports or AI agents; saves it to a file; falls back to the native message box (`ExceptionReport` in Atc.Wpf) | [Readme](src/Atc.Wpf.Components/Dialogs/ExceptionDialog_Readme.md) |
| **DialogService** | MVVM-friendly dialog management (incl. `ShowColorPicker`, `ShowFontPicker`, `ShowQuestion` with the "Don't ask again" tick; `IDialogService` / `IDialogBoxService`) | - |

*Note: ColorPickerDialogBox is located in `Atc.Wpf.Forms.Dialogs`*

### Flyout Controls

Sliding panel overlays that slide in from window edges - inspired by Azure Portal blade pattern.

| Control | Description | Documentation |
|---------|-------------|---------------|
| **Flyout** | Sliding panel overlay from edges (Right, Left, Top, Bottom) | [Readme](src/Atc.Wpf.Components/Flyouts/Flyout_Readme.md) |
| **FlyoutHost** | Container that manages multiple flyouts with nesting support | [Readme](src/Atc.Wpf.Components/Flyouts/Flyout_Readme.md#-flyouthost) |
| **FlyoutService** | MVVM-friendly service for programmatic flyout management | [Readme](src/Atc.Wpf.Components/Flyouts/Flyout_Readme.md#-iflyoutservice-mvvm) |

### Selectors

| Control | Description | Documentation |
|---------|-------------|---------------|
| **DualListSelector** | Dual-list transfer control with filtering, reordering and drag-drop; optional check boxes with tri-state **Select all**, one-way mode, locked items, a limit, grouping and virtualization | [Readme](src/Atc.Wpf.Components/Selectors/DualListSelector_Readme.md) |

### Layers

| Control | Description | Documentation |
|---------|-------------|---------------|
| **LayersPanel** | The layers of a drawing in a list: show/hide, lock, rename and elevation edited on the row, the owner's own switches and a fold-open line per kind of content, a grip to drag a layer (Alt+Up / Alt+Down from the keyboard) with the elevations kept in place, a name filter with Show all / Hide all; every change goes to the owner as one undo step | [Readme](src/Atc.Wpf.Components/Layers/LayersPanel_Readme.md) |

### Toolboxes

| Control | Description | Documentation |
|---------|-------------|---------------|
| **Toolbox** | A panel to drag new things from: icon tabs, a row of categories, one filter for every tab and grouped lists, items that look as the app's templates say, a drag session a `DesignerCanvas` takes with `BeginMove`, and a double-click or Enter for keyboard users | [Readme](src/Atc.Wpf.Components/Toolboxes/Toolbox_Readme.md) |

### Viewers

| Control | Description | Documentation |
|---------|-------------|---------------|
| **JsonViewer** | JSON document viewer with syntax highlighting | [Readme](src/Atc.Wpf.Components/Viewers/JsonViewer_Readme.md) |
| **TerminalViewer** | Terminal/console output viewer | [Readme](src/Atc.Wpf.Components/Viewers/TerminalViewer_Readme.md) |

### Monitoring

| Control | Description | Documentation |
|---------|-------------|---------------|
| **ApplicationMonitorView** | Application event monitoring component | [Readme](src/Atc.Wpf.Components/Monitoring/ApplicationMonitorView_Readme.md) |

### Notifications

| Control | Description | Documentation |
|---------|-------------|---------------|
| **ToastNotification** | Toast notification system | [Readme](src/Atc.Wpf.Components/Notifications/ToastNotification_Readme.md) |
| **IToastNotificationService** | MVVM-friendly notification service | [Readme](src/Atc.Wpf.Components/Notifications/ToastNotification_Readme.md) |
| **ToastNotificationHistoryView** | The toasts shown (and held back by a burst limit), filterable by kind | [Readme](src/Atc.Wpf.Components/Notifications/ToastNotificationHistory_Readme.md) |

### Printing

| Control | Description | Documentation |
|---------|-------------|---------------|
| **IPrintService / PrintService** | MVVM-friendly print and preview service | [Readme](src/Atc.Wpf.Components/Printing/PrintService_Readme.md) |

### Undo/Redo

| Control | Description | Documentation |
|---------|-------------|---------------|
| **UndoRedoHistoryView** | Unified history view for navigating undo/redo stacks | [Readme](src/Atc.Wpf.UndoRedo/UndoRedoHistoryView_Readme.md) |

### Busy Indicator

| Control | Description | Documentation |
|---------|-------------|---------------|
| **IBusyIndicatorService** | MVVM-friendly busy overlay management | [Readme](src/Atc.Wpf.Components/Progressing/BusyIndicatorService_Readme.md) |

### Screen Capture

| Control | Description | Documentation |
|---------|-------------|---------------|
| **ICaptureService** | MVVM-friendly screen and element capture | [Readme](src/Atc.Wpf.Components/Capture/CaptureService_Readme.md) |

### Settings

| Control | Description | Documentation |
|---------|-------------|---------------|
| **BasicApplicationSettingsView** | Embeddable settings panel | [Readme](src/Atc.Wpf.Components/Settings/BasicApplicationSettingsView_Readme.md) |

## 💟 Atc.Wpf.FontIcons - Font-Based Icons

Render SVG and image resources using font-based icon systems for crisp, scalable icons. See the **[complete Font Icons documentation](docs/FontIcons/@Readme.md)** for detailed usage.

### Features

- 🎨 Scalable vector icons from 7 font families
- 🎯 Font-based (`Font*`) and image-based (`Image*`) rendering
- 🔄 Spin animation, rotation, and flip transformations
- 🌈 Color and size customization

### Supported Icon Families

Font Awesome 5 (Solid, Regular, Brand), Font Awesome 7 (Solid, Regular, Brand), Bootstrap Glyphicons, Material Design, Weather Icons, IcoFont

### Resources

- **[Font Icons Guide](docs/FontIcons/@Readme.md)** - Complete documentation for all 14 icon controls
- **[ValueConverters](src/Atc.Wpf.FontIcons/ValueConverters/@Readme.md)** - Icon-related value converters

## 💟 Atc.Wpf.Theming - Light & Dark Mode

Complete theming infrastructure with Light and Dark mode support for all WPF controls. See the **[complete Theming documentation](docs/Theming/@Readme.md)** for detailed usage.

### Features

- 🌓 Light/Dark theme switching
- 🎨 Accent color customization
- 🎯 Automatic control styling
- 🔄 Runtime theme changes
- 🪟 NiceWindow with customizable title bar, window commands, and dialog hosting

### Key Controls

| Control | Description | Documentation |
|---------|-------------|---------------|
| **NiceWindow** | Enhanced window with title bar, commands, overlays | [Readme](docs/Theming/@Readme.md#-nicewindow) |
| **ThemeSelector** | Light/Dark theme dropdown | [Readme](docs/Theming/@Readme.md#-themeselector) |
| **AccentColorSelector** | Accent color dropdown | [Readme](docs/Theming/@Readme.md#-accentcolorselector) |
| **TransitioningContentControl** | Animated content transitions | [Readme](docs/Theming/@Readme.md#-transitioningcontentcontrol) |

### Resources

- **[Theming Guide](docs/Theming/@Readme.md)** - Complete documentation for all theming controls
- **[ValueConverters](src/Atc.Wpf.Theming/ValueConverters/@Readme.md)** - Theme-aware value converters

## 💟 Atc.Wpf.Network - Network Discovery Controls

Specialized controls for network scanning and host discovery, built on the [Atc.Network](https://github.com/atc-net/atc-network) library.

### NetworkScannerView Control

A comprehensive network scanner control that displays scan results in a sortable, filterable ListView.

**Features:**

- 🔍 IP range scanning with configurable start/end addresses
- 📊 Real-time progress reporting with cancellation support
- 🌐 Displays IP address, hostname, MAC address, and vendor information
- 🚪 Port scanning with configurable port lists
- 📶 Network quality indicators (ping status visualization)
- 🔄 Sortable columns with click-to-sort headers
- 🎛️ Configurable column visibility
- 🔎 Built-in filtering (show only successful pings, show only hosts with open ports)
- 💾 Export of the shown rows as CSV or JSON, to the file the app's own picker chooses (`ChooseExportFile`) or with the save file dialog
- 🌍 Localization support (English, Danish, German)

**Usage:**

```xml
<Window xmlns:atcNetwork="clr-namespace:Atc.Wpf.Network;assembly=Atc.Wpf.Network">
    <atcNetwork:NetworkScannerView DataContext="{Binding NetworkScannerVm}" />
</Window>
```

```csharp
// ViewModel setup
var viewModel = new NetworkScannerViewModel
{
    StartIpAddress = "192.168.1.1",
    EndIpAddress = "192.168.1.254",
    PortsNumbers = [80, 443, 22, 3389]
};

// Start scanning
await viewModel.ScanCommand.ExecuteAsync(null);

// Handle selection changes
viewModel.EntrySelected += (sender, args) =>
{
    var selectedHost = args.NetworkHost;
    // Handle selected host
};
```

**ViewModels:**

- `NetworkScannerViewModel` - Main ViewModel for the scanner control
- `NetworkHostViewModel` - Represents a discovered network host
- `NetworkScannerColumnsViewModel` - Controls column visibility
- `NetworkScannerFilterViewModel` - Controls result filtering

---

## 💟 Atc.Wpf.Hardware - Hardware, System and Inspection Pickers

Pickers for devices and system resources with live device-state detection (available, just connected,
in use, disconnected) and lost/reconnect handling. WinRT-backed pickers use `DeviceWatcher`; the others poll.
Requires Windows 10 version 2004 (build 19041) or later.

| Picker | Selects | Documentation |
|--------|---------|---------------|
| **SerialPortPicker** | Serial (COM) ports | [Readme](src/Atc.Wpf.Hardware/Pickers/SerialPortPicker_Readme.md) |
| **UsbPortPicker** | USB devices | [Readme](src/Atc.Wpf.Hardware/Pickers/UsbPortPicker_Readme.md) |
| **UsbCameraPicker** | Cameras, with optional live preview | [Readme](src/Atc.Wpf.Hardware/Pickers/UsbCameraPicker_Readme.md) |
| **AudioInputPicker** | Microphones, with optional level meter | [Readme](src/Atc.Wpf.Hardware/Pickers/AudioInputPicker_Readme.md) |
| **AudioOutputPicker** | Speakers, with optional test tone | [Readme](src/Atc.Wpf.Hardware/Pickers/AudioOutputPicker_Readme.md) |
| **BluetoothDevicePicker** | Bluetooth devices | [Readme](src/Atc.Wpf.Hardware/Pickers/BluetoothDevicePicker_Readme.md) |
| **DrivePicker** | Drives | [Readme](src/Atc.Wpf.Hardware/Pickers/DrivePicker_Readme.md) |
| **DisplayPicker** | Monitors | [Readme](src/Atc.Wpf.Hardware/Pickers/DisplayPicker_Readme.md) |
| **PrinterPicker** | Print queues | [Readme](src/Atc.Wpf.Hardware/Pickers/PrinterPicker_Readme.md) |
| **NetworkAdapterPicker** | Network adapters | [Readme](src/Atc.Wpf.Hardware/Pickers/NetworkAdapterPicker_Readme.md) |
| **ProcessPicker** | Running processes | [Readme](src/Atc.Wpf.Hardware/Pickers/ProcessPicker_Readme.md) |
| **WindowPicker** | Top-level windows | [Readme](src/Atc.Wpf.Hardware/Pickers/WindowPicker_Readme.md) |

Every picker has a `Label*` wrapper (e.g. `LabelSerialPortPicker`) for forms. See the
**[Hardware guide](docs/Hardware/@Readme.md)** for the shared properties and device-state behaviour.

---

## 💟 Atc.Wpf.Testing - Test Views Without a Screen

Show a view in a themed window off the screen, drive its view model and check what it shows, in `dotnet test` and with
any test framework: `StaRunner` (STA threads, failures with their own stack, dispatcher shut down), `OffScreenHost`
(theme per window so tests in parallel can use other themes, `Settle`, `Find`, `AutomationIds`, `SavePicture`),
`BindingTraceCapture`, `KeyPress`, `ControlLeakProbe` and `DispatcherPump`. `XamlRules` checks the XAML files as
text, with no WPF thread: no literal text where a translation belongs, no translation key that does not exist, no
group box inside a group box, no dialog larger than the main window. Atc runs these checks on its own XAML. See the
[Atc.Wpf.Testing readme](src/Atc.Wpf.Testing/Readme.md).

```csharp
[Fact]
public void The_save_button_is_off_until_the_form_is_valid()
    => StaRunner.Run(() =>
    {
        using var host = OffScreenHost.Show(new SettingsView { DataContext = new SettingsViewModel() });
        Assert.False(host.Find<Button>("SaveButton").IsEnabled);
    });
```

## 🎯 Source Generators

The [Atc.XamlToolkit](https://github.com/atc-net/atc-xaml-toolkit) packages (referenced directly, see [Installation](#installation)) provide source generators that reduce boilerplate code:

- **[ViewModel Generator](docs/SourceGenerators/ViewModel.md)** - Auto-generate ViewModels with `[ObservableProperty]` and `[RelayCommand]`
- **[DependencyProperty Generator](docs/SourceGenerators/DependencyProperty.md)** - Auto-generate WPF dependency properties with `[DependencyProperty]`
- **[AttachedProperty Generator](docs/SourceGenerators/AttachedProperty.md)** - Auto-generate WPF attached properties with `[AttachedProperty]`

---

## ♿ Accessibility

- [Accessibility](docs/Accessibility/@Readme.md) — UI Automation peers, keyboard rules, high contrast and right-to-left support

---

## 🤝 Contributing

We welcome contributions! Please read our guidelines:

- **[Contribution Guidelines](https://atc-net.github.io/introduction/about-atc#how-to-contribute)** - How to contribute to ATC projects
- **[Coding Guidelines](https://atc-net.github.io/introduction/about-atc#coding-guidelines)** - Code style and best practices

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

Built with ❤️ by the ATC.Net team and contributors.

- Visit [atc-net.github.io](https://atc-net.github.io) for more ATC projects
- Report issues on [GitHub Issues](https://github.com/atc-net/atc-wpf/issues)
- Contribute on [GitHub](https://github.com/atc-net/atc-wpf)
