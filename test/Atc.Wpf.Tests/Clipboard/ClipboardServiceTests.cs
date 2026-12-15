namespace Atc.Wpf.Tests.Clipboard;

[Collection("Clipboard")]
public sealed class ClipboardServiceTests
{
    private const int MaxRoundTrips = 5;

    [Fact]
    public void MaxHistorySize_Negative_Throws()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);

        Assert.Throws<ArgumentOutOfRangeException>(() => sut.MaxHistorySize = -1);
    }

    [Fact]
    public void MaxHistorySize_Zero_IsAllowed()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);

        sut.MaxHistorySize = 0;

        Assert.Equal(0, sut.MaxHistorySize);
    }

    [StaFact]
    public void MaxHistorySize_WhenReduced_TrimsTheHistoryImmediately()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        var newest = UniqueText();
        sut.SetText(UniqueText());
        sut.SetText(UniqueText());
        sut.SetText(newest);
        Assert.Equal(3, sut.History.Count);

        sut.MaxHistorySize = 1;

        Assert.Single(sut.History);
        Assert.Equal(newest, sut.History[0].Data);
    }

    [WpfFact]
    public async Task SetText_WhileMonitoring_RecordsTheEntryOnce()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        var text = UniqueText();
        var changedCount = 0;
        sut.ClipboardChanged += (_, e) =>
        {
            if (string.Equals(e.Entry.Data as string, text, StringComparison.Ordinal))
            {
                changedCount++;
            }
        };

        sut.StartMonitoring();
        sut.SetText(text);
        await PumpUntilAsync(() => CountEntries(sut, text) >= 1);

        // Give a possible duplicate notification time to arrive before counting.
        await Task.Delay(300);
        sut.StopMonitoring();

        Assert.Equal(1, CountEntries(sut, text));
        Assert.Equal(1, changedCount);
    }

    [WpfFact]
    public async Task SetText_FromAnotherThread_IsMarshalledToTheDispatcher()
    {
        // The clipboard is shared by every process on the machine. A clipboard redirector (Remote Desktop's msrdc) opens
        // it to copy each change, and a read at that moment comes back empty, so such a round trip is retried.
        for (var attempt = 1; attempt <= MaxRoundTrips; attempt++)
        {
            using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
            var text = UniqueText();

            await Task.Run(() => sut.SetText(text));
            var read = sut.GetText();

            if (read == text || attempt == MaxRoundTrips)
            {
                Assert.Equal(text, read);
                Assert.Single(sut.History);
                return;
            }
        }
    }

    [WpfFact]
    public async Task GetText_FromAnotherThread_IsMarshalledToTheDispatcher()
    {
        // Retried as in SetText_FromAnotherThread_IsMarshalledToTheDispatcher: another process can hold the clipboard.
        for (var attempt = 1; attempt <= MaxRoundTrips; attempt++)
        {
            using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
            var text = UniqueText();
            sut.SetText(text);

            var read = await Task.Run(sut.GetText);

            if (read == text || attempt == MaxRoundTrips)
            {
                Assert.Equal(text, read);
                return;
            }
        }
    }

    [WpfFact]
    public async Task SetImage_WhileMonitoring_RecordsTheImageOnce()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        var image = UniqueImage();
        var changedCount = 0;
        sut.ClipboardChanged += (_, e) =>
        {
            if (e.Entry.DataType == ClipboardDataType.Image)
            {
                changedCount++;
            }
        };

        sut.StartMonitoring();
        sut.SetImage(image);
        await PumpUntilAsync(() => CountImages(sut) >= 1);

        // Windows reports one write (set and flush) as more than one change; give the echo time to arrive.
        await Task.Delay(300);
        sut.StopMonitoring();

        Assert.Equal(1, CountImages(sut));
        Assert.Equal(1, changedCount);
    }

    [StaFact]
    public void HasSameContent_TwoImagesWithTheSamePixels_AreTheSame()
    {
        var first = UniqueImage();
        var copy = new WriteableBitmap(first);
        var other = UniqueImage();

        Assert.True(ClipboardService.HasSameContent(ImageEntry(first), ImageEntry(copy)));
        Assert.False(ClipboardService.HasSameContent(ImageEntry(first), ImageEntry(other)));
    }

    /// <summary>
    /// A copied image is read and decoded on a thread of the service's own, not on the UI thread; the entry is added
    /// and ClipboardChanged raised on the UI thread.
    /// </summary>
    [WpfFact]
    public async Task WhileMonitoring_AClipboardChange_IsReadOnAThreadOfItsOwn()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        var uiThread = Thread.CurrentThread;
        var image = UniqueImage();
        Thread? readOn = null;
        var readApartment = ApartmentState.Unknown;
        Thread? raisedOn = null;
        sut.SnapshotReader = () =>
        {
            readOn = Thread.CurrentThread;
            readApartment = Thread.CurrentThread.GetApartmentState();
            return ImageEntry(image);
        };
        sut.ClipboardChanged += (_, e) =>
        {
            if (ReferenceEquals(e.Entry.Data, image))
            {
                raisedOn = Thread.CurrentThread;
            }
        };

        sut.StartMonitoring();
        sut.OnClipboardUpdate();
        await PumpUntilAsync(() => raisedOn is not null);
        sut.StopMonitoring();

        Assert.NotNull(readOn);
        Assert.NotSame(uiThread, readOn);
        Assert.Equal(ApartmentState.STA, readApartment);
        Assert.Same(uiThread, raisedOn);
        Assert.Same(image, sut.History[0].Data);
        Assert.True(readOn.Join(TimeSpan.FromSeconds(5)), "The reading thread ends when monitoring stops.");
    }

    [WpfFact]
    public async Task WhileMonitoring_AChangeReadAfterStopMonitoring_IsNotAdded()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        using var reading = new ManualResetEventSlim();
        using var release = new ManualResetEventSlim();
        var raised = 0;
        sut.SnapshotReader = () =>
        {
            reading.Set();
            release.Wait(TimeSpan.FromSeconds(5));
            return ImageEntry(UniqueImage());
        };
        sut.ClipboardChanged += (_, _) => raised++;

        sut.StartMonitoring();
        sut.OnClipboardUpdate();
        Assert.True(reading.Wait(TimeSpan.FromSeconds(5)));
        sut.StopMonitoring();
        release.Set();
        await Task.Delay(300);

        Assert.Equal(0, raised);
        Assert.Empty(sut.History);
    }

    /// <summary>
    /// A clipboard that can't be read (a damaged image from another app) fails where it failed before, on the UI
    /// thread, for the app's handler of unhandled exceptions; the next change is still read.
    /// </summary>
    [WpfFact]
    public async Task WhileMonitoring_AReadThatFails_IsThrownOnTheUiThread_AndTheNextChangeIsRead()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        var uiThread = Thread.CurrentThread;
        var failure = new NotSupportedException("A damaged image.");
        var image = UniqueImage();
        var reads = 0;
        Exception? unhandled = null;
        Thread? unhandledOn = null;
        ClipboardEntry? raised = null;
        sut.SnapshotReader = () => Interlocked.Increment(ref reads) == 1
            ? throw failure
            : ImageEntry(image);
        sut.ClipboardChanged += (_, e) => raised = e.Entry;

        void OnUnhandled(
            object sender,
            DispatcherUnhandledExceptionEventArgs e)
        {
            unhandled = e.Exception;
            unhandledOn = Thread.CurrentThread;
            e.Handled = true;
        }

        Dispatcher.CurrentDispatcher.UnhandledException += OnUnhandled;

        try
        {
            sut.StartMonitoring();
            sut.OnClipboardUpdate();
            await PumpUntilAsync(() => unhandled is not null);
            sut.OnClipboardUpdate();
            await PumpUntilAsync(() => raised is not null);
            sut.StopMonitoring();
        }
        finally
        {
            Dispatcher.CurrentDispatcher.UnhandledException -= OnUnhandled;
        }

        Assert.Same(failure, unhandled);
        Assert.Same(uiThread, unhandledOn);
        Assert.NotNull(raised);
        Assert.Same(image, raised.Data);
    }

    /// <summary>
    /// 25 screenshots at 4K hold about 800 MB decoded; the images in the history keep to a byte budget.
    /// </summary>
    [StaFact]
    public void ImageHistory_OverTheByteBudget_DropsTheOldestImagesFirst()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        var images = Enumerable.Range(0, 4).Select(_ => UniqueImage()).ToArray();
        sut.MaxHistoryImageBytes = 2 * UniqueImageBytes;

        sut.TryAddHistoryEntry(TextEntry("oldest"));

        foreach (var image in images)
        {
            sut.TryAddHistoryEntry(ImageEntry(image));
        }

        sut.TryAddHistoryEntry(TextEntry("newest"));

        Assert.Equal([images[3], images[2]], ImagesInHistory(sut));
        Assert.Equal(2, sut.History.Count(e => e.DataType == ClipboardDataType.Text));
    }

    [StaFact]
    public void ImageHistory_TheNewestImage_IsKeptWhenItAloneIsOverTheBudget()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        var older = UniqueImage();
        var newest = UniqueImage();
        sut.MaxHistoryImageBytes = UniqueImageBytes / 2;

        sut.TryAddHistoryEntry(ImageEntry(older));
        sut.TryAddHistoryEntry(ImageEntry(newest));

        Assert.Equal([newest], ImagesInHistory(sut));
    }

    [StaFact]
    public void MaxHistoryImageBytes_WhenReduced_TrimsTheHistoryImmediately()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        var images = Enumerable.Range(0, 3).Select(_ => UniqueImage()).ToArray();

        foreach (var image in images)
        {
            sut.TryAddHistoryEntry(ImageEntry(image));
        }

        Assert.Equal(3, ImagesInHistory(sut).Length);

        sut.MaxHistoryImageBytes = UniqueImageBytes;

        Assert.Equal([images[2]], ImagesInHistory(sut));
    }

    [StaFact]
    public void MaxHistoryImageBytes_Negative_Throws()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);

        Assert.Throws<ArgumentOutOfRangeException>(() => sut.MaxHistoryImageBytes = -1);
    }

    [StaFact]
    public void MaxHistoryImageBytes_Default_Is128MiB()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);

        Assert.Equal(128L * 1024 * 1024, sut.MaxHistoryImageBytes);
    }

    /// <summary>
    /// The history keeps a frozen copy, which is measured and shown from any thread and doesn't change with the image.
    /// </summary>
    [StaFact]
    public void SetImage_AnImageThatIsNotFrozen_IsKeptAsAFrozenCopy()
    {
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        var image = new WriteableBitmap(UniqueImage());

        sut.SetImage(image);

        var kept = Assert.IsAssignableFrom<BitmapSource>(Assert.Single(sut.History).Data);
        Assert.True(kept.IsFrozen);
        Assert.True(ClipboardService.HasSameContent(ImageEntry(image), ImageEntry(kept)));
    }

    private const long UniqueImageBytes = 16 * 16 * 4;

    private static object?[] ImagesInHistory(ClipboardService service)
        => service.History
            .Where(e => e.DataType == ClipboardDataType.Image)
            .Select(e => e.Data)
            .ToArray();

    private static ClipboardEntry TextEntry(string text)
        => new()
        {
            DataType = ClipboardDataType.Text,
            Data = text,
            Summary = text,
        };

    private static ClipboardEntry ImageEntry(BitmapSource image)
        => new()
        {
            DataType = ClipboardDataType.Image,
            Data = image,
            Summary = "Image",
        };

    private static BitmapSource UniqueImage()
    {
        const int size = 16;
        var pixels = new byte[size * size * 4];
        System.Security.Cryptography.RandomNumberGenerator.Fill(pixels);

        for (var i = 3; i < pixels.Length; i += 4)
        {
            pixels[i] = 0xFF;
        }

        var image = BitmapSource.Create(size, size, 96, 96, PixelFormats.Bgra32, palette: null, pixels, size * 4);
        image.Freeze();
        return image;
    }

    private static int CountImages(ClipboardService service)
        => service.History.Count(e => e.DataType == ClipboardDataType.Image);

    private static string UniqueText()
        => $"ClipboardServiceTests-{Guid.NewGuid():N}";

    private static int CountEntries(
        ClipboardService service,
        string text)
        => service.History.Count(e => string.Equals(e.Data as string, text, StringComparison.Ordinal));

    private static async Task PumpUntilAsync(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (!condition() && DateTime.UtcNow < deadline)
        {
            await Task.Delay(25);
        }
    }
}