namespace Atc.Wpf.Forms.Internal.ValueConverters;

/// <summary>
/// MultiValueConverter: the top margin (Thickness) that puts a label control's mandatory asterisk or information icon
/// on the line it belongs to: the asterisk beside the label text, the icon beside the input.
/// </summary>
/// <remarks>
/// The parts are placed from the height of the rows they belong to, so they stay on their line whatever the height of
/// the input (Fluent's inputs are taller than Classic's) and whether the validation row is shown.
/// In a horizontal field the label and the input share the first row; in a vertical field the label has the first row
/// and the input the second.
/// Values: the field's <see cref="Orientation"/>, the part's height, the height of the horizontal field's first row,
/// and the heights of the vertical field's label row and input row.
/// Parameter: <see cref="LabelControlHideAreasType.Asterisk"/> or <see cref="LabelControlHideAreasType.Information"/>.
/// </remarks>
[ValueConversion(typeof(double), typeof(Thickness))]
internal sealed class LabelControlMarkerMarginMultiValueConverter : IMultiValueConverter
{
    /// <summary>
    /// The asterisk sits this far below the centre of the label's line, by the middle of the label's letters.
    /// </summary>
    private const double AsteriskBelowLineCenter = 1;

    public static readonly LabelControlMarkerMarginMultiValueConverter Instance = new();

    public object Convert(
        object[] values,
        Type targetType,
        object? parameter,
        CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length < 5 ||
            values[0] is not Orientation orientation)
        {
            return new Thickness(0);
        }

        var partHeight = Height(values[1]);
        var horizontalFieldRow = Height(values[2]);
        var verticalLabelRow = Height(values[3]);
        var verticalFieldRow = Height(values[4]);

        var (rowTop, rowHeight, offset) = parameter is LabelControlHideAreasType.Information
            ? orientation == Orientation.Horizontal
                ? (0d, horizontalFieldRow, 0d)
                : (verticalLabelRow, verticalFieldRow, 0d)
            : orientation == Orientation.Horizontal
                ? (0d, horizontalFieldRow, AsteriskBelowLineCenter)
                : (0d, verticalLabelRow, AsteriskBelowLineCenter);

        var top = rowTop + ((rowHeight - partHeight) / 2) + offset;

        return new Thickness(0, System.Math.Max(0, top), 0, 0);
    }

    public object[] ConvertBack(
        object value,
        Type[] targetTypes,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException("This is a OneWay converter.");

    private static double Height(object? value)
        => value is double height && double.IsFinite(height)
            ? height
            : 0;
}