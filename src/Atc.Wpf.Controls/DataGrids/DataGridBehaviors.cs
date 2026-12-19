namespace Atc.Wpf.Controls.DataGrids;

/// <summary>
/// Attached behaviours for the stock WPF <see cref="DataGrid"/>, for lists of things to open (recordings, documents,
/// cameras): Enter and a double-click on a row run <c>ActivateCommand</c> for the row's item, as Explorer opens the
/// selected file, instead of moving the selection down a row; and when the window is active again (a player or a
/// dialog the command opened was closed), the keyboard focus goes back to that row, so the arrow keys go on from
/// where the user was.
/// </summary>
/// <remarks>
/// <para>
/// Enter is only taken when the command can run for the item; otherwise the grid's own Enter still works. Enter while
/// a cell or a row is being edited commits the edit, as before, and is not an activation. A double-click counts only
/// on a row, not on a column header or the scroll bars.
/// </para>
/// </remarks>
public static partial class DataGridBehaviors
{
    // The accessor methods of the public attached properties are hand-written (further down): each has its own
    // documentation and parameter texts, which the generator cannot reproduce.

    /// <summary>
    /// The command to run for a row's item (the command parameter) on Enter or a double-click.
    /// </summary>
    [AttachedProperty(
        PropertyChangedCallback = nameof(OnActivateCommandChanged),
        GenerateClrAccessors = false)]
    private static ICommand? activateCommand;

    /// <summary>
    /// Whether a double-click on a row runs ActivateCommand too (default true).
    /// </summary>
    [AttachedProperty(DefaultValue = true, GenerateClrAccessors = false)]
    private static bool activateOnDoubleClick;

    /// <summary>
    /// Whether the keyboard focus goes back to the activated row when the window is active again (default true).
    /// </summary>
    [AttachedProperty(DefaultValue = true, GenerateClrAccessors = false)]
    private static bool restoreFocusOnActivated;

    [AttachedProperty(AccessModifier = PropertyAccessModifier.Private, GenerateClrAccessors = false)]
    private static DataGridActivationFocus? activationFocus;

    /// <summary>Gets the command that Enter and a double-click on a row run for the row's item.</summary>
    /// <param name="element">The grid.</param>
    /// <returns>The command, or <see langword="null"/>.</returns>
    public static ICommand? GetActivateCommand(DependencyObject element)
        => (ICommand?)(element ?? throw new ArgumentNullException(nameof(element))).GetValue(ActivateCommandProperty);

    /// <summary>
    /// Sets the command that Enter and a double-click on a row run, with the row's item as the parameter.
    /// <see langword="null"/> gives the grid its own Enter back.
    /// </summary>
    /// <param name="element">The grid.</param>
    /// <param name="value">The command.</param>
    public static void SetActivateCommand(
        DependencyObject element,
        ICommand? value)
        => (element ?? throw new ArgumentNullException(nameof(element))).SetValue(ActivateCommandProperty, value);

    /// <summary>Gets whether a double-click on a row runs the activate command.</summary>
    /// <param name="element">The grid.</param>
    /// <returns>The value.</returns>
    public static bool GetActivateOnDoubleClick(DependencyObject element)
        => (bool)(element ?? throw new ArgumentNullException(nameof(element))).GetValue(ActivateOnDoubleClickProperty);

    /// <summary>Sets whether a double-click on a row runs the activate command (default <see langword="true"/>).</summary>
    /// <param name="element">The grid.</param>
    /// <param name="value">The value.</param>
    public static void SetActivateOnDoubleClick(
        DependencyObject element,
        bool value)
        => (element ?? throw new ArgumentNullException(nameof(element))).SetValue(ActivateOnDoubleClickProperty, value);

    /// <summary>Gets whether the keyboard focus goes back to the activated row when the window is active again.</summary>
    /// <param name="element">The grid.</param>
    /// <returns>The value.</returns>
    public static bool GetRestoreFocusOnActivated(DependencyObject element)
        => (bool)(element ?? throw new ArgumentNullException(nameof(element))).GetValue(RestoreFocusOnActivatedProperty);

    /// <summary>
    /// Sets whether the keyboard focus goes back to the activated row (if it is still there) when the window is active
    /// again after an activation (default <see langword="true"/>).
    /// </summary>
    /// <param name="element">The grid.</param>
    /// <param name="value">The value.</param>
    public static void SetRestoreFocusOnActivated(
        DependencyObject element,
        bool value)
        => (element ?? throw new ArgumentNullException(nameof(element))).SetValue(RestoreFocusOnActivatedProperty, value);

    /// <summary>
    /// Runs the activate command for an item, when it can run: the activated row gets the focus back when the window
    /// is active again.
    /// </summary>
    /// <param name="grid">The grid.</param>
    /// <param name="item">The row's item.</param>
    /// <returns><see langword="true"/> when the command ran.</returns>
    internal static bool TryActivate(
        DataGrid grid,
        object? item)
    {
        if (item is null ||
            ReferenceEquals(item, CollectionView.NewItemPlaceholder) ||
            GetActivateCommand(grid) is not { } command ||
            !command.CanExecute(item))
        {
            return false;
        }

        // Armed before the command runs: a modal dialog it shows is closed again before Execute returns.
        GetActivationFocus(grid)?.Disarm();

        if (GetRestoreFocusOnActivated(grid) && Window.GetWindow(grid) is { } window)
        {
            var focus = new DataGridActivationFocus(grid, window, item);
            SetActivationFocus(grid, focus);
            focus.Arm();
        }

        command.Execute(item);
        return true;
    }

    /// <summary>
    /// Gets the focus restore that waits for the grid's window to be active again, for tests.
    /// </summary>
    internal static DataGridActivationFocus? GetActivationFocus(DataGrid grid)
        => (DataGridActivationFocus?)grid.GetValue(ActivationFocusProperty);

    private static void SetActivationFocus(
        DataGrid grid,
        DataGridActivationFocus? value)
        => grid.SetValue(ActivationFocusProperty, value);

    private static void OnActivateCommandChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not DataGrid grid)
        {
            return;
        }

        grid.PreviewKeyDown -= OnPreviewKeyDown;
        grid.MouseDoubleClick -= OnMouseDoubleClick;

        if (e.NewValue is null)
        {
            GetActivationFocus(grid)?.Disarm();
            return;
        }

        grid.PreviewKeyDown += OnPreviewKeyDown;
        grid.MouseDoubleClick += OnMouseDoubleClick;
    }

    private static void OnPreviewKeyDown(
        object sender,
        KeyEventArgs e)
    {
        if (sender is not DataGrid grid ||
            e.Handled ||
            e.Key != Key.Enter ||
            Keyboard.Modifiers != ModifierKeys.None ||
            IsEditing(grid, e.OriginalSource as DependencyObject))
        {
            return;
        }

        var item = FindAncestor<DataGridRow>(e.OriginalSource as DependencyObject, grid)?.Item ?? grid.SelectedItem;
        if (TryActivate(grid, item))
        {
            e.Handled = true;
        }
    }

    private static void OnMouseDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (sender is not DataGrid grid ||
            e.Handled ||
            e.ChangedButton != MouseButton.Left ||
            !GetActivateOnDoubleClick(grid) ||
            IsEditing(grid, e.OriginalSource as DependencyObject) ||
            FindAncestor<DataGridRow>(e.OriginalSource as DependencyObject, grid) is not { } row)
        {
            return;
        }

        if (TryActivate(grid, row.Item))
        {
            e.Handled = true;
        }
    }

    private static bool IsEditing(
        DataGrid grid,
        DependencyObject? source)
        => grid.Items is IEditableCollectionView { IsEditingItem: true } or IEditableCollectionView { IsAddingNew: true } ||
           FindAncestor<DataGridCell>(source, grid) is { IsEditing: true };

    /// <summary>
    /// Returns the nearest <typeparamref name="T"/> from an element up to (not past) the grid.
    /// </summary>
    private static T? FindAncestor<T>(
        DependencyObject? element,
        DataGrid grid)
        where T : DependencyObject
    {
        while (element is not null && !ReferenceEquals(element, grid))
        {
            if (element is T match)
            {
                return match;
            }

            element = element is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(element)
                : LogicalTreeHelper.GetParent(element);
        }

        return null;
    }
}