namespace Atc.Wpf.Forms.Tests.Controls;

public sealed class LabelPickerRecentTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "atc-wpf-tests", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [StaFact]
    public void LabelDirectoryPicker_ForwardsRecentStoreAndShowRecent()
    {
        var store = new RecentItemsStore(Path.Combine(folder, "recent.json"));
        var sut = new LabelDirectoryPicker { RecentStore = store, ShowRecent = false };
        var window = Show(sut);

        try
        {
            var picker = sut.FindChildren<DirectoryPicker>().Single();
            Assert.Same(store, picker.RecentStore);
            Assert.False(picker.ShowRecent);

            sut.ShowRecent = true;
            ProcessBindings();

            Assert.True(picker.ShowRecent);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void LabelFilePicker_ForwardsRecentStoreAndShowRecent()
    {
        var store = new RecentItemsStore(Path.Combine(folder, "recent.json"));
        var sut = new LabelFilePicker { RecentStore = store, ShowRecent = false };
        var window = Show(sut);

        try
        {
            var picker = sut.FindChildren<FilePicker>().Single();
            Assert.Same(store, picker.RecentStore);
            Assert.False(picker.ShowRecent);

            sut.RecentStore = null;
            ProcessBindings();

            Assert.Null(picker.RecentStore);
        }
        finally
        {
            window.Close();
        }
    }

    private static Window Show(UIElement content)
    {
        var window = new Window
        {
            Content = content,
            Width = 400,
            Height = 100,
            Left = -10000,
            Top = -10000,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };

        window.Show();
        ProcessBindings();
        return window;
    }

    private static void ProcessBindings()
        => Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
}