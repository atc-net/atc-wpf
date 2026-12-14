namespace Atc.Wpf.Navigation;

/// <summary>
/// Lets a view model clean up when <see cref="NavigationService"/> lets it go.
/// </summary>
/// <remarks>
/// The service never disposes a view model itself: the factory may hand out instances it shares, such as singletons
/// from a DI container. A view model that holds resources implements this interface and releases them (or disposes
/// itself) in <see cref="OnNavigationReleased"/>. A view model the factory can hand out again (a singleton) must stay
/// usable after it is released: it cleans up there and starts again in <see cref="INavigationAware.OnNavigatedTo"/>, and
/// doesn't dispose itself.
/// </remarks>
public interface INavigationReleasable
{
    /// <summary>
    /// Called once when the service no longer holds the view model: it is not the current view model and no history entry
    /// keeps it. That happens when the user leaves a view model that is not kept, when <c>NavigateTo</c> drops the forward
    /// history, and on <see cref="INavigationService.ClearHistory"/>. Called after <see cref="INavigationService.Navigated"/>.
    /// </summary>
    void OnNavigationReleased();
}