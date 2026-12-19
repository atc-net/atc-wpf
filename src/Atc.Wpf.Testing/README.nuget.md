# Atc.Wpf.Testing

Test WPF views without a screen: run test code on STA threads (`StaRunner`), show a view in a themed window off the screen (`OffScreenHost`), or an app's own window built with its `App.xaml` (`OffScreenApplication`, `OffScreenHost.ShowWindow`), let it settle, find its parts, see what UI Automation sees, save a picture, catch binding errors (`BindingTraceCapture`), send key presses (`KeyPress`), probe for leaks (`ControlLeakProbe`) and answer a view model's questions without a window (`TestDialogService`). It handles the WPF traps every test project runs into: parallel first use that deadlocks, views built on two threads at once that fail in WPF's resource package, a test host that does not exit, a theme that belongs to one thread. And it checks an app's XAML files as text (`XamlRules`): no literal text instead of a translation, no translation key that does not exist, no group box inside a group box, no dialog larger than the main window.

Part of [ATC.Net WPF](https://github.com/atc-net/atc-wpf), a set of WPF libraries for building MVVM desktop applications on .NET 10 (Windows). It works with any test framework.

## Installation

```shell
dotnet add package Atc.Wpf.Testing
```

## Usage

```csharp
[Fact]
public void The_save_button_is_off_until_the_form_is_valid()
    => StaRunner.Run(() =>
    {
        var viewModel = new SettingsViewModel();
        using var capture = BindingTraceCapture.Start();
        using var host = OffScreenHost.Show(new SettingsView { DataContext = viewModel }, new OffScreenHostOptions { ThemeBaseColor = "Dark" });

        Assert.False(host.Find<Button>("SaveButton").IsEnabled);

        viewModel.Name = "Kitchen";
        host.Settle();

        Assert.True(host.Find<Button>("SaveButton").IsEnabled);
        capture.ThrowIfAny();
    });
```

## Documentation

- [Atc.Wpf.Testing overview](https://github.com/atc-net/atc-wpf/blob/main/src/Atc.Wpf.Testing/Readme.md)
- [Documentation site](https://atc-net.github.io/atc-wpf/)
- [Repository README](https://github.com/atc-net/atc-wpf#readme)