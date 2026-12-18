# 🏷️ DialogHeader

The header of a dialog box: a bar in the theme's second background with an accent line below, showing an icon, a title and a subtitle.

## 🔍 Overview

`DialogHeader` replaces the `Border` + `StackPanel` + `Image` + `TextBlock` that dialogs repeat for their heading. The icon, the title and the subtitle are each shown only when set. Set `Content` instead of the title for a header of your own; the icon stays on the left.

## 📍 Namespace

```csharp
using Atc.Wpf.Theming.Controls;
```

In XAML it is in the `atc` namespace (`xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"`).

## 🚀 Usage

### Icon, title and subtitle

```xml
<DockPanel>
    <atc:DialogHeader
        DockPanel.Dock="Top"
        Title="Hub connection"
        Icon="pack://application:,,,/MyApp;component/Assets/hub.png"
        Subtitle="Choose a discovered hub or enter its URL." />

    <atc:DialogFooter DockPanel.Dock="Bottom">
        <Button atc:DialogFooter.DialogResult="True" Content="OK" IsDefault="True" />
        <Button Content="Cancel" IsCancel="True" />
    </atc:DialogFooter>

    <local:HubConnectionView Margin="20" />
</DockPanel>
```

### Built-in icon or SVG

The icon can be a geometry, such as one of the built-in icons of `Atc.Wpf.Controls` (24 × 24 outlines, drawn in the accent colour):

```xml
<atc:DialogHeader
    Title="Edit project"
    IconGeometry="{x:Static atc:ActionIcons.Edit}" />
```

An SVG file works through the `SvgIcon` markup extension of `Atc.Wpf`, which gives an `ImageSource`:

```xml
xmlns:svg="clr-namespace:Atc.Wpf.Controls.Media.W3cSvg;assembly=Atc.Wpf"

<atc:DialogHeader
    Title="Hub connection"
    Icon="{svg:SvgIcon /MyApp;component/Assets/hub.svg}" />
```

### Bound to the view model

```xml
<atc:DialogHeader
    DockPanel.Dock="Top"
    Title="{Binding ApplicationName}"
    Icon="{Binding Icon}"
    Subtitle="{atcTranslation:Resx ResxName=MyApp.Resources.Word, Key=CheckForUpdates}" />
```

### Own content

```xml
<atc:DialogHeader DockPanel.Dock="Top" Icon="{Binding Icon}">
    <ComboBox ItemsSource="{Binding Projects}" SelectedItem="{Binding Project}" />
</atc:DialogHeader>
```

### In the Fluent look

In the Fluent look (see [AtcLooks](../Theming/AtcLooks_Readme.md)) the header is the title of a Windows 11 content
dialog: no band and no line, on the dialog's own background, 24 from its edges. The title is SemiBold in
`AtcApps.Fonts.Family.Display` at `AtcApps.Font.Size.Heading` (20), the subtitle 14 in
`AtcApps.Brushes.Fluent.TextSecondary`, and the icon is in the accent (`AtcApps.Brushes.AccentBase`). Its style sets:

| Property | Fluent | Classic |
|----------|--------|---------|
| `Background` / `BorderBrush` / `BorderThickness` | `Transparent` / `Transparent` / `0` | `ThemeBackground1` / `Accent` / `0,0,0,1` |
| `Foreground` | `AtcApps.Brushes.Fluent.TextPrimary` | `AtcApps.Brushes.Text` |
| `IconBrush` | `AtcApps.Brushes.AccentBase` | `Accent` |
| `Padding` | `24,24,24,0` | `20,10` |
| `MinHeight` | `0` | `50` |

A value the app sets on the header, such as its own `TitleFontSize`, wins in both looks.

## ⚙️ Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `Title` | `string?` | `null` | The title |
| `Subtitle` | `string?` | `null` | The smaller, dimmed line below the title; hidden when empty |
| `Icon` | `ImageSource?` | `null` | The icon on the left: a bitmap, a `DrawingImage` or an SVG through `SvgIcon`; hidden when not set |
| `IconGeometry` | `Geometry?` | `null` | An icon drawn from outline path data in a 24 × 24 box; shown when `Icon` is not set |
| `IconBrush` | `Brush?` | `Accent` | The stroke of `IconGeometry` |
| `IconSize` | `double` | `32` | Width and height of the icon |
| `TitleFontSize` | `double` | `20` | Font size of the title |
| `Content` | `object?` | `null` | Shown instead of the title and the subtitle |
| `MinHeight` | `double` | `50` | Height of the bar |
| `Padding` | `Thickness` | `20,10` | Space around the icon and the text |
| `Background` / `BorderBrush` / `BorderThickness` | | `ThemeBackground1` / `Accent` / `0,0,0,1` | The bar and its accent line |

## 📝 Notes

- The title and the subtitle have the automation ids `DialogHeaderTitle` and `DialogHeaderSubtitle` (`DialogHeader.TitleAutomationId`, `DialogHeader.SubtitleAutomationId`)
- In XAML, `Icon` takes a pack URI or file path directly; in code, assign an `ImageSource` such as a `BitmapImage`
- The header is not a tab stop

## 🔗 Related Controls

- **DialogFooter** - The matching button footer
- **NiceDialogBox** - The themed dialog window

## 🎮 Sample Application

See the sample under **Wpf.Theming > Window > DialogHeader**.
