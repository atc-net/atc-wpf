# Atc.Wpf.Theming

Light / Dark theme infrastructure for the `Atc.Wpf.*` stack: ControlzEx's `ThemeManager` with Atc's themes and accent colors, themed default styles for the standard WPF controls, and the `NiceWindow` chrome. Built on `ControlzEx`.

## What lives here

| Area | Path | Highlights |
|---|---|---|
| Themes and accents | `Styles/Themes/`, `Theming/` | One resource dictionary per theme and accent (`Light.Blue.xaml`, `Dark.Steel.xaml`, …), registered with ControlzEx's `ThemeManager.Current` by `AtcAppsLibraryThemeProvider`; generated high-contrast themes |
| Theme helpers | `Helpers/` | `ThemeManagerHelper` (theme colors and brushes by resource key, `SetThemeAndAccent`), `WindowsThemeSync` (follow the Windows app mode and accent color), `AppearanceSnapshot` (capture the theme, language and format and apply them again) |
| Themed standard controls | `Styles/BaseControls/`, `Styles/Default.xaml` | re-styled `Button`, `TextBox`, `CheckBox`, `RadioButton`, `ComboBox`, `Slider`, `ScrollBar`, `Menu`, `Expander`, etc. |
| `NiceWindow` chrome | `Controls/Windows/NiceWindow.cs` | drop-in replacement for `Window` with custom chrome and theme awareness; full screen (`IsFullScreen`, `FullScreenKey` such as F11, `ToggleFullScreenCommand`), closed by its view model (`ClosesOnRequest`), placement saved in a JSON file (`JsonFileWindowPlacementSettings`); see [`NiceWindow_Readme.md`](Controls/Windows/NiceWindow_Readme.md) |
| Dialog parts and selectors | `Controls/` | `DialogHeader`, `DialogFooter`, `TransitioningContentControl`, the `ThemeSelector` and `AccentColorSelector` |
| Decorators | `Decorators/` | `ClipBorder` and other clipping/border decorators |

## Install

```xml
<PackageReference Include="Atc.Wpf.Theming" Version="5.*" />
```

Add the merged dictionary to your `App.xaml`:

```xml
<ResourceDictionary>
  <ResourceDictionary.MergedDictionaries>
    <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml" />
  </ResourceDictionary.MergedDictionaries>
</ResourceDictionary>
```

Or pick the theme + accent at runtime:

```csharp
ThemeManager.Current.ChangeTheme(Application.Current, "Dark", "Blue");

// or with the theme's full name
ThemeManagerHelper.SetThemeAndAccent(Application.Current, "Dark.Blue");
```

## Docs

- Theming overview & accent-color palette: [`docs/Theming/@Readme.md`](../../docs/Theming/@Readme.md)

## Dependencies

- [`Atc.Wpf`](../Atc.Wpf/README.md) — core
- `ControlzEx` (theme manager and window chrome primitives)
- `Microsoft.Windows.CsWin32` (Win32 P/Invoke for window chrome)
