namespace Atc.Wpf.Components.Tests.Notifications;

/// <summary>
/// <see cref="ToastNotificationHistoryView"/> lists a history newest first, filters it by kind with counts, says when
/// there is nothing to show, and asks before Clear.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class ToastNotificationHistoryViewTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 8, 14, 0, 0, TimeSpan.FromHours(1));

    [StaFact]
    public void The_rows_show_the_history_newest_first_and_a_held_back_toast_says_so()
    {
        var history = NewHistory();
        history.Add(Record(0, "Backup", ToastNotificationType.Success));
        history.Add(Record(10, "Porch", ToastNotificationType.Warning, wasShown: false));
        using var window = Show(history, out var view);

        Assert.Equal(["Porch", "Backup"], Rows(view).Select(r => r.Title), StringComparer.Ordinal);
        Assert.Equal(Visibility.Visible, HeldBackText(view, 0).Visibility);
        Assert.Equal(Visibility.Collapsed, HeldBackText(view, 1).Visibility);
        Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.NotShownAsToast, HeldBackText(view, 0).Text);
    }

    [StaFact]
    public void A_row_is_named_for_a_screen_reader_with_its_kind()
    {
        var history = NewHistory();
        history.Add(Record(0, "Porch", ToastNotificationType.Warning, wasShown: false));
        using var window = Show(history, out var view);

        var name = AutomationProperties.GetName(Container(view, 0));

        Assert.StartsWith(Atc.Wpf.Components.Resources.Miscellaneous.NotificationTypeWarning + ", ", name, StringComparison.Ordinal);
        Assert.Contains(": Porch. Porch message. ", name, StringComparison.Ordinal);
        Assert.EndsWith(Atc.Wpf.Components.Resources.Miscellaneous.NotShownAsToast, name, StringComparison.Ordinal);
    }

    [StaFact]
    public void A_chip_filters_the_list_and_the_counts_follow_new_records()
    {
        var history = NewHistory();
        history.Add(Record(0, "a", ToastNotificationType.Information));
        history.Add(Record(1, "b", ToastNotificationType.Warning));
        history.Add(Record(2, "c", ToastNotificationType.Warning));
        using var window = Show(history, out var view);

        Assert.Equal(Counts(1, 0, 2, 0), view.TypeChips.ItemCounts);

        history.Add(Record(3, "d", ToastNotificationType.Error));
        Assert.Equal(Counts(1, 0, 2, 1), view.TypeChips.ItemCounts);

        view.TypeChips.SelectedKeys.Add(nameof(ToastNotificationType.Warning));
        Assert.Equal(["c", "b"], Rows(view).Select(r => r.Title), StringComparer.Ordinal);

        view.TypeChips.SelectedKeys.Add(nameof(ToastNotificationType.Error));
        Assert.Equal(["d", "c", "b"], Rows(view).Select(r => r.Title), StringComparer.Ordinal);

        view.TypeChips.SelectedKeys.Clear();
        Assert.Equal(4, Rows(view).Count);
    }

    [StaFact]
    public void With_categories_the_chips_are_the_categories_with_their_texts_and_counts()
    {
        var history = NewHistory();
        history.Add(Record(0, "a", category: "MotionDetected"));
        history.Add(Record(1, "b", category: "RecordingStarted"));
        history.Add(Record(2, "c", category: "MotionDetected"));
        history.Add(Record(3, "d"));
        using var window = Show(
            history,
            out var view,
            v => v.Categories = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["MotionDetected"] = "Motion",
                ["RecordingStarted"] = "Recording started",
                ["CameraDisconnected"] = "Camera lost",
            });

        Assert.Equal(["MotionDetected", "RecordingStarted", "CameraDisconnected"], view.TypeChips.Items.Keys, StringComparer.Ordinal);
        Assert.Equal("Recording started", view.TypeChips.Items["RecordingStarted"]);
        Assert.Equal(CategoryCounts(2, 1, 0), view.TypeChips.ItemCounts);

        view.TypeChips.SelectedKeys.Add("MotionDetected");
        Assert.Equal(["c", "a"], Rows(view).Select(r => r.Title), StringComparer.Ordinal);

        history.Add(Record(4, "e", category: "CameraDisconnected"));
        Assert.Equal(CategoryCounts(2, 1, 1), view.TypeChips.ItemCounts);

        // Without categories the chips are the kinds again, and a chosen category no longer filters.
        view.Categories = null;
        Assert.Equal(Counts(5, 0, 0, 0), view.TypeChips.ItemCounts);
        Assert.Empty(view.TypeChips.SelectedKeys);
        Assert.Equal(5, Rows(view).Count);
    }

    [StaFact]
    public void An_empty_history_and_a_filter_that_hides_every_record_each_say_so()
    {
        var history = NewHistory();
        using var window = Show(history, out var view);

        Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.NoNotificationsYet, EmptyText(view));
        Assert.False(view.ClearButton.IsEnabled);

        history.Add(Record(0, "a", ToastNotificationType.Information));
        FlyoutWindow.Pump();
        Assert.Null(EmptyText(view));
        Assert.True(view.ClearButton.IsEnabled);

        view.TypeChips.SelectedKeys.Add(nameof(ToastNotificationType.Error));
        FlyoutWindow.Pump();
        Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.NoNotificationsOfTheChosenKinds, EmptyText(view));
    }

    [StaFact]
    public void Clear_asks_in_the_windows_flyout_host_and_clears_only_on_the_action()
    {
        var history = NewHistory();
        history.Add(Record(0, "a"));
        using var window = Show(history, out var view);

        Click(view.ClearButton);
        var question = TopFlyout(window);
        Assert.Equal(Atc.Wpf.Components.Resources.Miscellaneous.NotificationHistory, question.Header);
        Assert.Equal(
            Atc.Wpf.Resources.Word.Clear,
            Assert.IsType<InWindowDialogContent>(question.Content).ButtonBar.GetButton(DialogBoxButton.Affirmative)!.Content);
        Answer(question, DialogBoxButton.Negative);
        Assert.Single(history.Items);

        Click(view.ClearButton);
        Answer(TopFlyout(window), DialogBoxButton.Affirmative);
        Assert.True(FlyoutWindow.WaitUntil(() => history.Items.Count == 0), "The history was not cleared.");
        Assert.False(view.ClearButton.IsEnabled);
    }

    /// <summary>
    /// The answer comes back on the UI thread, not through the thread pool: once the question has gone, Clear can ask
    /// again, also while every thread of the pool is busy (as on a loaded build server).
    /// </summary>
    [StaFact]
    public void Clear_can_ask_again_as_soon_as_the_question_has_gone_also_while_the_thread_pool_is_busy()
    {
        var history = NewHistory();
        history.Add(Record(0, "a"));
        using var window = Show(history, out var view);

        Click(view.ClearButton);
        var question = TopFlyout(window);

        using (new BusyThreadPool())
        {
            Answer(question, DialogBoxButton.Negative);
            Click(view.ClearButton);

            Assert.True(window.Host.Items.Count > 0, "Clear did not ask again.");
        }

        Answer(TopFlyout(window), DialogBoxButton.Negative);
        Assert.Single(history.Items);
    }

    [StaFact]
    public void Clear_asks_the_given_dialog_service()
    {
        var history = NewHistory();
        history.Add(Record(0, "a"));
        var dialogs = Substitute.For<IDialogService>();
        dialogs.ConfirmAction(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(true));
        using var window = Show(history, out var view, v => v.DialogService = dialogs);

        Click(view.ClearButton);

        Assert.True(FlyoutWindow.WaitUntil(() => history.Items.Count == 0), "The history was not cleared.");
        _ = dialogs.Received(1).ConfirmAction(
            Atc.Wpf.Components.Resources.Miscellaneous.NotificationHistory,
            Atc.Wpf.Components.Resources.Miscellaneous.ClearNotificationHistoryQuestion,
            Atc.Wpf.Resources.Word.Clear,
            Arg.Any<CancellationToken>());
        Assert.Empty(window.Host.Items);
    }

    /// <summary>
    /// A question service that fails is no answer: the history stays, the failure is traced and Clear can ask again.
    /// </summary>
    [StaFact]
    public void Clear_keeps_the_history_when_the_question_fails_and_can_ask_again()
    {
        var history = NewHistory();
        history.Add(Record(0, "a"));
        var dialogs = Substitute.For<IDialogService>();
        dialogs.ConfirmAction(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(
                Task.FromException<bool>(new InvalidOperationException("The owner's dialogs are gone.")),
                Task.FromResult(true));
        using var window = Show(history, out var view, v => v.DialogService = dialogs);
        using var capture = TraceCapture.Start();

        Click(view.ClearButton);

        Assert.Single(history.Items);
        Assert.Equal(1, capture.Count("The owner's dialogs are gone."));

        Click(view.ClearButton);

        Assert.True(FlyoutWindow.WaitUntil(() => history.Items.Count == 0), "The history was not cleared.");
    }

    [StaFact]
    public void Without_confirm_clear_it_clears_at_once_and_the_button_can_be_hidden()
    {
        var history = NewHistory();
        history.Add(Record(0, "a"));
        using var window = Show(history, out var view, v => v.ConfirmClear = false);

        Click(view.ClearButton);

        Assert.Empty(history.Items);
        Assert.Empty(window.Host.Items);

        view.ShowClearButton = false;
        Assert.Equal(Visibility.Collapsed, view.ClearButton.Visibility);
    }

    [StaFact]
    public void A_new_history_replaces_the_shown_one()
    {
        var first = NewHistory();
        first.Add(Record(0, "first"));
        var second = NewHistory();
        second.Add(Record(0, "second", ToastNotificationType.Error));
        using var window = Show(first, out var view);

        view.History = second;
        FlyoutWindow.Pump();

        Assert.Equal(["second"], Rows(view).Select(r => r.Title), StringComparer.Ordinal);
        Assert.Equal(Counts(0, 0, 0, 1), view.TypeChips.ItemCounts);

        first.Add(Record(1, "ignored", ToastNotificationType.Warning));
        Assert.Equal(Counts(0, 0, 0, 1), view.TypeChips.ItemCounts);
    }

    [StaFact]
    public void A_language_switch_names_the_kinds_in_the_new_language()
    {
        var history = NewHistory();
        history.Add(Record(0, "Porch", ToastNotificationType.Error));
        var uiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;
        using var window = Show(history, out var view);

        try
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");
            FlyoutWindow.Pump();

            Assert.Equal("Fejl", view.TypeChips.Items[nameof(ToastNotificationType.Error)]);
            Assert.StartsWith("Fejl, ", AutomationProperties.GetName(Container(view, 0)), StringComparison.Ordinal);
        }
        finally
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = uiCulture;
        }

        FlyoutWindow.Pump();
        Assert.Equal(
            Atc.Wpf.Components.Resources.Miscellaneous.NotificationTypeError,
            view.TypeChips.Items[nameof(ToastNotificationType.Error)]);
    }

    [StaFact]
    public void The_view_is_collected_while_the_history_lives_on()
    {
        var history = NewHistory();
        history.Add(Record(0, "a"));
        using var window = FlyoutWindow.Show();

        var reference = ShowThenRemove(window, history);

        Assert.True(ControlLeakProbe.IsCollected(reference), "The history keeps the view alive.");
        GC.KeepAlive(history);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference ShowThenRemove(
        FlyoutWindow window,
        IToastNotificationHistory history)
    {
        var view = new ToastNotificationHistoryView { History = history };
        var root = (Grid)window.Window.Content;
        root.Children.Insert(0, view);
        FlyoutWindow.Pump();
        Assert.Single(Rows(view));

        root.Children.Remove(view);
        FlyoutWindow.Pump();
        return new WeakReference(view);
    }

    private static ToastNotificationHistory NewHistory()
        => new(Dispatcher.CurrentDispatcher);

    private static FlyoutWindow Show(
        IToastNotificationHistory history,
        out ToastNotificationHistoryView view,
        Action<ToastNotificationHistoryView>? configure = null)
    {
        var window = FlyoutWindow.Show(width: 700, height: 500);
        view = new ToastNotificationHistoryView { History = history };
        configure?.Invoke(view);
        ((Grid)window.Window.Content).Children.Insert(0, view);
        FlyoutWindow.Pump();
        return window;
    }

    private static List<ToastNotificationRecord> Rows(
        ToastNotificationHistoryView view)
        => view.RecordList.Items.Cast<ToastNotificationRecord>().ToList();

    private static ListBoxItem Container(
        ToastNotificationHistoryView view,
        int index)
    {
        FlyoutWindow.Pump();
        return Assert.IsType<ListBoxItem>(view.RecordList.ItemContainerGenerator.ContainerFromIndex(index));
    }

    private static TextBlock HeldBackText(
        ToastNotificationHistoryView view,
        int index)
        => Find<TextBlock>(Container(view, index), t => t.Name == "HeldBackText").Single();

    private static string? EmptyText(ToastNotificationHistoryView view)
    {
        var viewport = Find<ScrollContentPresenter>(view.RecordList, _ => true).First();
        var adorners = AdornerLayer.GetAdornerLayer(viewport)?.GetAdorners(viewport) ?? [];

        return adorners
            .Where(a => a.Visibility == Visibility.Visible && VisualTreeHelper.GetChildrenCount(a) > 0)
            .Select(a => VisualTreeHelper.GetChild(a, 0))
            .OfType<ContentPresenter>()
            .Select(p => (p.Content as TextBlock)?.Text)
            .FirstOrDefault(text => text is not null);
    }

    private static List<T> Find<T>(
        DependencyObject root,
        Func<T, bool> predicate)
        where T : DependencyObject
    {
        var found = new List<T>();
        var queue = new Queue<DependencyObject>();
        queue.Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current is T match && predicate(match))
            {
                found.Add(match);
            }

            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(current); i++)
            {
                queue.Enqueue(VisualTreeHelper.GetChild(current, i));
            }
        }

        return found;
    }

    private static Dictionary<string, int> Counts(
        int information,
        int success,
        int warning,
        int error)
        => new(StringComparer.Ordinal)
        {
            [nameof(ToastNotificationType.Information)] = information,
            [nameof(ToastNotificationType.Success)] = success,
            [nameof(ToastNotificationType.Warning)] = warning,
            [nameof(ToastNotificationType.Error)] = error,
        };

    private static Dictionary<string, int> CategoryCounts(
        int motion,
        int recording,
        int cameraLost)
        => new(StringComparer.Ordinal)
        {
            ["MotionDetected"] = motion,
            ["RecordingStarted"] = recording,
            ["CameraDisconnected"] = cameraLost,
        };

    /// <summary>
    /// In a dispatcher operation, as a real click is: the view's own awaits then continue on the UI thread.
    /// </summary>
    private static void Click(Button button)
    {
        Dispatcher.CurrentDispatcher.Invoke(() => button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent)));
        FlyoutWindow.Pump();
    }

    private static Flyout TopFlyout(FlyoutWindow window)
    {
        Assert.True(FlyoutWindow.WaitUntil(() => window.Host.Items.Count > 0), "The question was not shown in the host.");
        var flyout = Assert.IsType<Flyout>(window.Host.Items[^1]);
        var isAnimating = typeof(Flyout).GetField("isAnimating", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.True(
            FlyoutWindow.WaitUntil(() => flyout.IsOpen && !(bool)isAnimating.GetValue(flyout)!),
            "The question did not open.");
        return flyout;
    }

    private static void Answer(
        Flyout flyout,
        DialogBoxButton button)
    {
        var host = (FlyoutHost)ItemsControl.ItemsControlFromItemContainer(flyout)!;
        var count = host.Items.Count;
        Assert.IsType<InWindowDialogContent>(flyout.Content).ButtonBar.GetButton(button)!
            .RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        Assert.True(FlyoutWindow.WaitUntil(() => host.Items.Count < count), "The question did not close.");
    }

    private static ToastNotificationRecord Record(
        int seconds,
        string title,
        ToastNotificationType type = ToastNotificationType.Information,
        bool wasShown = true,
        string? category = null)
        => new(Start.AddSeconds(seconds), type, title, $"{title} message", wasShown, category);

    /// <summary>
    /// Keeps every thread the pool starts with busy, as a loaded build server can, until disposed (5 seconds at most).
    /// The threads sleep rather than wait on a task, so the pool does not add threads for them at once.
    /// </summary>
    private sealed class BusyThreadPool : IDisposable
    {
        private volatile bool isReleased;

        public BusyThreadPool()
        {
            ThreadPool.GetMinThreads(out var workers, out _);

            for (var i = 0; i < workers * 2; i++)
            {
                ThreadPool.UnsafeQueueUserWorkItem(static state => ((BusyThreadPool)state!).Hold(), this);
            }
        }

        public void Dispose()
            => isReleased = true;

        private void Hold()
        {
            var until = Environment.TickCount64 + 5000;
            while (!isReleased && Environment.TickCount64 < until)
            {
                Thread.Sleep(5);
            }
        }
    }
}