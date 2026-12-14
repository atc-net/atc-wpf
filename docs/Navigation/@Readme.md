# Navigation Framework

The **Atc.Wpf** library provides a ViewModel-based navigation framework with history support, navigation guards, and parameter passing.

## Features

| Component | Namespace | Description |
|---|---|---|
| `INavigationService` | Atc.Wpf.Navigation | Service interface for ViewModel-based navigation with back/forward history |
| `NavigationService` | Atc.Wpf.Navigation | Default implementation using a factory delegate for ViewModel creation |
| `INavigationAware` | Atc.Wpf.Navigation | Interface for ViewModels that receive `OnNavigatedTo` / `OnNavigatedFrom` callbacks |
| `INavigationGuard` | Atc.Wpf.Navigation | Interface for ViewModels that can block navigation (e.g. unsaved changes) |
| `INavigationKeepAlive` | Atc.Wpf.Navigation | Interface for ViewModels that decide whether they are kept when left (`KeepAlive`) |
| `INavigationTarget` | Atc.Wpf.Navigation | Interface for kept ViewModels that decide whether they show the page a navigation asks for |
| `INavigationReleasable` | Atc.Wpf.Navigation | Interface for ViewModels that clean up when the service lets them go (`OnNavigationReleased`) |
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

Each navigation that doesn't show a kept ViewModel (see below) asks the factory for a new ViewModel before anything changes. When the factory throws, or returns `null` (an `InvalidOperationException`), the exception reaches the caller and nothing has changed: the current ViewModel stays current and is not told it was left (`OnNavigatedFrom`), and the back and forward history are as before.

A navigation back or forward to a kept ViewModel doesn't ask the factory, so it works also while the factory would fail.

## Kept ViewModels

A ViewModel the user leaves is kept by its history entry, so its input, filters and loaded data are there when the user comes back:

- `GoBack` and `GoForward` show the same instance again and call `OnNavigatedTo` with that entry's parameters.
- `NavigateTo` shows a kept instance again when it was navigated to with the same type and the same parameters (the same keys with equal values): the current one, or one kept in the back or forward history. A `NavigationView` pane item that is clicked again shows the same ViewModel.
- Navigating to the page that is shown already adds no history entry. Its guard is asked as for any navigation (a page with unsaved changes stays as it is); when it allows it, the ViewModel gets `OnNavigatedFrom` and then `OnNavigatedTo` with the new parameters (they stay in pairs), and `Navigated` is raised with the same ViewModel as previous and current.
- A navigation to the same type with other parameters (`Details` for item 1, then item 2) makes a new ViewModel, so Back goes to item 1.

```csharp
// Not kept: a new ViewModel each time, as before
public class DetailsViewModel : ViewModelBase, INavigationKeepAlive
{
    public bool KeepAlive => false; // read after OnNavigatedFrom, so it can depend on the state
}

// Shows other parameters in place (a search page): the same instance, no new history entry
public class SearchViewModel : ViewModelBase, INavigationTarget, INavigationAware
{
    public bool IsNavigationTarget(NavigationParameters? parameters) => true;

    public void OnNavigatedTo(NavigationParameters? parameters) => Query = parameters?.GetValue<string>("Query");

    public void OnNavigatedFrom() { }
}
```

Set `NavigationService.KeepAliveByDefault = false` to keep only the ViewModels that ask for it (`INavigationKeepAlive.KeepAlive` is `true`); the others are made anew on every navigation. Kept ViewModels stay in memory while their history entry exists: a page that holds a lot of data can opt out, or the app can call `ClearHistory`.

### Releasing ViewModels

The service never disposes a ViewModel itself: the factory may hand out shared instances, such as singletons from a DI container. A ViewModel that holds resources implements `INavigationReleasable`; `OnNavigationReleased` is called once when the service no longer holds it (not current and kept by no history entry):

- when the user leaves a ViewModel that is not kept,
- when `NavigateTo` drops the forward history,
- on `ClearHistory`, for the ViewModels the history kept (the current one is released when the user leaves it).

It is called after `Navigated` (also when a `Navigated` or `PropertyChanged` handler throws), and not for a ViewModel that is shown again meanwhile (for example by a `Navigated` handler, or because the factory hands out the same instance). When a release throws, the navigation is done, the other ViewModels are still released, and the exception reaches the caller.

A ViewModel the factory can hand out again (a singleton) is released each time the service lets it go and is then shown again: it must not dispose itself in `OnNavigationReleased`, but clean up there and start again in `OnNavigatedTo`. Dispose in `OnNavigationReleased` only when the factory makes a new instance each time:

```csharp
public class MonitorViewModel : ViewModelBase, INavigationReleasable, IDisposable
{
    public void OnNavigationReleased() => Dispose();

    public void Dispose() => timer.Dispose();
}
```

## Responding to Navigation Events

`NavigationService` raises `PropertyChanged` for `CanGoBack`, `CanGoForward` and `CurrentViewModel` (before `Navigated`, and also on `ClearHistory`), so Back and Forward buttons can bind to them.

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
