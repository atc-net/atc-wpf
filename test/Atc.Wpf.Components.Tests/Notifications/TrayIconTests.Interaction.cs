namespace Atc.Wpf.Components.Tests.Notifications;

/// <summary>
/// The tray icon's single and double click, the WPF tooltip and popup at the icon, and the shell's balloon.
/// </summary>
public sealed partial class TrayIconTests
{
    [StaFact]
    public void Click_WithADoubleClickHandler_WaitsForTheDoubleClickTime()
    {
        var clicks = 0;
        using var trayIcon = CreateTrayIcon();
        trayIcon.Click += (_, _) => clicks++;
        trayIcon.DoubleClick += (_, _) => { };

        hosts[0].RaiseAction(TrayIconAction.Click);
        var clicksAtOnce = clicks;
        DispatcherPump.Until(() => clicks > 0, TimeSpan.FromSeconds(2));

        Assert.Equal(0, clicksAtOnce);
        Assert.Equal(1, clicks);
    }

    [StaFact]
    public void Click_WithADoubleClickCommand_WaitsForTheDoubleClickTime()
    {
        var executed = false;
        using var trayIcon = CreateTrayIcon(t =>
        {
            t.ClickCommand = new RelayCommand(() => executed = true);
            t.DoubleClickCommand = new RelayCommand(() => { });
        });

        hosts[0].RaiseAction(TrayIconAction.Click);
        var executedAtOnce = executed;
        DispatcherPump.Until(() => executed, TimeSpan.FromSeconds(2));

        Assert.False(executedAtOnce);
        Assert.True(executed);
    }

    /// <summary>
    /// A double-click comes as a select, the double-click and a select for the second release: one double-click and
    /// no click.
    /// </summary>
    [StaFact]
    public void DoubleClick_CancelsTheWaitingClickAndTheSelectAfterIt()
    {
        var clicks = 0;
        var doubleClicks = 0;
        using var trayIcon = CreateTrayIcon();
        trayIcon.Click += (_, _) => clicks++;
        trayIcon.DoubleClick += (_, _) => doubleClicks++;

        hosts[0].RaiseAction(TrayIconAction.Click);
        hosts[0].RaiseAction(TrayIconAction.DoubleClick);
        hosts[0].RaiseAction(TrayIconAction.Click);
        DispatcherPump.For(TimeSpan.FromMilliseconds(400));

        Assert.Equal(0, clicks);
        Assert.Equal(1, doubleClicks);
    }

    [StaFact]
    public void Click_LongAfterADoubleClick_IsAClickAgain()
    {
        var clicks = 0;
        using var trayIcon = CreateTrayIcon();
        trayIcon.Click += (_, _) => clicks++;
        trayIcon.DoubleClick += (_, _) => { };

        hosts[0].RaiseAction(TrayIconAction.Click);
        hosts[0].RaiseAction(TrayIconAction.DoubleClick);
        DispatcherPump.For(TimeSpan.FromMilliseconds(300));
        hosts[0].RaiseAction(TrayIconAction.Click);
        DispatcherPump.Until(() => clicks > 0, TimeSpan.FromSeconds(2));

        Assert.Equal(1, clicks);
    }

    /// <summary>
    /// Enter or Space on the icon is never the start of a double-click.
    /// </summary>
    [StaFact]
    public void KeyClick_IsRaisedAtOnce_AlsoWithADoubleClickHandler()
    {
        var clicks = 0;
        using var trayIcon = CreateTrayIcon();
        trayIcon.Click += (_, _) => clicks++;
        trayIcon.DoubleClick += (_, _) => { };

        hosts[0].RaiseAction(TrayIconAction.KeyClick);

        Assert.Equal(1, clicks);
    }

    [StaFact]
    public void Dispose_DropsAWaitingClick()
    {
        var clicks = 0;
        var trayIcon = CreateTrayIcon();
        trayIcon.Click += (_, _) => clicks++;
        trayIcon.DoubleClick += (_, _) => { };

        hosts[0].RaiseAction(TrayIconAction.Click);
        trayIcon.Dispose();
        DispatcherPump.For(TimeSpan.FromMilliseconds(300));

        Assert.Equal(0, clicks);
    }

    [StaFact]
    public void TrayToolTip_Set_TurnsTheStandardToolTipOff()
    {
        using var trayIcon = CreateTrayIcon(t => t.ToolTipText = "Status");
        var withoutTrayToolTip = hosts[0].LastShowsStandardToolTip;

        trayIcon.TrayToolTip = "Rich status";
        var withTrayToolTip = hosts[0].LastShowsStandardToolTip;
        trayIcon.TrayToolTip = null;

        Assert.True(withoutTrayToolTip);
        Assert.False(withTrayToolTip);
        Assert.True(hosts[0].LastShowsStandardToolTip);
        Assert.Equal(["Add:Status", "Update:Status", "Update:Status"], hosts[0].Calls);
    }

    [StaFact]
    public void PopupOpen_ShowsTheTrayToolTipAtTheIcon_AndPopupCloseHidesIt()
    {
        using var trayIcon = CreateTrayIcon(t => t.TrayToolTip = "Rich status");
        hosts[0].Scale = 0.5;

        hosts[0].RaiseAction(TrayIconAction.PopupOpen, 300, 200);
        var toolTip = Assert.IsType<ToolTip>(trayIcon.OpenToolTip);
        var isOpen = toolTip.IsOpen;
        var placement = (toolTip.Placement, toolTip.HorizontalOffset, toolTip.VerticalOffset);
        hosts[0].RaiseAction(TrayIconAction.PopupClose);

        Assert.True(isOpen);
        Assert.Equal("Rich status", toolTip.Content);
        Assert.Equal((PlacementMode.AbsolutePoint, 150.0, 100.0), placement);
        Assert.False(toolTip.IsOpen);
    }

    [StaFact]
    public void PopupOpen_WithAToolTipAsTrayToolTip_OpensThatToolTip()
    {
        var own = new ToolTip { Content = "Own" };
        using var trayIcon = CreateTrayIcon(t => t.TrayToolTip = own);

        hosts[0].RaiseAction(TrayIconAction.PopupOpen, 10, 10);

        Assert.Same(own, trayIcon.OpenToolTip);
        Assert.True(own.IsOpen);
        own.IsOpen = false;
    }

    [StaFact]
    public void PopupOpen_TheTrayToolTipInheritsTheDataContext()
    {
        using var trayIcon = CreateTrayIcon(t =>
        {
            t.TrayToolTip = new TextBlock();
            t.DataContext = "view model";
        });

        hosts[0].RaiseAction(TrayIconAction.PopupOpen, 10, 10);

        Assert.Equal("view model", trayIcon.OpenToolTip!.DataContext);
        hosts[0].RaiseAction(TrayIconAction.PopupClose);
    }

    [StaFact]
    public void PopupOpen_WithoutATrayToolTip_OpensNothing()
    {
        using var trayIcon = CreateTrayIcon(t => t.ToolTipText = "Status");

        hosts[0].RaiseAction(TrayIconAction.PopupOpen, 10, 10);

        Assert.Null(trayIcon.OpenToolTip);
    }

    [StaFact]
    public void Click_WithATrayPopup_OpensItAtTheIcon_AndStillRaisesClick()
    {
        var clicks = 0;
        var content = new Border { Width = 100, Height = 50 };
        using var trayIcon = CreateTrayIcon(t => t.TrayPopup = content);
        trayIcon.Click += (_, _) => clicks++;
        hosts[0].Scale = 0.5;

        hosts[0].RaiseAction(TrayIconAction.Click, 300, 200);
        var popup = trayIcon.TrayPopupHost;

        Assert.NotNull(popup);
        Assert.True(popup.IsOpen);
        Assert.False(popup.StaysOpen);
        Assert.Same(content, popup.Child);
        Assert.Equal((PlacementMode.AbsolutePoint, 150.0, 100.0), (popup.Placement, popup.HorizontalOffset, popup.VerticalOffset));
        Assert.Equal(1, clicks);
        popup.IsOpen = false;
    }

    [StaFact]
    public void TrayPopup_OpenedWhileTheTrayToolTipShows_ClosesTheToolTip()
    {
        using var trayIcon = CreateTrayIcon(t =>
        {
            t.TrayToolTip = "Rich status";
            t.TrayPopup = new Border();
        });

        hosts[0].RaiseAction(TrayIconAction.PopupOpen, 10, 10);
        var toolTip = trayIcon.OpenToolTip!;
        hosts[0].RaiseAction(TrayIconAction.KeyClick, 10, 10);

        Assert.False(toolTip.IsOpen);
        Assert.True(trayIcon.TrayPopupHost!.IsOpen);
        trayIcon.TrayPopupHost.IsOpen = false;
    }

    [StaFact]
    public void TrayPopup_SelectedAgainWhileOpen_Closes()
    {
        using var trayIcon = CreateTrayIcon(t => t.TrayPopup = new Border());

        hosts[0].RaiseAction(TrayIconAction.KeyClick, 10, 10);
        hosts[0].RaiseAction(TrayIconAction.KeyClick, 10, 10);

        Assert.False(trayIcon.TrayPopupHost!.IsOpen);
    }

    /// <summary>
    /// A click on the icon while the popup is open closes the popup first (it is a click outside it); the select that
    /// follows must not open it again, but a later one does.
    /// </summary>
    [StaFact]
    public void TrayPopup_TheClickThatClosedIt_DoesNotOpenItAgain()
    {
        using var trayIcon = CreateTrayIcon(t => t.TrayPopup = new Border());
        hosts[0].RaiseAction(TrayIconAction.Click, 10, 10);
        DispatcherPump.Idle();

        trayIcon.TrayPopupHost!.IsOpen = false;
        hosts[0].RaiseAction(TrayIconAction.Click, 10, 10);
        var reopenedAtOnce = trayIcon.TrayPopupHost.IsOpen;
        DispatcherPump.For(TimeSpan.FromMilliseconds(300));
        hosts[0].RaiseAction(TrayIconAction.Click, 10, 10);

        Assert.False(reopenedAtOnce);
        Assert.True(trayIcon.TrayPopupHost.IsOpen);
        trayIcon.TrayPopupHost.IsOpen = false;
    }

    /// <summary>
    /// With a double-click handler the click is raised only after the double-click time, longer after the popup closed
    /// than a check made then would allow; the click that closed it must still not open it again.
    /// </summary>
    [StaFact]
    public void TrayPopup_TheClickThatClosedIt_DoesNotOpenItAgain_WhenTheClickWaitsForADoubleClick()
    {
        using var trayIcon = CreateTrayIcon(t =>
        {
            t.TrayPopup = new Border();
            t.DoubleClick += (_, _) => { };
        });
        hosts[0].RaiseAction(TrayIconAction.Click, 10, 10);
        DispatcherPump.Until(() => trayIcon.TrayPopupHost is { IsOpen: true }, TimeSpan.FromSeconds(2));

        trayIcon.TrayPopupHost!.IsOpen = false;
        hosts[0].RaiseAction(TrayIconAction.Click, 10, 10);
        DispatcherPump.For(TimeSpan.FromMilliseconds(300));

        Assert.False(trayIcon.TrayPopupHost.IsOpen);
    }

    [StaFact]
    public void TrayToolTip_ChangedWhileShown_ClosesIt()
    {
        using var trayIcon = CreateTrayIcon(t => t.TrayToolTip = "Old");
        hosts[0].RaiseAction(TrayIconAction.PopupOpen, 10, 10);
        var toolTip = trayIcon.OpenToolTip!;

        trayIcon.TrayToolTip = "New";

        Assert.False(toolTip.IsOpen);
        Assert.Null(trayIcon.OpenToolTip);
    }

    [StaFact]
    public void TrayPopup_Escape_ClosesIt()
    {
        var content = new Border();
        using var trayIcon = CreateTrayIcon(t => t.TrayPopup = content);
        hosts[0].RaiseAction(TrayIconAction.KeyClick, 10, 10);

        var args = KeyPress.CreateArgs(UIElement.PreviewKeyDownEvent, Key.Escape, content);
        content.RaiseEvent(args);

        Assert.True(args.Handled);
        Assert.False(trayIcon.TrayPopupHost!.IsOpen);
    }

    [StaFact]
    public void TrayPopup_InheritsTheDataContext()
    {
        var content = new Border();
        using var trayIcon = CreateTrayIcon(t =>
        {
            t.TrayPopup = content;
            t.DataContext = "view model";
        });

        hosts[0].RaiseAction(TrayIconAction.KeyClick, 10, 10);

        Assert.Equal("view model", content.DataContext);
        trayIcon.TrayPopupHost!.IsOpen = false;
    }

    [StaFact]
    public void ShowBalloonTip_ShowsItThroughTheShell()
    {
        using var trayIcon = CreateTrayIcon();

        var shown = trayIcon.ShowBalloonTip("Backup", "Done", TrayIconBalloonIcon.Warning, playSound: false);

        Assert.True(shown);
        Assert.Equal(["Add:", "Balloon:Backup|Done|Warning|False"], hosts[0].Calls);
    }

    [StaFact]
    public void ShowBalloonTip_WhenTheShellRefusesIt_ReturnsFalse()
    {
        using var trayIcon = CreateTrayIcon();
        hosts[0].BalloonResult = false;

        Assert.False(trayIcon.ShowBalloonTip("Backup", "Done"));
    }

    [StaFact]
    public void ShowBalloonTip_WithoutAnIcon_ReturnsFalse()
    {
        using var trayIcon = new TrayIcon(() => new FakeTrayIconHost { AddResult = false });
        trayIcon.BeginInit();
        trayIcon.EndInit();

        Assert.False(trayIcon.ShowBalloonTip("Backup", "Done"));
    }

    [StaFact]
    public void HideBalloonTip_RemovesTheBalloon()
    {
        using var trayIcon = CreateTrayIcon();

        trayIcon.HideBalloonTip();

        Assert.Equal(["Add:", "HideBalloon"], hosts[0].Calls);
    }

    [StaFact]
    public void BalloonActions_RaiseTheBalloonEvents()
    {
        var events = new List<string>();
        using var trayIcon = CreateTrayIcon();
        trayIcon.BalloonTipClicked += (_, _) => events.Add("Clicked");
        trayIcon.BalloonTipClosed += (_, _) => events.Add("Closed");

        hosts[0].RaiseAction(TrayIconAction.BalloonClick);
        hosts[0].RaiseAction(TrayIconAction.BalloonClosed);

        Assert.Equal(["Clicked", "Closed"], events);
    }
}