namespace Atc.Wpf.Helpers;

/// <summary>
/// Keeps a view model's list in step with the selection of a <see cref="ListBox"/> (and <see cref="ListView"/>) or a
/// <see cref="MultiSelector"/> such as <see cref="DataGrid"/>, whose <c>SelectedItems</c> can't be bound.
/// </summary>
/// <remarks>
/// <para>
/// The control's selection goes into the list, and changes to the list (an <see cref="INotifyCollectionChanged"/>
/// such as <c>ObservableCollection&lt;T&gt;</c>) select and deselect in the control. When a list is bound, the control
/// selects what it holds: the view model's list wins, also after a new <c>DataContext</c>.
/// </para>
/// <para>
/// A new items source, such as from another view model, leaves the list alone: the items that left with the old
/// source are not taken out of it. An item taken out of the items, or hidden by a filter, leaves the selection and the
/// list, as in WPF. The list is followed weakly, so a long-lived view model doesn't keep the control alive.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// &lt;ListBox ItemsSource="{Binding Tiles}"
///          SelectionMode="Extended"
///          atc:SelectionHelper.SelectedItems="{Binding SelectedTiles}" /&gt;
/// </code>
/// </example>
public static class SelectionHelper
{
    /// <summary>
    /// Identifies the SelectedItems attached property: the view model's list the selection is kept in step with.
    /// </summary>
    public static readonly DependencyProperty SelectedItemsProperty = DependencyProperty.RegisterAttached(
        "SelectedItems",
        typeof(IList),
        typeof(SelectionHelper),
        new PropertyMetadata(defaultValue: null, OnSelectedItemsChanged));

    private static readonly DependencyProperty SyncProperty = DependencyProperty.RegisterAttached(
        "Sync",
        typeof(SelectionSync),
        typeof(SelectionHelper),
        new PropertyMetadata(defaultValue: null));

    /// <summary>
    /// Gets the list the selection is kept in step with.
    /// </summary>
    /// <param name="element">The list box or data grid.</param>
    /// <returns>The list, or <see langword="null"/>.</returns>
    public static IList? GetSelectedItems(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (IList?)element.GetValue(SelectedItemsProperty);
    }

    /// <summary>
    /// Sets the list the selection is kept in step with.
    /// </summary>
    /// <param name="element">The list box or data grid.</param>
    /// <param name="value">The list, or <see langword="null"/> to stop.</param>
    public static void SetSelectedItems(
        DependencyObject element,
        IList? value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(SelectedItemsProperty, value);
    }

    private static void OnSelectedItemsChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not (ListBox or MultiSelector))
        {
            Trace.TraceWarning($"{nameof(SelectionHelper)}: SelectedItems works on a ListBox or a MultiSelector such as DataGrid, not on {d.GetType().Name}.");
            return;
        }

        var sync = (SelectionSync?)d.GetValue(SyncProperty);
        if (sync is null)
        {
            if (e.NewValue is null)
            {
                return;
            }

            sync = new SelectionSync((Selector)d);
            d.SetValue(SyncProperty, sync);
        }

        sync.Follow(e.NewValue as IList);
    }
}