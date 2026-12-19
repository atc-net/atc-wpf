namespace Atc.Wpf.Network.Vnc;

/// <summary>
/// Manages a VNC client connection: connecting and authenticating, rendering framebuffer
/// updates into a <see cref="WriteableBitmap"/>, and forwarding pointer and key input.
/// </summary>
public sealed class VncConnectionService : IDisposable
{
    private readonly Func<string, int, IVncClient> clientFactory;
    private readonly Dispatcher dispatcher;
    private readonly ConcurrentQueue<PendingUpdate> pendingUpdates = new();
    private readonly System.Threading.Lock sendGate = new();
    private int renderScheduled;
    private IVncClient? vnc;
    private WriteableBitmap? framebuffer;
    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Owned and disposed by the running ConnectAsync; Dispose only cancels it.")]
    private CancellationTokenSource? connectCancellation;
    private Task lastSend = Task.CompletedTask;

    /// <summary>
    /// Initializes a new instance of the <see cref="VncConnectionService"/> class.
    /// </summary>
    public VncConnectionService()
        : this((hostname, port) => new VncClient(hostname, port, new VncClientConfig()))
    {
    }

    internal VncConnectionService(Func<string, int, IVncClient> clientFactory)
    {
        this.clientFactory = clientFactory;
        dispatcher = Application.Current?.Dispatcher ?? Dispatcher.CurrentDispatcher;
    }

    /// <summary>
    /// Gets a value indicating whether a VNC session is currently connected.
    /// </summary>
    public bool IsConnected { get; private set; }

    /// <summary>
    /// Gets the width, in pixels, of the remote framebuffer, or 0 when not connected.
    /// </summary>
    public int FramebufferWidth => framebuffer?.PixelWidth ?? 0;

    /// <summary>
    /// Gets the height, in pixels, of the remote framebuffer, or 0 when not connected.
    /// </summary>
    public int FramebufferHeight => framebuffer?.PixelHeight ?? 0;

    /// <summary>
    /// Gets the bitmap holding the current remote screen image, or <see langword="null"/> when not connected.
    /// </summary>
    public WriteableBitmap? CurrentFrame => framebuffer;

    /// <summary>
    /// Occurs when the connection has been established and screen updates have started.
    /// </summary>
    public event EventHandler? Connected;

    /// <summary>
    /// Occurs when the connection is closed or lost.
    /// </summary>
    public event EventHandler? Disconnected;

    /// <summary>
    /// Occurs when the server sends its clipboard text.
    /// </summary>
    public event EventHandler<VncClipboardEventArgs>? ClipboardTextReceived;

    /// <summary>
    /// Occurs when connecting or authenticating fails.
    /// </summary>
    public event EventHandler<VncConnectionFailedEventArgs>? ConnectionFailed;

    /// <summary>
    /// Occurs when <see cref="CurrentFrame"/> has been updated.
    /// </summary>
    /// <remarks>
    /// Raised on the UI thread once per batch: the rectangles that arrive before the UI thread gets to
    /// render them are drawn together, and the event is raised once if any of them changed pixels.
    /// </remarks>
    public event EventHandler? FramebufferUpdated;

    /// <summary>
    /// Connects to and authenticates with a VNC server, then starts receiving screen updates.
    /// Failures are reported through <see cref="ConnectionFailed"/> rather than thrown.
    /// </summary>
    /// <remarks>
    /// <see cref="DisconnectAsync"/>, another <see cref="ConnectAsync"/> or <see cref="Dispose"/> stops an attempt
    /// that is still under way; the attempt then ends without <see cref="ConnectionFailed"/>.
    /// </remarks>
    /// <param name="hostname">The host name or IP address of the VNC server.</param>
    /// <param name="port">The TCP port of the VNC server.</param>
    /// <param name="password">The optional password used for authentication.</param>
    /// <returns>A task that completes when the connection attempt has finished.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "VNC connection errors should be reported, not thrown.")]
    public async Task ConnectAsync(
        string hostname,
        int port,
        string? password)
    {
        CancelConnect();
        Cleanup();
        IsConnected = false;

        using var attempt = new CancellationTokenSource();
        connectCancellation = attempt;
        var cancellationToken = attempt.Token;

        try
        {
            var client = clientFactory(hostname, port);
            vnc = client;
            client.ConnectionLost += OnConnectionLost;
            client.FramebufferUpdated += OnVncFramebufferUpdated;
            client.ServerCutText += OnServerCutText;

            var failure = await ConnectAndAuthenticateAsync(client, password, cancellationToken).ConfigureAwait(false);
            if (failure is not null)
            {
                Cleanup();
                ConnectionFailed?.Invoke(this, new VncConnectionFailedEventArgs(failure));
                return;
            }

            await client.Initialize(cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();

            await CreateFramebufferAsync(client.Framebuffer!).ConfigureAwait(false);

            await client.StartUpdates(cancellationToken).ConfigureAwait(false);
            cancellationToken.ThrowIfCancellationRequested();

            IsConnected = true;
            Connected?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception) when (cancellationToken.IsCancellationRequested)
        {
            // Stopped by DisconnectAsync, a new attempt or Dispose, which release the client themselves:
            // whatever the client threw on the way out is not a failure to report.
        }
        catch (Exception ex)
        {
            Cleanup();
            var msg = ex.InnerException?.Message ?? ex.Message;
            ConnectionFailed?.Invoke(
                this,
                new VncConnectionFailedEventArgs(
                    string.Format(CultureInfo.CurrentCulture, Resources.Resources.VncConnectionFailedFormat1, msg)));
        }
        finally
        {
            _ = Interlocked.CompareExchange(ref connectCancellation, null, attempt);
        }
    }

    /// <summary>
    /// Returns the failure to report, or null when the client is connected and authenticated.
    /// </summary>
    private static async Task<string?> ConnectAndAuthenticateAsync(
        IVncClient client,
        string? password,
        CancellationToken cancellationToken)
    {
        var connected = await client.Connect(cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();

        if (!connected)
        {
            return Resources.Resources.VncConnectionFailed;
        }

        var authenticated = await client.Authenticate(password ?? string.Empty, cancellationToken).ConfigureAwait(false);
        cancellationToken.ThrowIfCancellationRequested();

        return authenticated
            ? null
            : Resources.Resources.VncAuthenticationFailed;
    }

    private Task CreateFramebufferAsync(VncFramebuffer source)
        => dispatcher.InvokeAsync(() =>
        {
            framebuffer = new WriteableBitmap(
                source.Width,
                source.Height,
                96,
                96,
                System.Windows.Media.PixelFormats.Bgra32,
                palette: null);
        }).Task;

    /// <summary>
    /// Disconnects from the VNC server, or stops a connect attempt that is still under way, and raises
    /// <see cref="Disconnected"/>.
    /// </summary>
    /// <returns>A task that completes when the connection has been closed.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failed disconnect still has to release the client and report Disconnected.")]
    public async Task DisconnectAsync()
    {
        CancelConnect();

        var client = vnc;
        if (client is not null)
        {
            try
            {
                await client.Disconnect().ConfigureAwait(false);
            }
            catch (Exception)
            {
                // The transport is already gone; releasing the client below is what matters.
            }
        }

        Cleanup();
        IsConnected = false;
        Disconnected?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Sends a pointer (mouse) event to the VNC server; does nothing when not connected.
    /// A failed send is reported as a lost connection.
    /// </summary>
    /// <remarks>
    /// Pointer, key and clipboard sends go out one at a time in the order they were asked for: a send waits for
    /// the ones before it.
    /// </remarks>
    /// <param name="buttonMask">The pressed-buttons bit mask (1 = left, 2 = middle, 4 = right).</param>
    /// <param name="x">The horizontal framebuffer coordinate.</param>
    /// <param name="y">The vertical framebuffer coordinate.</param>
    /// <returns>A task that completes when the event has been sent.</returns>
    public Task SendPointerEventAsync(
        byte buttonMask,
        int x,
        int y)
        => EnqueueSend(client => client.SendPointerEvent(buttonMask, x, y, CancellationToken.None));

    /// <summary>
    /// Sends a key press or release event to the VNC server; does nothing when not connected.
    /// A failed send is reported as a lost connection.
    /// </summary>
    /// <remarks>
    /// Sent after the pointer, key and clipboard sends asked for before it, one at a time.
    /// </remarks>
    /// <param name="keySym">The X11 keysym of the key.</param>
    /// <param name="pressed"><see langword="true"/> for a key press; <see langword="false"/> for a key release.</param>
    /// <returns>A task that completes when the event has been sent.</returns>
    public Task SendKeyEventAsync(
        uint keySym,
        bool pressed)
        => EnqueueSend(client => client.SendKeyEvent(keySym, pressed, CancellationToken.None));

    /// <summary>
    /// Sends clipboard text to the server; does nothing when not connected.
    /// </summary>
    /// <remarks>
    /// Sent after the pointer, key and clipboard sends asked for before it, one at a time.
    /// </remarks>
    /// <param name="text">The text.</param>
    /// <returns>A task that completes when the text has been sent.</returns>
    public Task SendClipboardTextAsync(string text)
        => EnqueueSend(client => client.SendClientCutText(text, CancellationToken.None));

    /// <inheritdoc />
    public void Dispose()
    {
        CancelConnect();
        Cleanup();
    }

    /// <summary>
    /// The view sends input from separate fire-and-forget handlers; chaining the sends keeps them
    /// in the order they were asked for and never writes two at once to the connection.
    /// </summary>
    private Task EnqueueSend(Func<IVncClient, Task> send)
    {
        var client = vnc;
        if (client is null || !IsConnected)
        {
            return Task.CompletedTask;
        }

        lock (sendGate)
        {
            lastSend = SendAfterAsync(lastSend, client, send);
            return lastSend;
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A failed send is reported as a lost connection.")]
    private async Task SendAfterAsync(
        Task previous,
        IVncClient client,
        Func<IVncClient, Task> send)
    {
        // Never faults: every send catches its own failure. Always go on on the thread pool: the client writes to the
        // socket synchronously, and a server that stops reading holds that write until the client's send timeout,
        // which must not happen on the UI thread the input came from.
        await previous.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);

        // Disconnected, or connected to another server, while it waited.
        if (!ReferenceEquals(vnc, client) || !IsConnected)
        {
            return;
        }

        try
        {
            await send(client).ConfigureAwait(false);
        }
        catch (Exception)
        {
            // Input is sent from fire-and-forget UI handlers; a dropped socket must surface as a
            // disconnect, not as an exception that reaches the dispatcher unhandled.
            OnConnectionLost();
        }
    }

    private void CancelConnect()
    {
        var attempt = Interlocked.Exchange(ref connectCancellation, null);

        try
        {
            attempt?.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // The attempt ended at this moment.
        }
    }

    private void OnVncFramebufferUpdated(
        object? sender,
        VncFramebufferUpdateEventArgs e)
    {
        // Updates arrive on the client's receive thread; capture the bitmap now so a Cleanup()
        // or reconnect racing with the queued render can neither null it nor swap in a
        // bitmap of another size underneath it.
        var target = framebuffer;
        if (target is null)
        {
            return;
        }

        pendingUpdates.Enqueue(new PendingUpdate(target, e.Framebuffer, e.Rectangle));

        // One dispatcher callback renders every rectangle queued until it runs.
        if (Interlocked.Exchange(ref renderScheduled, 1) == 0)
        {
            _ = dispatcher.BeginInvoke(RenderPendingUpdates);
        }
    }

    private void RenderPendingUpdates()
    {
        // Reset before draining: an update queued after this point schedules a new callback.
        Interlocked.Exchange(ref renderScheduled, 0);

        var target = framebuffer;
        var locked = false;
        var rendered = false;

        try
        {
            while (pendingUpdates.TryDequeue(out var update))
            {
                if (target is null ||
                    !ReferenceEquals(update.Target, target))
                {
                    // Disconnected or reconnected since the update was queued.
                    continue;
                }

                if (!locked)
                {
                    target.Lock();
                    locked = true;
                }

                rendered |= RenderUpdate(target, update.Source, update.Rectangle);
            }
        }
        finally
        {
            if (locked)
            {
                target!.Unlock();
            }
        }

        if (rendered)
        {
            FramebufferUpdated?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Copies <paramref name="rect"/> of <paramref name="source"/> into the locked <paramref name="target"/>,
    /// clipped to both the source and the target, and marks the copied region dirty.
    /// </summary>
    /// <returns><see langword="true"/> when pixels were copied; otherwise <see langword="false"/>.</returns>
    private static bool RenderUpdate(
        WriteableBitmap target,
        VncFramebuffer source,
        VncRectangle rect)
    {
        const int bytesPerPixel = 4;

        var left = System.Math.Max(rect.X, 0);
        var top = System.Math.Max(rect.Y, 0);
        var right = System.Math.Min(rect.X + rect.Width, System.Math.Min(source.Width, target.PixelWidth));
        var bottom = System.Math.Min(rect.Y + rect.Height, System.Math.Min(source.Height, target.PixelHeight));
        if (right <= left || bottom <= top)
        {
            return false;
        }

        var width = right - left;
        var sourceData = source.PixelData;

        try
        {
            var stride = target.BackBufferStride;

            for (var y = top; y < bottom; y++)
            {
                var destOffset = (y * stride) + (left * bytesPerPixel);
                var srcOffset = (y * source.Width) + left;
                Marshal.Copy(sourceData, srcOffset, target.BackBuffer + destOffset, width);
            }

            target.AddDirtyRect(new Int32Rect(left, top, width, bottom - top));
            return true;
        }
        catch (ArgumentException)
        {
            // The source pixel buffer is shorter than its stated size; drop this update
            // rather than fault the dispatcher - the next update repaints the region.
            return false;
        }
    }

    private void OnServerCutText(string text)
        => ClipboardTextReceived?.Invoke(this, new VncClipboardEventArgs(text));

    private void OnConnectionLost()
    {
        // Both a failed send and the client's own ConnectionLost event end up here; report the loss once.
        if (!IsConnected)
        {
            return;
        }

        IsConnected = false;
        Disconnected?.Invoke(this, EventArgs.Empty);
    }

    private void Cleanup()
    {
        if (vnc is not null)
        {
            vnc.FramebufferUpdated -= OnVncFramebufferUpdated;
            vnc.ConnectionLost -= OnConnectionLost;
            vnc.ServerCutText -= OnServerCutText;
            vnc.Dispose();
            vnc = null;
        }

        framebuffer = null;
        pendingUpdates.Clear();
    }

    private readonly record struct PendingUpdate(
        WriteableBitmap Target,
        VncFramebuffer Source,
        VncRectangle Rectangle);
}