namespace Atc.Wpf.Capture;

/// <summary>
/// Configuration settings for a capture operation.
/// </summary>
public sealed class CaptureSettings
{
    /// <summary>
    /// Gets or sets the horizontal DPI for rendering.
    /// A value below 1, the default, means the DPI of the captured visual's screen, so the image is as sharp as the
    /// screen shows it. Set 96 (standard WPF DPI) for one pixel per device-independent unit on any screen.
    /// </summary>
    public double DpiX { get; set; }

    /// <summary>
    /// Gets or sets the vertical DPI for rendering.
    /// A value below 1, the default, means the DPI of the captured visual's screen, so the image is as sharp as the
    /// screen shows it. Set 96 (standard WPF DPI) for one pixel per device-independent unit on any screen.
    /// </summary>
    public double DpiY { get; set; }
}