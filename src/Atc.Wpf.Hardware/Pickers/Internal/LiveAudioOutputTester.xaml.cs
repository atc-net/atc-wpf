// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Hardware.Pickers.Internal;

internal sealed partial class LiveAudioOutputTester : UserControl, IDisposable, IAsyncDisposable
{
    private const int RingCapacity = 200;
    private const int RenderIntervalMilliseconds = 33;
    private const int SineFrequencyHz = 1000;
    private const int FadeMilliseconds = 30;
    private const int SegmentMilliseconds = 1000;
    private const int WavSampleRate = 44100;
    private const double TestAmplitude = 0.4;

    private readonly float[] ring = new float[RingCapacity];
    private readonly WaveformPointBuffers waveformPoints = new(RingCapacity);
    private readonly DispatcherTimer renderTimer;

    [DependencyProperty(PropertyChangedCallback = nameof(OnDeviceIdChanged))]
    private string? deviceId;

    [DependencyProperty(DefaultValue = false, PropertyChangedCallback = nameof(OnIsActiveChanged))]
    private bool isActive;

    private int ringHead;
    private float currentPeak;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed manually in StopAsync.")]
    private Windows.Media.Playback.MediaPlayer? player;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed manually in StopAsync.")]
    private Windows.Storage.Streams.InMemoryRandomAccessStream? wavStream;

    private DateTime playbackStartUtc;
    private bool isPlaying;
    private bool startInProgress;
    private bool disposed;
    private Task? teardown;

    /// <summary>
    /// Counted up by every stop, so a start that awaits the device or the tone sees a stop made meanwhile.
    /// </summary>
    private int stopCount;

    public LiveAudioOutputTester()
    {
        InitializeComponent();
        renderTimer = new DispatcherTimer(DispatcherPriority.Render)
        {
            Interval = TimeSpan.FromMilliseconds(RenderIntervalMilliseconds),
        };
        renderTimer.Tick += OnRenderTick;
        Unloaded += OnUnloaded;
    }

    /// <summary>
    /// Gets or sets how a device id is turned into the device to play on; tests replace it.
    /// </summary>
    internal Func<string, Task<Windows.Devices.Enumeration.DeviceInformation>> ResolveDeviceAsync { get; set; }
        = static id => Windows.Devices.Enumeration.DeviceInformation.CreateFromIdAsync(id).AsTask();

    /// <summary>
    /// Gets a value indicating whether the test tone is playing.
    /// </summary>
    internal bool IsPlaying => isPlaying;

    /// <summary>
    /// Stops the device without blocking. The stop awaits work that resumes on the UI thread, so waiting for it
    /// here would deadlock when disposed from that thread; use <see cref="DisposeAsync"/> to await it.
    /// </summary>
    public void Dispose()
        => _ = BeginTeardown();

    /// <summary>
    /// Stops the device and completes once it has been released.
    /// </summary>
    public ValueTask DisposeAsync()
        => new(BeginTeardown());

    private Task BeginTeardown()
    {
        if (teardown is not null)
        {
            return teardown;
        }

        disposed = true;
        teardown = LiveDeviceTeardown.Start(Dispatcher, StopAsync, StopAsync);
        return teardown;
    }

    private static void OnDeviceIdChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is LiveAudioOutputTester t)
        {
            _ = t.StopAsync();
        }
    }

    private static void OnIsActiveChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is LiveAudioOutputTester t && !t.IsActive)
        {
            _ = t.StopAsync();
        }
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
        => _ = StopAsync();

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Test must not crash the picker on permission / device errors.")]
    private async void OnTestButtonClick(
        object sender,
        RoutedEventArgs e)
    {
        try
        {
            if (isPlaying)
            {
                await StopAsync();
                return;
            }

            if (disposed)
            {
                return;
            }

            if (string.IsNullOrEmpty(DeviceId))
            {
                ShowError(Miscellaneous.AudioPreviewUnavailable);
                return;
            }

            if (startInProgress)
            {
                return;
            }

            startInProgress = true;

            try
            {
                await StartInternalAsync(DeviceId);
            }
            finally
            {
                startInProgress = false;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[LiveAudioOutputTester] test click: {ex}");
            ShowError(Miscellaneous.AudioPreviewUnavailable);
            await StopAsync();
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Tester must not crash the picker on transient errors.")]
    internal async Task StartInternalAsync(string deviceId)
    {
        var startedAfter = Volatile.Read(ref stopCount);

        try
        {
            ClearError();

            var deviceInfo = await ResolveDeviceAsync(deviceId);

            if (IsStoppedSince(startedAfter))
            {
                return;
            }

            var (stream, wavLength) = await CreateToneStreamAsync();

            if (IsStoppedSince(startedAfter))
            {
                stream.Dispose();
                return;
            }

            wavStream = stream;
            stream.Seek(0);

            var source = Windows.Media.Core.MediaSource.CreateFromStream(stream, "audio/wav");

            player = new Windows.Media.Playback.MediaPlayer
            {
                AudioDevice = deviceInfo,
                Source = source,
                Volume = 1.0,
            };
            player.MediaFailed += OnMediaFailed;
            player.MediaEnded += OnMediaEnded;

            Debug.WriteLine(
                $"[LiveAudioOutputTester] starting MediaPlayer on '{deviceInfo.Name}', " +
                $"wav bytes={wavLength}");

            player.Play();

            playbackStartUtc = DateTime.UtcNow;
            renderTimer.Start();

            isPlaying = true;
            UpdateButtonLabel();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[LiveAudioOutputTester] start failed: {ex}");

            // A start that was stopped meanwhile (unloaded, another device) has nothing to report.
            if (!IsStoppedSince(startedAfter))
            {
                ShowError(Miscellaneous.AudioPreviewUnavailable);
                await StopAsync();
            }
        }
    }

    private bool IsStoppedSince(int startedAfter)
        => Volatile.Read(ref stopCount) != startedAfter;

    private static async Task<(Windows.Storage.Streams.InMemoryRandomAccessStream Stream, int Length)> CreateToneStreamAsync()
    {
        var wavBytes = WavGenerator.CreateStereoTestTone(
            sampleRate: WavSampleRate,
            frequencyHz: SineFrequencyHz,
            segmentMilliseconds: SegmentMilliseconds,
            fadeMilliseconds: FadeMilliseconds,
            amplitude: TestAmplitude);

        var stream = new Windows.Storage.Streams.InMemoryRandomAccessStream();

        try
        {
            await stream.WriteAsync(System.Runtime.InteropServices.WindowsRuntime
                .WindowsRuntimeBufferExtensions.AsBuffer(wavBytes));
        }
        catch
        {
            stream.Dispose();
            throw;
        }

        return (stream, wavBytes.Length);
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Stop must not throw on shutdown.")]
    private Task StopAsync()
    {
        Interlocked.Increment(ref stopCount);
        renderTimer.Stop();
        isPlaying = false;

        var existingPlayer = player;
        player = null;

        if (existingPlayer is not null)
        {
            try
            {
                existingPlayer.MediaFailed -= OnMediaFailed;
                existingPlayer.MediaEnded -= OnMediaEnded;
                existingPlayer.Pause();
                existingPlayer.Source = null;
                existingPlayer.Dispose();
            }
            catch (Exception)
            {
                // Best-effort cleanup.
            }
        }

        var existingStream = wavStream;
        wavStream = null;

        if (existingStream is not null)
        {
            try
            {
                existingStream.Dispose();
            }
            catch (Exception)
            {
                // Best-effort cleanup.
            }
        }

        LiveDeviceTeardown.OnUiThread(Dispatcher, () =>
        {
            ringHead = 0;
            currentPeak = 0;
            Array.Clear(ring, 0, ring.Length);
            PartTopLine.Points.Clear();
            PartBottomLine.Points.Clear();
            PartPeakBar.Height = 0;
            UpdateButtonLabel();
        });

        return Task.CompletedTask;
    }

    private void OnMediaFailed(
        Windows.Media.Playback.MediaPlayer sender,
        Windows.Media.Playback.MediaPlayerFailedEventArgs args)
    {
        Debug.WriteLine(
            $"[LiveAudioOutputTester] MediaPlayer failed: error={args.Error} " +
            $"hr=0x{args.ExtendedErrorCode?.HResult:X8} message={args.ErrorMessage}");
        _ = Dispatcher.BeginInvoke(new Action(() =>
        {
            ShowError(Miscellaneous.AudioPreviewUnavailable);
            _ = StopAsync();
        }));
    }

    private void OnMediaEnded(
        Windows.Media.Playback.MediaPlayer sender,
        object args)
    {
        Debug.WriteLine("[LiveAudioOutputTester] MediaEnded");
        _ = Dispatcher.BeginInvoke(new Action(() => _ = StopAsync()));
    }

    private void OnRenderTick(
        object? sender,
        EventArgs e)
    {
        // Synthesize a visualisation that mirrors what the WAV is playing in real time.
        // We can't tap into MediaPlayer's render pipeline, so we recompute the same
        // envelope locally based on wall-clock elapsed since play started.
        if (!isPlaying)
        {
            return;
        }

        var elapsedMs = (DateTime.UtcNow - playbackStartUtc).TotalMilliseconds;
        var samplesPerSegment = WavSampleRate * SegmentMilliseconds / 1000;
        var totalDurationMs = SegmentMilliseconds * 3;
        if (elapsedMs >= totalDurationMs)
        {
            // Tone is over; let the engine drain naturally and OnMediaEnded will stop.
            ringHead = (ringHead + 1) % RingCapacity;
            ring[ringHead] = 0;
            currentPeak = 0;
            RenderWaveform();
            return;
        }

        var samplePosition = (long)(elapsedMs * WavSampleRate / 1000);
        var segment = samplePosition / samplesPerSegment;
        var posInSegment = samplePosition - (segment * samplesPerSegment);
        var fadeSamples = WavSampleRate * FadeMilliseconds / 1000;

        var envelope = posInSegment < fadeSamples
            ? posInSegment / (double)fadeSamples
            : (samplesPerSegment - posInSegment) < fadeSamples
                ? (samplesPerSegment - posInSegment) / (double)fadeSamples
                : 1.0;

        var peak = (float)(TestAmplitude * envelope);
        ring[ringHead] = peak;
        ringHead = (ringHead + 1) % RingCapacity;
        currentPeak = peak;

        RenderWaveform();
    }

    private void OnCanvasSizeChanged(
        object sender,
        SizeChangedEventArgs e)
        => RenderWaveform();

    private void RenderWaveform()
    {
        var width = PartCanvas.ActualWidth;
        var height = PartCanvas.ActualHeight;
        if (width <= 0 || height <= 0)
        {
            return;
        }

        var (topPoints, bottomPoints) = waveformPoints.Fill(ring, ringHead, width, height);
        PartTopLine.Points = topPoints;
        PartBottomLine.Points = bottomPoints;

        var peakHeight = currentPeak * height;
        PartPeakBar.Height = peakHeight;
        Canvas.SetLeft(PartPeakBar, width - 8);
        Canvas.SetTop(PartPeakBar, height - peakHeight);
    }

    private void UpdateButtonLabel()
        => PartTestButton.Content = isPlaying ? Miscellaneous.Stop : Miscellaneous.Test;

    private void ClearError()
        => Dispatcher.Invoke(() =>
        {
            PartError.Visibility = Visibility.Collapsed;
            PartError.Text = string.Empty;
        });

    private void ShowError(string text)
        => Dispatcher.Invoke(() =>
        {
            PartError.Text = text;
            PartError.Visibility = Visibility.Visible;
        });
}