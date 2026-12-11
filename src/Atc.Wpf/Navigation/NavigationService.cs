namespace Atc.Wpf.Navigation;

/// <summary>
/// Default implementation of <see cref="INavigationService"/>.
/// </summary>
/// <remarks>
/// A navigation first asks the view model factory for the new view model. When the factory throws, or returns
/// <see langword="null"/> (an <see cref="InvalidOperationException"/>), nothing has changed: the current view model stays
/// current and is not told it was left, and the history doesn't move. Only then is the current view model told it is
/// left (<see cref="INavigationAware.OnNavigatedFrom"/>), the history moved and the new one told it is shown.
/// </remarks>
public class NavigationService : INavigationService
{
    private readonly Func<Type, object> viewModelFactory;
    private readonly NavigationHistory history = new();
    private object? currentViewModel;

    /// <summary>
    /// Initializes a new instance of the <see cref="NavigationService"/> class.
    /// </summary>
    /// <param name="viewModelFactory">
    /// Factory function to create ViewModel instances.
    /// Typically this would be your DI container's resolve method.
    /// </param>
    public NavigationService(Func<Type, object> viewModelFactory)
    {
        this.viewModelFactory = viewModelFactory ?? throw new ArgumentNullException(nameof(viewModelFactory));
    }

    /// <inheritdoc />
    public bool CanGoBack => history.CanGoBack;

    /// <inheritdoc />
    public bool CanGoForward => history.CanGoForward;

    /// <inheritdoc />
    public object? CurrentViewModel => currentViewModel;

    /// <inheritdoc />
    public event EventHandler<NavigatedEventArgs>? Navigated;

    /// <inheritdoc />
    public bool NavigateTo<TViewModel>(NavigationParameters? parameters = null)
        where TViewModel : class
        => NavigateTo(typeof(TViewModel), parameters);

    /// <inheritdoc />
    public bool NavigateTo(
        Type viewModelType,
        NavigationParameters? parameters = null)
    {
        ArgumentNullException.ThrowIfNull(viewModelType);

        // Check navigation guard synchronously
        if (currentViewModel is INavigationGuard guard && !guard.CanNavigateAway())
        {
            return false;
        }

        return PerformNavigation(viewModelType, parameters);
    }

    /// <inheritdoc />
    public Task<bool> NavigateToAsync<TViewModel>(
        NavigationParameters? parameters = null,
        CancellationToken cancellationToken = default)
        where TViewModel : class
        => NavigateToAsync(typeof(TViewModel), parameters, cancellationToken);

    /// <inheritdoc />
    public async Task<bool> NavigateToAsync(
        Type viewModelType,
        NavigationParameters? parameters = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(viewModelType);

        // Check navigation guard asynchronously. Continue on the calling (UI) context so the
        // view-model callbacks and the Navigated event run on the thread the caller expects.
        if (currentViewModel is INavigationGuard guard &&
            !await guard.CanNavigateAwayAsync(cancellationToken).ConfigureAwait(true))
        {
            return false;
        }

        return PerformNavigation(viewModelType, parameters);
    }

    /// <inheritdoc />
    public bool GoBack()
    {
        if (!CanGoBack)
        {
            return false;
        }

        // Check navigation guard
        if (currentViewModel is INavigationGuard guard && !guard.CanNavigateAway())
        {
            return false;
        }

        return PerformGoBack();
    }

    /// <inheritdoc />
    public async Task<bool> GoBackAsync(
        CancellationToken cancellationToken = default)
    {
        if (!CanGoBack)
        {
            return false;
        }

        // Check navigation guard asynchronously. Continue on the calling (UI) context so the
        // view-model callbacks and the Navigated event run on the thread the caller expects.
        if (currentViewModel is INavigationGuard guard &&
            !await guard.CanNavigateAwayAsync(cancellationToken).ConfigureAwait(true))
        {
            return false;
        }

        return PerformGoBack();
    }

    /// <inheritdoc />
    public bool GoForward()
    {
        if (!CanGoForward)
        {
            return false;
        }

        // Check navigation guard
        if (currentViewModel is INavigationGuard guard && !guard.CanNavigateAway())
        {
            return false;
        }

        return PerformGoForward();
    }

    /// <inheritdoc />
    public async Task<bool> GoForwardAsync(
        CancellationToken cancellationToken = default)
    {
        if (!CanGoForward)
        {
            return false;
        }

        // Check navigation guard asynchronously. Continue on the calling (UI) context so the
        // view-model callbacks and the Navigated event run on the thread the caller expects.
        if (currentViewModel is INavigationGuard guard &&
            !await guard.CanNavigateAwayAsync(cancellationToken).ConfigureAwait(true))
        {
            return false;
        }

        return PerformGoForward();
    }

    /// <inheritdoc />
    public void ClearHistory()
    {
        history.Clear();
    }

    /// <summary>
    /// Raises the <see cref="Navigated"/> event.
    /// </summary>
    /// <param name="e">Event arguments.</param>
    protected virtual void OnNavigated(NavigatedEventArgs e)
    {
        Navigated?.Invoke(this, e);
    }

    private bool PerformNavigation(
        Type viewModelType,
        NavigationParameters? parameters)
    {
        var previousViewModel = currentViewModel;

        // Create the new ViewModel first: a factory that fails leaves everything as it was
        var newViewModel = CreateViewModel(viewModelType);

        // Notify the previous ViewModel that it's being navigated away from
        if (previousViewModel is INavigationAware previousAware)
        {
            previousAware.OnNavigatedFrom();
        }

        // Update current and history
        currentViewModel = newViewModel;
        history.Navigate(new NavigationEntry(viewModelType, parameters));

        // Notify the new ViewModel that it's been navigated to
        if (newViewModel is INavigationAware newAware)
        {
            newAware.OnNavigatedTo(parameters);
        }

        // Raise the Navigated event
        OnNavigated(new NavigatedEventArgs(previousViewModel, newViewModel, parameters));

        return true;
    }

    private bool PerformGoBack()
    {
        // The top of the back stack, read without moving the history until the view model is made
        var entry = history.BackStack.FirstOrDefault();
        if (entry is null)
        {
            return false;
        }

        return NavigateToEntry(entry, () => history.GoBack());
    }

    private bool PerformGoForward()
    {
        // The top of the forward stack, read without moving the history until the view model is made
        var entry = history.ForwardStack.FirstOrDefault();
        if (entry is null)
        {
            return false;
        }

        return NavigateToEntry(entry, () => history.GoForward());
    }

    private bool NavigateToEntry(
        NavigationEntry entry,
        Func<NavigationEntry?> moveHistory)
    {
        var previousViewModel = currentViewModel;

        // Create the new ViewModel first: a factory that fails leaves everything as it was
        var newViewModel = CreateViewModel(entry.ViewModelType);

        // Notify the previous ViewModel that it's being navigated away from
        if (previousViewModel is INavigationAware previousAware)
        {
            previousAware.OnNavigatedFrom();
        }

        // Update current and history
        currentViewModel = newViewModel;
        moveHistory();

        // Notify the new ViewModel that it's been navigated to
        if (newViewModel is INavigationAware newAware)
        {
            newAware.OnNavigatedTo(entry.Parameters);
        }

        // Raise the Navigated event
        OnNavigated(new NavigatedEventArgs(previousViewModel, newViewModel, entry.Parameters));

        return true;
    }

    private object CreateViewModel(Type viewModelType)
        => viewModelFactory(viewModelType)
           ?? throw new InvalidOperationException(
               $"The view model factory returned null for {viewModelType.FullName}.");
}