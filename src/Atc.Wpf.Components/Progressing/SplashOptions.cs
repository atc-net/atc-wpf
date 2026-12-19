namespace Atc.Wpf.Components.Progressing;

/// <summary>
/// What a <see cref="SplashWindow"/> shows, and how. Everything is optional: leaving a property out gives the look's
/// own value, and leaving them all out gives the Card look as it has always been.
/// </summary>
public sealed class SplashOptions
{
    /// <summary>
    /// Gets or sets the title: the app's name, shown large and as the window's title and name for UI Automation, so
    /// a UI test that finds the main window by the app's name can find the splash too (its automation id is
    /// <c>SplashWindow</c>). The default is the entry assembly's name.
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the version, shown as "Version 1.8.0" (the revision only when it is not 0).
    /// </summary>
    public Version? Version { get; set; }

    /// <summary>
    /// Gets or sets a version line shown as given, such as "1.8.0-beta.2". It wins over <see cref="Version"/>.
    /// </summary>
    public string? VersionText { get; set; }

    /// <summary>
    /// Gets or sets the logo, shown 64 × 64 above the title in the Card look; none when <see langword="null"/>.
    /// </summary>
    public ImageSource? Logo { get; set; }

    /// <summary>
    /// Gets or sets the width of the splash. The default, <see cref="double.NaN"/>, is the look's own width (Card:
    /// 450); a set value must be positive.
    /// </summary>
    public double Width { get; set; } = double.NaN;

    /// <summary>
    /// Gets or sets the height of the splash. The default, <see cref="double.NaN"/>, is the look's own height (Card:
    /// 240, more when an overline, a tagline and a footer need room); a set value must be positive.
    /// </summary>
    public double Height { get; set; } = double.NaN;

    /// <summary>
    /// Gets or sets a value indicating whether the bar shows the reported percent. The default is
    /// <see langword="true"/>; <see langword="false"/> shows a moving bar, for an app that reports only messages.
    /// </summary>
    public bool ShowPercent { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether the splash stays on top of other windows.
    /// </summary>
    public bool Topmost { get; set; }

    /// <summary>
    /// Gets or sets how long the splash takes to fade out when it closes. The default is 200 ms;
    /// <see cref="TimeSpan.Zero"/> closes it at once, as does Windows' setting to show no animations.
    /// </summary>
    public TimeSpan FadeOutDuration { get; set; } = TimeSpan.FromMilliseconds(200);

    /// <summary>
    /// Gets or sets which of Atc's looks the splash has. The default is <see cref="SplashLook.Card"/>.
    /// <see cref="LookSource"/> wins over it.
    /// </summary>
    public SplashLook Look { get; set; }

    /// <summary>
    /// Gets or sets the address of a XAML resource dictionary with a look of the app's own: an implicit (unkeyed)
    /// style for <see cref="SplashView"/>, such as
    /// <c>pack://application:,,,/MyApp.Ui;component/Splash/MySplashLook.xaml</c>. It wins over <see cref="Look"/>;
    /// one that can't be loaded or holds no such style falls back to <see cref="Look"/> with a trace warning.
    /// </summary>
    public Uri? LookSource { get; set; }

    /// <summary>
    /// Gets or sets a short line above the title, such as the product family.
    /// </summary>
    public string? Overline { get; set; }

    /// <summary>
    /// Gets or sets a line under the title.
    /// </summary>
    public string? Tagline { get; set; }

    /// <summary>
    /// Gets or sets a large picture, raster or vector (<see cref="DrawingImage"/>). The Hero and Side looks show
    /// it; Card and Minimal leave it out.
    /// </summary>
    public ImageSource? Picture { get; set; }

    /// <summary>
    /// Gets or sets what fills the splash: a colour, a gradient, an <see cref="ImageBrush"/> or a
    /// <see cref="DrawingBrush"/>. The default is the look's own.
    /// </summary>
    public Brush? Background { get; set; }

    /// <summary>
    /// Gets or sets the colour of the texts. The default is the look's own.
    /// </summary>
    public Brush? Foreground { get; set; }

    /// <summary>
    /// Gets or sets the colour of the bar and of the title or overline where the look uses it. The default is the
    /// theme's accent colour.
    /// </summary>
    public Brush? Accent { get; set; }

    /// <summary>
    /// Gets or sets what is laid over the picture and the background, under the texts, to keep them readable. The
    /// default is the look's own (a dark gradient in Hero, none in Card).
    /// </summary>
    public Brush? Scrim { get; set; }

    /// <summary>
    /// Gets or sets the title's font. The default is the look's own.
    /// </summary>
    public FontFamily? TitleFontFamily { get; set; }

    /// <summary>
    /// Gets or sets a short corner label, such as "BETA".
    /// </summary>
    public string? Badge { get; set; }

    /// <summary>
    /// Gets or sets a small line at the bottom, such as a copyright.
    /// </summary>
    public string? Footer { get; set; }

    /// <summary>
    /// Gets or sets how long the splash takes to fade in when it shows. The default is <see cref="TimeSpan.Zero"/>.
    /// Only a splash on a thread of its own (<see cref="SplashWindow.ShowOnOwnThread(SplashOptions)"/>) fades in.
    /// </summary>
    public TimeSpan FadeInDuration { get; set; } = TimeSpan.Zero;

    /// <summary>
    /// Gets or sets a value indicating whether the bar glides to each new percent instead of jumping. The default is
    /// <see langword="true"/>. Only a splash on a thread of its own glides.
    /// </summary>
    public bool SmoothProgress { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether the picture drifts slowly while the splash shows. The default is
    /// <see langword="false"/>. Only a splash on a thread of its own moves.
    /// </summary>
    public bool AnimatePicture { get; set; }

    /// <summary>
    /// Gets or sets the shortest time the splash is shown, so a quick start-up never just flashes it. The default
    /// is <see cref="TimeSpan.Zero"/>. Closed earlier, the splash stays in front of the app's windows until its time
    /// is up, then fades out.
    /// </summary>
    public TimeSpan MinimumDisplayTime { get; set; } = TimeSpan.Zero;

    /// <summary>
    /// Gets or sets the look of the app that shows the splash, found on the app's thread; <see langword="null"/>
    /// finds it on the thread that makes the window.
    /// </summary>
    internal Atc.Wpf.Theming.AtcLook? AppLook { get; set; }

    /// <summary>
    /// A copy of these options, for the splash's own thread.
    /// </summary>
    internal SplashOptions Clone()
        => (SplashOptions)MemberwiseClone();
}