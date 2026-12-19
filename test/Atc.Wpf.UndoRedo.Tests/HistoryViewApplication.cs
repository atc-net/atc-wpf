namespace Atc.Wpf.UndoRedo.Tests;

/// <summary>
/// The one <see cref="Application"/> the history view tests share: the view bases its list item style on the app's
/// ListViewItem style (merged by the Atc themes in an app). Test classes run at the same time on their own threads, and
/// an <see cref="Application"/> can be made only once in a process, so it is made under a lock.
/// </summary>
internal static class HistoryViewApplication
{
    private static readonly Lock SyncLock = new();

    /// <summary>
    /// Makes the application unless there is one, and gives it a ListViewItem style.
    /// </summary>
    public static void Ensure()
    {
        lock (SyncLock)
        {
            var application = Application.Current ?? new Application();
            if (!application.Resources.Contains(typeof(System.Windows.Controls.ListViewItem)))
            {
                application.Resources[typeof(System.Windows.Controls.ListViewItem)] = new Style(typeof(System.Windows.Controls.ListViewItem));
            }
        }
    }
}