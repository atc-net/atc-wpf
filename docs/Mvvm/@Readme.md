# 🧱 MVVM in WPF

Windows Presentation Foundation (WPF) fully supports the **Model-View-ViewModel (MVVM)** pattern, which promotes a clear separation of concerns between the UI and business logic.

The MVVM infrastructure used with **Atc.Wpf** comes from [Atc.XamlToolkit](https://github.com/atc-net/atc-xaml-toolkit), providing a robust foundation for implementing MVVM effectively, reducing boilerplate code and simplifying development.

## ⚙️ Features

The MVVM infrastructure is provided by the **Atc.XamlToolkit** and **Atc.XamlToolkit.Wpf** packages, which you add to your project directly (`Atc.Wpf` does not depend on them):

| 🧩 Component             | 📦 Source Namespace       | 📋 Description                                                                 |
|---------------------------|---------------------------|--------------------------------------------------------------------------------|
| `ViewModelBase`           | Atc.XamlToolkit.Mvvm      | A base class for ViewModels.                                                   |
| `MainWindowViewModelBase` | Atc.XamlToolkit.Mvvm      | A base class for the main window ViewModel.                                    |
| `ViewModelDialogBase`     | Atc.XamlToolkit.Mvvm      | A base class for dialog ViewModels.                                            |
| `ObservableObject`        | Atc.XamlToolkit.Mvvm      | A base class for observable objects implementing `INotifyPropertyChanged`.     |
| `RelayCommand`            | Atc.XamlToolkit.Command   | A command supporting `CanExecute`.                                             |
| `RelayCommand<T>`         | Atc.XamlToolkit.Command   | A command with a generic parameter and `CanExecute`.                           |
| `RelayCommandAsync`       | Atc.XamlToolkit.Command   | An asynchronous command supporting `CanExecute`.                               |
| `RelayCommandAsync<T>`    | Atc.XamlToolkit.Command   | An asynchronous command with a generic parameter and `CanExecute`.             |
| `IRequestClose`           | Atc.XamlToolkit.Mvvm      | A view model that asks its window to close (`ViewModelDialogBase` is one).     |
| `WindowCloser.Source`     | Atc.XamlToolkit.Mvvm      | Attached: closes a plain `Window` when its view model asks.                    |
| `IUiDispatcher`           | Atc.XamlToolkit.Threading | Runs work on the UI thread without the view model naming a dispatcher.        |
| `WpfUiDispatcher`         | Atc.XamlToolkit.Threading | The `IUiDispatcher` for WPF (`Application.Current.Dispatcher`).               |
| `InlineUiDispatcher`      | Atc.XamlToolkit.Threading | The `IUiDispatcher` for unit tests: runs the work on the calling thread.      |

📖 For detailed information about source generators and commands, refer to the [ViewModel Source Generation documentation](../SourceGenerators/ViewModel.md).

🔁 Migrating an existing project from hand-rolled `INotifyPropertyChanged` / `RelayCommand` boilerplate? See the [Migration guide](Migration.md).

📦 For more information about the MVVM infrastructure, see the [Atc.XamlToolkit repository](https://github.com/atc-net/atc-xaml-toolkit).

---

### 🚀 Getting started using `ViewModelBase`

Below is a simple example demonstrating how to create a ViewModel using `ViewModelBase`:

```csharp
public class MyViewModel : ViewModelBase
{
    private string myProperty;

    public string MyProperty
    {
        get => myProperty;
        set
        {
            if (myProperty == value)
            {
                return;
            }

            myProperty = value;
            RaisePropertyChanged();
        }
    }
}
```

### 🚪 Closing a dialog from its view model

A `ViewModelDialogBase` calls `RequestClose(dialogResult)`. A `NiceWindow` or `NiceDialogBox` with that view model as
its `DataContext` closes, with the result when it is modal (`NiceWindow.ClosesOnRequest`, on by default); a plain
`Window` needs `WindowCloser.Source`. See "Closing from the View Model" in
`src/Atc.Wpf.Theming/Controls/Windows/NiceWindow_Readme.md`.

```csharp
public sealed partial class RenameViewModel : ViewModelDialogBase
{
    [RelayCommand]
    private void Ok() => RequestClose(dialogResult: true);
}
```

### 🧵 Updating the UI from another thread

A view model that loads data in the background takes an `IUiDispatcher` and updates its bound collections through
it. Register `WpfUiDispatcher` in the app, and give the view model an `InlineUiDispatcher` in unit tests.
`[RelayCommand(AutoSetIsBusy = true)]` sets `IsBusy` through the view model's `IUiDispatcher` when it has one.

```csharp
services.AddSingleton<IUiDispatcher, WpfUiDispatcher>();

public sealed partial class CamerasViewModel(
    IUiDispatcher uiDispatcher,
    ICameraRepository repository) : ViewModelBase
{
    public ObservableCollection<Camera> Cameras { get; } = [];

    [RelayCommand(AutoSetIsBusy = true)]
    private async Task LoadAsync(CancellationToken cancellationToken)
    {
        var cameras = await repository.GetAllAsync(cancellationToken).ConfigureAwait(false);

        await uiDispatcher.InvokeAsync(
            () =>
            {
                Cameras.Clear();
                foreach (var camera in cameras)
                {
                    Cameras.Add(camera);
                }
            },
            cancellationToken: cancellationToken);
    }
}
```

Without a UI, and once the application's dispatcher has begun to shut down, `WpfUiDispatcher` runs the work on the
calling thread. Work that touches objects tied to the UI thread (a `WriteableBitmap`, a collection a `DataGrid` shows
through its collection view) can then throw at exit; stop the background work when the view closes. The toolkit's
[UI dispatcher page](https://github.com/atc-net/atc-xaml-toolkit/blob/main/docs/Threading/Readme.md) has the rules.