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
    /// Initializes a new instance of the <see cref="ToastNotificationHistoryView"/> class.
    /// </summary>
    public ToastNotificationHistoryView()
    {
        InitializeComponent();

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

    // While loaded only: the history usually lives longer than the view.
    private void Attach()
    {
        if (History is not { } shown)
        {
            UpdateCounts();
            return;
        }

        records = new ListCollectionView(shown.Items)
        {
            Filter = new TypeFilter(selectedTypes).Accepts,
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
        => TypeChips.Items = Types.ToDictionary(
            type => type.ToString(),
            ToastNotificationRecordText.TypeText,
            StringComparer.Ordinal);

    private void UpdateCounts()
    {
        var items = watchedItems is null ? null : History?.Items;

        // A new dictionary each time: the chips follow the property, not the dictionary.
        TypeChips.ItemCounts = Types.ToDictionary(
            type => type.ToString(),
            type => items?.Count(record => record.Type == type) ?? 0,
            StringComparer.Ordinal);

        ClearButton.IsEnabled = items is { Count: > 0 };
    }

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

    // Holds the chosen kinds, not the view: the collection view lives as long as the history.
    private sealed class TypeFilter(ObservableCollection<string> selected)
    {
        public bool Accepts(object item)
            => item is ToastNotificationRecord record &&
               (selected.Count == 0 || selected.Contains(record.Type.ToString(), StringComparer.Ordinal));
    }
}