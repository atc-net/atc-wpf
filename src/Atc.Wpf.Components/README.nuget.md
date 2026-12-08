# Atc.Wpf.Components

Composite components built from the controls and form fields: dialogs (`InfoDialogBox`, `QuestionDialogBox`, `InputDialogBox`, `InputFormDialogBox`, `ExceptionDialog` and `UnhandledExceptions.Install` for unhandled exceptions, `ConfirmAction`, the same dialogs inside the window with `InWindowDialogService`, the `KeyboardShortcutsSheet`), viewers (`JsonViewer`, `TerminalViewer`), flyouts, toast notifications with a history and tray icon, the `SplashWindow` start-up splash (Atc's looks or the app's own, also on a thread of its own), application monitoring, printing, `DualListSelector`, the `Toolbox` to drag new items from, the `LayersPanel` and the zoom browser.

Part of [ATC.Net WPF](https://github.com/atc-net/atc-wpf), a set of WPF libraries for building MVVM desktop applications on .NET 10 (Windows).

## Installation

```shell
dotnet add package Atc.Wpf.Components
```

For the MVVM base classes and the `[ObservableProperty]` / `[RelayCommand]` / `[DependencyProperty]` source generators, also reference [Atc.XamlToolkit](https://www.nuget.org/packages/Atc.XamlToolkit) and [Atc.XamlToolkit.Wpf](https://www.nuget.org/packages/Atc.XamlToolkit.Wpf) directly; the generators do not flow through package dependencies.

## Usage

Merge the styles into `App.xaml`:

```xml
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml" />
            <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Controls;component/Styles/Controls.xaml" />
            <ResourceDictionary Source="pack://application:,,,/Atc.Wpf.Components;component/Styles/Controls.xaml" />
        </ResourceDictionary.MergedDictionaries>
    </ResourceDictionary>
</Application.Resources>
```

The Theming and Controls dictionaries are required, as for Atc.Wpf.Controls. The Components dictionary holds the styles of the flyouts, toast notifications and `DualListSelector`.

```csharp
var dialog = new InfoDialogBox(ownerWindow, "Save Complete", "Your document has been saved.");
dialog.ShowDialog();
```

## Documentation

- [Atc.Wpf.Components overview](https://github.com/atc-net/atc-wpf/blob/main/src/Atc.Wpf.Components/README.md)
- [Components guide](https://github.com/atc-net/atc-wpf/blob/main/docs/Components/%40Readme.md)
- [Documentation site](https://atc-net.github.io/atc-wpf/)
- [Repository README](https://github.com/atc-net/atc-wpf#readme)
- [Sample application](https://github.com/atc-net/atc-wpf/tree/main/sample/Atc.Wpf.Sample) - a control explorer showing every control with its XAML and code
