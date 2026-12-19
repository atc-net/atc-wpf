namespace Atc.Wpf.Forms.Tests.TestSupport;

/// <summary>
/// A view model that reports the errors a test gives it through <see cref="INotifyDataErrorInfo"/>: each
/// <see cref="SetErrors"/> replaces a property's errors and raises <see cref="ErrorsChanged"/> once, so a test can
/// change a message while the property stays invalid.
/// </summary>
internal sealed class DataErrorsViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
{
    private readonly Dictionary<string, List<string>> errors = new(StringComparer.Ordinal);
    private object? value;

    public event PropertyChangedEventHandler? PropertyChanged;

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    public object? Value
    {
        get => value;
        set
        {
            this.value = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
        }
    }

    public bool HasErrors
        => errors.Values.Any(x => x.Count > 0);

    public System.Collections.IEnumerable GetErrors(string? propertyName)
        => propertyName is not null && errors.TryGetValue(propertyName, out var list)
            ? list.ToList()
            : Enumerable.Empty<string>();

    public void SetErrors(
        string propertyName,
        params string[] messages)
    {
        errors[propertyName] = [.. messages];
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
    }

    public void ClearErrors(string propertyName)
    {
        errors.Remove(propertyName);
        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
    }
}