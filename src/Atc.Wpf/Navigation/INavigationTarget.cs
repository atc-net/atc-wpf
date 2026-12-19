namespace Atc.Wpf.Navigation;

/// <summary>
/// Lets a kept view model decide whether it is the page a navigation asks for, so
/// <see cref="NavigationService"/> shows it again instead of asking the factory for a new one.
/// </summary>
/// <remarks>
/// <see cref="INavigationService.NavigateTo(Type, NavigationParameters?)"/> looks at the current view model and the
/// view models kept in the history that were navigated to with the same type. Without this interface a kept view model
/// is the target when the parameters hold the same keys with equal values.
/// </remarks>
public interface INavigationTarget
{
    /// <summary>
    /// Determines whether this view model shows the page for the given parameters.
    /// </summary>
    /// <param name="parameters">The parameters of the navigation.</param>
    /// <returns><see langword="true"/> to be shown again for these parameters; otherwise, <see langword="false"/>.</returns>
    bool IsNavigationTarget(NavigationParameters? parameters);
}