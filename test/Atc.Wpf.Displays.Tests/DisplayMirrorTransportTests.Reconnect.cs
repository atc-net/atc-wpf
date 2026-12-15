namespace Atc.Wpf.Displays.Tests;

public sealed partial class DisplayMirrorTransportTests
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(2);

    [Fact]
    public async Task RunReconnectingAsync_StreamThatEnds_IsDisposedAndOpenedAgainAfterTheDelay()
    {
        var time = new ManualTimeProvider();
        using var receiver = new DisplayMirrorReceiver(time);
        var target = new CountingTarget(2);
        receiver.Register(1, target);
        var links = RecordLinks(receiver);
        var streams = new StreamFactory();
        using var cts = new CancellationTokenSource();

        var run = receiver.RunReconnectingAsync(streams.OpenAsync, RetryDelay, cts.Token);

        await WaitUntil(() => streams.Count == 1);
        streams[0].Send(DisplayMirrorProtocol.Encode(1, DisplayMirrorMessageType.Data, [1]));
        await WaitUntil(() => target.Count == 1);
        streams[0].Complete();
        await WaitUntil(() => streams[0].IsDisposed && time.ActiveTimerCount > 0);

        // Not opened again before the delay has passed.
        Assert.Equal(1, streams.Count);
        time.Advance(RetryDelay);
        await WaitUntil(() => streams.Count == 2);
        streams[1].Send(DisplayMirrorProtocol.Encode(1, DisplayMirrorMessageType.Data, [2]));
        await target.Done.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);

        await cts.CancelAsync();
        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);

        Assert.True(run.IsCompletedSuccessfully);
        Assert.True(streams[1].IsDisposed);
        Assert.Equal([(true, null), (false, null), (true, null), (false, null)], links.Snapshot());
    }

    [Fact]
    public async Task RunReconnectingAsync_StreamThatCannotBeOpened_IsReportedAndTriedAgain()
    {
        var time = new ManualTimeProvider();
        using var receiver = new DisplayMirrorReceiver(time);
        var links = RecordLinks(receiver);
        var unplugged = new IOException("The port 'COM5' does not exist.");
        var streams = new StreamFactory(unplugged, new UnauthorizedAccessException("Access to the port 'COM5' is denied."));
        using var cts = new CancellationTokenSource();

        var run = receiver.RunReconnectingAsync(streams.OpenAsync, RetryDelay, cts.Token);

        await WaitUntil(() => streams.Attempts == 1 && time.ActiveTimerCount > 0);
        time.Advance(RetryDelay);
        await WaitUntil(() => streams.Attempts == 2 && time.ActiveTimerCount > 0);
        time.Advance(RetryDelay);
        await WaitUntil(() => streams.Count == 1);

        await cts.CancelAsync();
        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);

        var seen = links.Snapshot();
        Assert.Equal(4, seen.Count);
        Assert.Equal((false, unplugged), seen[0]);
        Assert.IsType<UnauthorizedAccessException>(seen[1].Error);
        Assert.Equal((true, null), seen[2]);
        Assert.Equal((false, null), seen[3]);
    }

    [Fact]
    public async Task RunReconnectingAsync_StreamThatFails_IsReportedDisposedAndOpenedAgain()
    {
        var time = new ManualTimeProvider();
        using var receiver = new DisplayMirrorReceiver(time);
        var links = RecordLinks(receiver);
        using var failing = new FaultingChannelStream();
        var streams = new StreamFactory();
        var opened = 0;
        using var cts = new CancellationTokenSource();

        var run = receiver.RunReconnectingAsync(
            token => Interlocked.Increment(ref opened) == 1
                ? Task.FromResult<Stream>(failing)
                : streams.OpenAsync(token),
            RetryDelay,
            cts.Token);

        await WaitUntil(() => links.Snapshot().Count == 1);
        failing.Fault();
        await WaitUntil(() => links.Snapshot().Count == 2 && time.ActiveTimerCount > 0);
        time.Advance(RetryDelay);
        await WaitUntil(() => streams.Count == 1);

        await cts.CancelAsync();
        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);

        var seen = links.Snapshot();
        Assert.Equal((true, null), seen[0]);
        Assert.False(seen[1].Connected);
        Assert.IsType<IOException>(seen[1].Error);
        Assert.Equal((true, null), seen[2]);
    }

    [Fact]
    public async Task RunReconnectingAsync_APacketCutOffByTheLostStream_IsNotJoinedToTheNextStream()
    {
        // A partial-packet timeout longer than the retry delay, so only the new stream's fresh start drops the cut-off packet.
        var time = new ManualTimeProvider();
        using var receiver = new DisplayMirrorReceiver(time)
        {
            PartialPacketTimeout = TimeSpan.FromSeconds(10),
        };
        var target = new CountingTarget(1);
        receiver.Register(1, target);
        var streams = new StreamFactory();
        using var cts = new CancellationTokenSource();

        var run = receiver.RunReconnectingAsync(streams.OpenAsync, RetryDelay, cts.Token);

        // Half of a long packet, then the stream ends.
        var cutOff = DisplayMirrorProtocol.Encode(1, DisplayMirrorMessageType.Data, new byte[200]);
        await WaitUntil(() => streams.Count == 1);
        streams[0].Send(cutOff.AsSpan(0, 100).ToArray());
        streams[0].Complete();
        await WaitUntil(() => streams[0].IsDisposed && time.ActiveTimerCount > 0);
        time.Advance(RetryDelay);

        // The next stream's packet is shorter than the bytes the cut-off packet still waits for.
        await WaitUntil(() => streams.Count == 2);
        streams[1].Send(DisplayMirrorProtocol.Encode(1, DisplayMirrorMessageType.Data, [7]));
        await target.Done.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);

        await cts.CancelAsync();
        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
        Assert.Equal([DisplayMirrorMessageType.Data], target.Types);
    }

    [Fact]
    public async Task RunReconnectingAsync_CancelledWhileWaiting_ReturnsWithoutOpeningAgain()
    {
        var time = new ManualTimeProvider();
        using var receiver = new DisplayMirrorReceiver(time);
        var streams = new StreamFactory(new IOException("Not plugged in."));
        using var cts = new CancellationTokenSource();

        var run = receiver.RunReconnectingAsync(streams.OpenAsync, RetryDelay, cts.Token);
        await WaitUntil(() => streams.Attempts == 1 && time.ActiveTimerCount > 0);

        await cts.CancelAsync();
        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);

        Assert.True(run.IsCompletedSuccessfully);
        Assert.Equal(1, streams.Attempts);
    }

    [Fact]
    public async Task RunReconnectingAsync_DisposedReceiver_StopsAfterTheDelay()
    {
        var time = new ManualTimeProvider();
        var receiver = new DisplayMirrorReceiver(time);
        var streams = new StreamFactory(new IOException("Not plugged in."));

        var run = receiver.RunReconnectingAsync(streams.OpenAsync, RetryDelay, CancellationToken.None);
        await WaitUntil(() => streams.Attempts == 1 && time.ActiveTimerCount > 0);

        receiver.Dispose();
        time.Advance(RetryDelay);
        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);

        Assert.Equal(1, streams.Attempts);
    }

    [Fact]
    public async Task RunReconnectingAsync_AnErrorThatIsNotALinkFailure_Propagates()
    {
        using var receiver = new DisplayMirrorReceiver(new ManualTimeProvider());
        var streams = new StreamFactory(new NotSupportedException("The baud rate is not supported."));

        await Assert.ThrowsAsync<NotSupportedException>(
            () => receiver.RunReconnectingAsync(streams.OpenAsync, RetryDelay, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task RunReconnectingAsync_Arguments_AreChecked()
    {
        using var receiver = new DisplayMirrorReceiver();
        var streams = new StreamFactory();

        await Assert.ThrowsAsync<ArgumentNullException>(
            () => receiver.RunReconnectingAsync(null!, RetryDelay, TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => receiver.RunReconnectingAsync(streams.OpenAsync, TimeSpan.Zero, TestContext.Current.CancellationToken));
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => receiver.RunReconnectingAsync(_ => Task.FromResult<Stream>(null!), RetryDelay, TestContext.Current.CancellationToken));
        Assert.Equal(0, streams.Attempts);
    }

    private static LinkRecorder RecordLinks(DisplayMirrorReceiver receiver)
    {
        var recorder = new LinkRecorder();
        receiver.LinkChanged += (_, e) => recorder.Add(e.IsConnected, e.Error);
        return recorder;
    }

    private sealed class LinkRecorder
    {
        private readonly List<(bool Connected, Exception? Error)> seen = [];

        public void Add(
            bool connected,
            Exception? error)
        {
            lock (seen)
            {
                seen.Add((connected, error));
            }
        }

        public List<(bool Connected, Exception? Error)> Snapshot()
        {
            lock (seen)
            {
                return [.. seen];
            }
        }
    }

    /// <summary>
    /// Opens a new <see cref="ChannelStream"/> each time, after throwing the given failures one per attempt.
    /// </summary>
    private sealed class StreamFactory(params Exception[] failures)
    {
        private readonly List<ChannelStream> opened = [];
        private int attempts;

        public int Attempts => Volatile.Read(ref attempts);

        public int Count
        {
            get
            {
                lock (opened)
                {
                    return opened.Count;
                }
            }
        }

        public ChannelStream this[int index]
        {
            get
            {
                lock (opened)
                {
                    return opened[index];
                }
            }
        }

        public Task<Stream> OpenAsync(CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var attempt = Interlocked.Increment(ref attempts);
            if (attempt <= failures.Length)
            {
                throw failures[attempt - 1];
            }

            var stream = new ChannelStream();

            lock (opened)
            {
                opened.Add(stream);
            }

            return Task.FromResult<Stream>(stream);
        }
    }
}