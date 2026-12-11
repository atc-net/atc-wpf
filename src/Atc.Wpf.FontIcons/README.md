# Atc.Wpf.FontIcons

Font-based icon rendering for WPF. Embeds six glyph fonts (Font Awesome 5 and 7, Bootstrap Glyphicons, Material Design Icons, Weather Icons and IcoFont) and exposes them as `TextBlock`-based (`Font*`) and `Image`-based (`Image*`) controls and as value converters, so icons stay crisp at any DPI without bitmap assets.

## What lives here

| Area | Path | Highlights |
|---|---|---|
| Text icon controls | `Font*.cs`, `IcoFont.cs` | `FontAwesomeSolid`, `FontAwesomeRegular`, `FontAwesomeBrand` (and the `...7` versions for Font Awesome 7), `FontBootstrap`, `FontMaterialDesign`, `FontWeather`, `IcoFont`; `Spin`, `FlipOrientation` and `Rotation` on each |
| Image icon controls | `Image*.cs` | `ImageAwesomeSolid`, `ImageAwesomeRegular`, `ImageAwesomeBrand` (and the `...7` versions), `ImageBootstrap`, `ImageMaterialDesign`, `ImageWeather`, `ImageIcoFont`: an `Image` with a frozen, cached `DrawingImage` |
| Icon enums | `Enums/` | One enum per icon set (`FontAwesomeSolid7Type`, `FontMaterialDesignType`, …), the values of the `Icon` property |
| Embedded fonts | `Resources/fonts/` | The six font files |
| Helpers | `FontIconHelper.cs`, `ResourceFontHelper.cs` | Glyph drawings and image sources; the embedded font families, loaded once |
| Value converters | `ValueConverters/` | `FontIconImageSourceValueConverter` and `FontIconDrawingImageValueConverter` (an icon as an `ImageSource`, e.g. for a `MenuItem.Icon`); see [`ValueConverters/@Readme.md`](ValueConverters/@Readme.md) |

## Install

```xml
<PackageReference Include="Atc.Wpf.FontIcons" Version="5.*" />
```

Use a font icon in XAML:

```xml
<Window xmlns:fontIcons="clr-namespace:Atc.Wpf.FontIcons;assembly=Atc.Wpf.FontIcons">
    <StackPanel Orientation="Horizontal">
        <fontIcons:FontAwesomeSolid7 Icon="House" FontSize="24" />
        <fontIcons:ImageMaterialDesign Icon="ContentCopy" Width="20" Height="20" />
    </StackPanel>
</Window>
```

## Docs

- Font icons overview & supported icon sets: [`docs/FontIcons/@Readme.md`](../../docs/FontIcons/@Readme.md)

## Dependencies

- [`Atc.Wpf`](../Atc.Wpf/README.md) — core
