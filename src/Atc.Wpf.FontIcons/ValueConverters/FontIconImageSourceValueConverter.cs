namespace Atc.Wpf.FontIcons.ValueConverters;

/// <summary>
/// ValueConverter: font-icon enum value (FontAwesome / Bootstrap / IcoFont / Material / Weather)
/// → <see cref="System.Windows.Media.ImageSource"/>. <c>ConverterParameter</c> may be a
/// <see cref="System.Windows.Media.Brush"/> (foreground) or a <see cref="double"/> em-size, also given as a
/// string (<c>ConverterParameter=Red</c>, <c>ConverterParameter=24</c>);
/// otherwise falls back to <see cref="DefaultBrush"/> at <see cref="DefaultEmSize"/>em.
/// </summary>
/// <remarks>
/// Built-in defaults: <c>Brushes.Black</c> at <c>100</c>em. Override via the static properties
/// at application startup to retheme all FontIcon usages library-wide.
/// The image is a vector image in a line-high box at the em-size, so it stays sharp on a display scaled above
/// 100 %. An image drawn with a solid colour is made once per icon, colour and em-size and shared by every binding.
/// </remarks>
public sealed class FontIconImageSourceValueConverter : MarkupExtension, IValueConverter
{
    /// <summary>
    /// Gets a static default instance of <see cref="FontIconImageSourceValueConverter"/>.
    /// </summary>
    public static readonly FontIconImageSourceValueConverter Instance = new();

    /// <summary>The built-in default foreground brush (<c>Brushes.Black</c>).</summary>
    public static readonly Brush BuiltInDefaultBrush = Brushes.Black;

    /// <summary>The built-in default em-size (<c>100</c>).</summary>
    public static readonly double BuiltInDefaultEmSize = 100;

    /// <summary>
    /// Default foreground brush used when <c>ConverterParameter</c> is not a <see cref="Brush"/>.
    /// </summary>
    public static Brush DefaultBrush { get; set; } = BuiltInDefaultBrush;

    /// <summary>
    /// Default em-size used when <c>ConverterParameter</c> is not a <see cref="double"/>.
    /// </summary>
    public static double DefaultEmSize { get; set; } = BuiltInDefaultEmSize;

    /// <summary>Restores <see cref="DefaultBrush"/> and <see cref="DefaultEmSize"/> to their built-in values.</summary>
    public static void ResetToDefaults()
    {
        DefaultBrush = BuiltInDefaultBrush;
        DefaultEmSize = BuiltInDefaultEmSize;
    }

    /// <inheritdoc />
    public override object ProvideValue(IServiceProvider serviceProvider)
        => this;

    /// <inheritdoc />
    public object? Convert(
        object? value,
        Type? targetType,
        object? parameter,
        CultureInfo? culture)
    {
        if (GetGlyph(value) is not { } glyph)
        {
            return null;
        }

        var (brush, emSize) = FontIconConverterParameter.Resolve(
            parameter,
            DefaultBrush,
            DefaultEmSize);

        return FontIconHelper.GetIconImageSource(
            glyph.Typeface,
            glyph.IconChar,
            brush,
            emSize);
    }

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException("This is a OneWay converter.");

    private static (Typeface Typeface, string IconChar)? GetGlyph(object? value)
        => value switch
        {
            FontAwesomeRegularType type => (ImageAwesomeRegular.FontAwesomeRegularTypeface, ToIconChar((int)type)),
            FontAwesomeSolidType type => (ImageAwesomeSolid.FontAwesomeSolidTypeface, ToIconChar((int)type)),
            FontAwesomeBrandType type => (ImageAwesomeBrand.FontAwesomeBrandTypeface, ToIconChar((int)type)),
            FontAwesomeRegular7Type type => (ImageAwesomeRegular7.FontAwesomeRegular7Typeface, ToIconChar((int)type)),
            FontAwesomeSolid7Type type => (ImageAwesomeSolid7.FontAwesomeSolid7Typeface, ToIconChar((int)type)),
            FontAwesomeBrand7Type type => (ImageAwesomeBrand7.FontAwesomeBrand7Typeface, ToIconChar((int)type)),
            FontBootstrapType type => (ImageBootstrap.FontBootstrapTypeface, ToIconChar((int)type)),
            IcoFontType type => (ImageIcoFont.IcoFontTypeface, ToIconChar((int)type)),
            FontMaterialDesignType type => (ImageMaterialDesign.FontMaterialDesignTypeface, ToIconChar((int)type)),
            FontWeatherType type => (ImageWeather.FontWeatherTypeface, ToIconChar((int)type)),
            _ => null,
        };

    private static string ToIconChar(int codePoint)
        => char.ConvertFromUtf32(codePoint);
}