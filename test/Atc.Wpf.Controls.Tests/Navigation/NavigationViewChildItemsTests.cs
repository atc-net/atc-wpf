namespace Atc.Wpf.Controls.Tests.Navigation;

[Collection(nameof(PackResourceTestGroup))]
public sealed class NavigationViewChildItemsTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AChild_IsShownUnderItsParent_OnlyWhileTheParentIsExpanded(
        AtcLook look)
    {
        var (view, devices, cameras, sensors) = CreateTree();
        var window = Show(view, look);

        try
        {
            Assert.True(devices.HasMenuItems);
            Assert.Equal(0, devices.Depth);
            Assert.Equal(1, cameras.Depth);
            Assert.False(cameras.IsVisible);
            Assert.False(sensors.IsVisible);

            devices.IsExpanded = true;
            ThemedHost.Pump();

            Assert.True(cameras.IsVisible);
            Assert.True(sensors.IsVisible);

            // The children follow their parent in the pane.
            var host = (Panel)VisualTreeHelper.GetParent(devices);
            Assert.Same(host, VisualTreeHelper.GetParent(cameras));
            Assert.Equal(host.Children.IndexOf(devices) + 1, host.Children.IndexOf(cameras));
            Assert.Equal(host.Children.IndexOf(devices) + 2, host.Children.IndexOf(sensors));

            devices.IsExpanded = false;
            ThemedHost.Pump();

            Assert.False(cameras.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AGrandchild_HasDepthTwo_AndShowsOnlyWhenBothAncestorsAreExpanded(
        AtcLook look)
    {
        var (view, devices, cameras, _) = CreateTree();
        var lobby = new NavigationViewItem { Content = "Lobby" };
        cameras.MenuItems.Add(lobby);
        var window = Show(view, look);

        try
        {
            Assert.Equal(2, lobby.Depth);
            Assert.True(cameras.HasMenuItems);

            cameras.IsExpanded = true;
            ThemedHost.Pump();
            Assert.False(lobby.IsVisible);

            devices.IsExpanded = true;
            ThemedHost.Pump();
            Assert.True(lobby.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AChildTheAppHid_StaysHiddenWhenItsParentOpens(AtcLook look)
    {
        var (view, devices, cameras, sensors) = CreateTree();
        sensors.Visibility = Visibility.Collapsed;
        var window = Show(view, look);

        try
        {
            devices.IsExpanded = true;
            ThemedHost.Pump();

            Assert.True(cameras.IsVisible);
            Assert.False(sensors.IsVisible);
            Assert.Equal(Visibility.Collapsed, sensors.Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TheChildItemsOfAParentTheAppHid_StayHidden_AlsoWhenItIsExpanded_AndFollowItsVisibility(
        AtcLook look)
    {
        var (view, devices, cameras, sensors) = CreateTree();
        devices.Visibility = Visibility.Collapsed;
        devices.IsExpanded = true;
        var window = Show(view, look);

        try
        {
            Assert.False(cameras.IsVisible);
            Assert.False(sensors.IsVisible);

            devices.Visibility = Visibility.Visible;
            ThemedHost.Pump();

            Assert.True(cameras.IsVisible);
            Assert.True(sensors.IsVisible);

            devices.Visibility = Visibility.Collapsed;
            ThemedHost.Pump();

            Assert.False(cameras.IsVisible);
            Assert.False(sensors.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void TheChildItemsOfADisabledParent_AreDisabled()
    {
        var (_, devices, cameras, sensors) = CreateTree();

        devices.IsEnabled = false;

        Assert.False(cameras.IsEnabled);
        Assert.False(sensors.IsEnabled);

        devices.IsEnabled = true;

        Assert.True(cameras.IsEnabled);
        Assert.True(sensors.IsEnabled);
    }

    [StaFact]
    public void InvokingAParent_OpensAndClosesIt_AndSelectsIt()
    {
        var (view, devices, _, _) = CreateTree();

        Invoke(devices);

        Assert.True(devices.IsExpanded);
        Assert.Same(devices, view.SelectedItem);

        Invoke(devices);

        Assert.False(devices.IsExpanded);
        Assert.Same(devices, view.SelectedItem);
    }

    [StaFact]
    public void InvokingAParentThatDoesNotSelect_OnlyOpensIt()
    {
        var (view, devices, _, _) = CreateTree();
        var home = new NavigationViewItem { Content = "Home" };
        view.MenuItems.Insert(0, home);
        devices.SelectsOnInvoked = false;
        Invoke(home);

        Invoke(devices);

        Assert.True(devices.IsExpanded);
        Assert.Same(home, view.SelectedItem);
    }

    [StaFact]
    public void InvokingAChild_SelectsIt_AndRaisesItemInvoked()
    {
        var (view, devices, cameras, _) = CreateTree();
        devices.IsExpanded = true;
        NavigationViewItem? invoked = null;
        view.ItemInvoked += (_, e) => invoked = e.Item;

        Invoke(cameras);

        Assert.Same(cameras, invoked);
        Assert.Same(cameras, view.SelectedItem);
        Assert.True(cameras.IsSelected);
        Assert.False(devices.IsSelected);
    }

    [StaFact]
    public void InvokingAChildWithATarget_Navigates()
    {
        var (view, devices, cameras, _) = CreateTree();
        cameras.TargetViewModelType = typeof(CamerasViewModel);
        var service = new NavigationService(type => Activator.CreateInstance(type)!);
        view.NavigationService = service;
        devices.IsExpanded = true;

        Invoke(cameras);

        Assert.IsType<CamerasViewModel>(service.CurrentViewModel);
        Assert.IsType<CamerasViewModel>(view.Content);
    }

    [StaFact]
    public void ASelectedChild_StaysSelected_WhenAnotherItemIsAdded()
    {
        var (view, devices, cameras, _) = CreateTree();
        devices.IsExpanded = true;
        Invoke(cameras);

        view.MenuItems.Add(new NavigationViewItem { Content = "Reports" });
        devices.MenuItems.Add(new NavigationViewItem { Content = "Doors" });

        Assert.Same(cameras, view.SelectedItem);
        Assert.True(cameras.IsSelected);
    }

    [StaFact]
    public void AChildAddedLater_IsInvokable()
    {
        var (view, devices, _, _) = CreateTree();
        var doors = new NavigationViewItem { Content = "Doors" };

        devices.MenuItems.Add(doors);
        Invoke(doors);

        Assert.Same(doors, view.SelectedItem);
        Assert.Equal(1, doors.Depth);
    }

    [StaFact]
    public void AParentRemoved_TakesItsChildrenAndTheirSelectionWithIt()
    {
        var (view, devices, cameras, sensors) = CreateTree();
        devices.IsExpanded = true;
        Invoke(cameras);

        view.MenuItems.Remove(devices);

        Assert.Null(view.SelectedItem);
        Assert.False(cameras.IsSelected);

        Invoke(sensors);
        Assert.Null(view.SelectedItem);
    }

    [StaFact]
    public void AChildRemovedFromItsParent_IsNoLongerInvokable()
    {
        var (view, devices, cameras, _) = CreateTree();

        devices.MenuItems.Remove(cameras);
        Invoke(cameras);

        Assert.Null(view.SelectedItem);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AnItemAddedUnderItself_IsLeftOut(AtcLook look)
    {
        var (view, devices, _, _) = CreateTree();

        devices.MenuItems.Add(devices);
        var window = Show(view, look);

        try
        {
            Assert.Equal(0, devices.Depth);
            Assert.Equal(1, ((Panel)VisualTreeHelper.GetParent(devices)).Children.OfType<NavigationViewItem>().Count(x => ReferenceEquals(x, devices)));
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void NavigationFromCode_SelectsAChild_AndItsCollapsedParentShowsTheSelection(
        AtcLook look)
    {
        var (view, devices, cameras, _) = CreateTree();
        cameras.TargetViewModelType = typeof(CamerasViewModel);
        var service = new NavigationService(type => Activator.CreateInstance(type)!);
        view.NavigationService = service;
        var window = Show(view, look);

        try
        {
            service.NavigateTo<CamerasViewModel>();
            ThemedHost.Pump();

            Assert.Same(cameras, view.SelectedItem);
            Assert.False(devices.IsExpanded);
            Assert.True(devices.IsChildSelected);
            Assert.False(devices.IsSelected);

            devices.IsExpanded = true;
            ThemedHost.Pump();

            Assert.False(devices.IsChildSelected);
            Assert.True(cameras.IsSelected);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void InTheCompactPane_TheChildrenAreHidden_AndTheirParentShowsTheSelection(
        AtcLook look)
    {
        var (view, devices, cameras, _) = CreateTree();
        devices.IsExpanded = true;
        var window = Show(view, look);

        try
        {
            Invoke(cameras);

            view.IsPaneOpen = false;
            ThemedHost.Pump();

            Assert.False(cameras.IsVisible);
            Assert.True(devices.IsChildSelected);

            view.IsPaneOpen = true;
            ThemedHost.Pump();

            Assert.True(cameras.IsVisible);
            Assert.False(devices.IsChildSelected);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void InTheCompactPane_InvokingAParent_OpensThePaneWithTheParentExpanded(
        AtcLook look)
    {
        var (view, devices, cameras, _) = CreateTree();
        view.IsPaneOpen = false;
        var window = Show(view, look);

        try
        {
            Invoke(devices);
            ThemedHost.Pump();

            Assert.True(view.IsPaneOpen);
            Assert.True(devices.IsExpanded);
            Assert.True(cameras.IsVisible);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void RightOpensAParentThenGoesToItsFirstChild_AndLeftGoesBackToTheParentThenClosesIt(
        AtcLook look)
    {
        var (view, devices, cameras, _) = CreateTree();
        var window = Show(view, look);

        try
        {
            Assert.True(devices.Focus());

            KeyPress.Send(devices, Key.Right);
            ThemedHost.Pump();
            Assert.True(devices.IsExpanded);
            Assert.True(devices.IsKeyboardFocused);

            KeyPress.Send(devices, Key.Right);
            Assert.True(cameras.IsKeyboardFocused);

            KeyPress.Send(cameras, Key.Left);
            Assert.True(devices.IsKeyboardFocused);

            KeyPress.Send(devices, Key.Left);
            ThemedHost.Pump();
            Assert.False(devices.IsExpanded);
            Assert.True(devices.IsKeyboardFocused);

            // Opening and closing does not select.
            Assert.Null(view.SelectedItem);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void RightToLeft_TheLeftArrowOpensAndTheRightArrowCloses(
        AtcLook look)
    {
        var (view, devices, cameras, _) = CreateTree();
        view.FlowDirection = FlowDirection.RightToLeft;
        var window = Show(view, look);

        try
        {
            Assert.True(devices.Focus());

            KeyPress.Send(devices, Key.Left);
            ThemedHost.Pump();
            Assert.True(devices.IsExpanded);

            KeyPress.Send(devices, Key.Left);
            Assert.True(cameras.IsKeyboardFocused);

            KeyPress.Send(cameras, Key.Right);
            Assert.True(devices.IsKeyboardFocused);

            KeyPress.Send(devices, Key.Right);
            ThemedHost.Pump();
            Assert.False(devices.IsExpanded);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void UpAndDown_GoThroughTheChildrenOfAnOpenParent_AndSkipThoseOfAClosedOne(
        AtcLook look)
    {
        var (view, devices, cameras, sensors) = CreateTree();
        var reports = new NavigationViewItem { Content = "Reports" };
        view.MenuItems.Add(reports);
        var window = Show(view, look);

        try
        {
            Assert.True(devices.Focus());

            KeyPress.Send(devices, Key.Down);
            Assert.True(reports.IsKeyboardFocused);

            devices.IsExpanded = true;
            ThemedHost.Pump();

            KeyPress.Send(reports, Key.Up);
            Assert.True(sensors.IsKeyboardFocused);

            KeyPress.Send(sensors, Key.Up);
            Assert.True(cameras.IsKeyboardFocused);

            KeyPress.Send(cameras, Key.Up);
            Assert.True(devices.IsKeyboardFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void AParent_OffersExpandCollapseToUiAutomation_AndALeafDoesNot()
    {
        var (_, devices, cameras, _) = CreateTree();
        var parentPeer = UIElementAutomationPeer.CreatePeerForElement(devices);
        var leafPeer = UIElementAutomationPeer.CreatePeerForElement(cameras);

        var expandCollapse = Assert.IsAssignableFrom<IExpandCollapseProvider>(parentPeer.GetPattern(PatternInterface.ExpandCollapse));
        Assert.Equal(ExpandCollapseState.Collapsed, expandCollapse.ExpandCollapseState);

        expandCollapse.Expand();
        Assert.True(devices.IsExpanded);
        Assert.Equal(ExpandCollapseState.Expanded, expandCollapse.ExpandCollapseState);

        expandCollapse.Collapse();
        Assert.False(devices.IsExpanded);

        Assert.Null(leafPeer.GetPattern(PatternInterface.ExpandCollapse));
        Assert.Equal(ExpandCollapseState.LeafNode, ((NavigationViewItemAutomationPeer)leafPeer).ExpandCollapseState);
    }

    [StaFact]
    public void AnItem_TellsUiAutomationItsPlaceAmongItsSiblings()
    {
        var (view, devices, cameras, sensors) = CreateTree();
        var home = new NavigationViewItem { Content = "Home" };
        view.MenuItems.Insert(0, home);

        Assert.Equal(2, UIElementAutomationPeer.CreatePeerForElement(devices).GetPositionInSet());
        Assert.Equal(2, UIElementAutomationPeer.CreatePeerForElement(devices).GetSizeOfSet());
        Assert.Equal(1, UIElementAutomationPeer.CreatePeerForElement(cameras).GetPositionInSet());
        Assert.Equal(2, UIElementAutomationPeer.CreatePeerForElement(sensors).GetPositionInSet());
        Assert.Equal(2, UIElementAutomationPeer.CreatePeerForElement(sensors).GetSizeOfSet());
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TheTree_IsDrawnWithoutBindingErrors(AtcLook look)
    {
        using var trace = BindingTraceCapture.Start();
        var (view, devices, _, _) = CreateTree();
        var window = Show(view, look);

        try
        {
            devices.IsExpanded = true;
            ThemedHost.Pump();
            view.IsPaneOpen = false;
            ThemedHost.Pump();

            Assert.Empty(trace.Events);
        }
        finally
        {
            window.Close();
        }
    }

    private static (NavigationView View, NavigationViewItem Devices, NavigationViewItem Cameras, NavigationViewItem Sensors) CreateTree()
    {
        var cameras = new NavigationViewItem { Content = "Cameras" };
        var sensors = new NavigationViewItem { Content = "Sensors" };
        var devices = new NavigationViewItem { Content = "Devices" };
        devices.MenuItems.Add(cameras);
        devices.MenuItems.Add(sensors);
        var view = new NavigationView();
        view.MenuItems.Add(devices);
        return (view, devices, cameras, sensors);
    }

    private static void Invoke(NavigationViewItem item)
        => item.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, item));

    private static Window Show(
        NavigationView view,
        AtcLook look)
        => ThemedHost.Show(
            view,
            ThemedHost.InLook("Navigation/NavigationView.xaml", look),
            (typeof(NavigationView), "AtcApps.Styles.NavigationView"),
            (typeof(NavigationViewItem), "AtcApps.Styles.NavigationViewItem"));

    private sealed class CamerasViewModel;
}