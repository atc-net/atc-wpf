namespace Atc.Wpf.Internal;

/// <summary>
/// The language as a bindable source: every <see cref="Translation.UiCultureBindingExtension"/> binds to it, and it tells them
/// when <see cref="Translation.CultureManager.UiCulture"/> changes. Bindings follow it weakly, through WPF's own events.
/// </summary>
internal sealed class UiCultureSource : INotifyPropertyChanged
{
    static UiCultureSource()
    {
        // A static handler: the event keeps it for the process, and the source lives as long anyway.
        Translation.CultureManager.UiCultureChanged += static (_, _) => Instance.PropertyChanged?.Invoke(Instance, new PropertyChangedEventArgs(nameof(Culture)));
    }

    private UiCultureSource()
    {
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public static UiCultureSource Instance { get; } = new();

    public CultureInfo Culture => Translation.CultureManager.UiCulture;
}