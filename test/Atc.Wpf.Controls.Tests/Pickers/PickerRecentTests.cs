namespace Atc.Wpf.Controls.Tests.Pickers;

[Collection(nameof(PackResourceTestGroup))]
public sealed class PickerRecentTests : IDisposable
{
    private const string UnreachableFolder = @"\\atc-wpf-tests-no-such-host\share\folder";

    private readonly string folder = Path.Combine(Path.GetTempPath(), "atc-wpf-tests", Guid.NewGuid().ToString("N"));
    private readonly List<Window> windows = [];

    public PickerRecentTests()
    {
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        Directory.CreateDirectory(folder);
    }

    public void Dispose()
    {
        // An open menu holds the mouse capture. Giving it back while the dispatcher shuts down hangs in WPF's stylus
        // input (it waits for the pen thread), so menus are closed and the capture given back first.
        foreach (var window in windows)
        {
            var menu = window.Content switch
            {
                DirectoryPicker directoryPicker => directoryPicker.RecentDropDown.Menu,
                FilePicker filePicker => filePicker.RecentDropDown.Menu,
                _ => null,
            };

            if (menu is not null)
            {
                menu.IsOpen = false;
            }
        }

        Mouse.Capture(null);
        ThemedHost.Pump();

        foreach (var window in windows)
        {
            window.Close();
        }

        ThemedHost.Pump();

        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
        Directory.Delete(folder, recursive: true);
    }

    [StaFact]
    public void RecentButton_ShowsOnlyWithAStore_AndIsDimmedWhileTheListIsEmpty()
    {
        var sut = new DirectoryPicker();
        Assert.Equal(Visibility.Collapsed, sut.RecentButton.Visibility);

        var store = NewStore();
        sut.RecentStore = store;
        Assert.Equal(Visibility.Visible, sut.RecentButton.Visibility);
        Assert.False(sut.RecentButton.IsEnabled);

        store.Add(SubFolder("One"));
        Assert.True(sut.RecentButton.IsEnabled);

        sut.ShowRecent = false;
        Assert.Equal(Visibility.Collapsed, sut.RecentButton.Visibility);

        sut.RecentStore = null;
        sut.ShowRecent = true;
        Assert.Equal(Visibility.Collapsed, sut.RecentButton.Visibility);
    }

    [StaFact]
    public void TheRecentButton_IsNamedForScreenReaders()
    {
        var sut = new DirectoryPicker { RecentStore = NewStore() };
        Show(sut);

        Assert.Equal(Atc.Wpf.Resources.Word.Recent, AutomationProperties.GetName(sut.RecentButton));
    }

    [StaFact]
    public void Open_ListsTheRecentFolders_NewestFirst_ThenClearList()
    {
        var one = SubFolder("One");
        var two = SubFolder("Two");
        var store = NewStore();
        store.Add(one);
        store.Add(two);
        var sut = new DirectoryPicker { RecentStore = store };
        Show(sut);

        sut.RecentDropDown.Open();
        ThemedHost.Pump();

        var menu = sut.RecentDropDown.Menu!;
        Assert.True(menu.IsOpen);
        Assert.Equal(4, menu.Items.Count);
        Assert.Equal(two, HeaderText(menu, 0));
        Assert.Equal(one, HeaderText(menu, 1));
        Assert.IsType<Separator>(menu.Items[2]);
        Assert.Equal(Atc.Wpf.Resources.Miscellaneous.ClearList, HeaderText(menu, 3));

        menu.IsOpen = false;
    }

    [StaFact]
    public void ChoosingAFolderFromTheList_SetsTheValue_AndMovesItFirst()
    {
        var one = SubFolder("One");
        var store = NewStore();
        store.Add(one);
        store.Add(SubFolder("Two"));
        var sut = new DirectoryPicker { RecentStore = store };
        Show(sut);

        sut.RecentDropDown.Open();
        ThemedHost.Pump();
        Click(sut.RecentDropDown.Menu!, 1);

        Assert.Equal(one, sut.Value?.FullName);
        Assert.Equal(one, store.Items[0]);
    }

    [StaFact]
    public void ClearList_EmptiesTheStore_AndDimsTheButton()
    {
        var store = NewStore();
        store.Add(SubFolder("One"));
        var sut = new DirectoryPicker { RecentStore = store };
        Show(sut);

        sut.RecentDropDown.Open();
        ThemedHost.Pump();
        Click(sut.RecentDropDown.Menu!, 2);

        Assert.Empty(store.Items);
        Assert.False(sut.RecentButton.IsEnabled);
        Assert.Null(sut.Value);
    }

    [StaFact]
    public void ABrowsedFolder_IsAdded_ButAValueSetByCode_IsNot()
    {
        var store = NewStore();
        var sut = new DirectoryPicker { RecentStore = store };

        sut.Value = new DirectoryInfo(SubFolder("Code"));
        Assert.Empty(store.Items);

        var browsed = SubFolder("Browsed");
        sut.OnDirectoryChosen(browsed);

        Assert.Equal(browsed, sut.Value?.FullName);
        Assert.Equal([browsed], store.Items);
    }

    [StaFact]
    public void AFolderThatCannotBeReached_IsListedAtOnce_AndDimmedWhenTheCheckGivesUp()
    {
        var reachable = SubFolder("One");
        var store = NewStore();
        store.Add(reachable);
        store.Add(UnreachableFolder);
        var sut = new DirectoryPicker { RecentStore = store };
        Show(sut);
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher));
        var timeout = RecentPathsDropDown.AvailabilityTimeout;
        RecentPathsDropDown.AvailabilityTimeout = TimeSpan.FromMilliseconds(500);

        try
        {
            var stopwatch = Stopwatch.StartNew();
            sut.RecentDropDown.Open();
            Assert.True(stopwatch.Elapsed < TimeSpan.FromMilliseconds(400), stopwatch.Elapsed.ToString());

            var menu = sut.RecentDropDown.Menu!;
            PumpUntil(() => sut.RecentDropDown.Checks.IsCompleted);

            var unreachable = Assert.IsType<RecentPathEntry>(menu.Items[0]);
            Assert.Equal(UnreachableFolder, unreachable.Path);
            Assert.False(unreachable.IsAvailable);
            Assert.Equal(Atc.Wpf.Resources.Miscellaneous.NotAvailableNow, unreachable.ToolTip);
            Assert.Equal(0.5, HeaderTextBlock(menu, 0).Opacity);

            Assert.True(Assert.IsType<RecentPathEntry>(menu.Items[1]).IsAvailable);
            Assert.Equal(1, HeaderTextBlock(menu, 1).Opacity);
            Assert.Equal([UnreachableFolder, reachable], store.Items);

            menu.IsOpen = false;
        }
        finally
        {
            RecentPathsDropDown.AvailabilityTimeout = timeout;
        }
    }

    [StaFact]
    public void FilePicker_ListsRecentFiles_DimsAMissingOne_AndAddsAChosenFile()
    {
        var existing = Path.Combine(folder, "existing.txt");
        File.WriteAllText(existing, "x");
        var missing = Path.Combine(folder, "missing.txt");
        var store = NewStore();
        store.Add(existing);
        store.Add(missing);
        var sut = new FilePicker { RecentStore = store };
        Show(sut);
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(Dispatcher.CurrentDispatcher));

        sut.RecentDropDown.Open();
        var menu = sut.RecentDropDown.Menu!;
        PumpUntil(() => sut.RecentDropDown.Checks.IsCompleted);

        Assert.False(Assert.IsType<RecentPathEntry>(menu.Items[0]).IsAvailable);
        Assert.True(Assert.IsType<RecentPathEntry>(menu.Items[1]).IsAvailable);

        Click(menu, 1);
        Assert.Equal(existing, sut.Value?.FullName);
        Assert.Equal(existing, store.Items[0]);

        var chosen = Path.Combine(folder, "chosen.txt");
        sut.OnFileChosen(chosen);
        Assert.Equal([chosen, existing, missing], store.Items);
    }

    [StaFact]
    public void PickersSharingAStore_FollowEachOther()
    {
        var store = NewStore();
        var first = new DirectoryPicker { RecentStore = store };
        var second = new DirectoryPicker { RecentStore = store };

        first.OnDirectoryChosen(SubFolder("One"));

        Assert.True(second.RecentButton.IsEnabled);
    }

    private RecentItemsStore NewStore()
        => new(Path.Combine(folder, $"recent-{Guid.NewGuid():N}.json"));

    private string SubFolder(string name)
        => Directory.CreateDirectory(Path.Combine(folder, name)).FullName;

    private void Show(FrameworkElement content)
    {
        var window = new Window
        {
            Content = content,
            Width = 500,
            Height = 100,
            Left = -10000,
            Top = -10000,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };

        windows.Add(window);
        window.Show();
        ThemedHost.Pump();
    }

    private static MenuItem Container(
        ContextMenu menu,
        int index)
        => Assert.IsType<MenuItem>(menu.ItemContainerGenerator.ContainerFromIndex(index));

    private static TextBlock HeaderTextBlock(
        ContextMenu menu,
        int index)
    {
        var container = Container(menu, index);
        container.ApplyTemplate();
        container.UpdateLayout();
        return FindDescendant<TextBlock>(container, x => x.DataContext is RecentPathEntry);
    }

    private static string HeaderText(
        ContextMenu menu,
        int index)
        => HeaderTextBlock(menu, index).Text;

    private static void Click(
        ContextMenu menu,
        int index)
    {
        var container = Container(menu, index);
        container.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent, container));
        ThemedHost.Pump();
    }

    private static T FindDescendant<T>(
        DependencyObject parent,
        Func<T, bool> match)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);

            if (child is T found && match(found))
            {
                return found;
            }

            try
            {
                return FindDescendant(child, match);
            }
            catch (InvalidOperationException)
            {
                // Not under this child.
            }
        }

        throw new InvalidOperationException($"No {typeof(T).Name} found.");
    }

    private static void PumpUntil(Func<bool> condition)
    {
        var stopwatch = Stopwatch.StartNew();

        while (!condition())
        {
            Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(10), "The condition was not met in time.");

            var frame = new DispatcherFrame();
            var timer = new DispatcherTimer(TimeSpan.FromMilliseconds(20), DispatcherPriority.Background, (_, _) => frame.Continue = false, Dispatcher.CurrentDispatcher);
            timer.Start();
            Dispatcher.PushFrame(frame);
            timer.Stop();
        }

        ThemedHost.Pump();
    }
}