namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// Shows an <see cref="IToastNotificationHistory"/>: the toasts newest first, chips that filter by kind with a count
/// each, and a Clear button that asks first. An empty history, and a filter that hides every toast, each say so.
/// </summary>
/// <remarks>
/// <c>&lt;atc:ToastNotificationHistoryView History="{Binding ToastHistory}" /&gt;</c>. The question before Clear is
/// asked by <see cref="DialogService"/> when set, else in the window's <see cref="Flyouts.FlyoutHost"/>, else in a
/// dialog box.
/// </remarks>
public partial class ToastNotificationHistoryView
{
    private static readonly ToastNotificationType[] Types =
    [
        ToastNotificationType.Information,
        ToastNotificationType.Success,
        ToastNotificationType.Warning,
        ToastNotificationType.Error,
    ];

    private readonly ObservableCollection<string> selectedTypes = [];
    private readonly KindFilter filter;
    private ListCollectionView? records;
    private INotifyCollectionChanged? watchedItems;
    private bool isAsking;

    /// <summary>
    /// The history shown.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnHistoryChanged))]
    private IToastNotificationHistory? history;

    /// <summary>
    /// Whether Clear asks before it removes the toasts; <see langword="true"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true)]
    private bool confirmClear;

    /// <summary>
    /// Whether the Clear button is shown; <see langword="true"/> by default.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnShowClearButtonChanged))]
    private bool showClearButton;

    /// <summary>
    /// The service that asks before Clear, such as the view model's <see cref="Dialogs.InWindowDialogService"/>;
    /// when <see langword="null"/>, the question is shown in the window's flyout host, or else in a dialog box.
    /// </summary>
    [DependencyProperty]
    private IDialogService? dialogService;

    /// <summary>
    /// The app's own kinds of toast to filter by instead of the four kinds: each record's
    /// <see cref="ToastNotificationRecord.Category"/> (key) and its text in the app's language (value), in the order of
    /// the chips. A chip shows the number of records of its category; a record without a listed category shows only
    /// when no chip is chosen. Set a new dictionary when the app's language changes; <see langword="null"/> filters by
    /// the four kinds again.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnCategoriesChanged))]
    private IDictionary<string, string>? categories;

    /// <summary>
    /// Initializes a new instance of the <see cref="ToastNotificationHistoryView"/> class.
    /// </summary>
    public ToastNotificationHistoryView()
    {
        InitializeComponent();

        filter = new KindFilter(selectedTypes);
        TypeChips.SelectedKeys = selectedTypes;
        selectedTypes.CollectionChanged += OnSelectedTypesChanged;
        UpdateTypeTexts();
        UpdateCounts();

        Loaded += OnLoaded;
        Unloaded += OnUnloaded;

        // The event holds the handler weakly: it ends with this view.
        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    private static void OnHistoryChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var view = (ToastNotificationHistoryView)d;

        if (view.IsLoaded)
        {
            view.Detach();
            view.Attach();
        }
    }

    private static void OnCategoriesChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var view = (ToastNotificationHistoryView)d;

        // A chosen kind is not a category and the other way round: the filter starts again with every record.
        view.filter.ByCategory = e.NewValue is not null;
        view.selectedTypes.Clear();
        view.UpdateTypeTexts();
        view.UpdateCounts();
        view.records?.Refresh();
    }

    private static void OnShowClearButtonChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var view = (ToastNotificationHistoryView)d;
        view.ClearButton.Visibility = (bool)e.NewValue ? Visibility.Visible : Visibility.Collapsed;
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        // A style of its own for the rows, on the theme's: each row is named for a screen reader.
        if (RecordList.ItemContainerStyle is null)
        {
            var rowStyle = new Style(typeof(ListBoxItem), TryFindResource(typeof(ListBoxItem)) as Style);
            rowStyle.Setters.Add(new EventSetter(LoadedEvent, new RoutedEventHandler(OnRowLoaded)));
            RecordList.ItemContainerStyle = rowStyle;
        }

        Attach();
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
        => Detach();

    /// <summary>
    /// While loaded only: the history usually lives longer than the view.
    /// </summary>
    private void Attach()
    {
        if (History is not { } shown)
        {
            UpdateCounts();
            return;
        }

        records = new ListCollectionView(shown.Items)
        {
            Filter = filter.Accepts,
        };
        RecordList.ItemsSource = records;

        watchedItems = shown.Items;
        CollectionChangedEventManager.AddHandler(watchedItems, OnItemsChanged);
        UpdateCounts();
    }

    private void Detach()
    {
        if (watchedItems is not null)
        {
            CollectionChangedEventManager.RemoveHandler(watchedItems, OnItemsChanged);
            watchedItems = null;
        }

        RecordList.ItemsSource = null;
        records?.DetachFromSourceCollection();
        records = null;
    }

    private void OnItemsChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
        => UpdateCounts();

    private void OnSelectedTypesChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
        => records?.Refresh();

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
    {
        UpdateTypeTexts();

        // The rows are made again, with their kind and name in the new language.
        records?.Refresh();
    }

    private void OnRowLoaded(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is ListBoxItem { DataContext: ToastNotificationRecord record } row)
        {
            AutomationProperties.SetName(row, ToastNotificationRecordText.AutomationName(record));
        }
    }

    private void UpdateTypeTexts()
        => TypeChips.Items = Categories is { } shownCategories
            ? new Dictionary<string, string>(shownCategories, StringComparer.Ordinal)
            : Types.ToDictionary(
                type => type.ToString(),
                ToastNotificationRecordText.TypeText,
                StringComparer.Ordinal);

    private void UpdateCounts()
    {
        var items = watchedItems is null ? null : History?.Items;

        // A new dictionary each time: the chips follow the property, not the dictionary.
        TypeChips.ItemCounts = Categories is { } shownCategories
            ? shownCategories.Keys.ToDictionary(
                category => category,
                category => items?.Count(record => string.Equals(record.Category, category, StringComparison.Ordinal)) ?? 0,
                StringComparer.Ordinal)
            : Types.ToDictionary(
                type => type.ToString(),
                type => items?.Count(record => record.Type == type) ?? 0,
                StringComparer.Ordinal);

        ClearButton.IsEnabled = items is { Count: > 0 };
    }

    /// <summary>
    /// A question service that fails is no answer: the history stays, and the failure is traced instead of ending the
    /// app from a click.
    /// </summary>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "The app's question service can fail in any way.")]
    private async void OnClearClick(
        object sender,
        RoutedEventArgs e)
    {
        if (History is not { } shown || shown.Items.Count == 0 || isAsking)
        {
            return;
        }

        if (ConfirmClear)
        {
            isAsking = true;

            try
            {
                var isConfirmed = await GetQuestionService().ConfirmAction(
                    Atc.Wpf.Components.Resources.Miscellaneous.NotificationHistory,
                    Atc.Wpf.Components.Resources.Miscellaneous.ClearNotificationHistoryQuestion,
                    Atc.Wpf.Resources.Word.Clear);

                if (!isConfirmed)
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                Trace.TraceWarning($"{nameof(ToastNotificationHistoryView)}: the question before Clear failed, so the history is kept. {ex.Message}");
                return;
            }
            finally
            {
                isAsking = false;
            }
        }

        shown.Clear();
    }

    private IDialogService GetQuestionService()
    {
        if (DialogService is { } service)
        {
            return service;
        }

        if (Window.GetWindow(this) is { } window &&
            FlyoutHostLocator.Find(window, this) is { } host)
        {
            return new InWindowDialogService(FlyoutHostLocator.GetService(host));
        }

        return new DialogService();
    }

    /// <summary>
    /// Holds the chosen kinds or categories, not the view: the collection view lives as long as the history.
    /// </summary>
    private sealed class KindFilter(ObservableCollection<string> selected)
    {
        public bool ByCategory { get; set; }

        public bool Accepts(object item)
            => item is ToastNotificationRecord record &&
               (selected.Count == 0 ||
                (ByCategory
                    ? record.Category is { } category && selected.Contains(category, StringComparer.Ordinal)
                    : selected.Contains(record.Type.ToString(), StringComparer.Ordinal)));
    }
}