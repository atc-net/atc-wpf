namespace Atc.Wpf.Navigation;

/// <summary>
/// Default implementation of <see cref="INavigationService"/>.
/// </summary>
/// <remarks>
/// <para>
/// A view model the user leaves is kept with its history entry (<see cref="KeepAliveByDefault"/>,
/// <see cref="INavigationKeepAlive"/>): back and forward show the same instance again, and a navigation to the same type
/// with the same parameters shows a kept instance again instead of asking the factory (<see cref="INavigationTarget"/>).
/// A view model is released (<see cref="INavigationReleasable"/>) once the service no longer holds it; the service never
/// disposes one itself.
/// </para>
/// <para>
/// A navigation first gets the new view model: a kept one, or one from the factory. When the factory throws, or returns
/// <see langword="null"/> (an <see cref="InvalidOperationException"/>), nothing has changed: the current view model stays
/// current and is not told it was left, and the history doesn't move. Only then is the current view model told it is
/// left (<see cref="INavigationAware.OnNavigatedFrom"/>), the history moved and the new one told it is shown.
/// </para>
/// </remarks>
public class NavigationService : INavigationService, INotifyPropertyChanged
{
    private readonly Func<Type, object> viewModelFactory;
    private readonly NavigationHistory history = new();

    /// <summary>
    /// The view models kept by the entries of the back and forward history; the current entry's view model is currentViewModel.
    /// </summary>
    private readonly Dictionary<NavigationEntry, object> keptViewModels = new(ReferenceEqualityComparer.Instance);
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

    /// <summary>
    /// Gets or sets a value indicating whether a view model that doesn't implement <see cref="INavigationKeepAlive"/> is
    /// kept when the user leaves it, so back, forward and a navigation to the same page show the same instance again.
    /// The default is <see langword="true"/>.
    /// </summary>
    public bool KeepAliveByDefault { get; set; } = true;

    /// <inheritdoc />
    public event EventHandler<NavigatedEventArgs>? Navigated;

    /// <summary>
    /// Occurs when <see cref="CanGoBack"/>, <see cref="CanGoForward"/> or <see cref="CurrentViewModel"/> changes, also on
    /// <see cref="ClearHistory"/>.
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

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

        return IsCurrentTarget(viewModelType, parameters)
            ? ShowCurrentAgain(viewModelType, parameters)
            : PerformNavigation(viewModelType, parameters);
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

        return IsCurrentTarget(viewModelType, parameters)
            ? ShowCurrentAgain(viewModelType, parameters)
            : PerformNavigation(viewModelType, parameters);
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
    /// <remarks>
    /// The view models kept by the history are released (<see cref="INavigationReleasable"/>). The current view model stays
    /// current; it is released when the user leaves it, as it has no history entry to be kept by.
    /// </remarks>
    public void ClearHistory()
    {
        var state = new ObservedState(this);
        var dropped = keptViewModels.Values.ToList();

        keptViewModels.Clear();
        history.Clear();

        try
        {
            RaiseChanges(state);
        }
        finally
        {
            Release(dropped);
        }
    }

    /// <summary>
    /// Raises the <see cref="Navigated"/> event.
    /// </summary>
    /// <param name="e">Event arguments.</param>
    protected virtual void OnNavigated(NavigatedEventArgs e)
    {
        Navigated?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the <see cref="PropertyChanged"/> event.
    /// </summary>
    /// <param name="propertyName">The name of the property that changed.</param>
    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private static bool HaveSameValues(
        NavigationParameters? left,
        NavigationParameters? right)
    {
        var leftCount = left?.Count ?? 0;
        var rightCount = right?.Count ?? 0;
        if (leftCount != rightCount)
        {
            return false;
        }

        if (leftCount == 0)
        {
            return true;
        }

        foreach (var (key, value) in left!)
        {
            if (!right!.TryGetValue(key, out var otherValue) ||
                !Equals(value, otherValue))
            {
                return false;
            }
        }

        return true;
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Each failure is thrown again once every view model is released.")]
    private void Release(IEnumerable<object> viewModels)
    {
        List<Exception>? failures = null;
        var released = new HashSet<object>(ReferenceEqualityComparer.Instance);

        foreach (var viewModel in viewModels)
        {
            // Checked now, not when the navigation began: a Navigated handler may have navigated again
            if (viewModel is not INavigationReleasable releasable ||
                IsHeld(viewModel) ||
                !released.Add(viewModel))
            {
                continue;
            }

            try
            {
                releasable.OnNavigationReleased();
            }
            catch (Exception ex)
            {
                (failures ??= []).Add(ex);
            }
        }

        if (failures is null)
        {
            return;
        }

        if (failures.Count == 1)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failures[0]).Throw();
        }

        throw new AggregateException(failures);
    }

    private bool IsHeld(object viewModel)
        => ReferenceEquals(viewModel, currentViewModel) ||
           keptViewModels.Values.Any(x => ReferenceEquals(x, viewModel));

    private bool IsKeptAlive(object viewModel)
        => viewModel is INavigationKeepAlive keepAlive
            ? keepAlive.KeepAlive
            : KeepAliveByDefault;

    private bool IsCurrentTarget(
        Type viewModelType,
        NavigationParameters? parameters)
        => currentViewModel is { } current &&
           history.Current is { } entry &&
           entry.ViewModelType == viewModelType &&
           (current is INavigationTarget target
               ? target.IsNavigationTarget(parameters)
               : IsKeptAlive(current) && HaveSameValues(entry.Parameters, parameters));

    private object? FindKeptTarget(
        Type viewModelType,
        NavigationParameters? parameters)
    {
        // The most recent entries first: the back history from its top, then the forward history
        foreach (var entry in history.BackStack.Concat(history.ForwardStack))
        {
            if (entry.ViewModelType == viewModelType &&
                keptViewModels.TryGetValue(entry, out var viewModel) &&
                (viewModel is INavigationTarget target
                    ? target.IsNavigationTarget(parameters)
                    : HaveSameValues(entry.Parameters, parameters)))
            {
                return viewModel;
            }
        }

        return null;
    }

    private bool ShowCurrentAgain(
        Type viewModelType,
        NavigationParameters? parameters)
    {
        var current = currentViewModel!;

        // Told it is left and shown again, so OnNavigatedTo and OnNavigatedFrom stay in pairs (the guard was asked)
        if (current is INavigationAware aware)
        {
            aware.OnNavigatedFrom();
        }

        // The current entry gets the new parameters, so back and forward hand them back later
        history.ReplaceCurrent(new NavigationEntry(viewModelType, parameters));

        if (current is INavigationAware shownAware)
        {
            shownAware.OnNavigatedTo(parameters);
        }

        OnNavigated(new NavigatedEventArgs(current, current, parameters));

        return true;
    }

    private bool PerformNavigation(
        Type viewModelType,
        NavigationParameters? parameters)
    {
        // Get the new ViewModel first: a factory that fails leaves everything as it was
        var newViewModel = FindKeptTarget(viewModelType, parameters) ?? CreateViewModel(viewModelType);
        var entry = new NavigationEntry(viewModelType, parameters);

        // A new navigation drops the forward history
        var droppedEntries = history.ForwardStack.ToList();

        return Commit(
            newViewModel,
            parameters,
            () => history.Navigate(entry),
            droppedEntries);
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
        Action moveHistory)
    {
        // The kept ViewModel, or a new one: a factory that fails leaves everything as it was
        var newViewModel = keptViewModels.TryGetValue(entry, out var kept)
            ? kept
            : CreateViewModel(entry.ViewModelType);

        return Commit(newViewModel, entry.Parameters, moveHistory, droppedEntries: []);
    }

    private bool Commit(
        object newViewModel,
        NavigationParameters? parameters,
        Action moveHistory,
        IReadOnlyList<NavigationEntry> droppedEntries)
    {
        var state = new ObservedState(this);
        var previousViewModel = currentViewModel;
        var leftEntry = history.Current;

        // Notify the previous ViewModel that it's being navigated away from
        if (previousViewModel is INavigationAware previousAware)
        {
            previousAware.OnNavigatedFrom();
        }

        var releaseCandidates = KeepOrDrop(previousViewModel, leftEntry, droppedEntries);

        // Update current and history; the current entry's ViewModel is the current one, not a kept one
        currentViewModel = newViewModel;
        moveHistory();

        if (history.Current is { } currentEntry)
        {
            keptViewModels.Remove(currentEntry);
        }

        // The navigation is done: the view models no longer held are released also when a callback or handler throws
        try
        {
            // Notify the new ViewModel that it's been navigated to
            if (newViewModel is INavigationAware newAware)
            {
                newAware.OnNavigatedTo(parameters);
            }

            RaiseChanges(state);

            // Raise the Navigated event
            OnNavigated(new NavigatedEventArgs(previousViewModel, newViewModel, parameters));
        }
        finally
        {
            Release(releaseCandidates);
        }

        return true;
    }

    /// <summary>
    /// Forgets the view models of the dropped entries and keeps the one that is left with its entry when it is kept.
    /// </summary>
    /// <returns>The view models that may no longer be held, to release once the navigation is done.</returns>
    private List<object> KeepOrDrop(
        object? leftViewModel,
        NavigationEntry? leftEntry,
        IReadOnlyList<NavigationEntry> droppedEntries)
    {
        var releaseCandidates = new List<object>();

        foreach (var droppedEntry in droppedEntries)
        {
            if (keptViewModels.Remove(droppedEntry, out var droppedViewModel))
            {
                releaseCandidates.Add(droppedViewModel);
            }
        }

        if (leftViewModel is null)
        {
            return releaseCandidates;
        }

        if (leftEntry is not null && IsKeptAlive(leftViewModel))
        {
            keptViewModels[leftEntry] = leftViewModel;
        }
        else
        {
            releaseCandidates.Add(leftViewModel);
        }

        return releaseCandidates;
    }

    private void RaiseChanges(ObservedState before)
    {
        if (before.CanGoBack != CanGoBack)
        {
            OnPropertyChanged(nameof(CanGoBack));
        }

        if (before.CanGoForward != CanGoForward)
        {
            OnPropertyChanged(nameof(CanGoForward));
        }

        if (!ReferenceEquals(before.CurrentViewModel, CurrentViewModel))
        {
            OnPropertyChanged(nameof(CurrentViewModel));
        }
    }

    private object CreateViewModel(Type viewModelType)
        => viewModelFactory(viewModelType)
           ?? throw new InvalidOperationException(
               $"The view model factory returned null for {viewModelType.FullName}.");

    private readonly struct ObservedState(NavigationService service)
    {
        public bool CanGoBack { get; } = service.CanGoBack;

        public bool CanGoForward { get; } = service.CanGoForward;

        public object? CurrentViewModel { get; } = service.CurrentViewModel;
    }
}