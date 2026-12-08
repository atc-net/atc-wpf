#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataGrids;

/// <summary>
/// Gives the keyboard focus back to the row of an activated item when its window is active again: after a player or
/// a dialog that the activate command opened was closed, the arrow keys go on from that row.
/// </summary>
/// <remarks>
/// Armed when the command runs; it is given up when the focus is restored, when the user moves the focus out of the
/// grid while the window stays active (nothing was opened, the user went on elsewhere), and when the grid is unloaded.
/// </remarks>
internal sealed class DataGridActivationFocus
{
    private readonly DataGrid grid;
    private readonly Window window;
    private readonly object item;
    private bool isArmed;

    public DataGridActivationFocus(
        DataGrid grid,
        Window window,
        object item)
    {
        this.grid = grid;
        this.window = window;
        this.item = item;
    }

    /// <summary>Gets the item whose row gets the focus back.</summary>
    public object Item => item;

    /// <summary>Gets a value indicating whether it waits for the window to be active again.</summary>
    public bool IsArmed => isArmed;

    public void Arm()
    {
        if (isArmed)
        {
            return;
        }

        isArmed = true;
        window.Activated += OnWindowActivated;
        window.Closed += OnWindowClosed;
        grid.Unloaded += OnGridUnloaded;
        grid.IsKeyboardFocusWithinChanged += OnGridFocusWithinChanged;
    }

    public void Disarm()
    {
        if (!isArmed)
        {
            return;
        }

        isArmed = false;
        window.Activated -= OnWindowActivated;
        window.Closed -= OnWindowClosed;
        grid.Unloaded -= OnGridUnloaded;
        grid.IsKeyboardFocusWithinChanged -= OnGridFocusWithinChanged;
    }

    /// <summary>
    /// Focuses a cell in the row of the item (in the current column, or the first visible one) when the item is still
    /// in the grid and its row does not have the focus already.
    /// </summary>
    public void Restore()
    {
        Disarm();

        if (!grid.IsLoaded || !grid.Items.Contains(item))
        {
            return;
        }

        if (grid.ItemContainerGenerator.ContainerFromItem(item) is DataGridRow { IsKeyboardFocusWithin: true })
        {
            return;
        }

        grid.ScrollIntoView(item);
        grid.UpdateLayout();

        if (grid.ItemContainerGenerator.ContainerFromItem(item) is not DataGridRow row)
        {
            return;
        }

        var column = grid.CurrentColumn is { Visibility: Visibility.Visible } current
            ? current
            : grid.Columns
                .Where(x => x.Visibility == Visibility.Visible)
                .OrderBy(x => x.DisplayIndex)
                .FirstOrDefault();

        if (column?.GetCellContent(row)?.Parent is DataGridCell cell)
        {
            grid.CurrentCell = new DataGridCellInfo(item, column);
            cell.Focus();
            return;
        }

        row.Focus();
    }

    private void OnWindowActivated(
        object? sender,
        EventArgs e)
        => _ = grid.Dispatcher.BeginInvoke(
            DispatcherPriority.Input,
            () =>
            {
                // After the window has given the focus back to the element it had; given up meanwhile, nothing.
                if (isArmed)
                {
                    Restore();
                }
            });

    private void OnWindowClosed(
        object? sender,
        EventArgs e)
        => Disarm();

    private void OnGridUnloaded(
        object sender,
        RoutedEventArgs e)
        => Disarm();

    private void OnGridFocusWithinChanged(
        object sender,
        DependencyPropertyChangedEventArgs e)
    {
        if ((bool)e.NewValue)
        {
            return;
        }

        // A window opened by the command takes the activation first; checked once that has settled, so only a move of
        // the focus inside the still active window (the user went on elsewhere) gives the restore up.
        _ = grid.Dispatcher.BeginInvoke(
            DispatcherPriority.Background,
            () =>
            {
                if (isArmed && window.IsActive && !grid.IsKeyboardFocusWithin)
                {
                    Disarm();
                }
            });
    }
}