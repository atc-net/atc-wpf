namespace Atc.Wpf.Sample.SamplesWpfTheming.Window;

/// <summary>
/// A dialog built from a <see cref="DialogHeader"/>, content and a <see cref="DialogFooter"/>: OK closes it with
/// true through <c>DialogFooter.DialogResult</c>, Cancel (and Esc) with false through <c>IsCancel</c>; both buttons
/// have a <c>DialogFooter.ButtonIcon</c>, shown when the app turns button icons on.
/// </summary>
internal static class DialogHeaderFooterSample
{
    public static bool? ShowDialog(System.Windows.Window? owner)
    {
        var header = new DialogHeader
        {
            Title = "Hub connection",
            Subtitle = "Enter the URL of the hub to connect to.",
            Icon = new BitmapImage(new Uri("pack://application:,,,/Atc.Wpf.Sample;component/Assets/atc.png")),
        };
        DockPanel.SetDock(header, Dock.Top);

        var ok = new Button { Content = "OK", IsDefault = true };
        DialogFooter.SetDialogResult(ok, value: true);
        DialogFooter.SetButtonIcon(ok, DialogButtonIcons.Ok);
        var cancel = new Button { Content = "Cancel", IsCancel = true };
        DialogFooter.SetButtonIcon(cancel, DialogButtonIcons.Cancel);

        // Icons when the app turns them on (DialogFooter.DefaultShowButtonIcons), as in the other dialogs.
        var footer = new DialogFooter();
        footer.Items.Add(ok);
        footer.Items.Add(cancel);
        DockPanel.SetDock(footer, Dock.Bottom);

        var content = new StackPanel { Margin = new Thickness(20) };
        content.Children.Add(new TextBlock { Text = "Hub URL", Margin = new Thickness(0, 0, 0, 4) });
        content.Children.Add(new TextBox { Text = "https://hub.local:5001" });

        var dock = new DockPanel();
        dock.Children.Add(header);
        dock.Children.Add(footer);
        dock.Children.Add(content);

        var dialog = new NiceDialogBox
        {
            Owner = owner,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Width = 480,
            Height = 280,
            ShowCloseButton = true,
            Content = dock,
        };

        return dialog.ShowDialog();
    }
}