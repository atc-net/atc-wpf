namespace Atc.Wpf.Components.Tests.Dialogs;

/// <summary>
/// UnhandledExceptions: logged first, the harmless and ignored left alone, each UI policy, fatal before start-up, the
/// storm limit, one dialog at a time, the crash report in the chosen folder, unobserved tasks, and Dispose unhooking.
/// </summary>
[Collection(nameof(ExceptionDialogTestGroup))]
public sealed class UnhandledExceptionsTests
{
    private const string HarmlessBindingError =
        "Cannot find source for binding. BindingExpression:Path=HorizontalContentAlignment; DataItem=null; target element is 'ComboBoxItem' (Name='');";

    private readonly List<string> calls = [];
    private readonly List<int> exitCodes = [];

    [Fact]
    public void A_UI_error_is_logged_before_it_is_shown_and_the_app_shuts_down_by_default()
    {
        var exception = new InvalidOperationException("boom");
        using var sut = CreateHandler(new UnhandledExceptionOptions { Title = "My app" });
        string? shownTitle = null;
        sut.ShowDialog = (_, title, _) =>
        {
            shownTitle = title;
            calls.Add("show");
        };

        Assert.True(sut.HandleUiException(exception));

        Assert.Equal("log:UiThread:boom | show", string.Join(" | ", calls));
        Assert.Equal("My app", shownTitle);
        Assert.Equal([UnhandledExceptionHandler.ShutdownExitCode], exitCodes);
    }

    [Fact]
    public void The_harmless_binding_error_and_ignored_errors_are_left_alone()
    {
        using var sut = CreateHandler(new UnhandledExceptionOptions
        {
            Ignore = x => x is OperationCanceledException,
        });

        Assert.True(sut.HandleUiException(new InvalidOperationException(HarmlessBindingError)));
        Assert.True(sut.HandleUiException(new OperationCanceledException()));
        Assert.True(sut.HandleUnobservedTaskException(new AggregateException(new OperationCanceledException())));
        Assert.Empty(calls);

        // A task with one error that is not ignored is logged.
        sut.HandleUnobservedTaskException(new AggregateException(new OperationCanceledException(), new InvalidOperationException("real")));
        Assert.Single(calls);
        Assert.Empty(exitCodes);
    }

    [Fact]
    public void ShowAndContinue_shows_the_error_and_goes_on()
    {
        using var sut = CreateHandler(new UnhandledExceptionOptions { UiThreadPolicy = UiExceptionPolicy.ShowAndContinue });

        sut.HandleUiException(new InvalidOperationException("boom"));

        Assert.Equal("log:UiThread:boom | show", string.Join(" | ", calls));
        Assert.Empty(exitCodes);
    }

    [Fact]
    public void NotifyAndContinue_tells_about_the_error_and_goes_on_without_a_dialog()
    {
        using var sut = CreateHandler(new UnhandledExceptionOptions
        {
            UiThreadPolicy = UiExceptionPolicy.NotifyAndContinue,
            Notify = x => calls.Add("notify:" + x.Message),
        });

        sut.HandleUiException(new InvalidOperationException("boom"));

        Assert.Equal("log:UiThread:boom | notify:boom", string.Join(" | ", calls));
        Assert.Empty(exitCodes);
    }

    [Fact]
    public void Before_the_app_has_started_a_UI_error_is_fatal_whatever_the_policy()
    {
        var isStarted = false;
        using var sut = CreateHandler(new UnhandledExceptionOptions
        {
            UiThreadPolicy = UiExceptionPolicy.NotifyAndContinue,
            Notify = x => calls.Add("notify:" + x.Message),
            IsStarted = () => isStarted,
        });

        sut.HandleUiException(new InvalidOperationException("start-up"));
        Assert.Equal("log:UiThread:start-up | show", string.Join(" | ", calls));
        Assert.Single(exitCodes);

        isStarted = true;
        calls.Clear();
        sut.HandleUiException(new InvalidOperationException("later"));
        Assert.Equal("log:UiThread:later | notify:later", string.Join(" | ", calls));
        Assert.Single(exitCodes);
    }

    [Fact]
    public void A_failing_callback_does_not_hide_the_error()
    {
        using var sut = CreateHandler(new UnhandledExceptionOptions
        {
            UiThreadPolicy = UiExceptionPolicy.ShowAndContinue,
            Log = (_, _) => throw new IOException("log full"),
            Ignore = _ => throw new InvalidOperationException("broken filter"),
            IsStarted = () => throw new InvalidOperationException("broken test"),
        });

        Assert.True(sut.HandleUiException(new InvalidOperationException("boom")));

        Assert.Equal("show", string.Join(" | ", calls));
        Assert.Empty(exitCodes);
    }

    [Fact]
    public void The_storm_limit_fires_once_for_one_error_too_many_within_the_time()
    {
        var now = new DateTime(2026, 12, 8, 12, 0, 0, DateTimeKind.Utc);
        var exceeded = 0;
        using var sut = CreateHandler(new UnhandledExceptionOptions
        {
            UiThreadPolicy = UiExceptionPolicy.NotifyAndContinue,
            Notify = _ => calls.Add("notify"),
            StormLimit = new UiErrorStormLimit(2, TimeSpan.FromMinutes(1), () => exceeded++),
        });
        sut.UtcNow = () => now;

        sut.HandleUiException(new InvalidOperationException("1"));
        now = now.AddSeconds(10);
        sut.HandleUiException(new InvalidOperationException("2"));
        Assert.Equal(0, exceeded);

        now = now.AddSeconds(10);
        sut.HandleUiException(new InvalidOperationException("3"));
        Assert.Equal(1, exceeded);
        Assert.Equal(2, calls.Count(x => x == "notify"));

        now = now.AddSeconds(10);
        sut.HandleUiException(new InvalidOperationException("4"));
        Assert.Equal(1, exceeded);
        Assert.Equal(3, calls.Count(x => x == "notify"));
    }

    [Fact]
    public void Errors_spread_over_a_longer_time_do_not_reach_the_storm_limit()
    {
        var now = new DateTime(2026, 12, 8, 12, 0, 0, DateTimeKind.Utc);
        var exceeded = 0;
        using var sut = CreateHandler(new UnhandledExceptionOptions
        {
            UiThreadPolicy = UiExceptionPolicy.NotifyAndContinue,
            StormLimit = new UiErrorStormLimit(2, TimeSpan.FromMinutes(1), () => exceeded++),
        });
        sut.UtcNow = () => now;

        for (var i = 0; i < 10; i++)
        {
            sut.HandleUiException(new InvalidOperationException(i.ToString(CultureInfo.InvariantCulture)));
            now = now.AddSeconds(35);
        }

        Assert.Equal(0, exceeded);
    }

    [Fact]
    public void A_storm_limit_without_a_positive_time_is_refused()
        => Assert.Throws<ArgumentException>(() => CreateHandler(new UnhandledExceptionOptions
        {
            StormLimit = new UiErrorStormLimit(5, TimeSpan.Zero, () => { }),
        }));

    [Fact]
    public void An_error_while_the_dialog_is_open_is_logged_but_not_shown()
    {
        using var sut = CreateHandler(new UnhandledExceptionOptions());
        var shown = 0;
        sut.ShowDialog = (exception, _, _) =>
        {
            shown++;

            // Raised again while the dialog's message loop runs.
            sut.HandleUiException(new InvalidOperationException("again"));
        };

        sut.HandleUiException(new InvalidOperationException("first"));

        Assert.Equal(1, shown);
        Assert.Equal("log:UiThread:first | log:UiThread:again", string.Join(" | ", calls));
        Assert.Single(exitCodes);
    }

    [Fact]
    public void A_crash_report_lands_in_the_crash_folder_with_the_crash_title()
    {
        var folder = Path.Combine(Path.GetTempPath(), "atc-unhandled-" + Guid.NewGuid().ToString("N"));

        try
        {
            using var sut = CreateHandler(new UnhandledExceptionOptions
            {
                Title = "My app",
                CrashTitle = "My app crashed",
                CrashFolder = folder,
                ShowReportOnCrash = false,
            });

            sut.HandleCrash(new InvalidOperationException("worker died"));

            Assert.Equal("log:OtherThread:worker died", string.Join(" | ", calls));
            var file = Assert.Single(Directory.GetFiles(folder, "crash-*.txt"));
            var text = File.ReadAllText(file);
            Assert.StartsWith("My app crashed", text, StringComparison.Ordinal);
            Assert.Contains("worker died", text, StringComparison.Ordinal);
        }
        finally
        {
            if (Directory.Exists(folder))
            {
                Directory.Delete(folder, recursive: true);
            }
        }
    }

    [Fact]
    public void A_crash_is_shown_in_the_message_box_with_the_crash_folder()
    {
        using var sut = CreateHandler(new UnhandledExceptionOptions
        {
            Title = "My app",
            CrashFolder = @"C:\Data\Crashes",
        });
        sut.ShowMessageBox = (exception, title, folder) => calls.Add($"box:{title}:{folder}");

        sut.HandleCrash(new InvalidOperationException("worker died"));

        Assert.Equal(@"log:OtherThread:worker died | box:My app:C:\Data\Crashes", string.Join(" | ", calls));
    }

    [Fact]
    public void An_unobserved_task_exception_is_logged_and_observed_unless_told_not_to()
    {
        var options = new UnhandledExceptionOptions();
        using var sut = CreateHandler(options);

        Assert.True(sut.HandleUnobservedTaskException(new AggregateException(new InvalidOperationException("lost"))));

        options.ObserveTaskExceptions = false;
        Assert.False(sut.HandleUnobservedTaskException(new AggregateException(new InvalidOperationException("lost"))));

        Assert.Equal(2, calls.Count(x => x.StartsWith("log:UnobservedTask:", StringComparison.Ordinal)));
    }

    [Fact]
    public void ExceptionDialog_hands_the_folder_to_the_message_box_when_it_has_no_application()
    {
        Assert.Null(Application.Current);
        var original = ExceptionDialog.Fallback;
        string? givenFolder = null;
        ExceptionDialog.Fallback = (_, _, folder) => givenFolder = folder;

        try
        {
            ExceptionDialog.Show(new InvalidOperationException("boom"), "Title", @"C:\Data\Crashes");

            Assert.Equal(@"C:\Data\Crashes", givenFolder);
        }
        finally
        {
            ExceptionDialog.Fallback = original;
        }
    }

    [Fact]
    public void Install_hooks_the_UI_thread_and_unobserved_tasks_and_Dispose_unhooks_them()
    {
        var logged = new System.Collections.Concurrent.ConcurrentQueue<string>();
        using var ready = new ManualResetEventSlim();
        Dispatcher? dispatcher = null;
        var thread = new Thread(() =>
        {
            dispatcher = Dispatcher.CurrentDispatcher;

            // The app's own handler runs first; what it handles is left alone.
            dispatcher.UnhandledException += (_, e) => e.Handled |= e.Exception.Message == "handled by the app";
            ready.Set();
            Dispatcher.Run();
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        ready.Wait(TestContext.Current.CancellationToken);

        var sut = new UnhandledExceptionHandler(
            new UnhandledExceptionOptions
            {
                UiThreadPolicy = UiExceptionPolicy.NotifyAndContinue,
                Log = (exception, source) => logged.Enqueue($"{source}:{exception.InnerException?.Message ?? exception.Message}"),
            },
            dispatcher!,
            _ => { });

        try
        {
            dispatcher!.Invoke(sut.Hook);

            Throw(dispatcher, "handled by the app");
            Throw(dispatcher, "boom");
            LoseAFailedTask("lost task");
            CollectGarbage();

            Assert.Contains("UiThread:boom", logged, StringComparer.Ordinal);
            Assert.DoesNotContain("UiThread:handled by the app", logged, StringComparer.Ordinal);
            Assert.Contains("UnobservedTask:lost task", logged, StringComparer.Ordinal);

            sut.Dispose();
            dispatcher.Invoke(() => dispatcher.UnhandledException += (_, e) => e.Handled = true);
            var count = logged.Count;

            Throw(dispatcher, "after dispose");
            LoseAFailedTask("lost after dispose");
            CollectGarbage();

            Assert.Equal(count, logged.Count);
        }
        finally
        {
            sut.Dispose();
            dispatcher!.InvokeShutdown();
            thread.Join();
        }
    }

    private static void Throw(
        Dispatcher dispatcher,
        string message)
    {
        _ = dispatcher.BeginInvoke(() => throw new InvalidOperationException(message));
        dispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    private static void LoseAFailedTask(string message)
    {
        var task = Task.Run(() => throw new InvalidOperationException(message));
        ((IAsyncResult)task).AsyncWaitHandle.WaitOne();
    }

    [SuppressMessage("Major Code Smell", "S1215:\"GC.Collect\" should not be called", Justification = "An unobserved task exception is raised only when the task is finalized.")]
    private static void CollectGarbage()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    private UnhandledExceptionHandler CreateHandler(
        UnhandledExceptionOptions options)
    {
        options.Log ??= (exception, source) => calls.Add($"log:{source}:{exception.Message}");

        return new UnhandledExceptionHandler(options, Dispatcher.CurrentDispatcher, exitCodes.Add)
        {
            ShowDialog = (_, _, _) => calls.Add("show"),
            ShowMessageBox = (_, _, _) => calls.Add("box"),
        };
    }
}