# ValueConverters in Atc.Wpf.FontIcons

## 🧹 Usage

Each converter has a shared `Instance`. They share the `atcValueConverters` XAML namespace with the converters of
`Atc.Wpf`, so use them with `x:Static`. The `ConverterParameter` is the foreground brush or the em-size:

```xml
<UserControl
    xmlns:atcValueConverters="https://github.com/atc-net/atc-wpf/tree/main/schemas/value-converters"
    xmlns:fontIcons="clr-namespace:Atc.Wpf.FontIcons;assembly=Atc.Wpf.FontIcons">

    <Image
        Width="16"
        Height="16"
        Source="{Binding Source={x:Static fontIcons:FontMaterialDesignType.Login},
            Converter={x:Static atcValueConverters:FontIconImageSourceValueConverter.Instance},
            ConverterParameter={StaticResource AtcApps.Brushes.ThemeForeground}}" />

</UserControl>
```

Without a parameter they draw with `DefaultBrush` at `DefaultEmSize`: static properties you can set once at start-up
for the whole application.

`FontIconImageSourceValueConverter` gives a vector image in a line-high box at the em-size (the size the bitmap of
`CreateImageSource` has), so it stays sharp on a display scaled above 100 %. An image drawn with a solid colour is
made once per icon, colour and em-size and shared by every binding.

See [ValueConverters in Atc.Wpf](../../Atc.Wpf/ValueConverters/@Readme.md#-usage) for more on using converters.

## 🔄 ValueConverters

| Category                  | Type                                                     | Convert Examples                        | ConvertBack Examples                    |
| ------------------------- | -------------------------------------------------------- | --------------------------------------- | --------------------------------------- |
| FontIcon -> DrawingImage  | FontIconDrawingImageValueConverter                       |                                         |                                         |
| FontIcon -> ImageSource   | FontIconImageSourceValueConverter                        |                                         |                                         |
