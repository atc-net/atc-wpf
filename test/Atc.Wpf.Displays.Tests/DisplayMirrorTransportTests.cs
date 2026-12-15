namespace Atc.Wpf.Displays.Tests;

public sealed partial class DisplayMirrorTransportTests
{
    private static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(5);

    [Fact]
    public async Task RunAsync_TcpLoopback_AppliesPackets()
    {
        using var receiver = new DisplayMirrorReceiver();
        var target = new CountingTarget(2);
        receiver.Register(4, target);

        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        try
        {
            var port = ((IPEndPoint)listener.LocalEndpoint).Port;
            using var client = new TcpClient();
            await client.ConnectAsync(IPAddress.Loopback, port, TestContext.Current.CancellationToken).AsTask().WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
            using var accepted = await listener.AcceptTcpClientAsync(TestContext.Current.CancellationToken).AsTask().WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);

            var run = receiver.RunAsync(accepted.GetStream(), CancellationToken.None);

            byte[] stream =
            [
                .. DisplayMirrorProtocol.Encode(4, DisplayMirrorMessageType.Data, [1, 2, 3]),
                .. DisplayMirrorProtocol.Encode(4, DisplayMirrorMessageType.Commands, [0xAE]),
            ];
            var clientStream = client.GetStream();
            await clientStream.WriteAsync(stream.AsMemory(0, 7), TestContext.Current.CancellationToken);
            await clientStream.FlushAsync(TestContext.Current.CancellationToken);
            await clientStream.WriteAsync(stream.AsMemory(7), TestContext.Current.CancellationToken);
            await clientStream.FlushAsync(TestContext.Current.CancellationToken);

            await target.Done.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
            Assert.Equal(2, target.Types.Count);

            client.Close();
            await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
            Assert.Equal(2, receiver.GetStatistics(4).Packets);
        }
        finally
        {
            listener.Stop();
        }
    }

    [Fact]
    public async Task RunAsync_StalledPartialPacket_IsDroppedAfterTheTimeout()
    {
        var time = new ManualTimeProvider();
        using var receiver = new DisplayMirrorReceiver(time)
        {
            PartialPacketTimeout = TimeSpan.FromSeconds(1),
        };
        var target = new CountingTarget(1);
        receiver.Register(1, target);
        var rejected = new TaskCompletionSource<DisplayMirrorRejectReason>(TaskCreationOptions.RunContinuationsAsynchronously);
        receiver.PacketRejected += (_, e) => rejected.TrySetResult(e.Reason);

        using var channel = new ChannelStream();
        var run = receiver.RunAsync(channel, CancellationToken.None);

        var packet = DisplayMirrorProtocol.Encode(1, DisplayMirrorMessageType.Data, [5, 6, 7, 8]);
        channel.Send(packet.AsSpan(0, packet.Length / 2).ToArray());
        await WaitUntil(() => time.ActiveTimerCount > 0);

        time.Advance(TimeSpan.FromSeconds(2));

        Assert.Equal(DisplayMirrorRejectReason.Truncated, await rejected.Task.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken));
        Assert.Empty(target.Types);

        channel.Send(packet);
        await target.Done.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
        Assert.Equal([DisplayMirrorMessageType.Data], target.Types);

        channel.Complete();
        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task RunAsync_Cancellation_ReturnsPromptly()
    {
        using var receiver = new DisplayMirrorReceiver();
        using var cts = new CancellationTokenSource();
        using var channel = new ChannelStream();

        var run = receiver.RunAsync(channel, cts.Token);
        await Task.Delay(20, TestContext.Current.CancellationToken);
        Assert.False(run.IsCompleted);

        await cts.CancelAsync();

        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
        Assert.True(run.IsCompletedSuccessfully);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RunAsync_CancellationWithAStreamThatIgnoresTheToken_ReturnsPromptlyAndObservesTheLateRead(
        bool partialHeld)
    {
        var unobserved = new List<Exception>();
        void OnUnobserved(
            object? sender,
            UnobservedTaskExceptionEventArgs e)
        {
            lock (unobserved)
            {
                unobserved.Add(e.Exception);
            }
        }

        TaskScheduler.UnobservedTaskException += OnUnobserved;

        try
        {
            using var receiver = new DisplayMirrorReceiver();
            using var cts = new CancellationTokenSource();
            using var channel = new FaultingChannelStream();

            var run = receiver.RunAsync(channel, cts.Token);

            if (partialHeld)
            {
                var packet = DisplayMirrorProtocol.Encode(1, DisplayMirrorMessageType.Data, [1, 2, 3, 4]);
                channel.Send(packet.AsSpan(0, packet.Length / 2).ToArray());
                await Task.Delay(50, TestContext.Current.CancellationToken);
            }

            await cts.CancelAsync();
            await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
            Assert.True(run.IsCompletedSuccessfully);

            // The abandoned read faults after RunAsync has returned.
            channel.Fault();
            await Task.Delay(50, TestContext.Current.CancellationToken);

            for (var i = 0; i < 3; i++)
            {
#pragma warning disable S1215 // The unobserved-exception check needs finalizers to run.
                GC.Collect();
#pragma warning restore S1215
                GC.WaitForPendingFinalizers();
            }

            lock (unobserved)
            {
                Assert.Empty(unobserved);
            }
        }
        finally
        {
            TaskScheduler.UnobservedTaskException -= OnUnobserved;
        }
    }

    [Fact]
    public async Task RunAsync_StreamThatEnds_Returns()
    {
        using var receiver = new DisplayMirrorReceiver();
        var target = new CountingTarget(1);
        receiver.Register(1, target);
        using var stream = new MemoryStream(DisplayMirrorProtocol.Encode(1, DisplayMirrorMessageType.Reset, []));

        await receiver.RunAsync(stream, CancellationToken.None).WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);

        Assert.Equal([DisplayMirrorMessageType.Reset], target.Types);
        Assert.True(stream.CanRead);
    }

    [Fact]
    public async Task RunUdpAsync_LoopbackDatagrams_AppliesEachPacket()
    {
        using var receiver = new DisplayMirrorReceiver();
        var target = new CountingTarget(2);
        receiver.Register(2, target);
        using var server = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        var endpoint = (IPEndPoint)server.Client.LocalEndPoint!;
        using var cts = new CancellationTokenSource();

        var run = receiver.RunUdpAsync(server, cts.Token);

        using var sender = new UdpClient();
        var first = DisplayMirrorProtocol.Encode(2, DisplayMirrorMessageType.Data, [1]);
        var second = DisplayMirrorProtocol.Encode(2, DisplayMirrorMessageType.Commands, [2, 3]);
        await sender.SendAsync(first, endpoint, TestContext.Current.CancellationToken);
        await sender.SendAsync(second, endpoint, TestContext.Current.CancellationToken);

        await target.Done.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
        Assert.Equal([DisplayMirrorMessageType.Data, DisplayMirrorMessageType.Commands], target.Types);

        await cts.CancelAsync();
        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);

        // The caller's client is still usable: the receiver did not dispose it.
        Assert.NotNull(server.Client);
        _ = server.Client.LocalEndPoint;
    }

    [Fact]
    public async Task RunUdpAsync_DatagramWithTwoPackets_IsMalformed()
    {
        using var receiver = new DisplayMirrorReceiver();
        var target = new CountingTarget(1);
        receiver.Register(2, target);
        var rejected = new TaskCompletionSource<DisplayMirrorRejectReason>(TaskCreationOptions.RunContinuationsAsynchronously);
        receiver.PacketRejected += (_, e) => rejected.TrySetResult(e.Reason);
        using var server = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        var endpoint = (IPEndPoint)server.Client.LocalEndPoint!;
        using var cts = new CancellationTokenSource();

        var run = receiver.RunUdpAsync(server, cts.Token);

        using var sender = new UdpClient();
        byte[] two =
        [
            .. DisplayMirrorProtocol.Encode(2, DisplayMirrorMessageType.Data, [1]),
            .. DisplayMirrorProtocol.Encode(2, DisplayMirrorMessageType.Data, [2]),
        ];
        await sender.SendAsync(two, endpoint, TestContext.Current.CancellationToken);

        Assert.Equal(DisplayMirrorRejectReason.Malformed, await rejected.Task.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken));
        Assert.Empty(target.Types);

        await cts.CancelAsync();
        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task RunUdpAsync_ClientDisposedByTheCaller_ReturnsNormally()
    {
        using var receiver = new DisplayMirrorReceiver();
        var server = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));

        var run = receiver.RunUdpAsync(server, CancellationToken.None);
        await Task.Delay(50, TestContext.Current.CancellationToken);
        server.Dispose();

        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
        Assert.True(run.IsCompletedSuccessfully);
    }

    [Fact]
    public async Task RunUdpAsync_Port_BindsAndAppliesPackets()
    {
        using var receiver = new DisplayMirrorReceiver();
        var target = new CountingTarget(1);
        receiver.Register(2, target);

        int port;

        using (var probe = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)))
        {
            port = ((IPEndPoint)probe.Client.LocalEndPoint!).Port;
        }

        using var cts = new CancellationTokenSource();
        var run = receiver.RunUdpAsync(port, cts.Token);

        using var sender = new UdpClient();
        var packet = DisplayMirrorProtocol.Encode(2, DisplayMirrorMessageType.Reset, []);
        var endpoint = new IPEndPoint(IPAddress.Loopback, port);
        var deadline = DateTime.UtcNow + WaitTimeout;
        while (!target.Done.IsCompleted && DateTime.UtcNow < deadline)
        {
            await sender.SendAsync(packet, endpoint, TestContext.Current.CancellationToken);
            await Task.Delay(20, TestContext.Current.CancellationToken);
        }

        try
        {
            await target.Done.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
        }
        catch (TimeoutException) when (run.IsFaulted)
        {
            await run;
        }

        await cts.CancelAsync();
        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
        Assert.Equal([DisplayMirrorMessageType.Reset], target.Types);
    }

    [Fact]
    public async Task RunUdpAsync_Port_TakesIPv6AndIPv4Datagrams()
    {
        // A Python sender resolves "localhost" with getaddrinfo, which may give ::1.
        Assert.SkipUnless(Socket.OSSupportsIPv6, "IPv6 is not available.");
        using var receiver = new DisplayMirrorReceiver();
        var target = new CountingTarget(2);
        receiver.Register(2, target);

        int port;

        using (var probe = new UdpClient(AddressFamily.InterNetworkV6))
        {
            probe.Client.DualMode = true;
            probe.Client.Bind(new IPEndPoint(IPAddress.IPv6Any, 0));
            port = ((IPEndPoint)probe.Client.LocalEndPoint!).Port;
        }

        using var cts = new CancellationTokenSource();
        var run = receiver.RunUdpAsync(port, cts.Token);

        using var sender6 = new UdpClient(AddressFamily.InterNetworkV6);
        using var sender4 = new UdpClient(AddressFamily.InterNetwork);
        await SendUntilAsync(
            sender6,
            new IPEndPoint(IPAddress.IPv6Loopback, port),
            DisplayMirrorProtocol.Encode(2, DisplayMirrorMessageType.Reset, []),
            () => target.Types.Count >= 1,
            run);
        await SendUntilAsync(
            sender4,
            new IPEndPoint(IPAddress.Loopback, port),
            DisplayMirrorProtocol.Encode(2, DisplayMirrorMessageType.Data, [1]),
            () => target.Types.Count >= 2,
            run);

        await cts.CancelAsync();
        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
        Assert.Equal(DisplayMirrorMessageType.Reset, target.Types[0]);
        Assert.Contains(DisplayMirrorMessageType.Data, target.Types);
    }

    [Fact]
    public async Task RunTcpListenerAsync_TakesOneDeviceAfterAnother_AndDropsAPacketCutOffByADisconnect()
    {
        using var receiver = new DisplayMirrorReceiver();
        var target = new CountingTarget(2);
        receiver.Register(3, target);
        var rejected = 0;
        receiver.PacketRejected += (_, _) => Interlocked.Increment(ref rejected);
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        try
        {
            var endpoint = (IPEndPoint)listener.LocalEndpoint;
            using var cts = new CancellationTokenSource();
            var run = receiver.RunTcpListenerAsync(listener, cts.Token);

            using (var first = new TcpClient())
            {
                await first.ConnectAsync(endpoint, TestContext.Current.CancellationToken);
                await first.GetStream().WriteAsync(DisplayMirrorProtocol.Encode(3, DisplayMirrorMessageType.Reset, []), TestContext.Current.CancellationToken);
                await WaitUntil(() => target.Count >= 1);

                // The first device goes away in the middle of a packet.
                var cut = DisplayMirrorProtocol.Encode(3, DisplayMirrorMessageType.Data, [1, 2, 3, 4, 5, 6]);
                await first.GetStream().WriteAsync(cut.AsMemory(0, cut.Length / 2), TestContext.Current.CancellationToken);
                await Task.Delay(50, TestContext.Current.CancellationToken);
            }

            using (var second = new TcpClient())
            {
                await second.ConnectAsync(endpoint, TestContext.Current.CancellationToken);
                await second.GetStream().WriteAsync(DisplayMirrorProtocol.Encode(3, DisplayMirrorMessageType.Data, [9]), TestContext.Current.CancellationToken);
                await target.Done.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
            }

            await cts.CancelAsync();
            await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);

            Assert.Equal([DisplayMirrorMessageType.Reset, DisplayMirrorMessageType.Data], target.Types);
            Assert.Equal(0, Volatile.Read(ref rejected));
        }
        finally
        {
            listener.Stop();
            listener.Dispose();
        }
    }

    /// <summary>
    /// A device that resets its connection while it waits in the backlog (an ESP32 that restarts) must not end the
    /// listener: the next device is still taken.
    /// </summary>
    [Fact]
    public async Task RunTcpListenerAsync_ADeviceThatResetsWhileWaiting_DoesNotEndTheListener()
    {
        using var receiver = new DisplayMirrorReceiver();
        var target = new CountingTarget(2);
        receiver.Register(3, target);
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        try
        {
            var endpoint = (IPEndPoint)listener.LocalEndpoint;
            using var cts = new CancellationTokenSource();
            var run = receiver.RunTcpListenerAsync(listener, cts.Token);

            using (var first = new TcpClient())
            {
                await first.ConnectAsync(endpoint, TestContext.Current.CancellationToken);
                await first.GetStream().WriteAsync(DisplayMirrorProtocol.Encode(3, DisplayMirrorMessageType.Reset, []), TestContext.Current.CancellationToken);
                await WaitUntil(() => target.Count >= 1);

                // While the first device is connected, a second one connects, waits in the backlog and resets.
                using var waiting = new TcpClient();
                await waiting.ConnectAsync(endpoint, TestContext.Current.CancellationToken);
                waiting.LingerState = new LingerOption(enable: true, seconds: 0);
                waiting.Close();
                await Task.Delay(50, TestContext.Current.CancellationToken);
            }

            await Task.Delay(100, TestContext.Current.CancellationToken);
            Assert.False(run.IsCompleted, "The listener ended after a device reset while it waited.");

            using (var third = new TcpClient())
            {
                await third.ConnectAsync(endpoint, TestContext.Current.CancellationToken);
                await third.GetStream().WriteAsync(DisplayMirrorProtocol.Encode(3, DisplayMirrorMessageType.Data, [9]), TestContext.Current.CancellationToken);
                await target.Done.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
            }

            await cts.CancelAsync();
            await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);

            Assert.Equal([DisplayMirrorMessageType.Reset, DisplayMirrorMessageType.Data], target.Types);
        }
        finally
        {
            listener.Stop();
            listener.Dispose();
        }
    }

    [Fact]
    public async Task RunTcpListenerAsync_Port_TakesIPv6AndIPv4Connections_AndStopsWhenCancelled()
    {
        Assert.SkipUnless(Socket.OSSupportsIPv6, "IPv6 is not available.");
        using var receiver = new DisplayMirrorReceiver();
        var target = new CountingTarget(2);
        receiver.Register(5, target);
        int port;

        using (var probe = new TcpListener(IPAddress.IPv6Any, 0))
        {
            probe.Server.DualMode = true;
            probe.Start();
            port = ((IPEndPoint)probe.LocalEndpoint).Port;
            probe.Stop();
        }

        using var cts = new CancellationTokenSource();
        var run = receiver.RunTcpListenerAsync(port, cts.Token);

        foreach (var address in new[] { IPAddress.IPv6Loopback, IPAddress.Loopback })
        {
            var before = target.Count;
            using var device = await ConnectUntilAsync(new IPEndPoint(address, port), run);
            await device.GetStream().WriteAsync(DisplayMirrorProtocol.Encode(5, DisplayMirrorMessageType.Reset, []), TestContext.Current.CancellationToken);
            await WaitUntil(() => target.Count > before);
        }

        await cts.CancelAsync();
        await run.WaitAsync(WaitTimeout, TestContext.Current.CancellationToken);
        Assert.True(run.IsCompletedSuccessfully);
    }

    private static async Task<TcpClient> ConnectUntilAsync(
        IPEndPoint endpoint,
        Task run)
    {
        var deadline = DateTime.UtcNow + WaitTimeout;

        while (true)
        {
            var device = new TcpClient(endpoint.AddressFamily);

            try
            {
                await device.ConnectAsync(endpoint, TestContext.Current.CancellationToken);
                return device;
            }
            catch (SocketException) when (!run.IsCompleted && DateTime.UtcNow < deadline)
            {
                // The listener has not started yet.
                device.Dispose();
                await Task.Delay(20, TestContext.Current.CancellationToken);
            }
            catch
            {
                device.Dispose();
                throw;
            }
        }
    }

    private static async Task SendUntilAsync(
        UdpClient sender,
        IPEndPoint endpoint,
        byte[] packet,
        Func<bool> received,
        Task run)
    {
        var deadline = DateTime.UtcNow + WaitTimeout;
        while (!received() && !run.IsCompleted && DateTime.UtcNow < deadline)
        {
            await sender.SendAsync(packet, endpoint, TestContext.Current.CancellationToken);
            await Task.Delay(20, TestContext.Current.CancellationToken);
        }

        if (run.IsFaulted)
        {
            await run;
        }

        Assert.True(received(), $"Nothing arrived from {endpoint}.");
    }

    private static async Task WaitUntil(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow + WaitTimeout;

        while (!condition())
        {
            Assert.True(DateTime.UtcNow < deadline, "The condition was not met in time.");
            await Task.Delay(5, TestContext.Current.CancellationToken);
        }
    }

    private sealed class CountingTarget(int expected) : IDisplayMirrorTarget
    {
        private readonly TaskCompletionSource done = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public List<DisplayMirrorMessageType> Types { get; } = [];

        public Task Done => done.Task;

        public int Count
        {
            get
            {
                lock (Types)
                {
                    return Types.Count;
                }
            }
        }

        public DisplayMirrorRejectReason Apply(DisplayMirrorPacket packet)
        {
            lock (Types)
            {
                Types.Add(packet.Type);

                if (Types.Count >= expected)
                {
                    done.TrySetResult();
                }
            }

            return DisplayMirrorRejectReason.None;
        }
    }

    /// <summary>
    /// A stream that ignores cancellation tokens and fails its pending read when <see cref="Fault"/> is called.
    /// </summary>
    private sealed class FaultingChannelStream : Stream
    {
        private readonly TaskCompletionSource<int> pending = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly ChannelStream inner = new(honourToken: false);

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public void Send(byte[] bytes)
            => inner.Send(bytes);

        public void Fault()
        {
            pending.TrySetException(new IOException("The stream failed after the receiver stopped reading."));
            inner.Complete();
        }

        public override async ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default)
        {
            var first = await inner.ReadAsync(buffer, CancellationToken.None);
            if (first > 0)
            {
                return first;
            }

            return await pending.Task;
        }

        public override int Read(
            byte[] buffer,
            int offset,
            int count)
            => throw new NotSupportedException();

        public override void Flush()
        {
        }

        public override long Seek(
            long offset,
            SeekOrigin origin)
            => throw new NotSupportedException();

        public override void SetLength(long value)
            => throw new NotSupportedException();

        public override void Write(
            byte[] buffer,
            int offset,
            int count)
            => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                inner.Dispose();
            }

            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// A read-only stream fed by the test: bytes written arrive as the next read, <see cref="Complete"/> is the end of the stream.
    /// </summary>
    private sealed class ChannelStream(bool honourToken = true) : Stream
    {
        private readonly Channel<byte[]> channel = Channel.CreateUnbounded<byte[]>();
        private byte[] current = [];
        private int offset;
        private volatile bool isDisposed;

        public bool IsDisposed => isDisposed;

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public void Send(byte[] bytes)
            => channel.Writer.TryWrite(bytes);

        public void Complete()
            => channel.Writer.TryComplete();

        public override async ValueTask<int> ReadAsync(
            Memory<byte> buffer,
            CancellationToken cancellationToken = default)
        {
            if (!honourToken)
            {
                cancellationToken = CancellationToken.None;
            }

            if (offset >= current.Length)
            {
                if (!await channel.Reader.WaitToReadAsync(cancellationToken))
                {
                    return 0;
                }

                current = await channel.Reader.ReadAsync(cancellationToken);
                offset = 0;
            }

            var take = System.Math.Min(buffer.Length, current.Length - offset);
            current.AsMemory(offset, take).CopyTo(buffer);
            offset += take;
            return take;
        }

        public override int Read(
            byte[] buffer,
            int offset,
            int count)
            => throw new NotSupportedException();

        public override void Flush()
        {
        }

        public override long Seek(
            long offset,
            SeekOrigin origin)
            => throw new NotSupportedException();

        public override void SetLength(long value)
            => throw new NotSupportedException();

        public override void Write(
            byte[] buffer,
            int offset,
            int count)
            => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            isDisposed = true;
            Complete();
            base.Dispose(disposing);
        }
    }
}