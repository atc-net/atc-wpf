namespace Atc.Wpf.Components.Flyouts;

/// <summary>
/// Default implementation of <see cref="IFlyoutService"/> for showing flyouts in an MVVM-friendly way.
/// </summary>
public class FlyoutService : IFlyoutService
{
    private readonly Dictionary<Type, Func<FrameworkElement>> viewFactories = new();
    private readonly Stack<OpenFlyout> openFlyouts = new();
    private FlyoutHost? flyoutHost;
    private Panel? hostPanel;

    /// <summary>
    /// Initializes a new instance of the <see cref="FlyoutService"/> class.
    /// </summary>
    public FlyoutService()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FlyoutService"/> class with a host panel.
    /// </summary>
    /// <param name="hostPanel">The panel that will host the flyouts (typically a Grid at the window root).</param>
    public FlyoutService(Panel hostPanel)
    {
        SetHostPanel(hostPanel);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FlyoutService"/> class with a FlyoutHost.
    /// </summary>
    /// <param name="flyoutHost">The FlyoutHost that will manage the flyouts.</param>
    public FlyoutService(FlyoutHost flyoutHost)
    {
        SetFlyoutHost(flyoutHost);
    }

    /// <inheritdoc />
    public int OpenFlyoutCount => openFlyouts.Count;

    /// <summary>
    /// Gets a value indicating whether a host panel or <see cref="FlyoutHost"/> has been set, so flyouts can be shown.
    /// </summary>
    public bool IsHostConfigured
        => hostPanel is not null || flyoutHost is not null;

    /// <inheritdoc />
    public bool IsAnyFlyoutOpen => openFlyouts.Count > 0;

    /// <summary>
    /// Gets the <see cref="FlyoutHost"/> the flyouts are shown in, or <see langword="null"/> when there is none (no
    /// host, or a host panel).
    /// </summary>
    internal FlyoutHost? CurrentFlyoutHost => flyoutHost;

    /// <summary>
    /// Sets the host panel for flyouts. Call this before showing any flyouts.
    /// </summary>
    /// <param name="panel">The panel that will host the flyouts.</param>
    public void SetHostPanel(Panel panel)
    {
        ArgumentNullException.ThrowIfNull(panel);
        hostPanel = panel;
        flyoutHost = null;
    }

    /// <summary>
    /// Sets the FlyoutHost for managing flyouts. Call this before showing any flyouts.
    /// </summary>
    /// <param name="host">The FlyoutHost that will manage the flyouts.</param>
    public void SetFlyoutHost(FlyoutHost host)
    {
        ArgumentNullException.ThrowIfNull(host);
        flyoutHost = host;
        hostPanel = null;
    }

    /// <inheritdoc />
    public void RegisterView<TViewModel, TView>()
        where TViewModel : class
        where TView : FrameworkElement, new()
    {
        viewFactories[typeof(TViewModel)] = () => new TView();
    }

    /// <inheritdoc />
    public void RegisterViewFactory<TViewModel>(
        Func<FrameworkElement> viewFactory)
        where TViewModel : class
    {
        ArgumentNullException.ThrowIfNull(viewFactory);
        viewFactories[typeof(TViewModel)] = viewFactory;
    }

    /// <inheritdoc />
    public Task<object?> ShowAsync(
        string header,
        object content,
        FlyoutOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        EnsureHostConfigured();

        options ??= FlyoutOptions.Default;
        var flyout = CreateFlyout(header, content, options);

        return ShowFlyoutAsync(flyout, cancellationToken);
    }

    /// <inheritdoc />
    public Task<object?> ShowAsync<TViewModel>(
        string header,
        TViewModel viewModel,
        FlyoutOptions? options = null,
        CancellationToken cancellationToken = default)
        where TViewModel : class
    {
        ArgumentNullException.ThrowIfNull(viewModel);
        EnsureHostConfigured();

        var view = ResolveView(viewModel);

        // A view passed as content keeps its own DataContext (its view model); only a resolved view gets one.
        if (!ReferenceEquals(view, viewModel))
        {
            view.DataContext = viewModel;
        }

        options ??= FlyoutOptions.Default;
        var flyout = CreateFlyout(header, view, options);

        return ShowFlyoutAsync(flyout, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TResult?> ShowAsync<TViewModel, TResult>(
        string header,
        TViewModel viewModel,
        FlyoutOptions? options = null,
        CancellationToken cancellationToken = default)
        where TViewModel : class
    {
        var result = await ShowAsync(header, viewModel, options, cancellationToken).ConfigureAwait(false);

        if (result is TResult typedResult)
        {
            return typedResult;
        }

        return default;
    }

    /// <inheritdoc />
    public bool CloseTopFlyout()
    {
        if (openFlyouts.Count == 0)
        {
            return false;
        }

        openFlyouts.Peek().Flyout.IsOpen = false;
        return true;
    }

    /// <inheritdoc />
    public void CloseAllFlyouts()
    {
        // Close a snapshot (top first). A flyout with a close animation only leaves the stack when its
        // Closed event fires after the animation, so waiting for the stack to empty here would never end.
        foreach (var openFlyout in openFlyouts.ToArray())
        {
            openFlyout.Flyout.IsOpen = false;
        }
    }

    /// <inheritdoc />
    public bool CloseTopFlyoutWithResult(object? result)
    {
        if (openFlyouts.Count == 0)
        {
            return false;
        }

        var flyout = openFlyouts.Peek().Flyout;
        flyout.Result = result;
        flyout.IsOpen = false;
        return true;
    }

    /// <summary>
    /// Lets go of a host that is going away (its window closes): the flyouts still open on it are taken off it and
    /// their tasks complete with no result, as for a flyout closed without one; when it is the current host, the
    /// service has no host afterwards.
    /// </summary>
    /// <param name="host">The <see cref="FlyoutHost"/> or host panel.</param>
    internal void ReleaseHost(object host)
    {
        ArgumentNullException.ThrowIfNull(host);

        var released = openFlyouts
            .Where(x => ReferenceEquals(x.Host, host))
            .ToList();

        if (released.Count > 0)
        {
            var kept = openFlyouts
                .Where(x => !ReferenceEquals(x.Host, host))
                .Reverse()
                .ToList();

            openFlyouts.Clear();

            foreach (var openFlyout in kept)
            {
                openFlyouts.Push(openFlyout);
            }

            foreach (var openFlyout in released)
            {
                openFlyout.Detach();
            }
        }

        if (ReferenceEquals(flyoutHost, host))
        {
            flyoutHost = null;
        }

        if (ReferenceEquals(hostPanel, host))
        {
            hostPanel = null;
        }

        // Answered last, so code that continues on the answer and asks again finds the host gone.
        foreach (var openFlyout in released)
        {
            openFlyout.Completion.TrySetResult(result: null);
        }
    }

    private void EnsureHostConfigured()
    {
        if (hostPanel is null && flyoutHost is null)
        {
            throw new InvalidOperationException(
                "FlyoutService is not configured. Call SetHostPanel or SetFlyoutHost before showing flyouts.");
        }
    }

    private FrameworkElement ResolveView<TViewModel>(TViewModel viewModel)
        where TViewModel : class
    {
        // A view passed as content (C# binds an element to the generic overload) is shown as it is.
        if (viewModel is FrameworkElement view)
        {
            return view;
        }

        var viewModelType = viewModel.GetType();

        if (viewFactories.TryGetValue(viewModelType, out var factory))
        {
            return factory();
        }

        // Try to find a view by convention (ViewModelName -> ViewName)
        var viewTypeName = viewModelType.FullName?.Replace(
            "ViewModel",
            "View",
            StringComparison.Ordinal);
        if (viewTypeName is not null &&
            !string.Equals(viewTypeName, viewModelType.FullName, StringComparison.Ordinal))
        {
            var viewType = viewModelType.Assembly.GetType(viewTypeName);
            if (viewType is not null && typeof(FrameworkElement).IsAssignableFrom(viewType))
            {
                return (FrameworkElement)Activator.CreateInstance(viewType)!;
            }
        }

        // Fallback: wrap in a ContentControl
        return new ContentControl { Content = viewModel };
    }

    private Flyout CreateFlyout(
        string header,
        object content,
        FlyoutOptions options)
    {
        var flyout = new Flyout
        {
            Header = header,
            Content = content,
            Position = options.Position,
            FlyoutWidth = options.Width,
            FlyoutHeight = options.Height,
            IsLightDismissEnabled = options.IsLightDismissEnabled,
            ShowOverlay = options.ShowOverlay,
            OverlayOpacity = options.OverlayOpacity,
            ShowCloseButton = options.ShowCloseButton,
            CloseOnEscape = options.CloseOnEscape,
            AnimationDuration = options.AnimationDuration,
            CornerRadius = options.CornerRadius,
            Padding = options.Padding,
            IsPinned = options.IsPinned,
            IsResizable = options.IsResizable,
            MinFlyoutWidth = options.MinWidth,
            MaxFlyoutWidth = options.MaxWidth,
            MinFlyoutHeight = options.MinHeight,
            MaxFlyoutHeight = options.MaxHeight,
            EasingFunction = options.EasingFunction,
        };

        // Show pin button if the flyout is pinned or if light dismiss is enabled
        flyout.ShowPinButton = options.IsPinned || options.IsLightDismissEnabled;

        return flyout;
    }

    private Task<object?> ShowFlyoutAsync(
        Flyout flyout,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return Task.FromCanceled<object?>(cancellationToken);
        }

        var tcs = new TaskCompletionSource<object?>();

        // Handle cancellation. The registration is released when the flyout closes, so a long-lived
        // token does not keep every flyout (and its view model) shown with it alive.
        var registration = RegisterCancellation(flyout, tcs, cancellationToken);

        // The host the flyout is added to: it is taken off that host, even when the service has another one by then.
        var host = (object?)flyoutHost ?? hostPanel!;

        // Takes the flyout off its host and lets go of its events and the token.
        void Detach()
        {
            flyout.Closed -= OnClosed;

            // Unregister (not Dispose): Dispose would wait for a running callback, and the callback
            // itself closes the flyout through the dispatcher.
            registration.Unregister();

            RemoveFlyoutFromHost(host, flyout);
        }

        // Handle flyout closed
        void OnClosed(
            object? sender,
            RoutedEventArgs e)
        {
            RemoveFlyoutFromStack(flyout);
            Detach();
            tcs.TrySetResult(flyout.Result);
        }

        flyout.Closed += OnClosed;

        // Add to host and show
        AddFlyoutToHost(host, flyout);
        openFlyouts.Push(new OpenFlyout(flyout, host, tcs, Detach));
        flyout.IsOpen = true;

        return tcs.Task;
    }

    private static CancellationTokenRegistration RegisterCancellation(
        Flyout flyout,
        TaskCompletionSource<object?> tcs,
        CancellationToken cancellationToken)
    {
        if (!cancellationToken.CanBeCanceled)
        {
            return default;
        }

        return cancellationToken.Register(() =>
        {
            flyout.Dispatcher.Invoke(() =>
            {
                if (flyout.IsOpen)
                {
                    flyout.IsOpen = false;
                }
            });

            tcs.TrySetCanceled(cancellationToken);
        });
    }

    private static void AddFlyoutToHost(
        object host,
        Flyout flyout)
    {
        if (host is FlyoutHost itemsHost)
        {
            itemsHost.Items.Add(flyout);
        }
        else if (host is Panel panel)
        {
            panel.Children.Add(flyout);
        }
    }

    private static void RemoveFlyoutFromHost(
        object host,
        Flyout flyout)
    {
        if (host is FlyoutHost itemsHost)
        {
            itemsHost.Items.Remove(flyout);
        }
        else if (host is Panel panel)
        {
            panel.Children.Remove(flyout);
        }
    }

    private void RemoveFlyoutFromStack(Flyout flyout)
    {
        var tempStack = new Stack<OpenFlyout>();

        while (openFlyouts.Count > 0)
        {
            var item = openFlyouts.Pop();
            if (item.Flyout == flyout)
            {
                break;
            }

            tempStack.Push(item);
        }

        while (tempStack.Count > 0)
        {
            openFlyouts.Push(tempStack.Pop());
        }
    }

    /// <summary>
    /// A flyout shown by the service: the host it was added to, its task and how to take it off that host.
    /// </summary>
    private sealed record OpenFlyout(
        Flyout Flyout,
        object Host,
        TaskCompletionSource<object?> Completion,
        Action Detach);
}