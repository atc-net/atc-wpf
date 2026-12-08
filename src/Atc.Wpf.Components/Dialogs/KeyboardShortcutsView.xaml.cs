namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// Shows keyboard shortcuts in their groups: the keys as a key cap, and what they do. The shortcuts without a group
/// come first, then each group in the order it first appears.
/// </summary>
public sealed partial class KeyboardShortcutsView
{
    /// <summary>
    /// Gets or sets the shortcuts to show, such as those <see cref="KeyboardShortcuts.Collect"/> lists.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnShortcutsChanged))]
    private IEnumerable<KeyboardShortcut>? shortcuts;

    /// <summary>
    /// Initializes a new instance of the <see cref="KeyboardShortcutsView"/> class.
    /// </summary>
    public KeyboardShortcutsView()
    {
        InitializeComponent();
        EmptyText.Text = Atc.Wpf.Components.Resources.Miscellaneous.NoKeyboardShortcuts;
        ShowGroups();
    }

    /// <summary>
    /// Gets the groups shown.
    /// </summary>
    internal IReadOnlyList<KeyboardShortcutGroup> Groups { get; private set; } = [];

    private static void OnShortcutsChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((KeyboardShortcutsView)d).ShowGroups();

    private void ShowGroups()
    {
        Groups = (Shortcuts ?? [])
            .GroupBy(x => x.Group, StringComparer.Ordinal)
            .OrderBy(x => x.Key is null ? 0 : 1)
            .Select(x => new KeyboardShortcutGroup(x.Key, [.. x]))
            .ToList();

        GroupList.ItemsSource = Groups;
        EmptyText.Visibility = Groups.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }
}