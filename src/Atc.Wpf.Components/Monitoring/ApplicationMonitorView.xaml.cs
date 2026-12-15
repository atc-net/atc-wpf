namespace Atc.Wpf.Components.Monitoring;

public partial class ApplicationMonitorView
{
    private const double TailDetectionThresholdPixels = 2d;

    private readonly ContextMenu? defaultContextMenu;

    /// <summary>
    /// True only when the user has manually scrolled away from the tail. The
    /// scroll-changed handler ignores layout-induced events (VerticalChange == 0)
    /// and our own programmatic scrolls — without those guards a single layout
    /// overflow or our own ScrollIntoView would falsely latch this true and
    /// disable auto-scroll for the rest of the session.
    /// </summary>
    private bool isUserDetached;
    private bool isPerformingProgrammaticScroll;

    /// <summary>
    /// The view model whose ScrollRequested this view listens to (only while loaded, so it does not keep the view alive).
    /// </summary>
    private ApplicationMonitorViewModel? scrollSource;

    [DependencyProperty(DefaultValue = true)]
    private bool showToolbar;

    [DependencyProperty(DefaultValue = true)]
    private bool showClearInToolbar;

    [DependencyProperty(DefaultValue = true)]
    private bool showAutoScrollInToolbar;

    [DependencyProperty(DefaultValue = true)]
    private bool showPauseInToolbar;

    [DependencyProperty(DefaultValue = true)]
    private bool showSearchInToolbar;

    [DependencyProperty(DefaultValue = false)]
    private bool showExportInToolbar;

    // ---------------------------------------------------------------------
    // VM-bridged behaviour DPs (two-way; synced via DataContextChanged +
    // OnViewModelPropertyChanged below)
    // ---------------------------------------------------------------------
    [DependencyProperty(
        DefaultValue = true,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnAutoScrollChanged))]
    private bool autoScroll;

    [DependencyProperty(
        DefaultValue = false,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnIsPausedChanged))]
    private bool isPaused;

    /// <summary>
    /// Maximum number of entries kept in the buffer. When exceeded, the oldest
    /// entries are dropped (ring-buffer semantics). Set to <c>0</c> for no cap
    /// (unbounded — only safe for short-running apps). Default <c>10000</c>.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 10000,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnMaxEntriesChanged))]
    private int maxEntries;

    /// <summary>
    /// <c>true</c> while the user has manually scrolled away from the tail of
    /// the list. Auto-scroll is suppressed while this is <c>true</c>; the
    /// "Jump to live" overlay appears (bound to this DP).
    /// </summary>
    [DependencyProperty(DefaultValue = false)]
    private bool isDetachedFromTail;

    /// <summary>
    /// Count of new entries received since the user detached from the tail.
    /// Reset to <c>0</c> when the user scrolls back to the tail or clicks
    /// <em>Jump to live</em>.
    /// </summary>
    [DependencyProperty(DefaultValue = 0)]
    private int newSinceDetached;

    /// <summary>
    /// How the toolbar icons and the log-level icon of every entry are drawn: <see cref="IconColorMode.Colored"/>
    /// (the default; a colour per log level and per button) or <see cref="IconColorMode.Monochrome"/> (the
    /// theme's text colour).
    /// </summary>
    [DependencyProperty(
        DefaultValue = IconColorMode.Colored,
        PropertyChangedCallback = nameof(OnIconColorModeChanged))]
    private IconColorMode iconColorMode;

    [DependencyProperty(DefaultValue = 150d)]
    private double areaColumnWidth;

    [DependencyProperty(DefaultValue = 400d)]
    private double messageColumnWidth;

    [DependencyProperty(
        DefaultValue = true,
        GeneratePartialHooks = true)]
    private bool enableContextMenu;

    /// <summary>
    /// Initializes a new instance of the <see cref="ApplicationMonitorView"/> class.
    /// </summary>
    public ApplicationMonitorView()
    {
        InitializeComponent();

        defaultContextMenu = LvEntries.ContextMenu;
        ApplyContextMenuState();

        Loaded += OnApplicationMonitorViewLoaded;
        Unloaded += OnApplicationMonitorViewUnloaded;
        DataContextChanged += OnApplicationMonitorViewDataContextChanged;
    }

    /// <summary>
    /// Programmatically scrolls to the tail of the list (bottom for ascending
    /// sort, top for descending) and resets the detached state. Safe to call
    /// when there are no entries.
    /// </summary>
    public void JumpToLive()
    {
        if (LvEntries.Items.Count <= 0)
        {
            return;
        }

        var direction = (DataContext as ApplicationMonitorViewModel)?.SortDirection
                        ?? ListSortDirection.Ascending;

        ScrollToTail(direction);

        IsDetachedFromTail = false;
        NewSinceDetached = 0;
        isUserDetached = false;
    }

    /// <summary>
    /// One template per colour mode, swapped on the column once, so the rows need no binding to the view.
    /// </summary>
    private static void OnIconColorModeChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var view = (ApplicationMonitorView)d;
        view.LogLevelColumn.CellTemplate = (DataTemplate)view.Resources[
            (IconColorMode)e.NewValue == IconColorMode.Monochrome
                ? "MonochromeLogLevelIconTemplate"
                : "ColoredLogLevelIconTemplate"];
    }

    private void OnApplicationMonitorViewLoaded(
        object sender,
        RoutedEventArgs e)
        => SubscribeToScrollRequests(DataContext as ApplicationMonitorViewModel);

    private void OnApplicationMonitorViewUnloaded(
        object sender,
        RoutedEventArgs e)
        => SubscribeToScrollRequests(viewModel: null);

    private void SubscribeToScrollRequests(
        ApplicationMonitorViewModel? viewModel)
    {
        if (scrollSource is not null)
        {
            scrollSource.ScrollRequested -= OnViewModelScrollRequested;
        }

        scrollSource = viewModel;

        if (scrollSource is not null)
        {
            scrollSource.ScrollRequested += OnViewModelScrollRequested;
        }
    }

    // ---------------------------------------------------------------------
    // VM bridge — when DataContext attaches, push only the view DPs that were
    // set on the view (locally or by a binding) into the VM and show the VM's
    // own values for the rest, then mirror back any VM-driven changes so
    // toolbar toggles stay in sync.
    // ---------------------------------------------------------------------
    private void OnApplicationMonitorViewDataContextChanged(
        object sender,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue is ApplicationMonitorViewModel oldVm)
        {
            oldVm.PropertyChanged -= OnViewModelPropertyChanged;
        }

        var newVm = e.NewValue as ApplicationMonitorViewModel;
        if (newVm is not null)
        {
            SyncSetting(AutoScrollProperty, AutoScroll, newVm.AutoScroll, value => newVm.AutoScroll = value);
            SyncSetting(MaxEntriesProperty, MaxEntries, newVm.MaxEntries, value => newVm.MaxEntries = value);
            SyncSetting(IsPausedProperty, IsPaused, newVm.IsPaused, value => newVm.IsPaused = value);
            newVm.PropertyChanged += OnViewModelPropertyChanged;
        }

        if (IsLoaded)
        {
            SubscribeToScrollRequests(newVm);
        }
    }

    private void SyncSetting<T>(
        DependencyProperty property,
        T viewValue,
        T viewModelValue,
        Action<T> setViewModelValue)
    {
        if (DependencyPropertyHelper.GetValueSource(this, property).BaseValueSource == BaseValueSource.Local)
        {
            setViewModelValue(viewValue);
        }
        else
        {
            SetCurrentValue(property, viewModelValue);
        }
    }

    private void OnViewModelPropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (sender is not ApplicationMonitorViewModel vm)
        {
            return;
        }

        switch (e.PropertyName)
        {
            case nameof(ApplicationMonitorViewModel.AutoScroll)
                when AutoScroll != vm.AutoScroll:
                AutoScroll = vm.AutoScroll;
                break;

            case nameof(ApplicationMonitorViewModel.MaxEntries)
                when MaxEntries != vm.MaxEntries:
                MaxEntries = vm.MaxEntries;
                break;

            case nameof(ApplicationMonitorViewModel.IsPaused)
                when IsPaused != vm.IsPaused:
                IsPaused = vm.IsPaused;
                break;
        }
    }

    private static void OnAutoScrollChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is ApplicationMonitorView view &&
            view.DataContext is ApplicationMonitorViewModel vm &&
            vm.AutoScroll != (bool)e.NewValue)
        {
            vm.AutoScroll = (bool)e.NewValue;
        }
    }

    private static void OnMaxEntriesChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is ApplicationMonitorView view &&
            view.DataContext is ApplicationMonitorViewModel vm &&
            vm.MaxEntries != (int)e.NewValue)
        {
            vm.MaxEntries = (int)e.NewValue;
        }
    }

    private static void OnIsPausedChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is ApplicationMonitorView view &&
            view.DataContext is ApplicationMonitorViewModel vm &&
            vm.IsPaused != (bool)e.NewValue)
        {
            vm.IsPaused = (bool)e.NewValue;
        }
    }

    partial void OnEnableContextMenuChanged(
        bool oldValue,
        bool newValue)
        => ApplyContextMenuState();

    private void ApplyContextMenuState()
        => LvEntries.ContextMenu = EnableContextMenu
            ? defaultContextMenu
            : null;

    /// <summary>
    /// Pushes the ListView's multi-selection into the ViewModel so its copy
    /// commands' CanExecute can react. WPF's ListView.SelectedItems is not
    /// directly bindable to a collection property, so this thin shim is the
    /// pragmatic bridge.
    /// </summary>
    private void OnEntriesSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (DataContext is ApplicationMonitorViewModel viewModel)
        {
            viewModel.SetSelectedEntries(LvEntries.SelectedItems.OfType<ApplicationEventEntry>());
        }
    }

    /// <summary>
    /// Tracks whether the user is "at the tail" of the list. When they scroll
    /// away from the tail we suppress further auto-scroll and surface the
    /// <em>Jump to live</em> overlay; when they return to the tail we resume
    /// auto-scroll and clear the new-entry counter.
    /// </summary>
    private void OnListViewScrollChanged(
        object sender,
        ScrollChangedEventArgs e)
    {
        if (e.OriginalSource is not ScrollViewer sv)
        {
            return;
        }

        if (System.Math.Abs(e.VerticalChange) < double.Epsilon)
        {
            // Pure layout change — content overflowed or viewport resized but
            // the user didn't move. Don't latch detached state.
            return;
        }

        if (isPerformingProgrammaticScroll)
        {
            // Our own ScrollIntoView; don't misread it as user detachment.
            return;
        }

        var direction = (DataContext as ApplicationMonitorViewModel)?.SortDirection
                        ?? ListSortDirection.Ascending;

        // For ascending sort the tail is the bottom (max VerticalOffset).
        // For descending sort the tail is the top (VerticalOffset == 0).
        var atTail = direction == ListSortDirection.Ascending
            ? sv.VerticalOffset >= sv.ScrollableHeight - TailDetectionThresholdPixels
            : sv.VerticalOffset <= TailDetectionThresholdPixels;

        if (atTail)
        {
            isUserDetached = false;

            if (IsDetachedFromTail)
            {
                IsDetachedFromTail = false;
                NewSinceDetached = 0;
            }
        }
        else
        {
            isUserDetached = true;

            if (!IsDetachedFromTail)
            {
                IsDetachedFromTail = true;
            }
        }
    }

    private void OnViewModelScrollRequested(
        object? sender,
        ApplicationMonitorScrollRequestedEventArgs e)
    {
        var obj = e.ScrollEvent;
        _ = Dispatcher.BeginInvokeIfRequired(() =>
        {
            if (LvEntries.Items.Count <= 0)
            {
                return;
            }

            if (isUserDetached)
            {
                NewSinceDetached += obj.AddedCount;
                return;
            }

            ScrollToTail(obj.Direction);
        });
    }

    private void ScrollToTail(ListSortDirection direction)
    {
        var count = LvEntries.Items.Count;
        if (count <= 0)
        {
            return;
        }

        isPerformingProgrammaticScroll = true;

        try
        {
            LvEntries.ScrollIntoView(
                direction == ListSortDirection.Ascending
                    ? LvEntries.Items[count - 1]!
                    : LvEntries.Items[0]!);
        }
        finally
        {
            // Defer reset until after pending ScrollChanged events (which
            // fire at ContextIdle when layout completes) have run.
            _ = Dispatcher.BeginInvoke(
                new Action(() => isPerformingProgrammaticScroll = false),
                DispatcherPriority.ApplicationIdle);
        }
    }

    private void OnJumpToLiveClick(
        object sender,
        RoutedEventArgs e)
        => JumpToLive();
}