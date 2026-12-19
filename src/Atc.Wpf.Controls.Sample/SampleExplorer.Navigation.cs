namespace Atc.Wpf.Controls.Sample;

/// <content>
/// The sample list (filter, category tabs and trees) of the explorer can be collapsed to a narrow rail, to give the
/// sample more room. The rail keeps the categories: clicking one opens the list over the sample, and picking a
/// sample (or Escape, or a click outside) closes it again. Ctrl+B collapses or expands, Ctrl+F filters, and the
/// splitter resizes the list (below its minimum width it collapses; a double-click collapses or expands).
/// </content>
public partial class SampleExplorer
{
    /// <summary>
    /// The width of the rail the sample list collapses to.
    /// </summary>
    public const double RailWidth = 40;

    /// <summary>
    /// The narrowest the expanded sample list can be; dragging the splitter below it collapses the list.
    /// </summary>
    public const double MinimumNavigationWidth = 350;

    /// <summary>
    /// The widest the expanded sample list can be.
    /// </summary>
    public const double MaximumNavigationWidth = 800;

    private static readonly Duration NavigationAnimationDuration = new(TimeSpan.FromMilliseconds(150));

    private static readonly DependencyProperty AnimatedNavigationWidthProperty = DependencyProperty.Register(
        "AnimatedNavigationWidth",
        typeof(double),
        typeof(SampleExplorer),
        new PropertyMetadata(500d, OnAnimatedNavigationWidthChanged));

    private readonly List<ToggleButton> railCategories = [];
    private bool isLayoutLoaded;

    /// <summary>
    /// Whether the sample list is expanded (true) or collapsed to the rail (false); binds both ways by default.
    /// </summary>
    [DependencyProperty(
        DefaultValue = true,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnNavigationLayoutChanged))]
    private bool isNavigationExpanded;

    /// <summary>
    /// The width of the expanded sample list, between <see cref="MinimumNavigationWidth"/> and
    /// <see cref="MaximumNavigationWidth"/>; also the width of the list opened over the sample from the rail.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 500d,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnNavigationLayoutChanged))]
    private double navigationWidth;

    /// <summary>
    /// The JSON file that remembers whether the sample list is collapsed and how wide it is, between runs;
    /// <see langword="null"/> (the default) remembers nothing. <see cref="SampleMainWindow"/> sets it to
    /// <see cref="DefaultLayoutSettingsPath"/>.
    /// </summary>
    [DependencyProperty]
    private string? layoutSettingsPath;

    /// <summary>
    /// Gets the file <see cref="SampleMainWindow"/> remembers the sample-list layout in:
    /// <c>%LocalAppData%\&lt;application name&gt;\SampleExplorer.json</c>.
    /// </summary>
    public static string DefaultLayoutSettingsPath
        => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Assembly.GetEntryAssembly()?.GetName().Name ?? "Atc.Wpf.Sample",
            "SampleExplorer.json");

    /// <summary>
    /// Gets a value indicating whether the collapsed sample list is open over the sample.
    /// </summary>
    internal bool IsNavigationPeekOpen { get; private set; }

    /// <summary>
    /// Gets the category buttons of the rail, in the order of the <see cref="Categories"/>.
    /// </summary>
    internal IReadOnlyList<ToggleButton> RailCategories => railCategories;

    /// <summary>
    /// Gets the width the sample-list column has now (or, while it animates, will have).
    /// </summary>
    internal double NavigationColumnWidth
        => (double)GetValue(AnimatedNavigationWidthProperty);

    /// <summary>
    /// Collapses an expanded sample list, or expands a collapsed one.
    /// </summary>
    internal void ToggleNavigation()
        => SetCurrentValue(IsNavigationExpandedProperty, !IsNavigationExpanded);

    /// <summary>
    /// Focuses the filter; while the sample list is collapsed, it is opened over the sample first.
    /// </summary>
    internal void FocusFilter()
    {
        if (!IsNavigationExpanded)
        {
            OpenNavigationPeek();
        }

        // After the list is laid out, so the text box can take the focus.
        _ = Dispatcher.BeginInvoke(
            DispatcherPriority.Input,
            () =>
            {
                FilterTextBox.Focus();
                FilterTextBox.SelectAll();
            });
    }

    /// <summary>
    /// Opens the collapsed sample list over the sample, beside the rail.
    /// </summary>
    internal void OpenNavigationPeek()
    {
        if (IsNavigationExpanded || IsNavigationPeekOpen)
        {
            return;
        }

        IsNavigationPeekOpen = true;
        UpdateNavigationHost();
    }

    /// <summary>
    /// Closes the sample list opened over the sample.
    /// </summary>
    internal void CloseNavigationPeek()
    {
        if (!IsNavigationPeekOpen)
        {
            return;
        }

        IsNavigationPeekOpen = false;
        UpdateNavigationHost();
    }

    /// <summary>
    /// Applies the end of a splitter drag: below <see cref="MinimumNavigationWidth"/> the list collapses to the rail,
    /// otherwise it is expanded at that width.
    /// </summary>
    /// <param name="width">The width the splitter was dragged to.</param>
    internal void ApplySplitterWidth(double width)
    {
        if (width < MinimumNavigationWidth)
        {
            SetCurrentValue(IsNavigationExpandedProperty, false);
        }
        else
        {
            SetCurrentValue(NavigationWidthProperty, ClampNavigationWidth(width));
            SetCurrentValue(IsNavigationExpandedProperty, true);
        }

        // The splitter set the column's width itself; put it back to the width of the state, even if unchanged.
        ApplyNavigationLayout(animate: false);
    }

    /// <summary>
    /// Reads the remembered layout from <see cref="LayoutSettingsPath"/>, if any.
    /// </summary>
    internal void LoadNavigationLayout()
    {
        var layout = SampleExplorerLayout.Load(LayoutSettingsPath);
        if (layout is not null)
        {
            SetCurrentValue(NavigationWidthProperty, ClampNavigationWidth(layout.NavigationWidth));
            SetCurrentValue(IsNavigationExpandedProperty, layout.IsNavigationExpanded);
        }

        isLayoutLoaded = true;
        ApplyNavigationLayout(animate: false);
    }

    private static double ClampNavigationWidth(double width)
        => double.IsNaN(width) || double.IsInfinity(width)
            ? 500
            : System.Math.Clamp(width, MinimumNavigationWidth, MaximumNavigationWidth);

    private static void OnNavigationLayoutChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var explorer = (SampleExplorer)d;
        explorer.ApplyNavigationLayout(animate: e.Property == IsNavigationExpandedProperty);

        if (explorer.isLayoutLoaded)
        {
            SampleExplorerLayout.Save(
                explorer.LayoutSettingsPath,
                new SampleExplorerLayout(explorer.IsNavigationExpanded, explorer.NavigationWidth));
        }
    }

    private static void OnAnimatedNavigationWidthChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((SampleExplorer)d).NavigationColumn.Width = new GridLength((double)e.NewValue);

    private void InitializeNavigation()
    {
        foreach (var toggle in new[] { NavigationToggle, RailToggle })
        {
            toggle.SetBinding(
                IconToggleButton.IsOnProperty,
                new Binding(nameof(IsNavigationExpanded)) { Source = this, Mode = BindingMode.TwoWay });
        }

        InputBindings.Add(new KeyBinding(new RelayCommand(ToggleNavigation), Key.B, ModifierKeys.Control));
        InputBindings.Add(new KeyBinding(new RelayCommand(FocusFilter), Key.F, ModifierKeys.Control));
        PreviewMouseDown += OnPreviewMouseDownCloseNavigationPeek;
        KeyDown += OnKeyDownCloseNavigationPeek;
        ApplyNavigationLayout(animate: false);
    }

    private void ApplyNavigationLayout(bool animate)
    {
        var expanded = IsNavigationExpanded;
        if (expanded)
        {
            IsNavigationPeekOpen = false;
        }

        NavigationRail.Visibility = expanded ? Visibility.Collapsed : Visibility.Visible;
        UpdateNavigationHost();

        var target = expanded ? ClampNavigationWidth(NavigationWidth) : RailWidth;
        BeginAnimation(AnimatedNavigationWidthProperty, animation: null);
        var from = NavigationColumn.ActualWidth;
        SetValue(AnimatedNavigationWidthProperty, target);

        // The base value is the target, so the column ends there when the animation stops.
        NavigationColumn.Width = new GridLength(target);

        if (animate && IsLoaded && SystemParameters.ClientAreaAnimation && from > 0 && System.Math.Abs(from - target) > 1)
        {
            BeginAnimation(
                AnimatedNavigationWidthProperty,
                new DoubleAnimation(from, target, NavigationAnimationDuration)
                {
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                    FillBehavior = FillBehavior.Stop,
                });
        }
    }

    private void UpdateNavigationHost()
    {
        if (IsNavigationExpanded)
        {
            // Docked in its column.
            NavigationHost.Visibility = Visibility.Visible;
            Grid.SetColumn(NavigationHost, 0);
            Grid.SetColumnSpan(NavigationHost, 1);
            NavigationHost.Width = double.NaN;
            NavigationHost.HorizontalAlignment = HorizontalAlignment.Stretch;
            NavigationHost.BorderThickness = new Thickness(0);
            NavigationHost.Effect = null;
        }
        else if (IsNavigationPeekOpen)
        {
            // Over the sample, beside the rail.
            NavigationHost.Visibility = Visibility.Visible;
            Grid.SetColumn(NavigationHost, 1);
            Grid.SetColumnSpan(NavigationHost, 2);
            NavigationHost.Width = ClampNavigationWidth(NavigationWidth);
            NavigationHost.HorizontalAlignment = HorizontalAlignment.Left;
            NavigationHost.BorderThickness = new Thickness(0, 0, 1, 0);
            NavigationHost.Effect = new DropShadowEffect { BlurRadius = 16, ShadowDepth = 2, Opacity = 0.35 };
        }
        else
        {
            NavigationHost.Visibility = Visibility.Collapsed;
            NavigationHost.Effect = null;
        }

        foreach (var railCategory in railCategories)
        {
            RefreshRailCategory(railCategory);
        }
    }

    private void ClearRailCategories()
    {
        foreach (var railCategory in railCategories)
        {
            railCategory.Click -= RailCategoryOnClick;
        }

        railCategories.Clear();
        RailCategoryPanel.Children.Clear();
    }

    private void AddRailCategory(
        SampleCategory category,
        TabItem tab)
    {
        var railCategory = new ToggleButton
        {
            Tag = tab,
            ToolTip = category.Header,
            Content = new TextBlock
            {
                Text = category.Header,
                LayoutTransform = new RotateTransform(90),
            },
        };

        if (TryFindResource("SampleRailCategoryStyle") is Style style)
        {
            railCategory.Style = style;
        }

        AutomationProperties.SetAutomationId(railCategory, SampleExplorerIds.RailCategory(category.Key));
        AutomationProperties.SetName(railCategory, category.Header);
        railCategory.SetBinding(
            ToggleButton.IsCheckedProperty,
            new Binding(nameof(TabItem.IsSelected)) { Source = tab, Mode = BindingMode.OneWay });
        railCategory.Click += RailCategoryOnClick;
        RailCategoryPanel.Children.Add(railCategory);
        railCategories.Add(railCategory);
    }

    /// <summary>
    /// A click toggles the button itself; it shows whether its category is the selected one, so read that again.
    /// </summary>
    private static void RefreshRailCategory(ToggleButton railCategory)
        => BindingOperations.GetBindingExpression(railCategory, ToggleButton.IsCheckedProperty)?.UpdateTarget();

    private void RailCategoryOnClick(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not ToggleButton { Tag: TabItem tab } railCategory)
        {
            return;
        }

        if (IsNavigationPeekOpen && tab.IsSelected)
        {
            // A second click on the open category closes the list again.
            CloseNavigationPeek();
        }
        else
        {
            tab.IsSelected = true;
            OpenNavigationPeek();
            var index = categoryTabs.IndexOf(tab);
            if (index >= 0)
            {
                var tree = sampleTreeViews[index];
                _ = Dispatcher.BeginInvoke(DispatcherPriority.Input, () => tree.Focus());
            }
        }

        RefreshRailCategory(railCategory);
    }

    private void RailFilterOnClick(
        object sender,
        RoutedEventArgs e)
        => FocusFilter();

    /// <summary>
    /// A sample picked with the mouse (or Enter) closes the list opened over the sample; arrowing through the tree does not.
    /// </summary>
    private void TreePanelOnPreviewMouseLeftButtonUp(
        object sender,
        MouseButtonEventArgs e)
    {
        if (IsNavigationPeekOpen &&
            e.OriginalSource is DependencyObject source &&
            FindAncestor<SampleTreeViewItem>(source) is { IsSelected: true })
        {
            CloseNavigationPeek();
        }
    }

    /// <summary>
    /// The trees are stacked in one scroll viewer and get all the height they need, so their own scroll viewers
    /// never scroll, but they still take the mouse wheel. The panel scrolls the outer scroll viewer instead.
    /// </summary>
    private void TreePanelOnPreviewMouseWheel(
        object sender,
        MouseWheelEventArgs e)
        => ScrollWithMouseWheel(TreeScrollViewer, e);

    /// <summary>
    /// Scrolls <paramref name="scrollViewer"/> with a mouse-wheel turn that inner scroll viewers would otherwise take.
    /// </summary>
    /// <param name="scrollViewer">The scroll viewer to scroll.</param>
    /// <param name="e">The mouse-wheel event, marked handled.</param>
    internal static void ScrollWithMouseWheel(
        ScrollViewer scrollViewer,
        MouseWheelEventArgs e)
    {
        if (e.Handled)
        {
            return;
        }

        e.Handled = true;
        scrollViewer.RaiseEvent(
            new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
            {
                RoutedEvent = MouseWheelEvent,
                Source = scrollViewer,
            });
    }

    private void TreePanelOnKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (IsNavigationPeekOpen &&
            e.Key == Key.Enter &&
            e.OriginalSource is SampleTreeViewItem { IsSelected: true })
        {
            CloseNavigationPeek();
            e.Handled = true;
        }
    }

    private void OnPreviewMouseDownCloseNavigationPeek(
        object sender,
        MouseButtonEventArgs e)
    {
        if (IsNavigationPeekOpen &&
            e.OriginalSource is DependencyObject source &&
            !IsWithin(source, NavigationHost) &&
            !IsWithin(source, NavigationRail))
        {
            CloseNavigationPeek();
        }
    }

    private void OnKeyDownCloseNavigationPeek(
        object sender,
        KeyEventArgs e)
    {
        if (IsNavigationPeekOpen && e.Key == Key.Escape)
        {
            CloseNavigationPeek();
            RailToggle.Focus();
            e.Handled = true;
        }
    }

    private void NavigationSplitterOnDragCompleted(
        object sender,
        DragCompletedEventArgs e)
        => ApplySplitterWidth(NavigationColumn.ActualWidth);

    private void NavigationSplitterOnMouseDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        ToggleNavigation();
        e.Handled = true;
    }

    private static bool IsWithin(
        DependencyObject source,
        DependencyObject container)
    {
        for (var current = source; current is not null; current = GetParent(current))
        {
            if (ReferenceEquals(current, container))
            {
                return true;
            }
        }

        return false;
    }

    private static T? FindAncestor<T>(DependencyObject source)
        where T : DependencyObject
    {
        for (var current = source; current is not null; current = GetParent(current))
        {
            if (current is T match)
            {
                return match;
            }
        }

        return null;
    }

    /// <summary>
    /// Text elements (a Run in a tree item's header) are not visuals; walk their logical parent instead.
    /// </summary>
    private static DependencyObject? GetParent(DependencyObject current)
        => current is Visual or System.Windows.Media.Media3D.Visual3D
            ? VisualTreeHelper.GetParent(current)
            : LogicalTreeHelper.GetParent(current);
}