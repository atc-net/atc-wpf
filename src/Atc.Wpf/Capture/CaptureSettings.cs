namespace Atc.Wpf.Capture;

/// <summary>
/// Configuration settings for a capture operation.
/// </summary>
public sealed class CaptureSettings
{
    /// <summary>
    /// Gets or sets the horizontal DPI for rendering.
    /// Default is 96 (standard WPF DPI): one pixel per device-independent unit.
    /// A value below 1 means the DPI of the captured visual's screen, so the image is as sharp as the screen shows it.
    /// </summary>
    public double DpiX { get; set; } = 96;

    /// <summary>
    /// Gets or sets the vertical DPI for rendering.
    /// Default is 96 (standard WPF DPI): one pixel per device-independent unit.
    /// A value below 1 means the DPI of the captured visual's screen, so the image is as sharp as the screen shows it.
    /// </summary>
    public double DpiY { get; set; } = 96;
}