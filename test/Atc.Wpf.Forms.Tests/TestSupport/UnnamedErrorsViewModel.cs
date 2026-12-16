namespace Atc.Wpf.Forms.Tests.TestSupport;

/// <summary>
/// A view model with errors of its own that it clears all at once with one <see cref="INotifyDataErrorInfo.ErrorsChanged"/>
/// that names no property, as some validators do (Atc.XamlToolkit 4.3's <c>ClearAllErrors</c>). It counts the reads of
/// <see cref="Name"/>, so a test can tell whether a binding read it again.
/// </summary>
internal sealed class UnnamedErrorsViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
{
    private readonly Lock sync = new();
    private readonly Dictionary<string, string> errors = new(StringComparer.Ordinal);
    private string name = "Ada";
    private int count = 5;
    private int nameReads;

    public event PropertyChangedEventHandler? PropertyChanged;

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    public string Name
    {
        get
        {
            Interlocked.Increment(ref nameReads);
            return name;
        }

        set
        {
            name = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
        }
    }

    public int Count
    {
        get => count;
        set
        {
            count = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Count)));
        }
    }

    public int NameReads
        => Volatile.Read(ref nameReads);

    public bool HasErrors
    {
        get
        {
            lock (sync)
            {
                return errors.Count > 0;
            }
        }
    }

    public System.Collections.IEnumerable GetErrors(string? propertyName)
    {
        lock (sync)
        {
            return propertyName is not null && errors.TryGetValue(propertyName, out var message)
                ? new[] { message }
                : Array.Empty<string>();
        }
    }

    /// <summary>
    /// Gives a property an error and names it in <see cref="ErrorsChanged"/>.
    /// </summary>
    public void SetError(
        string propertyName,
        string message)
    {
        lock (sync)
        {
            errors[propertyName] = message;
        }

        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Clears every error and raises one <see cref="ErrorsChanged"/> with an empty name.
    /// </summary>
    public void ClearAllWithoutNames()
    {
        lock (sync)
        {
            errors.Clear();
        }

        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(string.Empty));
    }

    /// <summary>
    /// Raises <see cref="ErrorsChanged"/> for a property without changing any error.
    /// </summary>
    public void RaiseErrorsChanged(string? propertyName)
        => ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
}