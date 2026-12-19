namespace Atc.Wpf.FontIcons.Tests;

public sealed class ImageIconTests
{
    public static TheoryData<Type> ImageIconTypes => new()
    {
        typeof(ImageAwesomeSolid),
        typeof(ImageAwesomeRegular),
        typeof(ImageAwesomeBrand),
        typeof(ImageAwesomeSolid7),
        typeof(ImageAwesomeRegular7),
        typeof(ImageAwesomeBrand7),
        typeof(ImageBootstrap),
        typeof(ImageMaterialDesign),
        typeof(ImageWeather),
        typeof(ImageIcoFont),
    };

    [StaTheory]
    [MemberData(nameof(ImageIconTypes))]
    public void Rotation_OnAStaticIcon_RotatesTheImage(Type imageType)
    {
        ArgumentNullException.ThrowIfNull(imageType);

        var image = CreateImage(imageType);

        image.SetValue(GetDependencyProperty(imageType, "RotationProperty"), 90d);

        var rotateTransform = Assert.IsType<TransformGroup>(image.RenderTransform)
            .Children
            .OfType<RotateTransform>()
            .Single();
        Assert.Equal(90d, rotateTransform.Angle);
    }

    [StaTheory]
    [MemberData(nameof(ImageIconTypes))]
    public void Source_IsASharedVectorImage(Type imageType)
    {
        ArgumentNullException.ThrowIfNull(imageType);

        var first = (Image)CreateImage(imageType);
        var second = (Image)CreateImage(imageType);
        var foregroundProperty = GetDependencyProperty(imageType, "ForegroundProperty");
        first.SetValue(foregroundProperty, new SolidColorBrush(Colors.Red));
        second.SetValue(foregroundProperty, new SolidColorBrush(Colors.Red));

        Assert.IsType<DrawingImage>(first.Source);
        Assert.Same(first.Source, second.Source);
    }

    [StaFact]
    public void Source_KeepsTheSizeOfTheBitmapImage()
    {
        var image = new ImageAwesomeSolid
        {
            Icon = FontAwesomeSolidType.Square,
            Foreground = Brushes.Red,
        };
        var bitmap = (BitmapSource)ImageAwesomeSolid.CreateImageSource(FontAwesomeSolidType.Square, Brushes.Red);

        Assert.Equal(bitmap.Width, image.Source.Width, 3);
        Assert.Equal(bitmap.Height, image.Source.Height, 3);
    }

    [StaFact]
    public void Source_DrawsTheGlyphWhereTheBitmapImageDid()
    {
        var vector = RenderInkBounds(new ImageAwesomeSolid { Icon = FontAwesomeSolidType.Square, Foreground = Brushes.Red });
        var raster = RenderInkBounds(new Image { Source = ImageAwesomeSolid.CreateImageSource(FontAwesomeSolidType.Square, Brushes.Red) });

        Assert.False(vector.IsEmpty);
        Assert.InRange(System.Math.Abs(vector.Left - raster.Left), 0, 2);
        Assert.InRange(System.Math.Abs(vector.Top - raster.Top), 0, 2);
        Assert.InRange(System.Math.Abs(vector.Right - raster.Right), 0, 2);
        Assert.InRange(System.Math.Abs(vector.Bottom - raster.Bottom), 0, 2);
    }

    [StaFact]
    public void Source_ChangingForeground_UsesTheNewColor()
    {
        var image = new ImageMaterialDesign { Icon = FontMaterialDesignType.Home, Foreground = Brushes.Red };
        var redSource = image.Source;

        image.Foreground = Brushes.Blue;

        Assert.NotSame(redSource, image.Source);
        var drawing = Assert.IsType<DrawingImage>(image.Source).Drawing;
        Assert.Contains(
            EnumerateGlyphRunDrawings(drawing),
            g => g.ForegroundBrush is SolidColorBrush { Color: var c } && c == Colors.Blue);
    }

    /// <summary>
    /// An icon in a themed window, a button or a menu takes the colour of the text around it, as a Font* icon does,
    /// instead of black whatever the theme.
    /// </summary>
    [StaTheory]
    [MemberData(nameof(ImageIconTypes))]
    public void Foreground_NotSet_FollowsTheForegroundAroundIt(Type imageType)
    {
        ArgumentNullException.ThrowIfNull(imageType);

        var foregroundProperty = GetDependencyProperty(imageType, "ForegroundProperty");
        var image = CreateIconImage(imageType);
        _ = new ContentControl { Foreground = Brushes.Red, Content = image };
        var red = CreateIconImage(imageType);
        red.SetValue(foregroundProperty, Brushes.Red);

        Assert.Same(Brushes.Red, image.GetValue(foregroundProperty));
        Assert.Same(red.Source, image.Source);
    }

    [StaTheory]
    [MemberData(nameof(ImageIconTypes))]
    public void Foreground_NotSet_FollowsAChangeOfTheForegroundAroundIt(
        Type imageType)
    {
        ArgumentNullException.ThrowIfNull(imageType);

        var image = CreateIconImage(imageType);
        var host = new ContentControl { Foreground = Brushes.Red, Content = image };

        host.Foreground = Brushes.Blue;

        var drawing = Assert.IsType<DrawingImage>(image.Source).Drawing;
        Assert.Contains(
            EnumerateGlyphRunDrawings(drawing),
            g => g.ForegroundBrush is SolidColorBrush { Color: var c } && c == Colors.Blue);
    }

    [StaTheory]
    [MemberData(nameof(ImageIconTypes))]
    public void Foreground_Set_WinsOverTheForegroundAroundIt(Type imageType)
    {
        ArgumentNullException.ThrowIfNull(imageType);

        var foregroundProperty = GetDependencyProperty(imageType, "ForegroundProperty");
        var image = CreateIconImage(imageType);
        image.SetValue(foregroundProperty, Brushes.Green);
        _ = new ContentControl { Foreground = Brushes.Red, Content = image };

        Assert.Same(Brushes.Green, image.GetValue(foregroundProperty));
    }

    [StaTheory]
    [MemberData(nameof(ImageIconTypes))]
    public void Foreground_NothingAround_IsBlack(Type imageType)
    {
        ArgumentNullException.ThrowIfNull(imageType);

        var image = CreateIconImage(imageType);

        Assert.Same(Brushes.Black, image.GetValue(GetDependencyProperty(imageType, "ForegroundProperty")));
    }

    private static Image CreateIconImage(Type imageType)
    {
        var image = (Image)CreateImage(imageType);
        var iconProperty = GetDependencyProperty(imageType, "IconProperty");
        image.SetValue(iconProperty, Enum.GetValues(iconProperty.PropertyType).GetValue(1));
        return image;
    }

    private static Rect RenderInkBounds(Image image)
    {
        const int size = 64;
        image.Width = size;
        image.Height = size;
        image.Stretch = Stretch.Uniform;
        image.Measure(new Size(size, size));
        image.Arrange(new Rect(0, 0, size, size));

        var target = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
        target.Render(image);

        var pixels = new byte[size * size * 4];
        target.CopyPixels(pixels, size * 4, 0);

        int minX = size, minY = size, maxX = -1, maxY = -1;

        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                if (pixels[(((y * size) + x) * 4) + 3] < 128)
                {
                    continue;
                }

                minX = System.Math.Min(minX, x);
                minY = System.Math.Min(minY, y);
                maxX = System.Math.Max(maxX, x);
                maxY = System.Math.Max(maxY, y);
            }
        }

        return maxX < 0
            ? Rect.Empty
            : new Rect(minX, minY, maxX - minX + 1, maxY - minY + 1);
    }

    private static IEnumerable<GlyphRunDrawing> EnumerateGlyphRunDrawings(
        Drawing drawing)
    {
        switch (drawing)
        {
            case GlyphRunDrawing glyphRunDrawing:
                yield return glyphRunDrawing;
                break;
            case DrawingGroup group:
                foreach (var child in group.Children)
                {
                    foreach (var inner in EnumerateGlyphRunDrawings(child))
                    {
                        yield return inner;
                    }
                }

                break;
        }
    }

    private static FrameworkElement CreateImage(Type imageType)
        => (FrameworkElement)Activator.CreateInstance(imageType)!;

    private static DependencyProperty GetDependencyProperty(
        Type imageType,
        string fieldName)
        => (DependencyProperty)imageType
            .GetField(fieldName, BindingFlags.Public | BindingFlags.Static)!
            .GetValue(null)!;
}