# Atc.Wpf

Core library of the ATC.Net WPF stack: the `GridEx` layout (minimum, maximum and shared size groups in its text) and `PanelEx`, value converters, helpers, attached behaviors, animation, view-model navigation, hotkeys and keyboard shortcut descriptions, and translation/culture infrastructure (the app's language and format culture followed everywhere). Also `UiResponsivenessWatch` for a hanging UI thread, `IdleAutoHide` for overlays, `RecentItemsStore` for recent paths, `SplashProgress` for start-up progress, `ApplicationRestart` and `BindingErrorTrace`. The other `Atc.Wpf.*` packages build on it; the other layout panels (`AutoGrid`, `FlexPanel`, `StaggeredPanel`, ...) and the controls are in [Atc.Wpf.Controls](https://www.nuget.org/packages/Atc.Wpf.Controls).

Part of [ATC.Net WPF](https://github.com/atc-net/atc-wpf), a set of WPF libraries for building MVVM desktop applications on .NET 10 (Windows).

## Installation

```shell
dotnet add package Atc.Wpf
```

For the MVVM base classes and the `[ObservableProperty]` / `[RelayCommand]` / `[DependencyProperty]` source generators, also reference [Atc.XamlToolkit](https://www.nuget.org/packages/Atc.XamlToolkit) and [Atc.XamlToolkit.Wpf](https://www.nuget.org/packages/Atc.XamlToolkit.Wpf) directly; the generators do not flow through package dependencies.

## Usage

The layouts, helpers and value converters need no resource dictionaries. XAML namespaces:

| Prefix | Namespace | Contains |
|--------|-----------|----------|
| `atc` | `https://github.com/atc-net/atc-wpf/tree/main/schemas` | `GridEx`, `PanelEx`, media, animation, helpers, markup extensions, drag and drop |
| `atcValueConverters` | `https://github.com/atc-net/atc-wpf/tree/main/schemas/value-converters` | Value converters |
| `atcTranslation` | `https://github.com/atc-net/atc-wpf/tree/main/schemas/translations` | Translation markup extensions |

```xml
<Window xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas">
    <atc:GridEx Rows="Auto,Auto,*" Columns="Auto,*">
        <TextBlock Grid.Row="0" Grid.Column="0" Text="Name:" />
        <TextBox Grid.Row="0" Grid.Column="1" />
    </atc:GridEx>
</Window>
```

Every value converter has a shared `Instance`, used with `x:Static` (nothing to declare in the resources):

```xml
<Window xmlns:atcValueConverters="https://github.com/atc-net/atc-wpf/tree/main/schemas/value-converters">
    <StackPanel
        Visibility="{Binding IsVisible,
            Converter={x:Static atcValueConverters:BoolToVisibilityVisibleValueConverter.Instance}}" />
</Window>
```

## Documentation

- [Atc.Wpf overview](https://github.com/atc-net/atc-wpf/blob/main/src/Atc.Wpf/README.md)
- [Layouts](https://github.com/atc-net/atc-wpf/blob/main/docs/Layouts/%40Readme.md)
- [MVVM guide](https://github.com/atc-net/atc-wpf/blob/main/docs/Mvvm/%40Readme.md)
- [Value converters](https://github.com/atc-net/atc-wpf/blob/main/src/Atc.Wpf/ValueConverters/%40Readme.md)
- [Documentation site](https://atc-net.github.io/atc-wpf/)
- [Repository README](https://github.com/atc-net/atc-wpf#readme)
- [Sample application](https://github.com/atc-net/atc-wpf/tree/main/sample/Atc.Wpf.Sample) - a control explorer showing every control with its XAML and code
