namespace Atc.Wpf.Collections;

/// <summary>
/// Extends ObservableCollection&lt;T&gt; to provide enhanced features such as the ability to suppress collection changed notifications
/// and efficiently add multiple items with a single notification. This is useful in scenarios where bulk updates are needed,
/// improving performance by minimizing UI updates and providing a more efficient way to refresh bound views.
/// </summary>
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix", Justification = "OK.")]
public sealed class ObservableCollectionEx<T> : ObservableCollection<T>
{
    private bool suppressNotification;

    /// <summary>
    /// Override the event so this class can access it
    /// </summary>
    public override event NotifyCollectionChangedEventHandler? CollectionChanged;

    /// <summary>
    ///   Gets or sets a value indicating whether set this property to suppress change notifications.
    /// </summary>
    public bool SuppressOnChangedNotification
    {
        get => suppressNotification;
        set
        {
            if (suppressNotification == value)
            {
                return;
            }

            suppressNotification = value;

            if (!suppressNotification)
            {
                OnCollectionChanged(
                    new NotifyCollectionChangedEventArgs(
                        NotifyCollectionChangedAction.Reset));
            }
        }
    }

    /// <summary>
    /// Adds a range of items to the collection. This method temporarily suppresses collection changed notifications,
    /// allowing for the bulk addition of items without triggering individual UI updates for each addition.
    /// A single <see cref="NotifyCollectionChangedAction.Reset"/> notification is raised after all items are added
    /// (WPF collection views do not accept multi-item Add notifications), improving performance and responsiveness
    /// when updating bound views with multiple items at once. Nothing is raised when <paramref name="list"/> is empty.
    /// </summary>
    /// <param name="list">The collection of items to be added to the ObservableCollectionEx. The items in this collection
    /// will be added to the ObservableCollectionEx, and a single notification will be raised after all items are added.</param>
    public void AddRange(IEnumerable<T> list)
    {
        ArgumentNullException.ThrowIfNull(list);

        var wasSuppressed = suppressNotification;
        var added = false;
        suppressNotification = true;

        try
        {
            foreach (var item in list)
            {
                Add(item);
                added = true;
            }
        }
        finally
        {
            suppressNotification = wasSuppressed;
        }

        if (!added)
        {
            return;
        }

        OnCollectionChanged(
            new NotifyCollectionChangedEventArgs(
                NotifyCollectionChangedAction.Reset));
    }

    /// <summary>
    /// Removes <paramref name="count"/> items from the collection, starting at <paramref name="index"/>, in one
    /// operation. A single <see cref="NotifyCollectionChangedAction.Reset"/> notification is raised after the items
    /// are removed (as <see cref="AddRange"/> raises one after its items are added), so a long list's oldest items go
    /// in one step instead of one <c>RemoveAt(0)</c> and one notification each. Nothing is raised when
    /// <paramref name="count"/> is 0.
    /// </summary>
    /// <param name="index">The index of the first item to remove.</param>
    /// <param name="count">The number of items to remove.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> or <paramref name="count"/> is negative.</exception>
    /// <exception cref="ArgumentException"><paramref name="index"/> and <paramref name="count"/> do not denote a range of items in the collection.</exception>
    public void RemoveRange(
        int index,
        int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfNegative(count);

        if (index + count > Count)
        {
            throw new ArgumentException("The index and count do not denote a range of items in the collection.", nameof(count));
        }

        if (count == 0)
        {
            return;
        }

        CheckReentrancy();

        if (Items is List<T> list)
        {
            list.RemoveRange(index, count);
        }
        else
        {
            for (var i = 0; i < count; i++)
            {
                Items.RemoveAt(index);
            }
        }

        OnPropertyChanged(new PropertyChangedEventArgs(nameof(Count)));
        OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
        OnCollectionChanged(
            new NotifyCollectionChangedEventArgs(
                NotifyCollectionChangedAction.Reset));
    }

    /// <summary>
    /// Forces a refresh of any views bound to this collection. This method raises a collection changed notification
    /// with the Reset action, indicating to bound views that they should re-evaluate the entire collection. This is
    /// particularly useful for manually triggering UI updates in response to changes in the collection that are not
    /// automatically captured by the standard collection changed notifications.
    /// </summary>
    /// <remarks>
    /// When the <see cref="Refresh"/> method is called, it triggers a <see cref="NotifyCollectionChangedAction.Reset"/>
    /// notification on the collection. This is the equivalent of telling any bound views that they should discard their
    /// current state and re-evaluate the entire collection. This can be useful in scenarios where the collection has been
    /// modified in a way that is not automatically detectable by the bound views (e.g., when properties of items within
    /// the collection have changed without modifying the collection itself).
    /// It's important to use this method judiciously as it can be resource-intensive in scenarios where the bound view is
    /// large or complex, since it effectively requires the view to be re-rendered from scratch.
    /// </remarks>
    public void Refresh()
    {
        OnCollectionChanged(
            new NotifyCollectionChangedEventArgs(
                NotifyCollectionChangedAction.Reset));
    }

    /// <summary>
    /// Forces a refresh of any views bound to this collection. This method raises a collection changed notification
    /// with the Reset action, indicating to bound views that they should re-evaluate the entire collection. This is
    /// particularly useful for manually triggering UI updates in response to changes in the collection that are not
    /// automatically captured by the standard collection changed notifications.
    /// </summary>
    /// <param name="e">The NotifyCollectionChanged EventArgs.</param>
    protected override void OnCollectionChanged(
        NotifyCollectionChangedEventArgs e)
    {
        // SuppressNotification is true during AddRange method
        if (suppressNotification)
        {
            return;
        }

        // ReSharper disable once CommentTypo
        // Be nice - use BlockReentrancy like MSDN said
        using (BlockReentrancy())
        {
            var eventHandler = CollectionChanged;
            if (eventHandler is null)
            {
                return;
            }

            var delegates = eventHandler.GetInvocationList();

            // Walk through invocation list
            foreach (var o in delegates)
            {
                var handler = (NotifyCollectionChangedEventHandler)o;

                // A subscriber owned by another thread (e.g. a CollectionView) gets the change on its own
                // thread. The call is synchronous on purpose: the event args carry indices that are only
                // valid until the next change, so the change must be handled before this thread continues.
                // Every subscriber - CollectionViews included - gets the incremental change itself;
                // turning it into a view refresh would reset every bound ItemsControl per item and throw
                // while a DataGrid is editing a row.
                if (handler.Target is DispatcherObject dispatcherObject &&
                    !dispatcherObject.CheckAccess())
                {
                    dispatcherObject.Dispatcher.Invoke(
                        DispatcherPriority.DataBind,
                        handler,
                        this,
                        e);
                }
                else
                {
                    handler(
                        this,
                        e);
                }
            }
        }
    }
}