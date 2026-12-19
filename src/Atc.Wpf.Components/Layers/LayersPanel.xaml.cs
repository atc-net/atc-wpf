namespace Atc.Wpf.Components.Layers;

/// <summary>
/// The layers of a drawing in a list, as drawing programs have it: one row per layer, top first, with a show/hide
/// switch and the name, and what the view model's settings show (<see cref="LayersPanelViewModel.ShowLock"/> and the
/// others): rename, lock, elevation, the owner's switches, a fold-open line for what is on the layer, and a grip to drag
/// the layer up or down; each can be shown without being changed (<see cref="LayersPanelViewModel.ReadOnlyLock"/> and
/// the others, <see cref="LayersPanelViewModel.IsReadOnly"/>).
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
    private readonly Func<LayersPanelLayer, Task<Color?>> colorPicker;

    /// <summary>
    /// The view model shown; when <see langword="null"/>, the panel's <see cref="FrameworkElement.DataContext"/> if that
    /// is a <see cref="LayersPanelViewModel"/>.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnViewModelChanged))]
    private LayersPanelViewModel? viewModel;

    /// <summary>
    /// The owner's own buttons at the end of each row, such as "zoom to the layer": a template for the row's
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
    private bool hasWarnedNoHost;
    private CancellationTokenSource? shownLifetime;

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

        // The view models shown get a color picker that knows the window, without keeping the panel alive.
        var self = new WeakReference<LayersPanel>(this);
        colorPicker = layer => self.TryGetTarget(out var panel)
            ? panel.ShowColorPicker(layer)
            : new DialogService().ShowColorPicker(LayersPanelViewModel.ColorPickerTitle(layer), layer.Color, CancellationToken.None);

        // The panel the user acts in shows the color picker in its own window.
        AddHandler(PreviewMouseDownEvent, new MouseButtonEventHandler((_, _) => ClaimColorPicker()), handledEventsToo: true);
        AddHandler(PreviewKeyDownEvent, new KeyEventHandler((_, _) => ClaimColorPicker()), handledEventsToo: true);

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
            !shown.Layers.Contains(row) ||
            !row.CanMove)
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

        if (!shown.CanMove(from, to))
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
    /// Gets the dialog service that shows Atc's color picker, as <see cref="LayersPanelViewModel.DialogMode"/> says: a
    /// dialog box owned by the panel's window, or a modal flyout in the <see cref="FlyoutHost"/> nearest the panel.
    /// </summary>
    /// <returns>The dialog service.</returns>
    internal IDialogService ResolveColorDialogs()
    {
        var dialogs = new DialogService(() => Window.GetWindow(this));
        var mode = ShownViewModel?.DialogMode ?? LayersPanelDialogMode.Autodetect;

        if (mode == LayersPanelDialogMode.Dialog ||
            Window.GetWindow(this) is not { } window ||
            (mode == LayersPanelDialogMode.Autodetect && !IsDialogBox(window)))
        {
            return dialogs;
        }

        if (FlyoutHostLocator.Find(window, this) is { } host)
        {
            return new InWindowDialogService(FlyoutHostLocator.GetService(host), dialogs);
        }

        if (mode == LayersPanelDialogMode.InWindowDialog && !hasWarnedNoHost)
        {
            hasWarnedNoHost = true;
            Trace.TraceWarning(
                "LayersPanel: DialogMode is InWindowDialog, but the window has no FlyoutHost; the color picker is shown as a dialog box.");
        }

        return dialogs;
    }

    /// <summary>
    /// Handles a key on the list: Alt+Up and Alt+Down move the selected layer, F2 renames it, Delete or Backspace
    /// on a color square takes the color away, Escape ends a drag.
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

        // Delete or Backspace on a color square takes the color away.
        if (modifiers == ModifierKeys.None &&
            key is Key.Delete or Key.Back &&
            source is FrameworkElement { Name: "ColorButton", DataContext: LayersPanelItem colored } &&
            colored.RemoveColorCommand.CanExecute(parameter: null))
        {
            colored.RemoveColorCommand.Execute(parameter: null);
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

    /// <summary>
    /// A window shown over another: one with an owner, or one that is not the application's main window. A main window
    /// that was never shown (the off-screen test kit's own) is no window to be shown over.
    /// </summary>
    private static bool IsDialogBox(Window window)
        => window.Owner is not null ||
           (Application.Current is { } application &&
            application.CheckAccess() &&
            application.MainWindow is { } mainWindow &&
            !ReferenceEquals(mainWindow, window) &&
            DialogService.WasShown(mainWindow));

    private void ApplyViewModel()
    {
        CancelReorder();

        ReleaseColorPicker();
        Root.DataContext = ViewModel ?? DataContext as LayersPanelViewModel;

        if (IsLoaded)
        {
            ClaimColorPicker();
        }
    }

    /// <summary>
    /// The view model's color picker is the one of the panel shown last or used last; a panel that goes gives it up.
    /// </summary>
    private void ClaimColorPicker()
    {
        if (ShownViewModel is { } shown)
        {
            shown.ViewColorPicker = colorPicker;
        }
    }

    private void ReleaseColorPicker()
    {
        if (ShownViewModel is { } shown &&
            ReferenceEquals(shown.ViewColorPicker, colorPicker))
        {
            shown.ViewColorPicker = null;
        }
    }

    /// <summary>
    /// Atc's color picker for a layer, starting from its color, the default color, or the theme's text color.
    /// It closes with the panel: a dialog box closed under an open picker ends the pick.
    /// </summary>
    private Task<Color?> ShowColorPicker(LayersPanelLayer layer)
        => ResolveColorDialogs().ShowColorPicker(
            LayersPanelViewModel.ColorPickerTitle(layer),
            layer.Color ?? ShownViewModel?.DefaultColor ?? (TryFindResource("AtcApps.Brushes.Text") as SolidColorBrush)?.Color,
            shownLifetime?.Token ?? CancellationToken.None);

    /// <summary>
    /// A style of its own for the rows, on the theme's: each row is named for a screen reader and a test, and says when
    /// its layer is hidden or locked. It is made as soon as the theme can be found, before the first rows: a row made
    /// without it and styled later is thrown away, and the theme's row style then looks for a list the row is no longer
    /// in. The alignments are set here for the same reason.
    /// </summary>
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
        shownLifetime ??= new CancellationTokenSource();
        ClaimColorPicker();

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
        ReleaseColorPicker();

        if (shownLifetime is { } lifetime)
        {
            shownLifetime = null;
            lifetime.Cancel();
            lifetime.Dispose();
        }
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

    /// <summary>
    /// The row under a height in the list, and whether the height is on its bottom half; above the first row the
    /// first, below the last row the last.
    /// </summary>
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

        // No line where the row can't land: the move would give a locked layer another place or elevation.
        if (row is not null &&
            reorderRow is not null &&
            ShownViewModel is { } shown &&
            shown.Layers.IndexOf(reorderRow) is var from and >= 0 &&
            LayerOrdering.DropIndex(from, shown.Layers.IndexOf(row), below) is var to &&
            to != from &&
            !shown.CanMove(from, to))
        {
            (row, container) = (null, null);
        }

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

    /// <summary>
    /// Near the top or bottom edge the list scrolls, also while the pointer rests there.
    /// </summary>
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

        if (row.CanMove)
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

    /// <summary>
    /// A box for the name or the elevation takes the focus with its text selected as soon as it shows.
    /// </summary>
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

    /// <summary>
    /// Clicking elsewhere keeps the typed name, as drawing programs do.
    /// </summary>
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

    /// <summary>
    /// Clicking elsewhere keeps a typed number; text that is not one is dropped.
    /// </summary>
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