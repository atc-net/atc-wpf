namespace Atc.Wpf.Components.Progressing;

/// <summary>
/// What a <see cref="SplashWindow"/> shows.
/// </summary>
public sealed class SplashOptions
{
    /// <summary>
    /// Gets or sets the title: the app's name, shown large and as the window's name for UI Automation. The default
    /// is the entry assembly's name.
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
    /// Gets or sets the logo, shown 64 × 64 above the title; none when <see langword="null"/>.
    /// </summary>
    public ImageSource? Logo { get; set; }

    /// <summary>
    /// Gets or sets the width of the splash. The default is 450.
    /// </summary>
    public double Width { get; set; } = 450;

    /// <summary>
    /// Gets or sets the height of the splash. The default is 240.
    /// </summary>
    public double Height { get; set; } = 240;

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
}