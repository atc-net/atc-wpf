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
    /// How the toolbar icons are drawn: <see cref="IconColorMode.Colored"/> (the default; the accent colour, the
    /// clear button red) or <see cref="IconColorMode.Monochrome"/> (the theme's text colour).
    /// </summary>
    [DependencyProperty(DefaultValue = IconColorMode.Colored)]
    private IconColorMode iconColorMode;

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