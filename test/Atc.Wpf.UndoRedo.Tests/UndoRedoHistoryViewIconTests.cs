namespace Atc.Wpf.UndoRedo.Tests;

/// <summary>
/// The history view's toolbar: six icon buttons with line icons that follow the view's colour mode and are
/// disabled while their command can't run.
/// </summary>
public sealed class UndoRedoHistoryViewIconTests
{
    public UndoRedoHistoryViewIconTests()
    {
        // The view bases its list item style on the app's ListViewItem style (merged by the Atc themes in an app).
        var application = Application.Current ?? new Application();
        if (!application.Resources.Contains(typeof(System.Windows.Controls.ListViewItem)))
        {
            application.Resources[typeof(System.Windows.Controls.ListViewItem)] = new Style(typeof(System.Windows.Controls.ListViewItem));
        }
    }

    [StaFact]
    public void TheToolbar_UsesLineIcons_ThatFollowTheColourMode()
    {
        var view = new UndoRedoHistoryView
        {
            ShowMarkSaved = true,
            DataContext = new UndoRedoHistoryViewModel { UndoRedoService = new UndoRedoService() },
        };
        var window = CreateWindow(view);
        try
        {
            ShowAndSettle(window);
            IconToggleButton[] toolbar =
            [
                view.UndoAllButton,
                view.UndoButton,
                view.RedoButton,
                view.RedoAllButton,
                view.MarkSavedButton,
                view.ClearButton,
            ];

            Assert.Equal(IconToggleColorMode.Colored, view.IconColorMode);
            Assert.All(toolbar, x => Assert.Equal(IconToggleColorMode.Colored, x.ColorMode));
            Assert.Same(IconToggleIcons.Undo, view.UndoButton.ActualIcon);
            Assert.Same(IconToggleIcons.Trash, view.ClearButton.ActualIcon);
            Assert.Same(IconToggleIcons.BadBrush, view.ClearButton.ActualIconBrush);

            view.IconColorMode = IconToggleColorMode.Monochrome;

            Assert.All(toolbar, x => Assert.Equal(IconToggleColorMode.Monochrome, x.ColorMode));
            Assert.Same(view.ClearButton.Foreground, view.ClearButton.ActualIconBrush);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void NothingToUndoOrRedo_DisablesThoseButtons()
    {
        var view = new UndoRedoHistoryView
        {
            DataContext = new UndoRedoHistoryViewModel { UndoRedoService = new UndoRedoService() },
        };
        var window = CreateWindow(view);
        try
        {
            ShowAndSettle(window);

            Assert.False(view.UndoButton.IsEnabled);
            Assert.False(view.RedoButton.IsEnabled);
            Assert.False(view.UndoAllButton.IsEnabled);
            Assert.False(view.RedoAllButton.IsEnabled);
        }
        finally
        {
            window.Close();
        }
    }

    // Shows the window and lets the pending layout, bindings and command updates run.
    private static void ShowAndSettle(Window window)
    {
        window.Show();
        window.UpdateLayout();
        window.Dispatcher.Invoke(static () => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
    }

    private static Window CreateWindow(object content)
        => new()
        {
            Width = 400,
            Height = 300,
            Left = -10000,
            Top = -10000,
            WindowStartupLocation = WindowStartupLocation.Manual,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
            Content = content,
        };
}