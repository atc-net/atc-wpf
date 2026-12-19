namespace Atc.Wpf.Components.Tests.Notifications;

/// <content>
/// The tray icon's tooltip and popup content written in a view, as a page writes them in XAML: bindings to a named
/// element of the view and to the view's data context work, without binding errors, in each look.
/// </content>
public sealed partial class TrayIconTests
{
    public static TheoryData<AtcLook, bool> LooksAndOrders
        => new()
        {
            { AtcLook.Classic, false },
            { AtcLook.Fluent, false },
            { AtcLook.Fluent, true },
        };

    /// <param name="look">The look of the window the view is shown in.</param>
    /// <param name="contentBeforeTheView">
    /// <see langword="false"/>: the icon is in the view before its content is set, as the XAML reader builds a page;
    /// <see langword="true"/>: the content is set first and the icon put in the view afterwards, as code may do.
    /// </param>
    [StaTheory]
    [MemberData(nameof(LooksAndOrders))]
    public void Content_in_a_view_binds_to_named_elements_and_the_data_context_without_binding_errors(
        AtcLook look,
        bool contentBeforeTheView)
    {
        using var capture = BindingTraceCapture.Start();

        var view = new Grid { DataContext = new TrayStatus("Running") };
        NameScope.SetNameScope(view, new NameScope());
        var title = new TextBox { Text = "Tray title" };
        view.Children.Add(title);
        view.RegisterName("TbToolTip", title);

        var toolTipTitle = TitleBoundToTheView();
        var popupTitle = TitleBoundToTheView();
        var popupStatus = new TextBlock();
        popupStatus.SetBinding(TextBlock.TextProperty, new Binding(nameof(TrayStatus.Status)));

        var trayIcon = new TrayIcon(CreateHost);
        trayIcon.BeginInit();

        if (!contentBeforeTheView)
        {
            view.Children.Add(trayIcon);
        }

        trayIcon.TrayToolTip = new StackPanel { Children = { toolTipTitle } };
        trayIcon.TrayPopup = new Border { Child = new StackPanel { Children = { popupTitle, popupStatus } } };

        if (contentBeforeTheView)
        {
            view.Children.Add(trayIcon);
        }

        trayIcon.EndInit();

        using (trayIcon)
        using (var host = FluentHost.Show(view, look))
        {
            host.Settle();
            Assert.True(capture.Events.Count == 0, "Shown: " + string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));

            hosts[0].RaiseAction(TrayIconAction.PopupOpen, 10, 10);
            host.Settle();
            Assert.Equal("Tray title", toolTipTitle.Text);
            hosts[0].RaiseAction(TrayIconAction.PopupClose);

            hosts[0].RaiseAction(TrayIconAction.KeyClick, 10, 10);
            host.Settle();
            Assert.True(trayIcon.TrayPopupHost!.IsOpen);
            Assert.Equal("Tray title", popupTitle.Text);
            Assert.Equal("Running", popupStatus.Text);
            trayIcon.TrayPopupHost.IsOpen = false;

            Assert.True(capture.Events.Count == 0, "Opened: " + string.Join(Environment.NewLine, capture.Events.Select(e => e.Message)));
        }
    }

    private static TextBlock TitleBoundToTheView()
    {
        var text = new TextBlock();
        text.SetBinding(TextBlock.TextProperty, new Binding(nameof(TextBox.Text)) { ElementName = "TbToolTip" });
        return text;
    }

    private sealed record TrayStatus(string Status);
}