namespace Atc.Wpf.Displays;

/// <summary>
/// The target of <see cref="DisplayRasterizer"/>: writes pixels of a frame buffer, which clips them to its size.
/// </summary>
internal interface IPixelSink
{
    /// <summary>
    /// Sets one pixel; returns true when it changed.
    /// </summary>
    bool Plot(
        long x,
        long y);

    /// <summary>
    /// Fills a rectangle; returns true when a pixel changed.
    /// </summary>
    bool Fill(
        long x,
        long y,
        long width,
        long height);
}