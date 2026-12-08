# ValueConverters in Atc.Wpf.Theming

## 🧹 Usage

Each converter has a shared `Instance`. The converters are in the `atc` XAML namespace, so use them with `x:Static`:

```xml
<Border
    xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
    CornerRadius="{Binding CornerRadius, RelativeSource={RelativeSource TemplatedParent},
        Converter={x:Static atc:CornerRadiusFilterValueConverter.Instance},
        ConverterParameter={x:Static atc:RadiusType.Top}}" />
```

`CornerRadiusBindingValueConverter`, `CornerRadiusFilterValueConverter` and `TreeViewMarginValueConverter` have settings
(`IgnoreRadius`, `Filter`, `Length`). Never change them on the shared `Instance`: give the corner per binding as the
`ConverterParameter`, or declare your own instance as a resource
(`<atc:CornerRadiusFilterValueConverter x:Key="TopCorners" Filter="Top" />`).

See [ValueConverters in Atc.Wpf](../../Atc.Wpf/ValueConverters/@Readme.md#-usage) for more on using converters.

## 🔄 ValueConverters

| Category                  | Type                                                     | Convert Examples                        | ConvertBack Examples                    |
| ------------------------- | -------------------------------------------------------- | --------------------------------------- | --------------------------------------- |
|                           | ColorToNameValueConverter                                |                                         | Not supported                           |
|                           | CornerRadiusBindingValueConverter                        |                                         | DependencyProperty.UnsetValue           |
|                           | CornerRadiusFilterValueConverter                         |                                         | DependencyProperty.UnsetValue           |
|                           | IsNiceWindowValueConverter                               | NiceWindow -> true, Window -> false     | DependencyProperty.UnsetValue           |
|                           | TreeViewMarginValueConverter                             |                                         | DependencyProperty.UnsetValue           |
