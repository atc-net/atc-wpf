namespace Atc.Wpf.Components.Tests.Notifications;

/// <summary>
/// With <see cref="ToastNotificationArea.MergeDuplicates"/> (or the service's), a toast like one already open (the same
/// kind, title and message) counts on that toast instead of stacking a second one, and its time starts again.
/// </summary>
public sealed class ToastNotificationMergeTests
{
    private static readonly TimeSpan TestTimeout = TimeSpan.FromSeconds(10);

    [WpfFact]
    public async Task MergeDuplicates_SameKindTitleAndMessage_CountsOnTheOpenToast()
    {
        var (window, area) = await ShowAreaAsync(mergeDuplicates: true);

        try
        {
            _ = area.ShowAsync(Content("Porch", "Connection lost"), TimeSpan.MaxValue, onClick: null, onClose: null);
            _ = area.ShowAsync(Content("Porch", "Connection lost"), TimeSpan.MaxValue, onClick: null, onClose: null);
            _ = area.ShowAsync(Content("Porch", "Connection lost"), TimeSpan.MaxValue, onClick: null, onClose: null);

            var toast = Assert.Single(area.GetOpenToasts());
            Assert.Equal(3, toast.DuplicateCount);
        }
        finally
        {
            window.Close();
        }
    }

    [WpfFact]
    public async Task MergeDuplicates_Off_ShowsEveryToast()
    {
        var (window, area) = await ShowAreaAsync(mergeDuplicates: false);

        try
        {
            _ = area.ShowAsync(Content("Porch", "Connection lost"), TimeSpan.MaxValue, onClick: null, onClose: null);
            _ = area.ShowAsync(Content("Porch", "Connection lost"), TimeSpan.MaxValue, onClick: null, onClose: null);

            Assert.Equal(2, area.GetOpenToasts().Count);
            Assert.All(area.GetOpenToasts(), t => Assert.Equal(1, t.DuplicateCount));
        }
        finally
        {
            window.Close();
        }
    }

    [WpfTheory]
    [InlineData(ToastNotificationType.Warning, "Porch", "Back online")]
    [InlineData(ToastNotificationType.Warning, "Garage", "Connection lost")]
    [InlineData(ToastNotificationType.Error, "Porch", "Connection lost")]
    [InlineData(ToastNotificationType.Warning, "porch", "Connection lost")]
    public async Task MergeDuplicates_AnotherKindTitleOrMessage_ShowsASecondToast(
        ToastNotificationType type,
        string title,
        string message)
    {
        var (window, area) = await ShowAreaAsync(mergeDuplicates: true);

        try
        {
            _ = area.ShowAsync(Content("Porch", "Connection lost"), TimeSpan.MaxValue, onClick: null, onClose: null);
            _ = area.ShowAsync(new ToastNotificationContent(type, title, message), TimeSpan.MaxValue, onClick: null, onClose: null);

            Assert.Equal(2, area.GetOpenToasts().Count);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Actions are delegates that can't be compared, and the app's own content is not known: neither is merged.
    /// </summary>
    [WpfFact]
    public async Task MergeDuplicates_ToastsWithActionsOrOwnContent_AreNeverMerged()
    {
        var (window, area) = await ShowAreaAsync(mergeDuplicates: true);
        var withActions = () => new ToastNotificationContent(ToastNotificationType.Information, "Deleted", "3 files")
        {
            Actions = [new ToastNotificationAction("Undo", () => { })],
        };

        try
        {
            _ = area.ShowAsync(withActions(), TimeSpan.MaxValue, onClick: null, onClose: null);
            _ = area.ShowAsync(withActions(), TimeSpan.MaxValue, onClick: null, onClose: null);
            _ = area.ShowAsync(new UserControl(), TimeSpan.MaxValue, onClick: null, onClose: null);
            _ = area.ShowAsync(new UserControl(), TimeSpan.MaxValue, onClick: null, onClose: null);

            Assert.Equal(4, area.GetOpenToasts().Count);
        }
        finally
        {
            window.Close();
        }
    }

    [WpfFact]
    public async Task MergeDuplicates_AClosingToast_IsNotMergedInto()
    {
        var (window, area) = await ShowAreaAsync(mergeDuplicates: true);

        try
        {
            _ = area.ShowAsync(Content("Porch", "Connection lost"), TimeSpan.MaxValue, onClick: null, onClose: null);
            var first = Assert.Single(area.GetOpenToasts());
            _ = first.CloseAsync();
            _ = area.ShowAsync(Content("Porch", "Connection lost"), TimeSpan.MaxValue, onClick: null, onClose: null);

            var second = Assert.Single(area.GetOpenToasts());
            Assert.NotSame(first, second);
            Assert.Equal(1, second.DuplicateCount);
        }
        finally
        {
            window.Close();
        }
    }

    [WpfFact]
    public async Task MergeDuplicates_StartsTheTimeAgain()
    {
        var (window, area) = await ShowAreaAsync(mergeDuplicates: true);
        var expiration = TimeSpan.FromMilliseconds(700);

        try
        {
            _ = area.ShowAsync(Content("Porch", "Connection lost"), expiration, onClick: null, onClose: null);
            var toast = Assert.Single(area.GetOpenToasts());
            DispatcherPump.For(TimeSpan.FromMilliseconds(450));
            _ = area.ShowAsync(Content("Porch", "Connection lost"), expiration, onClick: null, onClose: null);
            DispatcherPump.For(TimeSpan.FromMilliseconds(450));
            var openAfterTheFirstTime = !toast.IsClosing;
            DispatcherPump.Until(() => toast.IsClosing, TimeSpan.FromSeconds(3));

            Assert.True(openAfterTheFirstTime);
            Assert.True(toast.IsClosing);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Every merged toast's close callback runs when the toast closes, and a click runs the newest one's click.
    /// </summary>
    [WpfFact]
    public async Task MergeDuplicates_RunsEveryOnClose_AndTheNewestOnClick()
    {
        var (window, area) = await ShowAreaAsync(mergeDuplicates: true);
        var calls = new List<string>();

        try
        {
            _ = area.ShowAsync(Content("Porch", "Connection lost"), TimeSpan.MaxValue, () => calls.Add("click 1"), () => calls.Add("close 1"));
            _ = area.ShowAsync(Content("Porch", "Connection lost"), TimeSpan.MaxValue, () => calls.Add("click 2"), () => calls.Add("close 2"));
            _ = area.ShowAsync(Content("Porch", "Connection lost"), TimeSpan.MaxValue, onClick: null, () => calls.Add("close 3"));

            var toast = Assert.Single(area.GetOpenToasts());
            toast.Activate();
            DispatcherPump.Until(() => calls.Count == 4, TimeSpan.FromSeconds(3));

            Assert.Equal(["click 2", "close 1", "close 2", "close 3"], calls);
        }
        finally
        {
            window.Close();
        }
    }

    [WpfFact]
    public async Task Service_MergeDuplicates_MergesInAnAreaThatDoesNot()
    {
        var (window, area) = await ShowAreaAsync(mergeDuplicates: false);
        var sut = new ToastNotificationService(Dispatcher.CurrentDispatcher) { MergeDuplicates = true };

        try
        {
            sut.ShowWarning("Porch", "Connection lost", area.Name, TimeSpan.MaxValue);
            sut.ShowWarning("Porch", "Connection lost", area.Name, TimeSpan.MaxValue);
            DispatcherPump.Idle();

            var toast = Assert.Single(area.GetOpenToasts());
            Assert.Equal(2, toast.DuplicateCount);
            Assert.Equal(2, sut.History.Items.Count);
        }
        finally
        {
            window.Close();
        }
    }

    [WpfFact]
    public async Task Service_Show_WithActions_GivesTheToastItsActions()
    {
        var (window, area) = await ShowAreaAsync(mergeDuplicates: false);
        var sut = new ToastNotificationService(Dispatcher.CurrentDispatcher);
        var undo = new ToastNotificationAction("Undo", () => { });

        try
        {
            sut.Show(
                ToastNotificationType.Information,
                "Deleted",
                "3 files",
                areaName: area.Name,
                expirationTime: TimeSpan.MaxValue,
                actions: [undo]);
            DispatcherPump.Idle();

            var content = Assert.IsType<ToastNotificationContent>(Assert.Single(area.GetOpenToasts()).Content);
            Assert.Same(undo, Assert.Single(content.Actions));
        }
        finally
        {
            window.Close();
        }
    }

    private static ToastNotificationContent Content(
        string title,
        string message)
        => new(ToastNotificationType.Warning, title, message);

    private static async Task<(Window Window, ToastNotificationArea Area)> ShowAreaAsync(
        bool mergeDuplicates)
    {
        var area = new ToastNotificationArea
        {
            Name = $"Area{Guid.NewGuid():N}",
            MergeDuplicates = mergeDuplicates,
        };
        var loaded = new TaskCompletionSource();
        area.Loaded += (_, _) => loaded.TrySetResult();

        var window = new Window
        {
            Width = 100,
            Height = 100,
            Left = -10000,
            Top = -10000,
            WindowStartupLocation = WindowStartupLocation.Manual,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
            Content = area,
        };
        window.Show();
        await loaded.Task.WaitAsync(TestTimeout);

        return (window, area);
    }
}