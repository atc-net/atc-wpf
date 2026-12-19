namespace Atc.Wpf.Sample.SamplesWpf.Threading;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "The watch is disposed when the view is unloaded.")]
public partial class UiResponsivenessWatchView
{
    private readonly ObservableCollection<string> reports = [];
    private UiResponsivenessWatch? watch;

    public UiResponsivenessWatchView()
    {
        InitializeComponent();

        ReportList.ItemsSource = reports;
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        watch?.Dispose();
        watch = new UiResponsivenessWatch(
            Dispatcher,
            new UiResponsivenessOptions
            {
                StillFrozenAfter = [TimeSpan.FromSeconds(10)],
                OnFrozen = elapsed => Report($"Not answering for {elapsed.TotalSeconds:0.0} s"),
                OnStillFrozen = elapsed => Report($"Still not answering after {elapsed.TotalSeconds:0.0} s"),
                OnRecovered = elapsed => Report($"Answered again after {elapsed.TotalSeconds:0.0} s"),
            });
        watch.Start();
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        watch?.Dispose();
        watch = null;
    }

    /// <summary>
    /// The callbacks run on the watch's thread; the time is taken there, and the line is shown once the UI answers.
    /// </summary>
    private void Report(string text)
    {
        var line = $"{DateTime.Now:HH:mm:ss.f}  {text}";
        _ = Dispatcher.BeginInvoke(() => reports.Insert(0, line));
    }

    private void OnHangShortClick(
        object sender,
        RoutedEventArgs e)
        => Thread.Sleep(TimeSpan.FromSeconds(3));

    private void OnHangLongClick(
        object sender,
        RoutedEventArgs e)
        => Thread.Sleep(TimeSpan.FromSeconds(12));

    private void OnTakeMaxDelayClick(
        object sender,
        RoutedEventArgs e)
        => reports.Insert(0, $"{DateTime.Now:HH:mm:ss.f}  Longest delay since the last take: {watch?.TakeMaxDelay().TotalMilliseconds ?? 0:0} ms");

    private void OnClearClick(
        object sender,
        RoutedEventArgs e)
        => reports.Clear();
}