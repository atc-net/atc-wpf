namespace Atc.Wpf.Controls.Tests.DataGrids;

using static DataGridFilterTestData;

[Collection(nameof(DesktopWindowTestGroup))]
public sealed class DataGridBehaviorsTests : IDisposable
{
    private readonly List<Window> windows = [];

    public void Dispose()
    {
        foreach (var window in windows)
        {
            window.Close();
        }

        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void Enter_on_a_row_runs_the_command_with_its_item_and_keeps_the_selection()
    {
        var command = new TestCommand();
        var grid = ShowGrid(command);
        grid.SelectedIndex = 2;

        var args = PressEnter(Cell(grid, row: 2));

        Assert.True(args.Handled);
        Assert.Equal([3], command.Runs.OfType<TestOrder>().Select(x => x.Id));
        Assert.Equal(2, grid.SelectedIndex);
    }

    [StaFact]
    public void Enter_on_the_grid_itself_runs_the_command_for_the_selected_item()
    {
        var command = new TestCommand();
        var grid = ShowGrid(command);
        grid.SelectedIndex = 4;

        PressEnter(grid);

        Assert.Equal([5], command.Runs.OfType<TestOrder>().Select(x => x.Id));
    }

    [StaFact]
    public void Enter_is_left_to_the_grid_when_the_command_cannot_run()
    {
        var command = new TestCommand { CanRun = _ => false };
        var grid = ShowGrid(command);
        grid.SelectedIndex = 1;

        var args = PressEnter(Cell(grid, row: 1));

        Assert.False(args.Handled);
        Assert.Empty(command.Runs);
    }

    [StaFact]
    public void Enter_while_a_cell_is_edited_is_not_an_activation()
    {
        var command = new TestCommand();
        var grid = ShowGrid(command);
        grid.SelectedIndex = 1;
        grid.CurrentCell = new DataGridCellInfo(grid.Items[1], grid.Columns[1]);
        Assert.True(grid.BeginEdit());

        var args = PressEnter(Cell(grid, row: 1, column: 1));

        Assert.False(args.Handled);
        Assert.Empty(command.Runs);
        grid.CancelEdit();
    }

    [StaFact]
    public void Enter_with_no_command_is_left_to_the_grid()
    {
        var command = new TestCommand();
        var grid = ShowGrid(command);
        DataGridBehaviors.SetActivateCommand(grid, value: null);
        grid.SelectedIndex = 1;

        var args = PressEnter(Cell(grid, row: 1));

        Assert.False(args.Handled);
        Assert.Empty(command.Runs);
    }

    [StaFact]
    public void A_double_click_on_a_row_runs_the_command_and_one_on_the_header_does_not()
    {
        var command = new TestCommand();
        var grid = ShowGrid(command);

        DoubleClick(grid, Cell(grid, row: 3));
        DoubleClick(grid, FindVisual<DataGridColumnHeader>(grid));

        Assert.Equal([4], command.Runs.OfType<TestOrder>().Select(x => x.Id));
    }

    [StaFact]
    public void A_double_click_is_ignored_when_ActivateOnDoubleClick_is_off()
    {
        var command = new TestCommand();
        var grid = ShowGrid(command);
        DataGridBehaviors.SetActivateOnDoubleClick(grid, value: false);

        DoubleClick(grid, Cell(grid, row: 3));

        Assert.Empty(command.Runs);
    }

    [StaFact]
    public void The_activated_row_gets_the_focus_back_when_the_window_is_active_again()
    {
        var (window, grid, button) = ShowActiveWindow();
        var other = CreateWindow(new TextBox());
        var command = new TestCommand
        {
            OnRun = _ =>
            {
                // A player opens; the main window remembers the button as its focused element meanwhile.
                other.Show();
                other.Activate();
                FocusManager.SetFocusedElement(window, button);
            },
        };
        DataGridBehaviors.SetActivateCommand(grid, command);
        grid.SelectedIndex = 2;

        PressEnter(Cell(grid, row: 2));
        PumpUntil(() => other.IsActive);
        SkipUnlessActive(other);
        Assert.True(DataGridBehaviors.GetActivationFocus(grid)?.IsArmed);

        other.Close();
        window.Activate();
        PumpUntil(() => window.IsActive && Row(grid, 2).IsKeyboardFocusWithin);
        SkipUnlessActive(window);

        Assert.True(Row(grid, 2).IsKeyboardFocusWithin);
        Assert.False(DataGridBehaviors.GetActivationFocus(grid)?.IsArmed);
    }

    [StaFact]
    public void The_focus_is_not_restored_when_RestoreFocusOnActivated_is_off()
    {
        var (window, grid, button) = ShowActiveWindow();
        var other = CreateWindow(new TextBox());
        var command = new TestCommand
        {
            OnRun = _ =>
            {
                other.Show();
                other.Activate();
                FocusManager.SetFocusedElement(window, button);
            },
        };
        DataGridBehaviors.SetActivateCommand(grid, command);
        DataGridBehaviors.SetRestoreFocusOnActivated(grid, value: false);
        grid.SelectedIndex = 2;

        PressEnter(Cell(grid, row: 2));
        PumpUntil(() => other.IsActive);
        SkipUnlessActive(other);
        other.Close();
        window.Activate();
        PumpUntil(() => window.IsActive && button.IsKeyboardFocused);
        SkipUnlessActive(window);
        Pump();

        Assert.True(button.IsKeyboardFocused);
        Assert.Null(DataGridBehaviors.GetActivationFocus(grid));
    }

    [StaFact]
    public void Moving_on_in_the_still_active_window_gives_the_restore_up()
    {
        var (_, grid, button) = ShowActiveWindow();
        DataGridBehaviors.SetActivateCommand(grid, new TestCommand());
        grid.SelectedIndex = 1;
        Cell(grid, row: 1).Focus();

        PressEnter(Cell(grid, row: 1));
        Assert.True(DataGridBehaviors.GetActivationFocus(grid)?.IsArmed);

        button.Focus();
        Pump();

        Assert.False(DataGridBehaviors.GetActivationFocus(grid)?.IsArmed);
    }

    private static KeyEventArgs PressEnter(UIElement target)
    {
        var args = KeyPress.CreateArgs(Keyboard.PreviewKeyDownEvent, Key.Enter);
        target.RaiseEvent(args);
        return args;
    }

    private static void DoubleClick(
        DataGrid grid,
        UIElement target)
    {
        // Control raises MouseDoubleClick directly on the grid, with the element under the mouse as the source.
        var args = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
        {
            RoutedEvent = Control.MouseDoubleClickEvent,
            Source = target,
        };
        grid.RaiseEvent(args);
    }

    private static DataGridRow Row(
        DataGrid grid,
        int index)
        => (DataGridRow)grid.ItemContainerGenerator.ContainerFromIndex(index);

    private static DataGridCell Cell(
        DataGrid grid,
        int row,
        int column = 0)
        => (DataGridCell)grid.Columns[column].GetCellContent(Row(grid, row))!.Parent;

    private static T FindVisual<T>(DependencyObject root)
        where T : DependencyObject
    {
        var stack = new Stack<DependencyObject>();
        stack.Push(root);

        while (stack.Count > 0)
        {
            var current = stack.Pop();
            if (current is T match)
            {
                return match;
            }

            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(current); i++)
            {
                stack.Push(VisualTreeHelper.GetChild(current, i));
            }
        }

        throw new InvalidOperationException($"No {typeof(T).Name} found.");
    }

    private static void Pump()
    {
        var frame = new DispatcherFrame();
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(
            DispatcherPriority.Background,
            () => frame.Continue = false);
        Dispatcher.PushFrame(frame);
    }

    /// <summary>
    /// Windows refuses to activate a window while another app holds the foreground; these tests need it to.
    /// </summary>
    private static void SkipUnlessActive(Window window)
    {
        if (!window.IsActive)
        {
            Assert.Skip("The test window could not become the active window on this machine.");
        }
    }

    private static void PumpUntil(Func<bool> condition)
    {
        var stopwatch = Stopwatch.StartNew();
        while (!condition() && stopwatch.Elapsed < TimeSpan.FromSeconds(3))
        {
            var frame = new DispatcherFrame();
            var timer = new DispatcherTimer(TimeSpan.FromMilliseconds(20), DispatcherPriority.Background, (_, _) => frame.Continue = false, Dispatcher.CurrentDispatcher);
            Dispatcher.PushFrame(frame);
            timer.Stop();
        }
    }

    private DataGrid ShowGrid(ICommand command)
    {
        var grid = CreateGrid(isEnabled: false);
        DataGridBehaviors.SetActivateCommand(grid, command);
        var window = CreateWindow(grid);
        window.Show();
        grid.UpdateLayout();
        return grid;
    }

    private (Window Window, DataGrid Grid, Button Button) ShowActiveWindow()
    {
        var grid = CreateGrid(isEnabled: false);
        var button = new Button { Content = "Elsewhere" };
        var panel = new DockPanel();
        DockPanel.SetDock(button, Dock.Top);
        panel.Children.Add(button);
        panel.Children.Add(grid);

        var window = CreateWindow(panel);
        window.ShowActivated = true;
        window.Show();
        window.Activate();
        PumpUntil(() => window.IsActive);
        SkipUnlessActive(window);
        grid.UpdateLayout();
        return (window, grid, button);
    }

    private Window CreateWindow(object content)
    {
        var window = new Window
        {
            Content = content,
            Width = 600,
            Height = 400,
            ShowActivated = false,
            ShowInTaskbar = false,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = 0,
            Top = 0,
        };

        windows.Add(window);
        return window;
    }

    private sealed class TestCommand : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public List<object?> Runs { get; } = [];

        public Func<object?, bool> CanRun { get; init; } = _ => true;

        public Action<object?>? OnRun { get; init; }

        public bool CanExecute(object? parameter)
            => CanRun(parameter);

        public void RaiseCanExecuteChanged()
            => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

        public void Execute(object? parameter)
        {
            Runs.Add(parameter);
            OnRun?.Invoke(parameter);
        }
    }
}