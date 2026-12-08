namespace Atc.Wpf.Components.Notifications;

/// <summary>
/// What a <see cref="ToastNotificationService"/> showed (and held back), newest first, so a user who comes back
/// later can see what happened. <see cref="ToastNotificationHistoryView"/> shows it.
/// </summary>
public interface IToastNotificationHistory
{
    /// <summary>
    /// Gets the records, newest first. A list can bind to it: it changes on the UI thread only.
    /// </summary>
    ReadOnlyObservableCollection<ToastNotificationRecord> Items { get; }

    /// <summary>
    /// Gets or sets how many records are kept; the oldest go first. 0 keeps none.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is negative.</exception>
    int Capacity { get; set; }

    /// <summary>
    /// Adds a record, by its <see cref="ToastNotificationRecord.Time"/>. It may be one that never was a toast. From
    /// another thread the record is added on the UI thread, a moment later.
    /// </summary>
    /// <param name="record">The record.</param>
    void Add(ToastNotificationRecord record);

    /// <summary>
    /// Removes every record. From another thread they are removed on the UI thread, a moment later.
    /// </summary>
    void Clear();
}