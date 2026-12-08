namespace Atc.Wpf.Sample.SamplesWpfComponents.Progressing;

public sealed partial class SplashWindowViewModel : ViewModelBase
{
    private static readonly string[] Steps =
    [
        "Loading settings",
        "Connecting to the database",
        "Loading the plug-ins",
        "Building the main window",
        "Ready",
    ];

    [ObservableProperty]
    private string splashTitle = "Atc.Wpf Sample";

    [ObservableProperty]
    private bool showLogo = true;

    [ObservableProperty]
    private bool showPercent = true;

    [ObservableProperty]
    private bool fadeOut = true;

    [ObservableProperty]
    private bool reportFromBackgroundThread;

    [ObservableProperty]
    private string log = string.Empty;

    [RelayCommand]
    private async Task ShowSplash()
    {
        Log = string.Empty;
        SplashProgress.Report("Starting", 0);

        var splash = SplashWindow.Show(new SplashOptions
        {
            Title = SplashTitle,
            Version = typeof(SplashWindowViewModel).Assembly.GetName().Version,
            Logo = ShowLogo
                ? new BitmapImage(new Uri("pack://application:,,,/Atc.Wpf.Sample;component/Assets/atc.png", UriKind.Absolute))
                : null,
            ShowPercent = ShowPercent,
            FadeOutDuration = FadeOut ? TimeSpan.FromMilliseconds(200) : TimeSpan.Zero,
        });

        SplashProgress.Reported += OnReported;

        try
        {
            for (var i = 0; i < Steps.Length; i++)
            {
                var step = Steps[i];
                var percent = (i + 1) * 100d / Steps.Length;

                if (ReportFromBackgroundThread)
                {
                    await Task.Run(() => SplashProgress.Report(step, percent)).ConfigureAwait(true);
                }
                else
                {
                    SplashProgress.Report(step, percent);
                }

                await Task.Delay(700).ConfigureAwait(true);
            }
        }
        finally
        {
            SplashProgress.Reported -= OnReported;
            splash.Close();
        }
    }

    private void OnReported(
        object? sender,
        SplashProgressEventArgs e)
    {
        var line = $"{DateTime.Now:HH:mm:ss.fff}  {e.Message} ({e.Percent:0} %), thread {Environment.CurrentManagedThreadId}";
        _ = Application.Current.Dispatcher.BeginInvoke(() => Log += line + Environment.NewLine);
    }
}