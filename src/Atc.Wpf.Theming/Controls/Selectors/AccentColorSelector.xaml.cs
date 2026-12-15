// ReSharper disable LoopCanBeConvertedToQuery
namespace Atc.Wpf.Theming.Controls.Selectors;

public partial class AccentColorSelector : INotifyPropertyChanged
{
    private string selectedKey = string.Empty;
    private CultureInfo? namesCulture;
    private bool isRefreshingNames;

    [DependencyProperty(DefaultValue = RenderColorIndicatorType.Square)]
    private RenderColorIndicatorType renderColorIndicatorType;

    /// <summary>
    /// Initializes a new instance of the <see cref="AccentColorSelector"/> class.
    /// </summary>
    public AccentColorSelector()
    {
        InitializeComponent();

        var detectTheme = ThemeManager.Current.DetectTheme(this);
        if (detectTheme is not null)
        {
            SelectedKey = detectTheme.ColorScheme;
        }

        Loaded += OnLoadedSubscribeToChanges;
        Unloaded += OnUnloadedUnsubscribeFromChanges;

        PopulateData();
    }

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Gets or sets the available accent colors, sorted by display name.
    /// </summary>
    public IList<ColorItem> Items { get; set; } = new List<ColorItem>();

    /// <summary>
    /// Gets or sets the name of the selected color scheme. Setting it changes the application accent;
    /// empty values are ignored.
    /// </summary>
    public string SelectedKey
    {
        get => selectedKey;
        set
        {
            // While the names are made anew, the list writes back the choice it had: that is no choice.
            if (string.IsNullOrEmpty(value) ||
                isRefreshingNames)
            {
                return;
            }

            selectedKey = value;
            OnPropertyChanged();

            // Without an application (a test, or an app that has shut down) there is no accent to set.
            if (Application.Current is null)
            {
                return;
            }

            var currentTheme = ThemeManager.Current.DetectTheme(Application.Current);
            if (string.Equals(currentTheme?.ColorScheme, value, StringComparison.Ordinal))
            {
                return;
            }

            // An accent picked by hand wins over following the Windows accent color.
            WindowsThemeSync.Stop(WindowsThemeSyncMode.Accent);
            ThemeManager.Current.ChangeThemeColorScheme(
                Application.Current,
                value);
        }
    }

    /// <summary>
    /// Raises the <see cref="PropertyChanged"/> event.
    /// </summary>
    /// <param name="propertyName">The name of the property that changed.</param>
    protected virtual void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }

    private void PopulateData()
    {
        if (string.IsNullOrEmpty(SelectedKey))
        {
            selectedKey = "Blue";
        }

        var list = new List<ColorItem>();
        namesCulture = CultureManager.UiCulture;

        foreach (var item in ThemeManager.Current
                     .Themes
                     .Where(x => !x.ColorScheme.Contains(
                         '.',
                         StringComparison.Ordinal))
                     .GroupBy(
                         x => x.ColorScheme,
                         StringComparer.Ordinal)
                     .Select(x => x.First())
                     .OrderBy(
                         x => x.ColorScheme,
                         StringComparer.Ordinal))
        {
            var translatedName = ColorNames.ResourceManager.GetString(
                item.ColorScheme,
                namesCulture);
            var showcaseBrush = FrozenCopyOf(item.ShowcaseBrush);

            list.Add(
                new ColorItem(
                    item.ColorScheme,
                    translatedName ?? "#" + item.ColorScheme,
                    DisplayHexCode: string.Empty,
                    showcaseBrush,
                    showcaseBrush));
        }

        Items = list
            .OrderBy(
                x => x.DisplayName,
                StringComparer.Ordinal)
            .ToList();
    }

    /// <summary>
    /// A theme's brush belongs to the thread that loaded the themes first, which need not be this control's (a test, a
    /// splash on a thread of its own): a frozen copy can be used on any thread.
    /// </summary>
    private static Brush FrozenCopyOf(Brush brush)
    {
        // A frozen brush has no dispatcher; IsFrozen itself may only be read on the owner's thread.
        if (brush.Dispatcher is not { } owner)
        {
            return brush;
        }

        return owner.CheckAccess()
            ? CopyIfFreezable(brush)
            : owner.Invoke(() => CopyIfFreezable(brush));

        static Brush CopyIfFreezable(Brush source)
            => source.CanFreeze ? (Brush)source.GetAsFrozen() : source;
    }

    private void OnLoadedSubscribeToChanges(
        object sender,
        RoutedEventArgs e)
    {
        // ThemeManager is process-wide: only listen while in the visual tree, otherwise it keeps this control alive.
        ThemeManager.Current.ThemeChanged -= OnThemeChanged;
        ThemeManager.Current.ThemeChanged += OnThemeChanged;

        // The language too: the event never keeps a subscriber alive, but a selector of a closed window would get it
        // until it is collected.
        CultureManager.UiCultureChanged -= OnUiCultureChanged;
        CultureManager.UiCultureChanged += OnUiCultureChanged;

        // Away from its window it heard neither: show the accent and the language as they are now, setting neither.
        ShowCurrentAccent();

        if (!Equals(namesCulture, CultureManager.UiCulture))
        {
            RefreshNames();
        }
    }

    private void OnUnloadedUnsubscribeFromChanges(
        object sender,
        RoutedEventArgs e)
    {
        ThemeManager.Current.ThemeChanged -= OnThemeChanged;
        CultureManager.UiCultureChanged -= OnUiCultureChanged;
    }

    /// <summary>
    /// Shows an accent applied from elsewhere, such as Windows theme sync, without applying it again.
    /// </summary>
    private void OnThemeChanged(
        object? sender,
        ThemeChangedEventArgs e)
    {
        if (e.Target is not Application ||
            string.Equals(selectedKey, e.NewTheme.ColorScheme, StringComparison.Ordinal))
        {
            return;
        }

        selectedKey = e.NewTheme.ColorScheme;
        OnPropertyChanged(nameof(SelectedKey));
    }

    private void OnUiCultureChanged(
        object? sender,
        EventArgs e)
        => RefreshNames();

    /// <summary>
    /// The colors named in the new language; the accent stays as it is, a language switch sets none.
    /// </summary>
    private void RefreshNames()
    {
        isRefreshingNames = true;

        try
        {
            PopulateData();
            OnPropertyChanged(nameof(Items));
        }
        finally
        {
            isRefreshingNames = false;
        }

        OnPropertyChanged(nameof(SelectedKey));
    }

    private void ShowCurrentAccent()
    {
        var theme = Application.Current is { } application
            ? ThemeManager.Current.DetectTheme(application)
            : ThemeManager.Current.DetectTheme(this);

        if (theme is null ||
            string.Equals(selectedKey, theme.ColorScheme, StringComparison.Ordinal))
        {
            return;
        }

        selectedKey = theme.ColorScheme;
        OnPropertyChanged(nameof(SelectedKey));
    }
}