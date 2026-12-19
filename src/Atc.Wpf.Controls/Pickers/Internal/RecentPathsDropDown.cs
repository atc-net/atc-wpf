using SharedMisc = Atc.Wpf.Resources.Miscellaneous;

namespace Atc.Wpf.Controls.Pickers.Internal;

/// <summary>
/// The recent drop-down of a <see cref="DirectoryPicker"/> or <see cref="FilePicker"/>: a small arrow button that
/// opens a menu with the paths of a <see cref="RecentItemsStore"/> and a "Clear list" command.
/// </summary>
internal sealed class RecentPathsDropDown
{
    private static readonly DataTemplate ItemTemplate = CreateItemTemplate();

    private readonly Button button;
    private readonly Func<string, bool> exists;
    private readonly Action<string> choose;
    private RecentItemsStore? store;
    private bool isShown = true;

    public RecentPathsDropDown(
        Button button,
        Func<string, bool> exists,
        Action<string> choose)
    {
        this.button = button;
        this.exists = exists;
        this.choose = choose;

        button.Click += (_, _) => Open();
        Update();
    }

    /// <summary>Gets or sets how long a path may take to answer before it is shown as not available.</summary>
    internal static TimeSpan AvailabilityTimeout { get; set; } = TimeSpan.FromSeconds(3);

    /// <summary>Gets the menu while it is (or was last) open, for tests.</summary>
    internal ContextMenu? Menu { get; private set; }

    /// <summary>Gets the checks of whether the paths can be reached, started when the menu opened; for tests.</summary>
    internal Task Checks { get; private set; } = Task.CompletedTask;

    public void SetStore(RecentItemsStore? value)
    {
        if (store is not null)
        {
            PropertyChangedEventManager.RemoveHandler(store, OnStoreChanged, nameof(RecentItemsStore.Items));
        }

        store = value;

        if (store is not null)
        {
            PropertyChangedEventManager.AddHandler(store, OnStoreChanged, nameof(RecentItemsStore.Items));
        }

        Update();
    }

    public void SetShown(bool value)
    {
        isShown = value;
        Update();
    }

    /// <summary>Opens the menu with the paths, newest first. Paths that can't be reached are dimmed when the checks
    /// come back; the menu doesn't wait for them, as an offline network folder can take half a minute to answer.</summary>
    public void Open()
    {
        if (store is null)
        {
            return;
        }

        // Another window may have changed the list since.
        store.Reload();

        var entries = store.Items
            .Select(x => new RecentPathEntry(x, x))
            .ToList();

        if (entries.Count == 0)
        {
            return;
        }

        var items = new List<object>(entries);
        items.Add(new Separator());
        items.Add(new RecentPathEntry(path: null, SharedMisc.ClearList));

        Menu ??= CreateMenu();
        Menu.ItemsSource = items;
        Menu.IsOpen = true;

        var notAvailable = SharedMisc.NotAvailableNow;
        Checks = Task.WhenAll(entries.Select(x => CheckAsync(x, notAvailable)));
    }

    private static DataTemplate CreateItemTemplate()
    {
        const string xaml = """
            <DataTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation">
                <TextBlock Text="{Binding Text, Mode=OneTime}" ToolTip="{Binding ToolTip}">
                    <TextBlock.Style>
                        <Style TargetType="TextBlock">
                            <Style.Triggers>
                                <DataTrigger Binding="{Binding IsAvailable}" Value="False">
                                    <Setter Property="Opacity" Value="0.5" />
                                </DataTrigger>
                            </Style.Triggers>
                        </Style>
                    </TextBlock.Style>
                </TextBlock>
            </DataTemplate>
            """;

        var template = (DataTemplate)XamlReader.Parse(xaml);
        template.Seal();
        return template;
    }

    private ContextMenu CreateMenu()
    {
        var menu = new ContextMenu
        {
            Placement = PlacementMode.Bottom,
            PlacementTarget = button,
            ItemTemplate = ItemTemplate,
        };

        menu.AddHandler(MenuItem.ClickEvent, new RoutedEventHandler(OnMenuItemClick));

        // As the button's own menu it finds the app's styles; a right-click opens it too.
        button.ContextMenu = menu;
        return menu;
    }

    private void OnMenuItemClick(
        object sender,
        RoutedEventArgs e)
    {
        if (e.OriginalSource is not MenuItem { DataContext: RecentPathEntry entry })
        {
            return;
        }

        e.Handled = true;

        if (entry.Path is null)
        {
            store?.Clear();
        }
        else
        {
            choose(entry.Path);
        }
    }

    private async Task CheckAsync(
        RecentPathEntry entry,
        string notAvailable)
    {
        var path = entry.Path!;
        bool isAvailable;

        try
        {
            isAvailable = await Task.Run(() => exists(path))
                .WaitAsync(AvailabilityTimeout)
                .ConfigureAwait(true);
        }
        catch (TimeoutException)
        {
            // The check goes on in the background; the answer comes too late for this menu.
            isAvailable = false;
        }

        if (!isAvailable)
        {
            entry.MarkNotAvailable(notAvailable);
        }
    }

    private void OnStoreChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (button.Dispatcher.CheckAccess())
        {
            Update();
        }
        else
        {
            _ = button.Dispatcher.BeginInvoke(Update);
        }
    }

    /// <summary>
    /// Shown with a store; dimmed (a no-op) while its list is empty.
    /// </summary>
    private void Update()
    {
        button.Visibility = store is not null && isShown
            ? Visibility.Visible
            : Visibility.Collapsed;
        button.IsEnabled = store is not null &&
                           store.Items.Count > 0;
    }
}