namespace Atc.Wpf.Sample.SamplesWpfComponents.Progressing;

public sealed partial class SplashWindowViewModel : ViewModelBase
{
    private const string BuildingTheMainWindow = "Building the main window";
    private const string SampleFolder = "pack://application:,,,/Atc.Wpf.Sample;component/SamplesWpfComponents/Progressing/";

    private static readonly Uri SampleLookSource = new(SampleFolder + "SampleSplashLook.xaml", UriKind.Absolute);

    private static readonly string[] Steps =
    [
        "Loading settings",
        "Connecting to the database",
        "Loading the plug-ins",
        BuildingTheMainWindow,
        "Ready",
    ];

    private static readonly Lazy<ImageSource> LogoImage = new(() => Frozen(new BitmapImage(new Uri("pack://application:,,,/Atc.Wpf.Sample;component/Assets/atc.png", UriKind.Absolute))));
    private static readonly Lazy<ImageSource> RoadImage = new(() => Frozen(new BitmapImage(new Uri("pack://application:,,,/Atc.Wpf.Sample;component/Assets/road.jpg", UriKind.Absolute))));
    private static readonly Lazy<ImageSource> RailsImage = new(() => Frozen((DrawingImage)Load(new Uri(SampleFolder + "SamplePictures.xaml", UriKind.Absolute), "SampleRailsPicture")));

    [PropertyDisplay("Look", "Look", 1)]
    [ObservableProperty]
    private SplashLookChoice look = SplashLookChoice.Hero;

    [PropertyDisplay("Title", "Look", 2)]
    [ObservableProperty]
    private string splashTitle = "Atc.Wpf Sample";

    [PropertyDisplay("Overline", "Look", 3)]
    [ObservableProperty]
    private string overline = "ATC.NET · WPF";

    [PropertyDisplay("Tagline", "Look", 4)]
    [ObservableProperty]
    private string tagline = "Controls for desktop apps";

    [PropertyDisplay("Badge", "Look", 5)]
    [ObservableProperty]
    private string badge = "PREVIEW";

    [PropertyDisplay("Footer", "Look", 6)]
    [ObservableProperty]
    private string footer = string.Empty;

    [PropertyDisplay("Logo", "Look", 7)]
    [ObservableProperty]
    private bool showLogo = true;

    [PropertyDisplay("Picture", "Look", 8)]
    [ObservableProperty]
    private SplashPictureChoice picture = SplashPictureChoice.RailsDrawing;

    [PropertyDisplay("Background", "Look", 9)]
    [ObservableProperty]
    private SplashBackgroundChoice background = SplashBackgroundChoice.LookDefault;

    [PropertyDisplay("Accent", "Look", 10)]
    [ObservableProperty]
    private SplashAccentChoice accent = SplashAccentChoice.LookDefault;

    [PropertyDisplay("Own thread", "Start-up", 1)]
    [ObservableProperty]
    private bool ownThread = true;

    [PropertyDisplay("Block the UI thread 3 s", "Start-up", 2)]
    [ObservableProperty]
    private bool blockUiThread = true;

    [PropertyDisplay("Show the percent", "Start-up", 3)]
    [ObservableProperty]
    private bool showPercent = true;

    [PropertyDisplay("Report from a worker", "Start-up", 4)]
    [ObservableProperty]
    private bool reportFromBackgroundThread;

    [PropertyDisplay("Fade in", "Motion", 1)]
    [ObservableProperty]
    private TimeSpan fadeIn = TimeSpan.FromMilliseconds(300);

    [PropertyDisplay("Smooth progress", "Motion", 2)]
    [ObservableProperty]
    private bool smoothProgress = true;

    [PropertyDisplay("Animate the picture", "Motion", 3)]
    [ObservableProperty]
    private bool animatePicture = true;

    [PropertyDisplay("Minimum display time", "Motion", 4)]
    [ObservableProperty]
    private TimeSpan minimumDisplayTime = TimeSpan.FromSeconds(1.5);

    [PropertyDisplay("Fade out", "Motion", 5)]
    [ObservableProperty]
    private bool fadeOut = true;

    [ObservableProperty]
    private string log = string.Empty;

    /// <summary>
    /// The sample's own look, as SplashOptions.LookSource loads it.
    /// </summary>
    public static Style LoadSampleLook()
        => (Style)Load(SampleLookSource, typeof(SplashView));

    /// <summary>
    /// Shows the settings on a view of the gallery. A value left at the look's default is cleared, so the look's own
    /// shows.
    /// </summary>
    public void ApplyTo(SplashView view)
    {
        ArgumentNullException.ThrowIfNull(view);

        view.Title = SplashTitle;
        view.VersionText = $"Version {Version.ToString(3)}";
        view.Message = "Loading the plug-ins";
        view.Percent = 60;
        view.IsIndeterminate = !ShowPercent;
        view.IsMotionEnabled = true;
        view.AnimatePicture = AnimatePicture;

        SetOrClear(view, SplashView.OverlineProperty, NullIfEmpty(Overline));
        SetOrClear(view, SplashView.TaglineProperty, NullIfEmpty(Tagline));
        SetOrClear(view, SplashView.BadgeProperty, NullIfEmpty(Badge));
        SetOrClear(view, SplashView.FooterProperty, NullIfEmpty(Footer));
        SetOrClear(view, SplashView.LogoProperty, ShowLogo ? LogoImage.Value : null);
        SetOrClear(view, SplashView.PictureProperty, CreatePicture());
        SetOrClear(view, Control.BackgroundProperty, CreateBackground());
        SetOrClear(view, SplashView.AccentProperty, CreateAccent());
    }

    private static Version Version
        => typeof(SplashWindowViewModel).Assembly.GetName().Version ?? new Version(1, 0, 0);

    [RelayCommand]
    private async Task ShowSplash()
    {
        Log = string.Empty;
        SplashProgress.Report("Starting", 0);

        var options = CreateOptions();
        SplashHandle? handle = null;
        SplashWindow? window = null;

        if (OwnThread)
        {
            handle = SplashWindow.ShowOnOwnThread(options);
        }
        else
        {
            window = SplashWindow.Show(options);
        }

        SplashProgress.Reported += OnReported;

        try
        {
            await RunPretendStartUp().ConfigureAwait(true);
        }
        finally
        {
            SplashProgress.Reported -= OnReported;
            handle?.Close();
            window?.Close();
        }
    }

    private async Task RunPretendStartUp()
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

            if (BlockUiThread && string.Equals(step, BuildingTheMainWindow, StringComparison.Ordinal))
            {
                BuildASlowMainWindow();
            }

            await Task.Delay(700).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// A main window that takes long to build: the UI thread can do nothing else meanwhile. A splash on its own thread
    /// keeps moving; one on this thread stands still until it is free again.
    /// </summary>
    private static void BuildASlowMainWindow()
        => Thread.Sleep(TimeSpan.FromSeconds(3));

    private static object Load(
        Uri source,
        object key)
    {
        var dictionary = new ResourceDictionary { Source = source };
        return dictionary[key];
    }

    private SplashOptions CreateOptions()
        => new()
        {
            Title = SplashTitle,
            Version = Version,
            Logo = ShowLogo ? LogoImage.Value : null,
            Look = Look switch
            {
                SplashLookChoice.Card => SplashLook.Card,
                SplashLookChoice.Side => SplashLook.Side,
                SplashLookChoice.Minimal => SplashLook.Minimal,
                _ => SplashLook.Hero,
            },
            LookSource = Look == SplashLookChoice.SampleCustomLook ? SampleLookSource : null,
            Overline = NullIfEmpty(Overline),
            Tagline = NullIfEmpty(Tagline),
            Badge = NullIfEmpty(Badge),
            Footer = NullIfEmpty(Footer),
            Picture = CreatePicture(),
            Background = CreateBackground(),
            Accent = CreateAccent(),
            ShowPercent = ShowPercent,
            FadeInDuration = FadeIn,
            SmoothProgress = SmoothProgress,
            AnimatePicture = AnimatePicture,
            MinimumDisplayTime = MinimumDisplayTime,
            FadeOutDuration = FadeOut ? TimeSpan.FromMilliseconds(250) : TimeSpan.Zero,
        };

    private ImageSource? CreatePicture()
        => Picture switch
        {
            SplashPictureChoice.RailsDrawing => RailsImage.Value,
            SplashPictureChoice.RoadPhoto => RoadImage.Value,
            _ => null,
        };

    private Brush? CreateBackground()
        => Background switch
        {
            SplashBackgroundChoice.NightSky => Gradient(Color.FromRgb(0x14, 0x1A, 0x33), Color.FromRgb(0x3B, 0x3F, 0x8C)),
            SplashBackgroundChoice.Brand => Gradient(Color.FromRgb(0x77, 0x6B, 0xE7), Color.FromRgb(0x1E, 0xC8, 0xA5)),
            SplashBackgroundChoice.Sunrise => Gradient(Color.FromRgb(0xFF, 0x9A, 0x5A), Color.FromRgb(0xE8, 0x4A, 0x7A)),
            _ => null,
        };

    private Brush? CreateAccent()
        => Accent switch
        {
            SplashAccentChoice.Violet => Frozen(new SolidColorBrush(Color.FromRgb(0x77, 0x6B, 0xE7))),
            SplashAccentChoice.Teal => Frozen(new SolidColorBrush(Color.FromRgb(0x1E, 0xC8, 0xA5))),
            SplashAccentChoice.Orange => Frozen(new SolidColorBrush(Color.FromRgb(0xFF, 0x8C, 0x1A))),
            _ => null,
        };

    private static LinearGradientBrush Gradient(
        Color from,
        Color to)
        => Frozen(new LinearGradientBrush(from, to, new Point(0, 0), new Point(1, 1)));

    private static T Frozen<T>(T value)
        where T : Freezable
    {
        value.Freeze();
        return value;
    }

    private static string? NullIfEmpty(string? text)
        => string.IsNullOrWhiteSpace(text) ? null : text;

    private static void SetOrClear(
        DependencyObject target,
        DependencyProperty property,
        object? value)
    {
        if (value is null)
        {
            target.ClearValue(property);
        }
        else
        {
            target.SetValue(property, value);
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