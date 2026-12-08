#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Turns the icon of a segment made from <see cref="Segmented.ItemsSource"/> into something to show: a
/// <see cref="Geometry"/> becomes a line icon in the 24 x 24 box (drawn as the built-in icons and the icon buttons draw
/// them, in the segment's text colour), an <see cref="ImageSource"/> becomes an image; anything else is shown as it is.
/// The icon is sized to the segment's font size.
/// </summary>
internal sealed class SegmentedIconConverter : IValueConverter
{
    public static readonly SegmentedIconConverter Instance = new();

    public object? Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => value switch
        {
            Geometry geometry => CreateLineIcon(geometry),
            ImageSource image => SizeToFont(new Image { Source = image, Stretch = Stretch.Uniform }),
            _ => value,
        };

    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException();

    private static Viewbox CreateLineIcon(Geometry geometry)
    {
        var path = new System.Windows.Shapes.Path
        {
            Width = 24,
            Height = 24,
            Data = geometry,
            StrokeThickness = 2,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            StrokeLineJoin = PenLineJoin.Round,
        };

        // The text colour of the segment, which changes when it is selected.
        path.SetBinding(
            Shape.StrokeProperty,
            new Binding
            {
                Path = new PropertyPath(TextElement.ForegroundProperty),
                RelativeSource = RelativeSource.Self,
            });

        return SizeToFont(new Viewbox { Child = path });
    }

    private static T SizeToFont<T>(T element)
        where T : FrameworkElement
    {
        var binding = new Binding
        {
            Path = new PropertyPath(TextElement.FontSizeProperty),
            RelativeSource = RelativeSource.Self,
            Converter = IconSizeConverter.Default,
        };

        element.SetBinding(FrameworkElement.WidthProperty, binding);
        element.SetBinding(FrameworkElement.HeightProperty, binding);
        return element;
    }

    /// <summary>
    /// The icon size for a font size: 16 for the 13 of a medium segment (14 small, 19 large).
    /// </summary>
    private sealed class IconSizeConverter : IValueConverter
    {
        public static readonly IconSizeConverter Default = new();

        public object Convert(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture)
            => value is double fontSize
                ? System.Math.Round(fontSize * 1.25)
                : 16d;

        public object ConvertBack(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture)
            => throw new NotSupportedException();
    }
}