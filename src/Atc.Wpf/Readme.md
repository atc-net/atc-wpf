# Atc.Wpf

Core WPF library for the ATC.Net WPF stack: the `GridEx` and `PanelEx` layouts, value converters, helpers, attached behaviors, view-model navigation, hotkeys, and translation infrastructure. All other `Atc.Wpf.*` packages depend on it. The MVVM base classes and source generators come from [`Atc.XamlToolkit`](https://github.com/atc-net/atc-xaml-toolkit); the other layout panels and the controls are in `Atc.Wpf.Controls`.

## What lives here

| Area | Path | Docs |
|---|---|---|
| MVVM (ViewModels, commands, messaging) | from [`Atc.XamlToolkit`](https://github.com/atc-net/atc-xaml-toolkit) (reference it directly) | [`docs/Mvvm/@Readme.md`](../../docs/Mvvm/@Readme.md) |
| Source generators (`[ObservableProperty]`, `[RelayCommand]`, `[DependencyProperty]`, `[AttachedProperty]`) | reference `Atc.XamlToolkit` / `Atc.XamlToolkit.Wpf` directly | [`docs/SourceGenerators/`](../../docs/SourceGenerators/ViewModel.md) |
| Layouts (`GridEx` with sizes as text and options such as `*[Min=240]` or `Auto[SharedSizeGroup=Label]`; `PanelEx`, which gives every child the panel's whole area). `AutoGrid`, `FlexPanel`, `StaggeredPanel`, `UniformSpacingPanel` and the other panels are in `Atc.Wpf.Controls` | `Controls/Layouts/` | [`docs/Layouts/@Readme.md`](../../docs/Layouts/@Readme.md) |
| Hotkeys (`IHotkeyService` / `HotkeyService`: global (system-wide) and window hotkeys, two-stroke chords such as Ctrl+K, Ctrl+C, conflict detection, bindings saved as `HotkeyBindingDefinition`) | `Hotkeys/` | [`docs/Hotkeys/@Readme.md`](../../docs/Hotkeys/@Readme.md) |
| Keyboard shortcuts (`KeyboardShortcuts.Description` / `Group` / `IsHidden` on key bindings, `Collect` for a window's described shortcuts, `FormatChord` and key names in the user's language) | `Hotkeys/` | [`KeyboardShortcutsSheet_Readme.md`](../Atc.Wpf.Components/Dialogs/KeyboardShortcutsSheet_Readme.md) |
| Navigation (view-model navigation: `INavigationService` / `NavigationService` with back and forward history, `INavigationAware`, `INavigationGuard` to block leaving a page, `NavigationParameters`; no frames or pages) | `Navigation/` | [`docs/Navigation/@Readme.md`](../../docs/Navigation/@Readme.md) |
| Translation (`CultureManager` with the language (`UiCulture`) and the format culture (`FormatCulture`, `FormatCulturePolicy`: `FollowLanguage`, `Regional`, `Fixed`), `FollowResources` (or `[assembly: FollowResources]` in a library) for an app's own resource classes, windows' `Language` that follows, `ResxExtension`, `UiCultureBinding` for converted texts that follow a switch, `UiCulturePreference` for the user's pick and the language to start in) | `Translation/` | [`Translation/@Readme.md`](Translation/@Readme.md) |
| Value converters (boolean, visibility, color, string, durations, `DecimalToDoubleValueConverter`, `FirstNotNullMultiValueConverter`, …), each with a shared `Instance` for `Converter={x:Static atcValueConverters:XxxValueConverter.Instance}` | `ValueConverters/` | [`ValueConverters/@Readme.md`](ValueConverters/@Readme.md) |
| Helpers (color, brush, file, image, geometry, `DurationFormatter` with `ToClock` for `1:02:03` and `ToShortText` for "2 h 5 min", `IdleAutoHide` for controls that fade out when the mouse rests, `VisualTreeHelperEx.FindChild<T>` for the first descendant of a type, the same search as the `FindChild<T>(name)` extension, which can also find one by name, …) | `Helpers/` | [`IdleAutoHide_Readme.md`](Helpers/IdleAutoHide_Readme.md) |
| Selection binding (`SelectionHelper.SelectedItems`: a multi-select `ListBox`, `ListView` or `DataGrid` kept in step with a view model's list, both ways) | `Helpers/` | [`SelectionHelper_Readme.md`](Helpers/SelectionHelper_Readme.md) |
| Window placement (`WindowPlacementHelper` and `window.GetPlacement()` / `window.SetPlacement(xml)`: where a window is and whether it is maximized, as XML to save and restore) | `Helpers/` | [`WindowPlacementHelper_Readme.md`](Helpers/WindowPlacementHelper_Readme.md) |
| Tile grids (`GridHelper`: the rows for a grid of equal tiles on a 4:3 or a 16:9 screen) | `Helpers/` | [`GridHelper_Readme.md`](Helpers/GridHelper_Readme.md) |
| Behaviors (`MouseEventToCommandBehavior`: commands for left and right clicks and double-clicks on any element; `AutoScrollListViewBehavior`: a `ListView` that follows its newest item) | `Behaviors/` | [`Behaviors/@Readme.md`](Behaviors/@Readme.md) |
| Markup extensions (`EnumToArrayBindingSource` / `EnumToKeyValueBindingSource`: an enum as a selector's items in the app's language; `MultiStyle`: several styles on one element; `ManagedMarkupExtension`: the base of an extension whose value changes after load) | `MarkupExtensions/` | [`MarkupExtensions/@Readme.md`](MarkupExtensions/@Readme.md) |
| Text formatters (`ITextFormatter` for `RichTextBoxEx`: RTF, plain text, and JSON, XAML or C# coloured for a light or a dark theme) | `Documents/TextFormatters/` | [`TextFormatters/@Readme.md`](Documents/TextFormatters/@Readme.md) |
| Application lifetime (`ApplicationRestart.Register` with `ApplicationRestartExclusions`: Windows starts the app again after a crash or a hang; `ApplicationRestart.RestartAfterExit` starts it again after its exit; `ApplicationAutoStart` starts it when the user signs in; `ApplicationExitWork` waits for asynchronous work such as stopping a Generic Host when it exits) | `Helpers/` | [`ApplicationLifetime_Readme.md`](Helpers/ApplicationLifetime_Readme.md) |
| Start-up progress (`SplashProgress.Report(message, percent)` from any thread; `Reported` with `SplashProgressEventArgs` for logging) | `DependencyObjects/` | [`SplashWindow_Readme.md`](../Atc.Wpf.Components/Progressing/SplashWindow_Readme.md) |
| Factories (`BitmapImageFactory`, incl. `TryCreateFromFile` for a frozen thumbnail decoded at its shown size without locking the file, `TryCreateThumbnail` / `TryCreateThumbnailFromFile` to fit a box on the longest side, `Create(stream)` / `CreateFromFile` that throw `NotSupportedException` with the decoder's reason and exception for any picture they can't read, and `TryCreateFromBase64` for a picture stored as Base64 text or a data URI; `BitmapEncoderFactory` for the encoder of a format) | `Factories/` | [`Factories/@Readme.md`](Factories/@Readme.md) |
| Collections (`ObservableDictionary`, `ObservableCollectionEx`, `RecentItemsStore` for recently used folders and files in a JSON file, `LruCache` for a thread-safe cache of a fixed size that drops the least recently used entry) | `Collections/` | [`RecentItemsStore_Readme.md`](Collections/RecentItemsStore_Readme.md) |
| Threading (`DebounceDispatcher`: an action once a burst of events stops, or at most once per interval; `DispatcherHelper`: work posted to the app's UI thread, `DoEvents`) | `System/Windows/Threading/` | [`Threading/@Readme.md`](System/Windows/Threading/@Readme.md) |
| Diagnostics (`UiResponsivenessWatch`: tells from another thread when the UI thread hangs, how long, and the longest delay) | `Diagnostics/` | [`UiResponsivenessWatch_Readme.md`](Diagnostics/UiResponsivenessWatch_Readme.md) |
| Diagnostics (`BindingErrorTrace`: binding errors written to a file an environment variable names, for UI tests and runs without a debugger) | `Diagnostics/` | [`BindingErrorTrace_Readme.md`](Diagnostics/BindingErrorTrace_Readme.md) |
| Exception report (`ExceptionReport`: saves, copies and shows an unhandled exception with only .NET and WPF; the last resort behind `ExceptionDialog`) | `Dialogs/` | [`ExceptionDialog_Readme.md`](../Atc.Wpf.Components/Dialogs/ExceptionDialog_Readme.md) |
| Internal SVG renderer (`W3cSvg`) | `Controls/Media/W3cSvg/` | — |

## Install

```xml
<PackageReference Include="Atc.Wpf" Version="5.*" />
```

## Notes

- `CultureManager.UiCultureChanged` and `FormatCultureChanged` never keep a subscriber alive: an instance-method handler, or a lambda that uses `this`, lives as long as that object, so a control needs no `-=` in its `Unloaded` handler. A lambda that captures only locals has no owner to follow, so it lives until it is removed with `-=`; keep the delegate in a field to remove it. See [Subscribing to Culture Changes](Translation/@Readme.md#-subscribing-to-culture-changes).
- This package targets `.NET 10.0-windows` and depends on `Atc` and `Microsoft.Xaml.Behaviors.Wpf`; it does not depend on `Atc.XamlToolkit`.
