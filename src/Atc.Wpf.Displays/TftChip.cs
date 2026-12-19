namespace Atc.Wpf.Displays;

/// <summary>
/// Specifies the controller chip of a colour TFT display module that <see cref="TftController"/> emulates.
/// </summary>
public enum TftChip
{
    /// <summary>
    /// ST7735: 132 x 162 RAM, the chip of the 1.8 inch 128 x 160, 1.44 inch 128 x 128 and 0.96 inch 80 x 160 modules.
    /// </summary>
    St7735,

    /// <summary>
    /// ST7789: 240 x 320 RAM, the chip of the 240 x 320, 240 x 240 and 1.14 inch 135 x 240 modules.
    /// </summary>
    St7789,

    /// <summary>
    /// ILI9341: 240 x 320 RAM, the chip of the 2.4 inch and 2.8 inch 240 x 320 modules.
    /// </summary>
    Ili9341,

    /// <summary>
    /// GC9A01 (GC9A01A): 240 x 240 RAM, the chip of the 1.28 inch round 240 x 240 modules. The display shows the whole square RAM;
    /// the round glass of the module hides its corners.
    /// </summary>
    Gc9a01,

    /// <summary>
    /// ST7796S: 320 x 480 RAM, the chip of 3.5 inch and 4.0 inch 320 x 480 modules.
    /// </summary>
    St7796,

    /// <summary>
    /// ILI9488: 320 x 480 RAM, the chip of 3.5 inch 320 x 480 modules. Over SPI it takes 18 bits per pixel (three bytes a pixel).
    /// </summary>
    Ili9488,
}