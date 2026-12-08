namespace Atc.Wpf.Controls.Pickers.Internal;

/// <summary>
/// One line in the recent drop-down of a <see cref="DirectoryPicker"/> or <see cref="FilePicker"/>: a recent path, or
/// the "Clear list" command.
/// </summary>
internal sealed class RecentPathEntry : INotifyPropertyChanged
{
    private bool isAvailable = true;
    private string? toolTip;

    public RecentPathEntry(
        string? path,
        string text)
    {
        Path = path;
        Text = text;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Gets the path, or <see langword="null"/> for the "Clear list" command.</summary>
    public string? Path { get; }

    public string Text { get; }

    /// <summary>Gets a value indicating whether the path could be reached when the drop-down was opened.</summary>
    public bool IsAvailable
    {
        get => isAvailable;
        private set
        {
            isAvailable = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsAvailable)));
        }
    }

    public string? ToolTip
    {
        get => toolTip;
        private set
        {
            toolTip = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ToolTip)));
        }
    }

    public void MarkNotAvailable(string text)
    {
        IsAvailable = false;
        ToolTip = text;
    }

    /// <inheritdoc />
    public override string ToString()
        => Text;
}