namespace Atc.Wpf.Components.Layers;

/// <summary>
/// The layers of a drawing in a list, as drawing programs have it: one row per layer, top first, with a show/hide
/// switch and the name, and what <see cref="LayersPanelViewModel.Features"/> adds: rename, lock, elevation, the
/// owner's switches, a fold-open line for what is on the layer, and a grip to drag the layer up or down.
/// </summary>
/// <remarks>
/// <para>
/// Dragging a row by its grip moves the layer: a line shows where it lands, the list scrolls near its top and bottom
/// edges, and Escape puts it back. Alt+Up and Alt+Down move the selected layer from the keyboard, F2 or a double-click on
/// the name renames it, and typing a name's first letters goes to it.
/// </para>
/// <para>
/// The view model is <see cref="ViewModel"/>, or the panel's <see cref="FrameworkElement.DataContext"/> when that is a
/// <see cref="LayersPanelViewModel"/>. The list is virtualized, so give the panel a height (not an endless one, as a
/// <see cref="StackPanel"/> gives) and 100 layers and more stay quick.
/// </para>
/// </remarks>
public partial class LayersPanel
{
    /// <summary>
    /// The resource key of the style of the list's rows, made from the theme's when the panel gets a parent.
    /// </summary>
    internal const string RowStyleKey = "AtcApps.Styles.LayersPanelRow";

    /// <summary>
    /// The resource key the rows read <see cref="RowExtrasTemplate"/> from.
    /// </summary>
    internal const string RowExtrasKey = "AtcApps.Templates.LayersPanelRowExtras";

    private const double ScrollEdge = 24;

    private readonly DispatcherTimer edgeScrollTimer;

    /// <summary>
    /// The view model shown; when <see langword="null"/>, the panel's <see cref="FrameworkElement.DataContext"/> if that
    /// is a <see cref="LayersPanelViewModel"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnViewModelChanged))]
    private LayersPanelViewModel? viewModel;

    /// <summary>
    /// The owner's own buttons at the end of each row, such as a colour swatch: a template for the row's
    /// <see cref="LayersPanelItem.Tag"/> (<see cref="LayersPanelLayer.Tag"/>).
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnRowExtrasTemplateChanged))]
    private DataTemplate? rowExtrasTemplate;

    private LayersPanelItem? pressedRow;
    private Point pressedAt;
    private LayersPanelItem? reorderRow;
    private Point lastPoint;
    private int edgeScrollDirection;
    private InsertionLineAdorner? insertionLine;

    /// <summary>
    /// Initializes a new instance of the <see cref="LayersPanel"/> class.
    /// </summary>
    public LayersPanel()
    {
        InitializeComponent();

        // The panel never shows a data context that is not a layers panel's: no binding errors on the way in.
        Root.DataContext = null;
        Root.Resources[RowExtrasKey] = null;
        TextSearch.SetTextPath(LayerList, nameof(LayersPanelItem.Name));

        edgeScrollTimer = new DispatcherTimer(DispatcherPriority.Input, Dispatcher)
        {
            Interval = TimeSpan.FromMilliseconds(60),
        };
        edgeScrollTimer.Tick += OnEdgeScrollTick;

        DataContextChanged += (_, _) => ApplyViewModel();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>
    /// Gets the view model the panel shows.
    /// </summary>
    internal LayersPanelViewModel? ShownViewModel
        => Root.DataContext as LayersPanelViewModel;

    /// <summary>
    /// Gets the list of rows.
    /// </summary>
    internal ListBox List
        => LayerList;

    /// <summary>
    /// Gets a value indicating whether a row is being dragged to a new place.
    /// </summary>
    internal bool IsReordering
        => reorderRow is not null;

    /// <summary>
    /// Gets the row a dragged row would be dropped on now.
    /// </summary>
    internal LayersPanelItem? DropRow { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a dragged row would land below <see cref="DropRow"/> (else above it).
    /// </summary>
    internal bool DropBelow { get; private set; }

    /// <summary>
    /// Gets the line that shows where a dragged row lands, while it is shown.
    /// </summary>
    internal InsertionLineAdorner? InsertionLine
        => insertionLine;

    /// <summary>
    /// Starts dragging a row to a new place; nothing happens while moving is not possible.
    /// </summary>
    /// <param name="row">The row.</param>
    /// <returns><see langword="true"/> when the drag started.</returns>
    internal bool BeginReorder(LayersPanelItem row)
    {
        if (ShownViewModel is not { CanReorder: true } shown ||
            !shown.Layers.Contains(row))
        {
            return false;
        }

        CancelReorder();
        reorderRow = row;
        shown.SelectedLayer = row;
        return true;
    }

    /// <summary>
    /// Moves a dragged row to a point: the line shows where it lands, and the list scrolls near its edges.
    /// </summary>
    /// <param name="point">The pointer, relative to the list.</param>
    internal void ReorderTo(Point point)
    {
        if (reorderRow is null)
        {
            return;
        }

        lastPoint = point;
        UpdateEdgeScroll(point.Y);
        UpdateDropTarget(point.Y);
    }

    /// <summary>
    /// Drops a dragged row where the line shows, and keeps the keyboard focus on it.
    /// </summary>
    /// <returns><see langword="true"/> when the layer moved.</returns>
    internal bool FinishReorder()
    {
        var row = reorderRow;
        var target = DropRow;
        var below = DropBelow;
        EndReorder();

        if (row is null ||
            target is null ||
            ShownViewModel is not { } shown)
        {
            return false;
        }

        var from = shown.Layers.IndexOf(row);
        var at = shown.Layers.IndexOf(target);

        if (from < 0 || at < 0)
        {
            return false;
        }

        var to = LayerOrdering.DropIndex(from, at, below);

        if (to == from)
        {
            return false;
        }

        shown.Move(from, to);
        FocusRow(row);
        return true;
    }

    /// <summary>
    /// Ends a drag without moving the layer.
    /// </summary>
    internal void CancelReorder()
        => EndReorder();

    /// <summary>
    /// Handles a key on the list: Alt+Up and Alt+Down move the selected layer, F2 renames it, Escape ends a drag.
    /// </summary>
    /// <param name="key">The key (the system key when Alt is down).</param>
    /// <param name="modifiers">The modifier keys held.</param>
    /// <param name="source">Where the key was pressed; the boxes a name or an elevation is typed in keep their keys.</param>
    /// <returns><see langword="true"/> when the key was used.</returns>
    internal bool HandleKey(
        Key key,
        ModifierKeys modifiers,
        object? source)
    {
        if (reorderRow is not null && key == Key.Escape)
        {
            CancelReorder();
            return true;
        }

        if (source is TextBox ||
            ShownViewModel is not { } shown)
        {
            return false;
        }

        if (modifiers == ModifierKeys.Alt && key is Key.Up or Key.Down)
        {
            var command = key == Key.Up ? shown.MoveUpCommand : shown.MoveDownCommand;

            if (shown.SelectedLayer is not { } row ||
                !command.CanExecute(parameter: null))
            {
                return false;
            }

            command.Execute(parameter: null);
            FocusRow(row);
            return true;
        }

        if (modifiers == ModifierKeys.None &&
            key == Key.F2 &&
            shown.SelectedLayer is { } selected &&
            selected.RenameCommand.CanExecute(parameter: null))
        {
            selected.RenameCommand.Execute(parameter: null);
            return true;
        }

        return false;
    }

    /// <summary>
    /// Scrolls a row into view and gives it the keyboard focus.
    /// </summary>
    /// <param name="row">The row.</param>
    internal void FocusRow(LayersPanelItem row)
    {
        LayerList.ScrollIntoView(row);
        LayerList.UpdateLayout();

        if (LayerList.ItemContainerGenerator.ContainerFromItem(row) is ListBoxItem container)
        {
            container.Focus();
        }
    }

    /// <inheritdoc />
    protected override void OnVisualParentChanged(DependencyObject oldParent)
    {
        base.OnVisualParentChanged(oldParent);

        if (VisualParent is not null)
        {
            EnsureRowStyle();
        }
    }

    private static void OnViewModelChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((LayersPanel)d).ApplyViewModel();

    private static void OnRowExtrasTemplateChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((LayersPanel)d).Root.Resources[RowExtrasKey] = e.NewValue;

    private static ScrollViewer? FindScrollViewer(DependencyObject parent)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);

            if (child is ScrollViewer scrollViewer)
            {
                return scrollViewer;
            }

            if (FindScrollViewer(child) is { } found)
            {
                return found;
            }
        }

        return null;
    }

    private static LayersPanelItem? RowOf(object sender)
        => (sender as FrameworkElement)?.DataContext as LayersPanelItem;

    private void ApplyViewModel()
    {
        CancelReorder();
        Root.DataContext = ViewModel ?? DataContext as LayersPanelViewModel;
    }

    // A style of its own for the rows, on the theme's: each row is named for a screen reader and a test, and says when
    // its layer is hidden or locked. It is made as soon as the theme can be found, before the first rows: a row made
    // without it and styled later is thrown away, and the theme's row style then looks for a list the row is no longer
    // in. The alignments are set here for the same reason.
    private void EnsureRowStyle()
    {
        var theme = TryFindResource(typeof(ListBoxItem)) as Style;

        if (Root.Resources[RowStyleKey] is Style existing &&
            (existing.BasedOn is not null || theme is null))
        {
            return;
        }

        var row = new Style(typeof(ListBoxItem), theme);
        row.Setters.Add(new Setter(AutomationProperties.AutomationIdProperty, new Binding(nameof(LayersPanelItem.AutomationId))));
        row.Setters.Add(new Setter(AutomationProperties.NameProperty, new Binding(nameof(LayersPanelItem.Name))));
        row.Setters.Add(new Setter(AutomationProperties.ItemStatusProperty, new Binding(nameof(LayersPanelItem.Status))));
        row.Setters.Add(new Setter(HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch));
        row.Setters.Add(new Setter(VerticalContentAlignmentProperty, VerticalAlignment.Center));
        Root.Resources[RowStyleKey] = row;
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        EnsureRowStyle();

        // The rows never scroll sideways (long names are shortened), whatever list template the theme brings.
        if (FindScrollViewer(LayerList) is { } scrollViewer)
        {
            scrollViewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        }
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        pressedRow = null;
        CancelReorder();
    }

    private void EndReorder()
    {
        reorderRow = null;
        DropRow = null;
        DropBelow = false;
        edgeScrollDirection = 0;
        edgeScrollTimer.Stop();
        RemoveInsertionLine();

        if (LayerList.IsMouseCaptured)
        {
            LayerList.ReleaseMouseCapture();
        }
    }

    // The row under a height in the list, and whether the height is on its bottom half; above the first row the
    // first, below the last row the last.
    private (LayersPanelItem? Row, bool Below, ListBoxItem? Container) TargetAt(
        double y)
    {
        y = System.Math.Clamp(y, 0, System.Math.Max(0, LayerList.ActualHeight - 1));
        ListBoxItem? last = null;

        for (var i = 0; i < LayerList.Items.Count; i++)
        {
            if (LayerList.ItemContainerGenerator.ContainerFromIndex(i) is not ListBoxItem { IsVisible: true, DataContext: LayersPanelItem row } container)
            {
                continue;
            }

            var top = container.TranslatePoint(default, LayerList).Y;

            if (y < top + container.ActualHeight)
            {
                return (row, y >= top + (container.ActualHeight / 2), container);
            }

            last = container;
        }

        return last is { DataContext: LayersPanelItem lastRow }
            ? (lastRow, true, last)
            : (null, false, null);
    }

    private void UpdateDropTarget(double y)
    {
        var (row, below, container) = TargetAt(y);
        DropRow = row;
        DropBelow = below;

        if (container is null)
        {
            RemoveInsertionLine();
            return;
        }

        if (insertionLine is not null &&
            (!ReferenceEquals(insertionLine.AdornedElement, container) || insertionLine.Below != below))
        {
            RemoveInsertionLine();
        }

        if (insertionLine is null &&
            AdornerLayer.GetAdornerLayer(container) is { } layer)
        {
            var brush = TryFindResource("AtcApps.Brushes.Accent") as Brush ?? SystemColors.HighlightBrush;
            insertionLine = new InsertionLineAdorner(container, below, brush);
            layer.Add(insertionLine);
        }
    }

    private void RemoveInsertionLine()
    {
        if (insertionLine is null)
        {
            return;
        }

        AdornerLayer.GetAdornerLayer(insertionLine.AdornedElement)?.Remove(insertionLine);
        insertionLine = null;
    }

    // Near the top or bottom edge the list scrolls, also while the pointer rests there.
    private void UpdateEdgeScroll(double y)
    {
        edgeScrollDirection = y < ScrollEdge
            ? -1
            : y > LayerList.ActualHeight - ScrollEdge
                ? 1
                : 0;

        if (edgeScrollDirection == 0)
        {
            edgeScrollTimer.Stop();
            return;
        }

        if (!edgeScrollTimer.IsEnabled)
        {
            ScrollStep();
            edgeScrollTimer.Start();
        }
    }

    private void ScrollStep()
    {
        if (FindScrollViewer(LayerList) is not { } scrollViewer)
        {
            return;
        }

        if (edgeScrollDirection < 0)
        {
            scrollViewer.LineUp();
        }
        else if (edgeScrollDirection > 0)
        {
            scrollViewer.LineDown();
        }
    }

    private void OnEdgeScrollTick(
        object? sender,
        EventArgs e)
    {
        if (reorderRow is null || edgeScrollDirection == 0)
        {
            edgeScrollTimer.Stop();
            return;
        }

        ScrollStep();
        LayerList.UpdateLayout();
        UpdateDropTarget(lastPoint.Y);
    }

    private void OnGripPressed(
        object sender,
        MouseButtonEventArgs e)
    {
        if (RowOf(sender) is not { } row ||
            ShownViewModel is not { } shown)
        {
            return;
        }

        // The press selects the row and gives it the focus (for Escape), but the list does not take the mouse: a drag
        // from the grip moves the layer instead of choosing the rows it passes.
        shown.SelectedLayer = row;
        FocusRow(row);
        pressedRow = row;
        pressedAt = e.GetPosition(LayerList);

        if (shown.CanReorder)
        {
            LayerList.CaptureMouse();
        }

        e.Handled = true;
    }

    private void OnListMouseMove(
        object sender,
        MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed)
        {
            pressedRow = null;

            if (reorderRow is not null)
            {
                CancelReorder();
            }

            return;
        }

        var point = e.GetPosition(LayerList);

        if (reorderRow is not null)
        {
            ReorderTo(point);
            e.Handled = true;
            return;
        }

        if (pressedRow is not { } row)
        {
            return;
        }

        e.Handled = true;

        if (System.Math.Abs(point.Y - pressedAt.Y) < SystemParameters.MinimumVerticalDragDistance)
        {
            return;
        }

        pressedRow = null;

        if (BeginReorder(row))
        {
            if (!LayerList.IsMouseCaptured)
            {
                LayerList.CaptureMouse();
            }

            ReorderTo(point);
        }
    }

    private void OnListButtonUp(
        object sender,
        MouseButtonEventArgs e)
    {
        pressedRow = null;

        if (reorderRow is not null)
        {
            FinishReorder();
            e.Handled = true;
        }
        else if (LayerList.IsMouseCaptured)
        {
            LayerList.ReleaseMouseCapture();
        }
    }

    private void OnListLostMouseCapture(
        object sender,
        MouseEventArgs e)
    {
        pressedRow = null;

        if (reorderRow is not null)
        {
            CancelReorder();
        }
    }

    private void OnListKeyDown(
        object sender,
        KeyEventArgs e)
    {
        var key = e.Key == Key.System ? e.SystemKey : e.Key;

        if (HandleKey(key, Keyboard.Modifiers, e.OriginalSource))
        {
            e.Handled = true;
        }
    }

    private void OnNamePressed(
        object sender,
        MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2 &&
            RowOf(sender) is { } row &&
            row.RenameCommand.CanExecute(parameter: null))
        {
            row.RenameCommand.Execute(parameter: null);
            e.Handled = true;
        }
    }

    // A box for the name or the elevation takes the focus with its text selected as soon as it shows.
    private void OnEditBoxShown(
        object sender,
        DependencyPropertyChangedEventArgs e)
    {
        if (sender is not TextBox { IsVisible: true } box)
        {
            return;
        }

        _ = Dispatcher.BeginInvoke(
            () =>
            {
                if (box.IsVisible)
                {
                    box.Focus();
                    box.SelectAll();
                }
            },
            DispatcherPriority.Input);
    }

    private void OnNameBoxKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (RowOf(sender) is not { } row)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.Enter:
                row.CommitRename();
                FocusRow(row);
                e.Handled = true;
                break;
            case Key.Escape:
                row.CancelRename();
                FocusRow(row);
                e.Handled = true;
                break;
            case Key.Up or Key.Down or Key.PageUp or Key.PageDown:
                // Keys that would choose another row stay in the box.
                e.Handled = true;
                break;
        }
    }

    // Clicking elsewhere keeps the typed name, as drawing programs do.
    private void OnNameBoxLostFocus(
        object sender,
        KeyboardFocusChangedEventArgs e)
    {
        if (RowOf(sender) is { IsRenaming: true } row)
        {
            row.CommitRename();
        }
    }

    private void OnElevationBoxKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (RowOf(sender) is not { } row)
        {
            return;
        }

        switch (e.Key)
        {
            case Key.Enter:
                if (row.CommitElevation())
                {
                    FocusRow(row);
                }

                e.Handled = true;
                break;
            case Key.Escape:
                row.CancelElevation();
                FocusRow(row);
                e.Handled = true;
                break;
            case Key.Up or Key.Down or Key.PageUp or Key.PageDown:
                e.Handled = true;
                break;
        }
    }

    // Clicking elsewhere keeps a typed number; text that is not one is dropped.
    private void OnElevationBoxLostFocus(
        object sender,
        KeyboardFocusChangedEventArgs e)
    {
        if (RowOf(sender) is { IsEditingElevation: true } row &&
            !row.CommitElevation())
        {
            row.CancelElevation();
        }
    }
}