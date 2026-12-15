namespace Atc.Wpf.Components.Tests.Dialogs;

/// <summary>
/// With no window to own them (a tray app with no window shown, an error before the main window), the dialogs and
/// the print preview open on their own, centred on the screen and shown in the taskbar so they can be found, instead
/// of failing: one rule for every dialog
/// (<see cref="DialogService.GetOwnerWindow"/>, and no owner means an unowned dialog).
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class DialogServiceNoOwnerTests
{
    [StaFact]
    public void ShowInputDialog_WithoutAnyWindow_OpensTheDialogUnowned()
    {
        Assert.Null(Application.Current);
        var sut = new DialogService();
        var opened = AnswerTheOpenDialog<InputDialogBox>(x => Click(x.ButtonBar, DialogBoxButton.Negative));

        var answer = sut.ShowInputDialog("New layout", "Name");

        Assert.Null(answer);
        Assert.True(opened.WasShown, "The dialog was not shown.");
        Assert.Null(opened.Owner);
        Assert.Equal(WindowStartupLocation.CenterScreen, opened.StartupLocation);
        Assert.True(opened.ShowInTaskbar, "An unowned dialog is not in the taskbar, so it can be lost behind other windows.");
    }

    [StaFact]
    public void ShowInputDialog_OwnerResolverGivesNoWindow_OpensTheDialogUnowned()
    {
        var sut = new DialogService(() => null);
        var opened = AnswerTheOpenDialog<InputDialogBox>(x => Click(x.ButtonBar, DialogBoxButton.Affirmative));

        var answer = sut.ShowInputDialog("New layout", "Name", "Main");

        Assert.Equal("Main", answer);
        Assert.True(opened.WasShown, "The dialog was not shown.");
        Assert.Null(opened.Owner);
    }

    [StaFact]
    public void PrintWithPreview_WithoutAnyWindow_ShowsThePreviewUnowned()
    {
        Assert.Null(Application.Current);
        var sut = new PrintService
        {
            DialogFactory = _ => new FakePrintDialog(),
        };
        var opened = new OpenedDialog();
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(
            () =>
            {
                var preview = OpenWindows().OfType<PrintPreviewWindow>().Single();
                opened.WasShown = true;
                opened.Owner = preview.Owner;
                opened.StartupLocation = preview.WindowStartupLocation;
                preview.Close();
            },
            DispatcherPriority.ContextIdle);

        var result = sut.PrintWithPreview(CreateArrangedVisual());

        Assert.True(opened.WasShown, "The preview was not shown: " + result.ErrorMessage);
        Assert.True(result.IsCancelled, result.ErrorMessage);
        Assert.Null(opened.Owner);
        Assert.Equal(WindowStartupLocation.CenterScreen, opened.StartupLocation);
    }

    [StaFact]
    public void PrintWithPreview_OwnerNeverShown_ShowsThePreviewUnowned()
    {
        var neverShown = new Window();
        var sut = new PrintService(() => neverShown)
        {
            DialogFactory = _ => new FakePrintDialog(),
        };
        var opened = new OpenedDialog();
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(
            () =>
            {
                var preview = OpenWindows().OfType<PrintPreviewWindow>().Single();
                opened.WasShown = true;
                opened.Owner = preview.Owner;
                preview.Close();
            },
            DispatcherPriority.ContextIdle);

        var result = sut.PrintWithPreview(CreateArrangedVisual());

        Assert.True(opened.WasShown, "The preview was not shown: " + result.ErrorMessage);
        Assert.True(result.IsCancelled, result.ErrorMessage);
        Assert.Null(opened.Owner);
    }

    [StaFact]
    public void ExportFailureDialog_WithoutAnyWindow_IsShownUnowned()
    {
        Assert.Null(Application.Current);
        var opened = AnswerTheOpenDialog<InfoDialogBox>(x => x.Close());

        ExportFailureDialog.Show(
            "Could not export the log: {0}",
            new IOException("The disk is full."));

        Assert.True(opened.WasShown, "The dialog was not shown.");
        Assert.Null(opened.Owner);
        Assert.Equal("Could not export the log: The disk is full.", opened.Text);
        Assert.True(opened.ShowInTaskbar, "An unowned dialog is not in the taskbar, so it can be lost behind other windows.");
    }

    /// <summary>
    /// The dialogs on this thread: without an application there is no window list, but each shown window has a
    /// source. The sources are the whole process's, and other tests show dialogs on their own threads.
    /// </summary>
    private static IEnumerable<Window> OpenWindows()
        => PresentationSource.CurrentSources
            .OfType<HwndSource>()
            .Where(source => source.CheckAccess())
            .Select(source => source.RootVisual)
            .OfType<Window>()
            .ToList();

    /// <summary>
    /// Answers the dialog from inside its own message loop, once it is shown.
    /// </summary>
    private static OpenedDialog AnswerTheOpenDialog<TDialog>(
        Action<TDialog> answer)
        where TDialog : Window
    {
        var opened = new OpenedDialog();
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(
            () =>
            {
                var dialog = OpenWindows().OfType<TDialog>().Single();
                opened.WasShown = true;
                opened.Owner = dialog.Owner;
                opened.StartupLocation = dialog.WindowStartupLocation;
                opened.ShowInTaskbar = dialog.ShowInTaskbar;
                opened.Text = (dialog as InfoDialogBox)?.ContentText;
                answer(dialog);
            },
            DispatcherPriority.ContextIdle);

        return opened;
    }

    private static void Click(
        DialogBoxButtonBar buttonBar,
        DialogBoxButton button)
        => buttonBar.GetButton(button)!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));

    private static Border CreateArrangedVisual()
    {
        var border = new Border
        {
            Width = 300,
            Height = 300,
            Background = Brushes.White,
            Child = new TextBlock { Text = "Hello" },
        };

        border.Measure(new Size(300, 300));
        border.Arrange(new Rect(0, 0, 300, 300));
        return border;
    }

    private sealed class OpenedDialog
    {
        public bool WasShown { get; set; }

        public Window? Owner { get; set; }

        public WindowStartupLocation StartupLocation { get; set; }

        public bool ShowInTaskbar { get; set; }

        public string? Text { get; set; }
    }

    private sealed class FakePrintDialog : IPrintDialogAdapter
    {
        public Size PageSize { get; } = new(600, 800);

        public bool? ShowDialog()
            => true;

        public void PrintDocument(
            DocumentPaginator paginator,
            string description)
        {
        }
    }
}