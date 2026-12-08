namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// The <see cref="IToastNotificationHistory"/> that <see cref="ToastNotificationService.History"/> fills: the records
/// in memory, newest first, changed on the UI thread only.
/// </summary>
public sealed class ToastNotificationHistory : IToastNotificationHistory
{
    /// <summary>
    /// The number of records kept unless <see cref="Capacity"/> is set.
    /// </summary>
    public const int DefaultCapacity = 100;

    private readonly ObservableCollection<ToastNotificationRecord> items = [];
    private readonly Dispatcher dispatcher;
    private int capacity = DefaultCapacity;

    /// <summary>
    /// Initializes a new instance of the <see cref="ToastNotificationHistory"/> class that changes on the
    /// application's UI thread.
    /// </summary>
    public ToastNotificationHistory()
        : this(dispatcher: null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ToastNotificationHistory"/> class.
    /// </summary>
    /// <param name="dispatcher">
    /// The dispatcher of the thread it changes on, or <see langword="null"/> for the application's (or else the
    /// calling thread's).
    /// </param>
    public ToastNotificationHistory(Dispatcher? dispatcher)
    {
        this.dispatcher = dispatcher ?? Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;
        Items = new ReadOnlyObservableCollection<ToastNotificationRecord>(items);
    }

    /// <inheritdoc />
    public ReadOnlyObservableCollection<ToastNotificationRecord> Items { get; }

    /// <inheritdoc />
    public int Capacity
    {
        get => Volatile.Read(ref capacity);
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);
            Volatile.Write(ref capacity, value);
            OnUiThread(Trim);
        }
    }

    /// <inheritdoc />
    public void Add(ToastNotificationRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        OnUiThread(() => Insert(record));
    }

    /// <inheritdoc />
    public void Clear()
        => OnUiThread(items.Clear);

    private void Insert(ToastNotificationRecord record)
    {
        // By time: a record from another thread can come after a newer one made on the UI thread.
        var index = 0;
        while (index < items.Count && items[index].Time > record.Time)
        {
            index++;
        }

        if (index >= Capacity)
        {
            return;
        }

        items.Insert(index, record);
        Trim();
    }

    private void Trim()
    {
        var max = Capacity;
        while (items.Count > max)
        {
            items.RemoveAt(items.Count - 1);
        }
    }

    private void OnUiThread(Action action)
    {
        if (dispatcher.CheckAccess())
        {
            action();
            return;
        }

        // Once the UI thread shuts down, a change from another thread is dropped: a list bound to the records would
        // throw on a foreign thread, and nobody sees them any more.
        if (dispatcher.HasShutdownStarted)
        {
            return;
        }

        _ = dispatcher.BeginInvoke(action);
    }
}