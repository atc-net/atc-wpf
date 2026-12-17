namespace Atc.Wpf.Controls.Tests.Navigation;

[Collection(nameof(PackResourceTestGroup))]
public sealed class NavigationViewSearchTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TheSearchBox_IsShownOnlyWithShowSearchBox(AtcLook look)
    {
        var (view, _) = CreateTree();
        var window = Show(view, look);

        try
        {
            Assert.Equal(Visibility.Collapsed, Part(view, "PART_SearchRow").Visibility);

            view.ShowSearchBox = true;
            ThemedHost.Pump();

            Assert.Equal(Visibility.Visible, Part(view, "PART_SearchRow").Visibility);
            Assert.True(Part(view, "PART_SearchBox").IsVisible);
            Assert.False(Part(view, "PART_SearchButton").IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TheSearchBox_IsNamedForUiAutomation_AndHasAWatermark(
        AtcLook look)
    {
        var (view, _) = CreateTree();
        view.ShowSearchBox = true;
        var window = Show(view, look);

        try
        {
            var box = ThemedHost.Part<TextBox>(view, "PART_SearchBox");
            var button = Part(view, "PART_SearchButton");

            Assert.False(string.IsNullOrEmpty(AutomationProperties.GetName(box)));
            Assert.False(string.IsNullOrEmpty(TextBoxHelper.GetWatermark(box)));
            Assert.False(string.IsNullOrEmpty(AutomationProperties.GetName(button)));
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void SearchText_ShowsTheMatchingItemsAndTheItemsAboveThem_IgnoringCase(
        AtcLook look)
    {
        var (view, items) = CreateTree();
        var window = Show(view, look);

        try
        {
            view.SearchText = "CAM";
            ThemedHost.Pump();

            Assert.True(items.Devices.IsVisible);
            Assert.True(items.Cameras.IsVisible);
            Assert.False(items.Home.IsVisible);
            Assert.False(items.Sensors.IsVisible);
            Assert.False(items.Reports.IsVisible);
            Assert.False(items.Devices.IsExpanded);

            view.SearchText = string.Empty;
            ThemedHost.Pump();

            Assert.True(items.Home.IsVisible);
            Assert.True(items.Devices.IsVisible);
            Assert.True(items.Reports.IsVisible);
            Assert.False(items.Cameras.IsVisible);
            Assert.False(items.Devices.IsExpanded);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AMatchingParent_IsShownWithoutItsChildItemsThatDoNotMatch(
        AtcLook look)
    {
        var (view, items) = CreateTree();
        var window = Show(view, look);

        try
        {
            view.SearchText = "dev";
            ThemedHost.Pump();

            Assert.True(items.Devices.IsVisible);
            Assert.False(items.Cameras.IsVisible);
            Assert.False(items.Sensors.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TheFooterItems_AreNotFiltered(AtcLook look)
    {
        var (view, items) = CreateTree();
        var window = Show(view, look);

        try
        {
            view.SearchText = "cam";
            ThemedHost.Pump();

            Assert.True(items.Settings.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AnItemTheAppHid_StaysHiddenWhenItMatches(AtcLook look)
    {
        var (view, items) = CreateTree();
        items.Reports.Visibility = Visibility.Collapsed;
        var window = Show(view, look);

        try
        {
            view.SearchText = "rep";
            ThemedHost.Pump();

            Assert.False(items.Reports.IsVisible);

            view.SearchText = null;
            ThemedHost.Pump();

            Assert.False(items.Reports.IsVisible);
            Assert.Equal(Visibility.Collapsed, items.Reports.Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AMatchUnderAParentTheAppHid_StaysHidden(AtcLook look)
    {
        var (view, items) = CreateTree();
        items.Devices.Visibility = Visibility.Collapsed;
        var window = Show(view, look);

        try
        {
            view.SearchText = "cam";
            ThemedHost.Pump();

            Assert.False(items.Devices.IsVisible);
            Assert.False(items.Cameras.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void EnterInTheBox_SkipsAMatchTheAppHid(AtcLook look)
    {
        var (view, items) = CreateTree();
        view.ShowSearchBox = true;
        items.Home.Visibility = Visibility.Collapsed;
        NavigationViewItem? invoked = null;
        view.ItemInvoked += (_, e) => invoked = e.Item;
        var window = Show(view, look);

        try
        {
            view.SearchText = "o";
            ThemedHost.Pump();

            KeyPress.Send(ThemedHost.Part<TextBox>(view, "PART_SearchBox"), Key.Enter);

            Assert.Same(items.Sensors, invoked);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TheSearch_MatchesInTheLanguageOfTheUi_NotInTheFormatCulture(
        AtcLook look)
    {
        var (view, items) = CreateTree();
        var window = Show(view, look);
        var formatCulture = Thread.CurrentThread.CurrentCulture;

        try
        {
            // Turkish casing has a dotless i: "DEVICES" and "Devices" differ there, but not in the UI language.
            Thread.CurrentThread.CurrentCulture = new CultureInfo("tr-TR");

            view.SearchText = "DEVICES";
            ThemedHost.Pump();

            Assert.True(items.Devices.IsVisible);
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = formatCulture;
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TypingInTheBox_SetsSearchText_AndFiltersTheItems(AtcLook look)
    {
        var (view, items) = CreateTree();
        view.ShowSearchBox = true;
        var window = Show(view, look);

        try
        {
            ThemedHost.Part<TextBox>(view, "PART_SearchBox").Text = "rep";
            ThemedHost.Pump();

            Assert.Equal("rep", view.SearchText);
            Assert.True(items.Reports.IsVisible);
            Assert.False(items.Home.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void EnterInTheBox_InvokesTheFirstMatch(AtcLook look)
    {
        var (view, items) = CreateTree();
        view.ShowSearchBox = true;
        NavigationViewItem? invoked = null;
        view.ItemInvoked += (_, e) => invoked = e.Item;
        var window = Show(view, look);

        try
        {
            view.SearchText = "s";
            ThemedHost.Pump();

            var handled = KeyPress.Send(ThemedHost.Part<TextBox>(view, "PART_SearchBox"), Key.Enter);

            Assert.True(handled);
            Assert.Same(items.Devices, invoked);
            Assert.False(items.Devices.IsExpanded);

            view.SearchText = "sens";
            ThemedHost.Pump();
            KeyPress.Send(ThemedHost.Part<TextBox>(view, "PART_SearchBox"), Key.Enter);

            Assert.Same(items.Sensors, invoked);
            Assert.Same(items.Sensors, view.SelectedItem);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void EscapeInTheBox_ClearsTheSearch_ThenClosesThePaneOverTheContent(
        AtcLook look)
    {
        var (view, _) = CreateTree();
        view.ShowSearchBox = true;
        view.PaneDisplayMode = NavigationViewPaneDisplayMode.LeftCompact;
        var window = Show(view, look);

        try
        {
            view.IsPaneOpen = true;
            view.SearchText = "cam";
            ThemedHost.Pump();
            var box = ThemedHost.Part<TextBox>(view, "PART_SearchBox");

            Assert.True(KeyPress.Send(box, Key.Escape));
            Assert.True(string.IsNullOrEmpty(view.SearchText));
            Assert.True(view.IsPaneOpen);

            Assert.True(KeyPress.Send(box, Key.Escape));
            Assert.False(view.IsPaneOpen);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void DownInTheBox_GoesToTheFirstShownItem_AndTheArrowsSkipTheHiddenOnes(
        AtcLook look)
    {
        var (view, items) = CreateTree();
        view.ShowSearchBox = true;
        var window = Show(view, look);

        try
        {
            view.SearchText = "cam";
            ThemedHost.Pump();
            var box = ThemedHost.Part<TextBox>(view, "PART_SearchBox");
            Assert.True(box.Focus());

            Assert.True(KeyPress.Send(box, Key.Down));
            Assert.True(items.Devices.IsKeyboardFocused);

            KeyPress.Send(items.Devices, Key.Down);
            Assert.True(items.Cameras.IsKeyboardFocused);

            KeyPress.Send(items.Cameras, Key.Down);
            Assert.True(items.Settings.IsKeyboardFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void InTheCompactPane_TheSearchButtonOpensThePane_AndPutsTheFocusInTheBox(
        AtcLook look)
    {
        var (view, _) = CreateTree();
        view.ShowSearchBox = true;
        view.IsPaneOpen = false;
        var window = Show(view, look);

        try
        {
            var button = ThemedHost.Part<ButtonBase>(view, "PART_SearchButton");
            Assert.True(button.IsVisible);
            Assert.False(Part(view, "PART_SearchBox").IsVisible);

            button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, button));
            ThemedHost.Pump();

            Assert.True(view.IsPaneOpen);
            Assert.True(Part(view, "PART_SearchBox").IsKeyboardFocusWithin);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TheSearch_IsDrawnWithoutBindingErrors(AtcLook look)
    {
        using var trace = BindingTraceCapture.Start();
        var (view, _) = CreateTree();
        view.ShowSearchBox = true;
        var window = Show(view, look);

        try
        {
            view.SearchText = "cam";
            ThemedHost.Pump();
            view.IsPaneOpen = false;
            ThemedHost.Pump();
            view.SearchText = null;
            view.IsPaneOpen = true;
            ThemedHost.Pump();

            Assert.Empty(trace.Events);
        }
        finally
        {
            window.Close();
        }
    }

    private static (NavigationView View, TreeItems Items) CreateTree()
    {
        var items = new TreeItems(
            Home: new NavigationViewItem { Content = "Home" },
            Devices: new NavigationViewItem { Content = "Devices" },
            Cameras: new NavigationViewItem { Content = "Cameras" },
            Sensors: new NavigationViewItem { Content = "Sensors" },
            Reports: new NavigationViewItem { Content = "Reports" },
            Settings: new NavigationViewItem { Content = "Settings" });
        items.Devices.MenuItems.Add(items.Cameras);
        items.Devices.MenuItems.Add(items.Sensors);

        var view = new NavigationView();
        view.MenuItems.Add(items.Home);
        view.MenuItems.Add(items.Devices);
        view.MenuItems.Add(items.Reports);
        view.FooterMenuItems.Add(items.Settings);
        return (view, items);
    }

    private static FrameworkElement Part(
        NavigationView view,
        string name)
        => ThemedHost.Part<FrameworkElement>(view, name);

    private static Window Show(
        NavigationView view,
        AtcLook look)
        => ThemedHost.Show(
            view,
            ThemedHost.InLook("Navigation/NavigationView.xaml", look),
            (typeof(NavigationView), "AtcApps.Styles.NavigationView"),
            (typeof(NavigationViewItem), "AtcApps.Styles.NavigationViewItem"));

    private sealed record TreeItems(
        NavigationViewItem Home,
        NavigationViewItem Devices,
        NavigationViewItem Cameras,
        NavigationViewItem Sensors,
        NavigationViewItem Reports,
        NavigationViewItem Settings);
}