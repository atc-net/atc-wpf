namespace Atc.Wpf.UndoRedo;

public partial class UndoRedoHistoryView
{
    [DependencyProperty(DefaultValue = true)]
    private bool showToolbar;

    [DependencyProperty(DefaultValue = true)]
    private bool showClear;

    [DependencyProperty(DefaultValue = false)]
    private bool showMarkSaved;

    /// <summary>
    /// How the toolbar icons are drawn: <see cref="IconToggleColorMode.Colored"/> (the default; the accent colour, the
    /// clear button red) or <see cref="IconToggleColorMode.Monochrome"/> (the theme's text colour).
    /// </summary>
    [DependencyProperty(DefaultValue = IconToggleColorMode.Colored)]
    private IconToggleColorMode iconColorMode;

    /// <summary>
    /// Initializes a new instance of the <see cref="UndoRedoHistoryView"/> class.
    /// </summary>
    public UndoRedoHistoryView()
    {
        InitializeComponent();
    }

    private void OnSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (DataContext is UndoRedoHistoryViewModel vm &&
            LvHistory.SelectedItem is UndoRedoHistoryItem item)
        {
            vm.NavigateToCommand.Execute(item);
        }
    }
}