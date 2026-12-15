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

            Assert.Equal(IconColorMode.Colored, view.IconColorMode);
            Assert.All(toolbar, x => Assert.Equal(IconColorMode.Colored, x.ColorMode));
            Assert.Same(ActionIcons.Undo, view.UndoButton.ActualIcon);
            Assert.Same(ActionIcons.Trash, view.ClearButton.ActualIcon);
            Assert.Same(IconBrushes.Bad, view.ClearButton.ActualIconBrush);

            view.IconColorMode = IconColorMode.Monochrome;

            Assert.All(toolbar, x => Assert.Equal(IconColorMode.Monochrome, x.ColorMode));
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

    /// <summary>
    /// Shows the window and lets the pending layout, bindings and command updates run.
    /// Ctrl+Shift+Z redoes with UndoRedoKeyBindingBehavior, as in most editors; in the view it undid everything.
    /// </summary>
    [StaFact]
    public void CtrlShiftZ_InTheView_RedoesOneStep_AsTheKeyBehaviourDoes()
    {
        var service = new UndoRedoService();
        service.Execute(new UndoCommand("A", () => { }, () => { }));
        service.Execute(new UndoCommand("B", () => { }, () => { }));
        service.Undo();
        service.Undo();
        var view = new UndoRedoHistoryView
        {
            DataContext = new UndoRedoHistoryViewModel { UndoRedoService = service },
        };
        var window = CreateWindow(view);

        try
        {
            ShowAndSettle(window);
            var ctrlShiftZ = view.InputBindings
                .OfType<KeyBinding>()
                .Single(x => x.Key == Key.Z && x.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift));

            ctrlShiftZ.Command.Execute(ctrlShiftZ.CommandParameter);

            Assert.True(service.CanUndo);
            Assert.True(service.CanRedo);
            Assert.DoesNotContain("Ctrl+Shift+Z", ((System.Windows.Controls.ToolTip)view.UndoAllButton.ToolTip).ContentStringFormat ?? string.Empty, StringComparison.Ordinal);
        }
        finally
        {
            window.Close();
        }
    }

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