namespace Atc.Wpf.Navigation;

/// <summary>
/// Lets a view model decide whether <see cref="NavigationService"/> keeps it when the user leaves it.
/// </summary>
/// <remarks>
/// A kept view model stays with its history entry: <see cref="INavigationService.GoBack"/> and
/// <see cref="INavigationService.GoForward"/> show the same instance again, with its input, filters and loaded data, and
/// <see cref="INavigationService.NavigateTo(Type, NavigationParameters?)"/> shows it again for the same parameters
/// (see <see cref="INavigationTarget"/>). A view model that is not kept gets a new instance from the factory each time.
/// View models that don't implement this interface follow <see cref="NavigationService.KeepAliveByDefault"/>, which is
/// <see langword="true"/>.
/// </remarks>
public interface INavigationKeepAlive
{
    /// <summary>
    /// Gets a value indicating whether the view model is kept when the user leaves it. Read after
    /// <see cref="INavigationAware.OnNavigatedFrom"/>, so it can depend on the view model's state at that moment.
    /// </summary>
    bool KeepAlive { get; }
}