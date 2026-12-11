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
/// An image drawn with a solid colour is made once per icon, colour and em-size and shared by every binding.
/// </remarks>
public sealed class FontIconImageSourceValueConverter : MarkupExtension, IValueConverter
{
    private const int MaxCachedImages = 512;

    private static readonly ConcurrentDictionary<(Enum Icon, Color Color, double EmSize), ImageSource> CachedImages = new();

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
        var (brush, emSize) = FontIconConverterParameter.Resolve(
            parameter,
            DefaultBrush,
            DefaultEmSize);

        // Only a solid colour is a reliable cache key; another brush is drawn each time.
        if (value is not Enum icon ||
            brush is not SolidColorBrush solidBrush)
        {
            return CreateImageSource(value, brush, emSize);
        }

        var key = (icon, solidBrush.Color, emSize);
        if (CachedImages.TryGetValue(key, out var cached))
        {
            return cached;
        }

        var image = CreateImageSource(value, brush, emSize);
        if (image is null)
        {
            return null;
        }

        if (CachedImages.Count >= MaxCachedImages)
        {
            CachedImages.Clear();
        }

        return CachedImages.GetOrAdd(key, image);
    }

    /// <inheritdoc />
    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException("This is a OneWay converter.");

    private static ImageSource? CreateImageSource(
        object? value,
        Brush brush,
        double emSize)
        => value switch
        {
            FontAwesomeRegularType type => ImageAwesomeRegular.CreateImageSource(
                type,
                brush,
                emSize),
            FontAwesomeSolidType type => ImageAwesomeSolid.CreateImageSource(
                type,
                brush,
                emSize),
            FontAwesomeBrandType type => ImageAwesomeBrand.CreateImageSource(
                type,
                brush,
                emSize),
            FontAwesomeRegular7Type type => ImageAwesomeRegular7.CreateImageSource(
                type,
                brush,
                emSize),
            FontAwesomeSolid7Type type => ImageAwesomeSolid7.CreateImageSource(
                type,
                brush,
                emSize),
            FontAwesomeBrand7Type type => ImageAwesomeBrand7.CreateImageSource(
                type,
                brush,
                emSize),
            FontBootstrapType bootstrapType => ImageBootstrap.CreateImageSource(
                bootstrapType,
                brush,
                emSize),
            IcoFontType icoFontType => ImageIcoFont.CreateImageSource(
                icoFontType,
                brush,
                emSize),
            FontMaterialDesignType materialDesignType => ImageMaterialDesign.CreateImageSource(
                materialDesignType,
                brush,
                emSize),
            FontWeatherType weatherType => ImageWeather.CreateImageSource(
                weatherType,
                brush,
                emSize),
            _ => null,
        };
}