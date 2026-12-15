namespace Atc.Wpf.Tests.Diagnostics;

public sealed class UiResponsivenessWatchTests : IDisposable
{
    private static readonly TimeSpan WaitLimit = TimeSpan.FromSeconds(10);

    private readonly UiThread ui = new();
    private readonly ConcurrentQueue<TimeSpan> frozen = new();
    private readonly ConcurrentQueue<TimeSpan> stillFrozen = new();
    private readonly ConcurrentQueue<TimeSpan> recovered = new();

    public void Dispose()
        => ui.Dispose();

    [Fact]
    public void AHang_IsReportedOnce_AndItsEnd_Once()
    {
        using var sut = Start();

        ui.Hang(TimeSpan.FromMilliseconds(600));
        WaitUntil(() => !recovered.IsEmpty);

        Assert.Single(frozen);
        Assert.True(frozen.Single() >= TimeSpan.FromMilliseconds(150));
        Assert.Single(recovered);
        Assert.True(recovered.Single() >= TimeSpan.FromMilliseconds(500), recovered.Single().ToString());
        Assert.Empty(stillFrozen);
    }

    [Fact]
    public void ALongHang_IsReportedAgain_AtTheStillFrozenTimes()
    {
        using var sut = Start(stillFrozenAfter: [TimeSpan.FromMilliseconds(500), TimeSpan.FromMilliseconds(5000)]);

        ui.Hang(TimeSpan.FromMilliseconds(1000));
        WaitUntil(() => !recovered.IsEmpty);

        Assert.Single(frozen);
        var still = Assert.Single(stillFrozen);
        Assert.True(still >= TimeSpan.FromMilliseconds(500), still.ToString());
        Assert.Single(recovered);
    }

    [Fact]
    public async Task AResponsiveUiThread_IsNotReported()
    {
        using var sut = Start(frozenAfter: TimeSpan.FromSeconds(1));

        await Task.Delay(600, TestContext.Current.CancellationToken);

        Assert.True(sut.IsRunning);
        Assert.Empty(frozen);
        Assert.Empty(recovered);
    }

    [Fact]
    public async Task TakeMaxDelay_ReturnsTheLongestWait_AndStartsOver()
    {
        using var sut = Start();

        ui.Hang(TimeSpan.FromMilliseconds(400));
        WaitUntil(() => !recovered.IsEmpty);

        var first = sut.TakeMaxDelay();
        await Task.Delay(200, TestContext.Current.CancellationToken);
        var second = sut.TakeMaxDelay();

        // The longest wait is the ping that waited out the hang: the wait reported when the hang ended, long enough to
        // count as frozen (150 ms). It is shorter than the hang by how far into the hang that ping was posted, up to the
        // ping interval and the watch thread's own lateness, so a 400 ms hang can be measured as less than 350 ms.
        Assert.Equal(recovered.Single(), first);
        Assert.True(first >= TimeSpan.FromMilliseconds(150), first.ToString());
        Assert.True(second < TimeSpan.FromMilliseconds(150), second.ToString());
    }

    [Fact]
    public void TakeMaxDelay_DuringAHang_CountsTheHangSoFar()
    {
        using var sut = Start();

        ui.Hang(TimeSpan.FromMilliseconds(1500));
        WaitUntil(() => !frozen.IsEmpty);

        Assert.True(sut.TakeMaxDelay() >= TimeSpan.FromMilliseconds(150));
    }

    [Fact]
    public void ACallbackThatThrows_DoesNotStopTheWatch()
    {
        using var sut = new UiResponsivenessWatch(
            ui.Dispatcher,
            new UiResponsivenessOptions
            {
                PingInterval = TimeSpan.FromMilliseconds(50),
                FrozenAfter = TimeSpan.FromMilliseconds(150),
                OnFrozen = _ => throw new InvalidOperationException("Test callback failure."),
                OnRecovered = recovered.Enqueue,
            });
        sut.Start();

        ui.Hang(TimeSpan.FromMilliseconds(400));
        WaitUntil(() => recovered.Count == 1);
        ui.Hang(TimeSpan.FromMilliseconds(400));
        WaitUntil(() => recovered.Count == 2);

        Assert.True(sut.IsRunning);
    }

    [Fact]
    public void DispatcherShutdown_EndsTheWatch()
    {
        using var sut = Start();
        Assert.True(sut.IsRunning);

        ui.Dispatcher.InvokeShutdown();

        WaitUntil(() => !sut.IsRunning);
        Assert.Empty(frozen);
    }

    [Fact]
    public void Dispose_WhileTheUiThreadHangs_ReturnsQuickly()
    {
        var sut = Start();
        ui.Hang(TimeSpan.FromSeconds(4));
        WaitUntil(() => !frozen.IsEmpty);

        var stopwatch = Stopwatch.StartNew();
        sut.Dispose();

        Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(2), stopwatch.Elapsed.ToString());
        Assert.False(sut.IsRunning);
        Assert.Throws<ObjectDisposedException>(sut.Start);
    }

    [Fact]
    public void Constructor_NoIntervalOrFrozenTime_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new UiResponsivenessWatch(ui.Dispatcher, new UiResponsivenessOptions { PingInterval = TimeSpan.Zero }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new UiResponsivenessWatch(ui.Dispatcher, new UiResponsivenessOptions { FrozenAfter = TimeSpan.Zero }));
        Assert.Throws<ArgumentNullException>(() => new UiResponsivenessWatch(ui.Dispatcher, null!));
    }

    private UiResponsivenessWatch Start(
        TimeSpan? frozenAfter = null,
        IReadOnlyList<TimeSpan>? stillFrozenAfter = null)
    {
        var watch = new UiResponsivenessWatch(
            ui.Dispatcher,
            new UiResponsivenessOptions
            {
                PingInterval = TimeSpan.FromMilliseconds(50),
                FrozenAfter = frozenAfter ?? TimeSpan.FromMilliseconds(150),
                StillFrozenAfter = stillFrozenAfter ?? [TimeSpan.FromSeconds(30)],
                OnFrozen = frozen.Enqueue,
                OnStillFrozen = stillFrozen.Enqueue,
                OnRecovered = recovered.Enqueue,
            });
        watch.Start();
        return watch;
    }

    private static void WaitUntil(Func<bool> condition)
    {
        var stopwatch = Stopwatch.StartNew();

        while (!condition())
        {
            Assert.True(stopwatch.Elapsed < WaitLimit, "The condition was not met in time.");
            Thread.Sleep(20);
        }
    }

    /// <summary>
    /// A UI thread of its own, so a test can make it hang.
    /// </summary>
    private sealed class UiThread : IDisposable
    {
        private readonly Thread thread;

        public UiThread()
        {
            using var ready = new ManualResetEventSlim();
            Dispatcher? dispatcher = null;

            thread = new Thread(() =>
            {
                dispatcher = Dispatcher.CurrentDispatcher;
                ready.Set();
                Dispatcher.Run();
            })
            {
                IsBackground = true,
                Name = "Test UI thread",
            };
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            ready.Wait();
            Dispatcher = dispatcher!;
        }

        public Dispatcher Dispatcher { get; }

        public void Hang(TimeSpan duration)
            => _ = Dispatcher.BeginInvoke(() => Thread.Sleep(duration));

        public void Dispose()
        {
            if (!Dispatcher.HasShutdownStarted)
            {
                Dispatcher.InvokeShutdown();
            }

            thread.Join(TimeSpan.FromSeconds(5));
        }
    }
}