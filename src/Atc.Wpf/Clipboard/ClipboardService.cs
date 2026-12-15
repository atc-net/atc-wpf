namespace Atc.Wpf.Clipboard;

/// <summary>
/// Provides clipboard operations with history tracking and
/// real-time change notifications via a Win32 clipboard format listener.
/// </summary>
/// <remarks>
/// <para>
/// While monitoring, a change is read on a thread of the service's own (an STA thread, as the clipboard needs), so a
/// copied screenshot is read and decoded without holding up the UI thread. The entry is then added to the history, and
/// <see cref="ClipboardChanged"/> raised, on the dispatcher's thread.
/// </para>
/// <para>
/// The history keeps images frozen, and keeps them to <see cref="MaxHistoryImageBytes"/>: the oldest images are dropped
/// first.
/// </para>
/// </remarks>
public sealed class ClipboardService : IClipboardService
{
    private const int WmClipboardUpdate = 0x031D;
    private const int DefaultMaxHistorySize = 25;
    private const long DefaultMaxHistoryImageBytes = 128L * 1024 * 1024;
    private const int SummaryMaxLength = 100;

    /// <summary>
    /// A fingerprint of an image's pixels, kept while the image lives, so the echo of one write isn't stored twice
    /// </summary>
    private static readonly ConditionalWeakTable<BitmapSource, StrongBox<long>> ImageFingerprints = new();

    private readonly Dispatcher dispatcher;
    private readonly Lock historyLock = new();
    private readonly List<ClipboardEntry> history = [];

    private HwndSource? hwndSource;
    private bool disposed;
    private int maxHistorySize = DefaultMaxHistorySize;
    private long maxHistoryImageBytes = DefaultMaxHistoryImageBytes;

    /// <summary>
    /// The dispatcher of the thread that reads the clipboard while monitoring.
    /// </summary>
    private Dispatcher? readerDispatcher;

    /// <summary>
    /// One per StartMonitoring: a read that ends after StopMonitoring belongs to an old session and is dropped.
    /// </summary>
    private object? monitoringSession;

    /// <summary>
    /// 1 while a read is queued and has not started; more changes meanwhile are read by that read.
    /// </summary>
    private int readQueued;

    /// <summary>
    /// Initializes a new instance of the <see cref="ClipboardService"/> class.
    /// </summary>
    public ClipboardService(Dispatcher? dispatcher = null)
    {
        this.dispatcher = dispatcher
            ?? Application.Current?.Dispatcher
            ?? Dispatcher.CurrentDispatcher;
    }

    /// <inheritdoc />
    public event EventHandler<ClipboardChangedEventArgs>? ClipboardChanged;

    /// <inheritdoc />
    public IReadOnlyList<ClipboardEntry> History
    {
        get
        {
            lock (historyLock)
            {
                return history.ToList().AsReadOnly();
            }
        }
    }

    /// <inheritdoc />
    public int MaxHistorySize
    {
        get => maxHistorySize;
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);

            lock (historyLock)
            {
                maxHistorySize = value;
                TrimHistory();
            }
        }
    }

    /// <summary>
    /// Gets or sets how many bytes the images in the history may take, decoded (height × stride: a 3840 × 2160
    /// screenshot takes about 33 MB). Older images are dropped first when the images take more; the newest image is
    /// always kept, also when it alone takes more. The default is 128 MiB.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is negative.</exception>
    public long MaxHistoryImageBytes
    {
        get => Interlocked.Read(ref maxHistoryImageBytes);
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegative(value);

            lock (historyLock)
            {
                maxHistoryImageBytes = value;
                TrimHistory();
            }
        }
    }

    /// <inheritdoc />
    public bool IsMonitoring => hwndSource is not null;

    /// <summary>
    /// Gets or sets what reads the clipboard when it changes while monitoring; tests replace it.
    /// </summary>
    internal Func<ClipboardEntry?> SnapshotReader { get; set; } = CreateSnapshotEntry;

    /// <inheritdoc />
    public void SetText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (ExecuteClipboardOperation(() => System.Windows.Clipboard.SetText(text)))
        {
            AddHistoryEntry(ClipboardDataType.Text, text, TruncateText(text));
        }
    }

    /// <inheritdoc />
    public string? GetText()
        => ExecuteClipboardOperation(System.Windows.Clipboard.GetText);

    /// <inheritdoc />
    public bool ContainsText()
        => ExecuteClipboardOperation(System.Windows.Clipboard.ContainsText);

    /// <inheritdoc />
    public void SetImage(BitmapSource image)
    {
        ArgumentNullException.ThrowIfNull(image);

        if (ExecuteClipboardOperation(() => System.Windows.Clipboard.SetImage(image)) &&
            !IsMonitoring)
        {
            // A frozen copy: measured and shown from any thread, and later changes to the image don't change it.
            var historyImage = ToFrozen(image);
            AddHistoryEntry(ClipboardDataType.Image, historyImage, ImageSummary(historyImage));
        }
    }

    /// <inheritdoc />
    public BitmapSource? GetImage()
        => ExecuteClipboardOperation(System.Windows.Clipboard.GetImage);

    /// <inheritdoc />
    public bool ContainsImage()
        => ExecuteClipboardOperation(System.Windows.Clipboard.ContainsImage);

    /// <inheritdoc />
    public void SetFileDropList(StringCollection fileDropList)
    {
        ArgumentNullException.ThrowIfNull(fileDropList);

        if (ExecuteClipboardOperation(() => System.Windows.Clipboard.SetFileDropList(fileDropList)))
        {
            AddHistoryEntry(ClipboardDataType.FileDropList, fileDropList, FileDropListSummary(fileDropList.Count));
        }
    }

    /// <inheritdoc />
    public StringCollection? GetFileDropList()
        => ExecuteClipboardOperation(System.Windows.Clipboard.GetFileDropList);

    /// <inheritdoc />
    public bool ContainsFileDropList()
        => ExecuteClipboardOperation(System.Windows.Clipboard.ContainsFileDropList);

    /// <inheritdoc />
    public void SetData(
        string format,
        object data)
    {
        ArgumentNullException.ThrowIfNull(format);
        ArgumentNullException.ThrowIfNull(data);

        if (ExecuteClipboardOperation(() => System.Windows.Clipboard.SetData(format, data)))
        {
            AddHistoryEntry(
                ClipboardDataType.Other,
                data,
                string.Format(Translation.CultureManager.UiCulture, Miscellaneous.DataFormat1, format));
        }
    }

    /// <inheritdoc />
    public object? GetData(string format)
    {
        ArgumentNullException.ThrowIfNull(format);
        return ExecuteClipboardOperation(() => System.Windows.Clipboard.GetData(format));
    }

    /// <inheritdoc />
    public bool ContainsData(string format)
    {
        ArgumentNullException.ThrowIfNull(format);
        return ExecuteClipboardOperation(() => System.Windows.Clipboard.ContainsData(format));
    }

    /// <inheritdoc />
    public void Clear()
    {
        ExecuteClipboardOperation(System.Windows.Clipboard.Clear);
    }

    /// <inheritdoc />
    public void ClearHistory()
    {
        lock (historyLock)
        {
            history.Clear();
        }
    }

    /// <inheritdoc />
    public void StartMonitoring()
    {
        if (hwndSource is not null)
        {
            return;
        }

        if (dispatcher.CheckAccess())
        {
            CreateListener();
        }
        else
        {
            dispatcher.Invoke(CreateListener);
        }
    }

    /// <inheritdoc />
    public void StopMonitoring()
    {
        if (hwndSource is null)
        {
            return;
        }

        if (dispatcher.CheckAccess())
        {
            DestroyListener();
        }
        else
        {
            dispatcher.Invoke(DestroyListener);
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;
        StopMonitoring();
    }

    private static string TruncateText(string text)
    {
        var singleLine = text.ReplaceLineEndings(" ");
        return singleLine.Length <= SummaryMaxLength
            ? singleLine
            : string.Concat(singleLine.AsSpan(0, SummaryMaxLength), "...");
    }

    /// <summary>
    /// Runs a clipboard operation on the dispatcher thread (the WPF clipboard needs an STA thread).
    /// </summary>
    /// <returns><see langword="true"/> when the operation ran; <see langword="false"/> when the clipboard was unavailable.</returns>
    private bool ExecuteClipboardOperation(Action operation)
    {
        try
        {
            if (dispatcher.CheckAccess())
            {
                operation();
            }
            else
            {
                dispatcher.Invoke(operation);
            }

            return true;
        }
        catch (Exception ex) when (ex is ExternalException or ThreadStateException)
        {
            // Clipboard is locked by another process or unavailable — silently ignore.
            return false;
        }
    }

    private T? ExecuteClipboardOperation<T>(Func<T> operation)
    {
        try
        {
            return dispatcher.CheckAccess()
                ? operation()
                : dispatcher.Invoke(operation);
        }
        catch (Exception ex) when (ex is ExternalException or ThreadStateException)
        {
            return default;
        }
    }

    private void AddHistoryEntry(
        ClipboardDataType dataType,
        object? data,
        string summary)
    {
        // While monitoring, the clipboard listener records the change (and raises ClipboardChanged),
        // so adding it here as well would duplicate the entry.
        if (IsMonitoring)
        {
            return;
        }

        TryAddHistoryEntry(new ClipboardEntry
        {
            DataType = dataType,
            Data = data,
            Timestamp = DateTime.Now,
            Summary = summary,
        });
    }

    /// <summary>
    /// Adds the entry to the front of the history unless it carries the same content as the newest entry.
    /// Windows raises more than one clipboard update for a single OLE write (set followed by flush),
    /// so an identical consecutive snapshot is treated as an echo of the previous one.
    /// Images are expected frozen, as the service makes them, so they can be compared and measured on any thread.
    /// </summary>
    /// <returns><see langword="true"/> when the entry was added; <see langword="false"/> when it duplicated the newest entry.</returns>
    internal bool TryAddHistoryEntry(ClipboardEntry entry)
    {
        lock (historyLock)
        {
            if (history.Count > 0 && HasSameContent(history[0], entry))
            {
                return false;
            }

            history.Insert(0, entry);
            TrimHistory();
            return true;
        }
    }

    internal static bool HasSameContent(
        ClipboardEntry existing,
        ClipboardEntry candidate)
    {
        if (existing.DataType != candidate.DataType)
        {
            return false;
        }

        return candidate.DataType switch
        {
            ClipboardDataType.Text => string.Equals(existing.Data as string, candidate.Data as string, StringComparison.Ordinal),
            ClipboardDataType.FileDropList => existing.Data is StringCollection existingFiles &&
                                              candidate.Data is StringCollection candidateFiles &&
                                              existingFiles.Cast<string>().SequenceEqual(candidateFiles.Cast<string>(), StringComparer.OrdinalIgnoreCase),
            ClipboardDataType.Image => existing.Data is BitmapSource existingImage &&
                                       candidate.Data is BitmapSource candidateImage &&
                                       HasSamePixels(existingImage, candidateImage),
            _ => false,
        };
    }

    /// <summary>
    /// Determines whether two images have the same size, format and pixels, through a fingerprint of the pixels
    /// that is made once per image.
    /// </summary>
    private static bool HasSamePixels(
        BitmapSource first,
        BitmapSource second)
    {
        if (ReferenceEquals(first, second))
        {
            return true;
        }

        if (first.PixelWidth != second.PixelWidth ||
            first.PixelHeight != second.PixelHeight ||
            first.Format != second.Format)
        {
            return false;
        }

        return GetFingerprint(first) is { } firstFingerprint &&
               GetFingerprint(second) is { } secondFingerprint &&
               firstFingerprint == secondFingerprint;
    }

    private static long? GetFingerprint(BitmapSource image)
    {
        if (ImageFingerprints.TryGetValue(image, out var known))
        {
            return known.Value;
        }

        byte[]? pixels = null;

        try
        {
            var stride = ((image.PixelWidth * image.Format.BitsPerPixel) + 7) / 8;
            var length = stride * image.PixelHeight;
            pixels = System.Buffers.ArrayPool<byte>.Shared.Rent(length);
            image.CopyPixels(Int32Rect.Empty, pixels, stride, 0);

            var low = default(HashCode);
            low.AddBytes(pixels.AsSpan(0, length));
            var high = default(HashCode);
            high.Add(length);
            high.AddBytes(pixels.AsSpan(0, length / 2));
            var fingerprint = ((long)high.ToHashCode() << 32) | (uint)low.ToHashCode();

            ImageFingerprints.AddOrUpdate(image, new StrongBox<long>(fingerprint));
            return fingerprint;
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or OverflowException or NotSupportedException)
        {
            // Another thread's image, or one that can't give its pixels
            return null;
        }
        finally
        {
            if (pixels is not null)
            {
                System.Buffers.ArrayPool<byte>.Shared.Return(pixels);
            }
        }
    }

    /// <summary>
    /// Gets the bytes an image takes decoded: its height times its stride.
    /// </summary>
    private static long GetImageBytes(BitmapSource image)
    {
        try
        {
            var stride = (((long)image.PixelWidth * image.Format.BitsPerPixel) + 7) / 8;
            return stride * image.PixelHeight;
        }
        catch (InvalidOperationException)
        {
            // Another thread's image that is not frozen: not measured
            return 0;
        }
    }

    private static long GetImageBytes(ClipboardEntry entry)
        => entry is { DataType: ClipboardDataType.Image, Data: BitmapSource image }
            ? GetImageBytes(image)
            : 0;

    /// <summary>
    /// Gets the image as a frozen image: itself when it is frozen, else a frozen copy (of its pixels when it can't be
    /// frozen).
    /// </summary>
    private static BitmapSource ToFrozen(BitmapSource image)
    {
        if (image.IsFrozen)
        {
            return image;
        }

        if (image.CanFreeze)
        {
            return (BitmapSource)image.GetAsFrozen();
        }

        var stride = ((image.PixelWidth * image.Format.BitsPerPixel) + 7) / 8;
        var pixels = new byte[stride * image.PixelHeight];
        image.CopyPixels(pixels, stride, 0);

        var copy = BitmapSource.Create(
            image.PixelWidth,
            image.PixelHeight,
            image.DpiX,
            image.DpiY,
            image.Format,
            image.Palette,
            pixels,
            stride);
        copy.Freeze();
        return copy;
    }

    /// <summary>
    /// Removes the oldest entries until the history fits <see cref="MaxHistorySize"/>, then the oldest images until the
    /// images fit <see cref="MaxHistoryImageBytes"/>, always keeping the newest image. Call under <see cref="historyLock"/>.
    /// </summary>
    private void TrimHistory()
    {
        if (history.Count > maxHistorySize)
        {
            history.RemoveRange(maxHistorySize, history.Count - maxHistorySize);
        }

        var imageBytes = 0L;
        var newestImageIndex = -1;

        for (var i = 0; i < history.Count; i++)
        {
            var bytes = GetImageBytes(history[i]);
            if (bytes > 0 && newestImageIndex < 0)
            {
                newestImageIndex = i;
            }

            imageBytes += bytes;
        }

        for (var i = history.Count - 1; i > newestImageIndex && imageBytes > maxHistoryImageBytes; i--)
        {
            var bytes = GetImageBytes(history[i]);
            if (bytes == 0)
            {
                continue;
            }

            history.RemoveAt(i);
            imageBytes -= bytes;
        }
    }

    /// <summary>
    /// Starts the thread that reads the clipboard while monitoring: an STA thread, as the clipboard needs, with a
    /// dispatcher of its own. A background thread, so it never keeps the process alive.
    /// </summary>
    private static Dispatcher StartReaderThread()
    {
        using var started = new ManualResetEventSlim();
        Dispatcher? readerThreadDispatcher = null;

        var thread = new Thread(() =>
        {
            readerThreadDispatcher = Dispatcher.CurrentDispatcher;
            started.Set();
            Dispatcher.Run();
        })
        {
            IsBackground = true,
            Name = "Atc ClipboardService reader",
        };

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        started.Wait();

        return readerThreadDispatcher!;
    }

    private void CreateListener()
    {
        if (hwndSource is not null)
        {
            return;
        }

        readerDispatcher = StartReaderThread();
        Volatile.Write(ref monitoringSession, new object());

        // A read queued on an old reader thread never ran: it was dropped when that thread ended.
        Volatile.Write(ref readQueued, 0);

        var parameters = new HwndSourceParameters("ClipboardListener")
        {
            ParentWindow = new nint(-3), // HWND_MESSAGE
            Width = 0,
            Height = 0,
        };

        hwndSource = new HwndSource(parameters);
        hwndSource.AddHook(WndProc);

        NativeMethods.AddClipboardFormatListener(hwndSource.Handle);
    }

    private void DestroyListener()
    {
        if (hwndSource is null)
        {
            return;
        }

        NativeMethods.RemoveClipboardFormatListener(hwndSource.Handle);
        hwndSource.RemoveHook(WndProc);
        hwndSource.Dispose();
        hwndSource = null;

        // A read still running ends, and is dropped; the reader thread ends after it.
        Volatile.Write(ref monitoringSession, null);
        readerDispatcher?.BeginInvokeShutdown(DispatcherPriority.Send);
        readerDispatcher = null;
    }

    private nint WndProc(
        nint hwnd,
        int msg,
        nint wParam,
        nint lParam,
        ref bool handled)
    {
        if (msg != WmClipboardUpdate)
        {
            return nint.Zero;
        }

        handled = true;
        OnClipboardUpdate();

        return nint.Zero;
    }

    /// <summary>
    /// Queues a read of the clipboard on the reader thread. Windows reports one write as more than one change, and a
    /// read reads what the clipboard holds when it runs, so one queued read is enough for a burst of changes.
    /// </summary>
    internal void OnClipboardUpdate()
    {
        var session = Volatile.Read(ref monitoringSession);
        var reader = readerDispatcher;
        if (session is null ||
            reader is null ||
            Interlocked.Exchange(ref readQueued, 1) == 1)
        {
            return;
        }

        _ = reader.BeginInvoke(() => ReadClipboard(session));
    }

    /// <summary>
    /// Reads the clipboard on the reader thread, makes its image frozen and fingerprinted there, and hands the entry to
    /// the dispatcher's thread.
    /// </summary>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Thrown again on the dispatcher's thread; an exception that escaped this thread would end the process.")]
    private void ReadClipboard(object session)
    {
        // A change from now on queues a read of its own.
        Volatile.Write(ref readQueued, 0);

        if (!ReferenceEquals(session, Volatile.Read(ref monitoringSession)))
        {
            return;
        }

        ClipboardEntry? entry;

        try
        {
            entry = SnapshotReader();

            if (entry?.Data is BitmapSource image)
            {
                // Compared with the newest entry when added; the fingerprint is made here, off the UI thread.
                _ = GetFingerprint(image);
            }
        }
        catch (ExternalException)
        {
            // The clipboard is locked by another process or unavailable
            return;
        }
        catch (Exception ex)
        {
            // Thrown on the dispatcher's thread, where the clipboard was read before, so the app's handler of
            // unhandled exceptions sees it; this thread goes on with the next change.
            var failure = System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(ex);

            if (!dispatcher.HasShutdownStarted)
            {
                _ = dispatcher.BeginInvoke(failure.Throw);
            }

            return;
        }

        if (entry is not null &&
            !dispatcher.HasShutdownStarted)
        {
            _ = dispatcher.BeginInvoke(() => AddMonitoredEntry(session, entry));
        }
    }

    private void AddMonitoredEntry(
        object session,
        ClipboardEntry entry)
    {
        // Monitoring stopped (or started again) while the clipboard was read.
        if (!ReferenceEquals(session, Volatile.Read(ref monitoringSession)))
        {
            return;
        }

        if (TryAddHistoryEntry(entry))
        {
            ClipboardChanged?.Invoke(this, new ClipboardChangedEventArgs(entry));
        }
    }

    private static ClipboardEntry? CreateSnapshotEntry()
    {
        try
        {
            if (System.Windows.Clipboard.ContainsText())
            {
                var text = System.Windows.Clipboard.GetText();
                return new ClipboardEntry
                {
                    DataType = ClipboardDataType.Text,
                    Data = text,
                    Timestamp = DateTime.Now,
                    Summary = TruncateText(text),
                };
            }

            if (System.Windows.Clipboard.ContainsImage())
            {
                return CreateImageSnapshotEntry();
            }

            if (System.Windows.Clipboard.ContainsFileDropList())
            {
                var files = System.Windows.Clipboard.GetFileDropList();
                return new ClipboardEntry
                {
                    DataType = ClipboardDataType.FileDropList,
                    Data = files,
                    Timestamp = DateTime.Now,
                    Summary = FileDropListSummary(files.Count),
                };
            }

            return new ClipboardEntry
            {
                DataType = ClipboardDataType.Other,
                Timestamp = DateTime.Now,
                Summary = Miscellaneous.OtherData,
            };
        }
        catch (ExternalException)
        {
            return null;
        }
    }

    /// <summary>
    /// The summaries are read by a person: in the app's language (Atc's resource classes follow
    /// CultureManager.UiCulture on every thread, the monitoring thread included).
    /// </summary>
    private static string ImageSummary(BitmapSource? image)
        => image is null
            ? Miscellaneous.Image
            : string.Format(
                Translation.CultureManager.UiCulture,
                Miscellaneous.ImageSize2,
                (int)image.Width,
                (int)image.Height);

    private static string FileDropListSummary(int count)
        => count == 1
            ? Miscellaneous.OneFile
            : string.Format(Translation.CultureManager.UiCulture, Miscellaneous.FileCount1, count);

    private static ClipboardEntry CreateImageSnapshotEntry()
    {
        // Frozen (in place: the image is the service's own), so the history's image can be shown, compared and
        // measured from any thread; one that can't be frozen is copied
        var read = System.Windows.Clipboard.GetImage();
        if (read is { IsFrozen: false, CanFreeze: true })
        {
            read.Freeze();
        }

        var image = read is not null
            ? ToFrozen(read)
            : null;

        return new ClipboardEntry
        {
            DataType = ClipboardDataType.Image,
            Data = image,
            Timestamp = DateTime.Now,
            Summary = ImageSummary(image),
        };
    }
}