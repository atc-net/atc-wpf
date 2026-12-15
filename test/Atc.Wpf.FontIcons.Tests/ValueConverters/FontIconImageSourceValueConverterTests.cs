namespace Atc.Wpf.FontIcons.Tests.ValueConverters;

[Collection("Sequential")]
public sealed class FontIconImageSourceValueConverterTests
{
    private readonly IValueConverter converter = new FontIconImageSourceValueConverter();

    [Fact]
    public void Instance_Is_Not_Null()
        => Assert.NotNull(FontIconImageSourceValueConverter.Instance);

    [Fact]
    public void Convert_Null_ReturnsNull()
        => Assert.Null(converter.Convert(
            value: null,
            targetType: typeof(System.Windows.Media.ImageSource),
            parameter: null,
            culture: CultureInfo.InvariantCulture));

    [Fact]
    public void Convert_NonFontIconType_ReturnsNull()
        => Assert.Null(converter.Convert(
            value: 42,
            targetType: typeof(System.Windows.Media.ImageSource),
            parameter: null,
            culture: CultureInfo.InvariantCulture));

    /// <summary>
    /// Many bindings show the same icon (a toolbar in every row): the image is made once per icon, colour and size.
    /// </summary>
    [StaFact]
    public void Convert_SameIconColorAndSize_ReturnsTheSameImage()
    {
        var icon = Enum.GetValues<FontAwesomeSolid7Type>()[1];

        var first = converter.Convert(icon, typeof(System.Windows.Media.ImageSource), "Red", CultureInfo.InvariantCulture);
        var second = converter.Convert(icon, typeof(System.Windows.Media.ImageSource), "Red", CultureInfo.InvariantCulture);

        Assert.NotNull(first);
        Assert.Same(first, second);
    }

    [StaFact]
    public void Convert_OtherColor_ReturnsAnotherImage()
    {
        var icon = Enum.GetValues<FontAwesomeSolid7Type>()[1];

        var red = converter.Convert(icon, typeof(System.Windows.Media.ImageSource), "Red", CultureInfo.InvariantCulture);
        var blue = converter.Convert(icon, typeof(System.Windows.Media.ImageSource), "Blue", CultureInfo.InvariantCulture);

        Assert.NotNull(red);
        Assert.NotNull(blue);
        Assert.NotSame(red, blue);
    }

    public static TheoryData<Type> IconTypes => new()
    {
        typeof(FontAwesomeSolidType),
        typeof(FontAwesomeRegularType),
        typeof(FontAwesomeBrandType),
        typeof(FontAwesomeSolid7Type),
        typeof(FontAwesomeRegular7Type),
        typeof(FontAwesomeBrand7Type),
        typeof(FontBootstrapType),
        typeof(FontMaterialDesignType),
        typeof(FontWeatherType),
        typeof(IcoFontType),
    };

    /// <summary>
    /// A bitmap made at 96 DPI turns blurry on a display scaled above 100 %; a vector image stays sharp.
    /// </summary>
    [StaTheory]
    [MemberData(nameof(IconTypes))]
    public void Convert_ReturnsAVectorImage(Type iconType)
    {
        ArgumentNullException.ThrowIfNull(iconType);

        var icon = Enum.GetValues(iconType).GetValue(1);

        var image = converter.Convert(icon, typeof(ImageSource), "Red", CultureInfo.InvariantCulture);

        Assert.IsType<DrawingImage>(image);
    }

    [StaTheory]
    [InlineData(24d)]
    [InlineData(100d)]
    public void Convert_KeepsTheSizeOfTheBitmapImage(double emSize)
    {
        var image = (ImageSource)converter.Convert(
            FontAwesomeSolidType.Square,
            typeof(ImageSource),
            emSize,
            CultureInfo.InvariantCulture)!;
        var bitmap = (BitmapSource)ImageAwesomeSolid.CreateImageSource(
            FontAwesomeSolidType.Square,
            Brushes.Black,
            emSize);

        Assert.Equal(bitmap.Width, image.Width, 3);
        Assert.Equal(bitmap.Height, image.Height, 3);
    }

    [StaFact]
    public void Convert_OtherSize_ReturnsAnotherImage()
    {
        var small = converter.Convert(FontAwesomeSolidType.Square, typeof(ImageSource), 24d, CultureInfo.InvariantCulture);
        var large = converter.Convert(FontAwesomeSolidType.Square, typeof(ImageSource), 48d, CultureInfo.InvariantCulture);

        Assert.NotNull(small);
        Assert.NotNull(large);
        Assert.NotSame(small, large);
    }

    [StaFact]
    public void Convert_GradientBrush_DrawsWithIt()
    {
        var gradient = new LinearGradientBrush(Colors.Red, Colors.Blue, 0);

        var image = converter.Convert(FontAwesomeSolidType.Square, typeof(ImageSource), gradient, CultureInfo.InvariantCulture);

        Assert.IsType<DrawingImage>(image);
    }

    [Fact]
    public void ConvertBack_Throws_NotSupportedException()
    {
        var exception = Record.Exception(() => converter.ConvertBack(
            value: null,
            targetType: typeof(FontAwesomeSolidType),
            parameter: null,
            culture: CultureInfo.InvariantCulture));

        Assert.IsType<NotSupportedException>(exception);
        Assert.Equal("This is a OneWay converter.", exception.Message);
    }

    [Fact]
    public void Defaults_Match_BuiltInValues()
    {
        try
        {
            FontIconImageSourceValueConverter.ResetToDefaults();
            Assert.Same(System.Windows.Media.Brushes.Black, FontIconImageSourceValueConverter.DefaultBrush);
            Assert.Equal(100.0, FontIconImageSourceValueConverter.DefaultEmSize);
        }
        finally
        {
            FontIconImageSourceValueConverter.ResetToDefaults();
        }
    }

    [Fact]
    public void DefaultBrush_IsSettable()
    {
        try
        {
            FontIconImageSourceValueConverter.DefaultBrush = System.Windows.Media.Brushes.Red;
            Assert.Same(System.Windows.Media.Brushes.Red, FontIconImageSourceValueConverter.DefaultBrush);
        }
        finally
        {
            FontIconImageSourceValueConverter.ResetToDefaults();
        }
    }

    [Fact]
    public void DefaultEmSize_IsSettable()
    {
        try
        {
            FontIconImageSourceValueConverter.DefaultEmSize = 24;
            Assert.Equal(24.0, FontIconImageSourceValueConverter.DefaultEmSize);
        }
        finally
        {
            FontIconImageSourceValueConverter.ResetToDefaults();
        }
    }

    [Fact]
    public void ResetToDefaults_RestoresBuiltInValues()
    {
        FontIconImageSourceValueConverter.DefaultBrush = System.Windows.Media.Brushes.HotPink;
        FontIconImageSourceValueConverter.DefaultEmSize = 42;

        FontIconImageSourceValueConverter.ResetToDefaults();

        Assert.Same(FontIconImageSourceValueConverter.BuiltInDefaultBrush, FontIconImageSourceValueConverter.DefaultBrush);
        Assert.Equal(FontIconImageSourceValueConverter.BuiltInDefaultEmSize, FontIconImageSourceValueConverter.DefaultEmSize);
    }
}