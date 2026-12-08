namespace Atc.Wpf.Components.Toolboxes;

/// <summary>
/// What a <see cref="Toolbox"/> shows: the tabs, the open one, and one filter that applies to every tab, so switching
/// tabs keeps what was typed.
/// </summary>
public sealed class ToolboxViewModel : ViewModelBase
{
    private ToolboxTab? selectedTab;
    private string filter = string.Empty;
    private bool isShowing;

    /// <summary>
    /// Initializes a new instance of the <see cref="ToolboxViewModel"/> class.
    /// </summary>
    public ToolboxViewModel()
        => Tabs.CollectionChanged += OnTabsChanged;

    /// <summary>
    /// Gets the tabs, in the order they are shown. A tab added here is filtered by <see cref="Filter"/> at once, and
    /// the first tab added opens.
    /// </summary>
    public ObservableCollection<ToolboxTab> Tabs { get; } = [];

    /// <summary>
    /// Gets or sets the open tab.
    /// </summary>
    public ToolboxTab? SelectedTab
    {
        get => selectedTab;
        set
        {
            if (ReferenceEquals(value, selectedTab))
            {
                return;
            }

            selectedTab = value;
            RaisePropertyChanged();
        }
    }

    /// <summary>
    /// Gets or sets what is typed in the filter; it applies to every tab.
    /// </summary>
    public string Filter
    {
        get => filter;
        set
        {
            value ??= string.Empty;

            if (string.Equals(value, filter, StringComparison.Ordinal))
            {
                return;
            }

            filter = value;

            foreach (var tab in Tabs)
            {
                tab.ApplyFilter(filter);
            }

            RaisePropertyChanged();
        }
    }

    /// <summary>
    /// Shows these tabs instead of the ones shown. The tab with the key of the open one opens, else the first.
    /// </summary>
    /// <param name="tabs">The tabs.</param>
    public void Show(IEnumerable<ToolboxTab> tabs)
    {
        ArgumentNullException.ThrowIfNull(tabs);

        var previous = selectedTab?.Key;
        isShowing = true;

        try
        {
            Tabs.Clear();

            foreach (var tab in tabs)
            {
                Tabs.Add(tab);
            }
        }
        finally
        {
            isShowing = false;
        }

        SelectedTab = Tabs.FirstOrDefault(x => string.Equals(x.Key, previous, StringComparison.Ordinal)) ??
                      Tabs.FirstOrDefault();
    }

    /// <summary>
    /// Opens a tab by its key.
    /// </summary>
    /// <param name="key">The tab's key.</param>
    /// <returns><see langword="true"/> when there is such a tab.</returns>
    public bool Open(string key)
    {
        var tab = Tabs.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.Ordinal));

        if (tab is null)
        {
            return false;
        }

        SelectedTab = tab;
        return true;
    }

    private void OnTabsChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
    {
        foreach (var tab in e.NewItems?.OfType<ToolboxTab>() ?? [])
        {
            tab.ApplyFilter(filter);
        }

        if (isShowing)
        {
            return;
        }

        if (selectedTab is null || !Tabs.Contains(selectedTab))
        {
            SelectedTab = Tabs.FirstOrDefault();
        }
    }
}