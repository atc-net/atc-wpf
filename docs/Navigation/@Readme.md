# Navigation Framework

The **Atc.Wpf** library provides a ViewModel-based navigation framework with history support, navigation guards, and parameter passing.

## Features

| Component | Namespace | Description |
|---|---|---|
| `INavigationService` | Atc.Wpf.Navigation | Service interface for ViewModel-based navigation with back/forward history |
| `NavigationService` | Atc.Wpf.Navigation | Default implementation using a factory delegate for ViewModel creation |
| `INavigationAware` | Atc.Wpf.Navigation | Interface for ViewModels that receive `OnNavigatedTo` / `OnNavigatedFrom` callbacks |
| `INavigationGuard` | Atc.Wpf.Navigation | Interface for ViewModels that can block navigation (e.g. unsaved changes) |
| `NavigationParameters` | Atc.Wpf.Navigation | Dictionary-based parameter bag with typed `GetValue<T>` and fluent `WithParameter` |
| `NavigationHistory` | Atc.Wpf.Navigation | Back/forward stack management |

## Basic Navigation

```csharp
// Create the service with a ViewModel factory (typically from your DI container)
INavigationService navigationService = new NavigationService(
    type => serviceProvider.GetRequiredService(type));

// Navigate to a ViewModel
navigationService.NavigateTo<HomeViewModel>();

// Navigate with parameters
navigationService.NavigateTo<DetailsViewModel>(
    new NavigationParameters()
        .WithParameter("ItemId", 42)
        .WithParameter("ItemName", "Widget"));

// Back / Forward
navigationService.GoBack();
navigationService.GoForward();
```

## Navigation Awareness

Implement `INavigationAware` to respond to navigation lifecycle events:

```csharp
public class DetailsViewModel : ViewModelBase, INavigationAware
{
    public void OnNavigatedTo(NavigationParameters? parameters)
    {
        var id = parameters?.GetValue<int>("ItemId");
        // Load data...
    }

    public void OnNavigatedFrom()
    {
        // Clean up...
    }
}
```

## Navigation Guards

Implement `INavigationGuard` to conditionally block navigation away from a ViewModel:

```csharp
public class SettingsViewModel : ViewModelBase, INavigationGuard
{
    public bool HasUnsavedChanges { get; set; }

    public bool CanNavigateAway() => !HasUnsavedChanges;

    public Task<bool> CanNavigateAwayAsync(CancellationToken ct)
        => Task.FromResult(CanNavigateAway());
}
```

When `CanNavigateAway()` returns `false`, calls to `NavigateTo`, `GoBack`, and `GoForward` return `false` and the current ViewModel remains active.

## When the factory fails

Each navigation (also `GoBack` and `GoForward`) asks the factory for a new ViewModel before anything changes. When the factory throws, or returns `null` (an `InvalidOperationException`), the exception reaches the caller and nothing has changed: the current ViewModel stays current and is not told it was left (`OnNavigatedFrom`), and the back and forward history are as before.

Every navigation, also `GoBack` and `GoForward`, gets a new ViewModel from the factory: a page that should keep its state when the user comes back needs the factory to return the same instance (for example a singleton in the DI container).

## Responding to Navigation Events

Subscribe to the `Navigated` event to update the UI when the current ViewModel changes:

```csharp
navigationService.Navigated += (sender, e) =>
{
    CurrentView = CreateViewForViewModel(e.CurrentViewModel);
};
```

## Navigation shell

`NavigationView` (in `Atc.Wpf.Controls`) is a ready-made shell for the service: set its `NavigationService` and give each pane item a `TargetViewModelType`. It shows the current ViewModel through DataTemplates, selects the matching item after back/forward or code navigation, and keeps the selection when a guard blocks the navigation. See `NavigationView_Readme.md`.

## Sample Application

See **Wpf > Navigation > NavigationService** in the sample application for a working demo that includes parameter passing, navigation guards with unsaved-change detection, and back/forward history, and **Wpf.Controls > Navigation > NavigationView** for the same pages in a NavigationView shell.
