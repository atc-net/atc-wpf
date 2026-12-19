# Atc.Wpf.Controls

Atomic / primitive WPF controls that act as the building blocks for the higher-level `Atc.Wpf.Forms` and `Atc.Wpf.Components` libraries. Includes 14+ base controls, button styles, color controls, data-display controls, layouts, selectors, progressing controls (`BusyOverlay`, `LoadingIndicator`, `Skeleton`), and the `ZoomBox` family.

## What lives here

| Area | Path | Docs |
|---|---|---|
| Base controls (`NumericBox`, `IntegerBox`, `DecimalBox`, `CurrencyBox`, `IntegerXyBox`, `DecimalXyBox`, `DecimalSizeBox`, `PixelSizeBox`, `ThicknessBox`, `RangeSlider`, `Rating`, `RichTextBoxEx`, `ToggleSwitch`) | `Inputs/` | [`Inputs/Readme.md`](Inputs/Readme.md) and per-control `_Readme.md` |
| Buttons (`IconButton`, `IconToggleButton`, `ImageButton`, `ImageToggledButton`, `SplitButton`, `AuthenticationButton`, `ConnectivityButton`) | `Buttons/` | per-control `_Readme.md` |
| Icons (the built-in icon set: `ActionIcons`, `NavigationIcons` and 33 more categories; `CountryFlags` and `FlagImage` for a country's flag) | `Icons/` | `Icons_Readme.md`, `CountryFlags_Readme.md` |
| Color controls (`HueSlider`, `SaturationBrightnessPicker`, `TransparencySlider`, `WellKnownColorPicker`) | `ColorEditing/` | per-control `_Readme.md` |
| Data-display controls (`Avatar`, `AvatarGroup`, `Badge`, `Breadcrumb`, `Card`, `Carousel`, `Chip`, `ChipGroup`, `Divider`, `EmptyState`, `EmptyStateMessage`, `Popover`, `Segmented`, `Sparkline`, `Timeline`, and the time lanes `TimeLane`, `TimeLaneView`, `TimeRuler`, `TimeViewport`) | `DataDisplay/` | [`docs/DataDisplay/@Readme.md`](../../docs/DataDisplay/@Readme.md) |
| DataGrid behaviours (`DataGridFilter`: Excel-style column filters, search by a phrase or every word, column chooser, layout persistence for the stock `DataGrid`; `DataGridBehaviors`: Enter and a double-click run a command for the row, the focus back to that row when the window is active again) | `DataGrids/` | [`DataGridFilter_Readme.md`](DataGrids/DataGridFilter_Readme.md) |
| Layouts (`AutoGrid`, `DockPanelPro`, `FlexPanel`, `GroupBoxExpander`, the `Row` / `Col` grid, `ResponsivePanel`, `ReversibleStackPanel`, `StaggeredPanel`, `UniformSpacingPanel`, `VirtualizingStaggeredPanel`, …) | `Layouts/` | [`docs/Layouts/@Readme.md`](../../docs/Layouts/@Readme.md) |
| Progressing (`BusyOverlay`, `LoadingIndicator`, `Skeleton`, `Overlay`) | `Progressing/` | per-control `_Readme.md` |
| Selectors (`CardSelector`, `CascaderComboBox`, `CheckListBox`, `CheckTreeView`, `CountrySelector`, `FontFamilySelector`, `FontSizeSelector`, `LanguageSelector` (also the app's own languages), `MultiColumnComboBox`, `MultiSelectComboBox`, `TokenBox`, `TreeSelectComboBox`; `AccentColorSelector`, `ThemeSelector` and `WellKnownColorSelector` live in Atc.Wpf.Theming) | `Selectors/` | per-control `_Readme.md` |
| Pickers (`DirectoryPicker` and `FilePicker` with a drop-down of recent paths from a `RecentItemsStore`; `ColorPicker`, `FontPicker` and `AdvancedFontPicker` live in Atc.Wpf.Forms) | `Pickers/` | per-control `_Readme.md` |
| Clocks (`AnalogClock`, `DigitalClock`, `SevenSegment`) | `Clocks/` | per-control `_Readme.md` |
| Designer (`DesignerCanvas`, `DesignerItem`: select, move, resize and turn items) | `Designer/` | `DesignerCanvas_Readme.md` |
| Zoom (`ZoomBox`, `ZoomMiniMap`, `ZoomRuler` in real units (mm, m, in, ft) with a pointer marker, mouse/touch handlers, undo/redo glue) | `Zoom/` | per-control `_Readme.md` |
| Localization resources (en / da / de) | `Resources/` | — |

## Install

```xml
<PackageReference Include="Atc.Wpf.Controls" Version="5.*" />
```

For the MVVM base classes and the source generators, also reference the toolkit directly (the generators do not flow through package dependencies):

```xml
<PackageReference Include="Atc.XamlToolkit" Version="5.*" />
<PackageReference Include="Atc.XamlToolkit.Wpf" Version="5.*" />
```

Add the merged dictionary to your `App.xaml` so the styles load:

```xml
<ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Controls;component/Styles/Controls.xaml" />
```

## Dependencies

- [`Atc.Wpf`](../Atc.Wpf/Readme.md) — core
- [`Atc.Wpf.Theming`](../Atc.Wpf.Theming/Readme.md) — theme resources
- [`Atc.Wpf.FontIcons`](../Atc.Wpf.FontIcons/Readme.md) — icons
