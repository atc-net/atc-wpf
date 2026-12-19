# 🎨 Theming Controls

The `Atc.Wpf.Theming` library provides window infrastructure, theme switching, icon rendering, and enhanced base controls for building themed WPF applications.

## 📍 Namespace

```csharp
using Atc.Wpf.Theming.Controls.Windows;    // NiceWindow, WindowCommands
using Atc.Wpf.Theming.Controls.Selectors;  // ThemeSelector, AccentColorSelector
using Atc.Wpf.Theming.Controls.Icons;      // FontIcon, PathIcon
using Atc.Wpf.Theming.Controls.Images;     // MultiFrameImage
using Atc.Wpf.Theming.Controls;            // TransitioningContentControl, ContentControlEx
```

---

## 🪟 NiceWindow

An enhanced WPF window with customizable title bar, window commands, overlay dimming, dialog hosting, flyout integration, and window placement persistence.

### Usage

```xml
<theming:NiceWindow
    x:Class="MyApp.MainWindow"
    xmlns:theming="https://github.com/atc-net/atc-wpf/tree/main/schemas"
    Title="My Application"
    TitleBarHeight="30"
    ShowIconOnTitleBar="True"
    SaveWindowPosition="True">

    <theming:NiceWindow.LeftWindowCommands>
        <theming:WindowCommands>
            <Button Content="Menu" />
        </theming:WindowCommands>
    </theming:NiceWindow.LeftWindowCommands>

    <Grid>
        <!-- Main content -->
    </Grid>
</theming:NiceWindow>
```

### Key Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `ShowTitleBar` | `bool` | `true` | Show/hide the title bar |
| `TitleBarHeight` | `int` | `30` | Title bar height in pixels |
| `TitleCharacterCasing` | `CharacterCasing` | `Normal` | Title text casing |
| `TitleAlignment` | `HorizontalAlignment` | `Stretch` | Title text alignment |
| `ShowIconOnTitleBar` | `bool` | `true` | Show window icon |
| `IconWidth` / `IconHeight` | `double` | `20` | Icon dimensions |
| `ShowMinButton` | `bool` | `true` | Show minimize button |
| `ShowMaxRestoreButton` | `bool` | `true` | Show maximize/restore button |
| `ShowCloseButton` | `bool` | `true` | Show close button |
| `SaveWindowPosition` | `bool` | `false` | Persist window placement (in `user.config`, or in a JSON file with `WindowPlacementSettings="{x:Static ...}"` set to a `JsonFileWindowPlacementSettings`) |
| `IsFullScreen` | `bool` | `false` | Cover the whole monitor, taskbar included; `FullScreenKey` (such as F11) toggles and Escape leaves |
| `WindowTransitionsEnabled` | `bool` | `false` | Enable content transitions |
| `IsWindowDraggable` | `bool` | `true` | Allow window dragging |
| `UseNoneWindowStyle` | `bool` | `false` | Hide title bar entirely |
| `OverlayBrush` | `Brush` | - | Dialog overlay brush |
| `OverlayOpacity` | `double` | `0.7` | Overlay opacity |

### Overlay Methods

```csharp
// Show dimming overlay (for dialogs)
await myWindow.ShowOverlayAsync();

// Hide overlay
await myWindow.HideOverlayAsync();

// Focus management
myWindow.StoreFocus(currentElement);
myWindow.RestoreFocus();
```

---

## 🔄 TransitioningContentControl

Animates content changes with configurable transition effects.

### Usage

```xml
<theming:TransitioningContentControl
    Transition="Left"
    Content="{Binding CurrentView}" />
```

### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Transition` | `TransitionType` | `Default` | Animation type |
| `IsTransitioning` | `bool` | `false` | Read-only: currently animating |
| `RestartTransitionOnContentChange` | `bool` | `false` | Restart if same content set again |

### TransitionType Values

| Value | Description |
|-------|-------------|
| `Default` | Default behavior |
| `Normal` | Cross-fade |
| `Up` | Slide up |
| `Down` | Slide down |
| `Left` | Slide left |
| `Right` | Slide right |
| `LeftReplace` | Slide left with replacement |
| `RightReplace` | Slide right with replacement |
| `Custom` | User-defined visual states |

### Events

| Event | Description |
|-------|-------------|
| `TransitionCompleted` | Fires when transition animation finishes |

---

## 🎨 ThemeSelector

Dropdown selector for switching between Light and Dark themes.

### Usage

```xml
<theming:ThemeSelector
    RenderColorIndicatorType="Square" />
```

### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `RenderColorIndicatorType` | `RenderColorIndicatorType` | `Square` | Indicator shape (Square or Circle) |
| `SelectedKey` | `string` | - | Currently selected theme name |

---

## 🌈 AccentColorSelector

Dropdown selector for switching accent colors.

### Usage

```xml
<theming:AccentColorSelector
    RenderColorIndicatorType="Circle" />
```

### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `RenderColorIndicatorType` | `RenderColorIndicatorType` | `Square` | Indicator shape |
| `SelectedKey` | `string` | - | Currently selected accent color name |

---

## 🪟 Follow the Windows theme

`WindowsThemeSync` makes the application follow the Windows light/dark app mode, accent color and high contrast, and keeps following them while the app runs. While a Windows contrast theme is on, the application switches to a high-contrast theme built from the Windows system colors.

```csharp
using Atc.Wpf.Theming;
using Atc.Wpf.Theming.Helpers;

WindowsThemeSync.Mode = WindowsThemeSyncMode.All;
```

Picking a theme in `ThemeSelector` or an accent in `AccentColorSelector` stops following that part. See `WindowsThemeSync_Readme.md` for details.

---

## ✨ The Classic and the Fluent look

Atc's controls come in two looks. **Classic** is Atc's own look and the default. **Fluent** is the look of Windows 11:
rounded corners, Segoe UI Variable, 32 px high controls with 14 px text, and an accent line under the input that has
the focus. The colors come from the theme in both looks, so themes, accents, `WindowsThemeSync` and high contrast work
the same.

An app opts in by merging the `Styles/Fluent.xaml` of Atc.Wpf.Theming, Atc.Wpf.Controls and Atc.Wpf.Components instead
of `Styles/Default.xaml` and the two `Styles/Controls.xaml`, in that order:

```xml
<ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Theming;component/Styles/Fluent.xaml" />
<ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Controls;component/Styles/Fluent.xaml" />
<ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Components;component/Styles/Fluent.xaml" />
```

`AtcLooks` (namespace `Atc.Wpf.Theming.Theming`) gives these dictionaries per look (`GetStyleDictionaries`), tells the
look in force (`GetLook`, `FindLook`), lets a view that merges a dictionary of its own follow the look (`FollowLook`)
and switches a running app to the other look (`Apply`). See
[AtcLooks: the Classic and the Fluent look](../../src/Atc.Wpf.Theming/Theming/AtcLooks_Readme.md) for the dictionaries,
the `AtcApps.Brushes.Fluent.*` color keys, the sizes and fonts, high contrast, and what stays Classic.

---

## 💾 Try a look, then keep it or undo it

The theme, accent and language selectors change the app as soon as the user picks. `AppearanceSnapshot` holds the look
of the app at one moment (the theme, the Windows settings it follows, the language and the format of numbers and dates),
so a settings dialog with Cancel needs no fields and restore code of its own:

```csharp
using Atc.Wpf.Theming.Helpers;

// When the settings dialog opens
var before = AppearanceSnapshot.Capture();

// Cancel: back to the look before the preview
before.Apply();

// Save: what to keep
var chosen = AppearanceSnapshot.Capture();
settings.ThemeBase = chosen.BaseColorScheme;      // "Dark"
settings.ThemeAccent = chosen.ColorScheme;        // "Blue"
settings.Language = chosen.UiCulture?.Name;       // "da-DK"
```

At start-up, a snapshot made from saved settings applies only what it holds; a `null` value is left as it is:

```csharp
new AppearanceSnapshot
{
    BaseColorScheme = settings.ThemeBase,
    ColorScheme = settings.ThemeAccent,
    UiCulture = new CultureInfo(settings.Language),
}.Apply();
```

| Property | Applied as |
|----------|------------|
| `BaseColorScheme`, `ColorScheme` (`ThemeName`) | The theme of `Application.Current`; a theme made from a Windows accent comes back as it was captured; an unknown theme is traced and left |
| `ThemeSync` | `WindowsThemeSync.Mode`, after the theme |
| `FormatCulturePolicy` | `CultureManager.FormatCulturePolicy` |
| `UiCulture` | `CultureManager.UiCulture` |
| `FormatCulture` | `CultureManager.SetBackendCulture`, only under `FormatCulturePolicy.Fixed` (the other policies make it from the language or Windows' regional format) |

What is already so is left alone, so `Apply` raises no change events for it. Called from another thread, it hands the
work to the application's thread.

---

## 🚦 Status colors

Every theme, also one made from the Windows accent or for high contrast, has a brush for each status, with a brush for
the text on it. Each status brush reads both as a fill with its foreground on it and as text on the theme background
(at least 4.5:1 in every theme).

| Brush | On it | Light theme | Dark theme | Use |
|-------|-------|-------------|------------|-----|
| `AtcApps.Brushes.Danger` | `AtcApps.Brushes.DangerForeground` | `#C82333` | `#DC3545` | An action that cannot be undone |
| `AtcApps.Brushes.Success` | `AtcApps.Brushes.SuccessForeground` | `#0F7B0F` | `#6CCB5F` | A status that went well |
| `AtcApps.Brushes.Warning` | `AtcApps.Brushes.WarningForeground` | `#9D5D00` | `#FCE100` | A status that needs attention |
| `AtcApps.Brushes.Info` | `AtcApps.Brushes.InfoForeground` | `#005FB7` | `#60CDFF` | A neutral status or a hint |

```xml
<TextBlock Foreground="{DynamicResource AtcApps.Brushes.Warning}" Text="{Binding Path=NoNewFilesText}" />

<Border Background="{DynamicResource AtcApps.Brushes.Success}" CornerRadius="4">
    <TextBlock Foreground="{DynamicResource AtcApps.Brushes.SuccessForeground}" Text="Online" />
</Border>
```

The colors are also keys of `AtcApps.Colors.*` and of `AtcAppsBrushKeyType` / `AtcAppsColorKeyType`.

---

## 🔤 Headings, captions and secondary text

Text styles so that titles and small print have the same size and dimming in every view and every app:

| Style | Font size key | Size | Look | Use |
|-------|---------------|------|------|-----|
| `AtcApps.Styles.TextBlock.Heading` | `AtcApps.Font.Size.Heading` | 20 | SemiBold, wraps | The title of a view or a page |
| `AtcApps.Styles.TextBlock.Subheading` | `AtcApps.Font.Size.Subheading` | 16 | SemiBold, wraps | The title of a section |
| `AtcApps.Styles.TextBlock.Caption` | `AtcApps.Font.Size.Caption` | 11 | `AtcApps.Brushes.SecondaryText`, wraps | A hint, or a detail under a tile |

`AtcApps.Brushes.SecondaryText` (and `AtcApps.Colors.SecondaryText`) is the text color for what says less than the
text around it, at any size. Instead of `Opacity`, it stays readable: at least 4.5:1 on the theme background in every
theme, also one made from the Windows accent, and the full text color in a high-contrast theme.

| Brush | Light theme | Dark theme |
|-------|-------------|------------|
| `AtcApps.Brushes.SecondaryText` | `#5F5F5F` | `#B4B4B4` |

```xml
<TextBlock Style="{StaticResource AtcApps.Styles.TextBlock.Heading}" Text="{atcTranslation:Resx ResxName=MyApp.Resources.Word, Key=Findings}" />
<TextBlock Style="{StaticResource AtcApps.Styles.TextBlock.Caption}" Text="{Binding Path=OperationText}" />
<TextBlock Foreground="{DynamicResource AtcApps.Brushes.SecondaryText}" Text="{Binding Path=Hint}" />
```

In the Fluent look the heading is in `AtcApps.Fonts.Family.Display` (Segoe UI Variable Display), the caption is 12 and
in `AtcApps.Brushes.Fluent.TextSecondary`, and the content text is 14.

Change a size for the whole app by setting the font size key in `App.xaml`, after Atc's styles.

---

## 🎨 WellKnownColorSelector

ComboBox with the full WPF named color palette. Supports basic or extended colors.

### Usage

```xml
<theming:WellKnownColorSelector
    UseOnlyBasicColors="False"
    ShowHexCode="True"
    SelectedKey="{Binding SelectedColor, Mode=TwoWay}" />
```

### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `DropDownFirstItemType` | `DropDownFirstItemType` | `None` | First item: None, Blank, PleaseSelect, IncludeAll |
| `RenderColorIndicatorType` | `RenderColorIndicatorType` | `Square` | Indicator shape |
| `ShowHexCode` | `bool` | `true` | Display hex codes |
| `UseOnlyBasicColors` | `bool` | `false` | Show 16 basic colors vs. extended palette |
| `DefaultColorName` | `string` | `""` | Default color selection |
| `SelectedKey` | `string` | - | Two-way bindable selected color name |

### Events

| Event | Description |
|-------|-------------|
| `SelectorChanged` | Fires when color selection changes |

---

## 🔤 FontIcon

Renders a glyph from a font family as an icon.

### Usage

```xml
<theming:FontIcon Glyph="&#xE001;" FontFamily="Segoe MDL2 Assets" />
```

---

## 📐 PathIcon

Renders a vector path (WPF Geometry) as an icon.

### Usage

```xml
<theming:PathIcon Data="M10,10 L20,20 L10,30 Z" Foreground="Blue" />
```

---

## 🖼️ MultiFrameImage

Intelligently selects the best frame from multi-frame images (ICO, TIF) based on rendering size.

### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `MultiFrameImageMode` | `MultiFrameImageMode` | `ScaleDownLargerFrame` | Frame selection strategy |

---

## 💬 NiceDialogBox

Preconfigured dialog window (centered, no taskbar, no min/max buttons) inheriting from NiceWindow.

### Usage

```csharp
var dialog = new NiceDialogBox
{
    Content = new MyDialogContent(),
    Width = 400,
    Height = 300
};
dialog.ShowDialog();
```

---

## 🔧 WindowCommands

Specialized toolbar for hosting action buttons in the window title bar.

### Usage

```xml
<theming:NiceWindow.RightWindowCommands>
    <theming:WindowCommands ShowSeparators="True">
        <Button Content="Settings" />
        <Button Content="Help" />
    </theming:WindowCommands>
</theming:NiceWindow.RightWindowCommands>
```

### Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Theme` | `string` | `"Light"` | Active theme |
| `ShowSeparators` | `bool` | `true` | Show dividers between items |
| `ShowLastSeparator` | `bool` | `true` | Show separator after last item |
| `SeparatorHeight` | `double` | `15` | Separator height in pixels |

---

## 📝 Notes

- All controls automatically respond to theme changes via `ThemeManager`
- Atc's themes reach the theme manager through `AtcAppsLibraryThemeProvider`, registered the first time Atc's theme resources load or `AtcAppsLibraryThemeProvider.Instance` is touched. A registration that fails (the theme manager's themes shown in a list on another UI thread, such as a splash screen's, while they are added) is written to the trace and tried again: by `AtcAppsLibraryThemeProvider.EnsureRegistered()`, which tells whether Atc's themes are registered, and by the next load of the theme resources. It no longer breaks the type for the rest of the process
- Selectors respond to `CultureManager.UiCultureChanged` for localization
- NiceWindow integrates with the Flyout system from `Atc.Wpf.Controls`
- Standard WPF controls (Button, TextBox, etc.) are automatically themed when `Atc.Wpf.Theming/Styles/Default.xaml` is merged, or `Atc.Wpf.Theming/Styles/Fluent.xaml` for the Fluent look
- The clear button of the themed `TextBox`, `ComboBox` and `PasswordBox` (`TextBoxHelper.ClearTextButton`) shows only when there is something to clear; while the field is empty, read-only or disabled it is hidden, with its place kept so nothing moves

## 🎮 Sample Application

See the theming samples in the Atc.Wpf.Sample application under **Wpf.Theming** for interactive examples of all themed controls, NiceWindow configurations, and color selectors. **Theme > Appearance snapshot** previews another theme, accent and language and applies the snapshot on Cancel; **Misc > TextBlock** shows the heading, subheading and caption styles and the secondary text brush. The **Fluent look** check box beside the theme selectors of the sample explorer shows every sample in the Fluent look.
