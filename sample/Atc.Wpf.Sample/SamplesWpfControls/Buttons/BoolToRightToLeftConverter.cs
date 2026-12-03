namespace Atc.Wpf.Sample.SamplesWpfControls.Buttons;

/// <summary>Maps a ticked box to right to left, for trying the icon buttons both ways.</summary>
public sealed class BoolToRightToLeftConverter : IValueConverter
{
    public object Convert(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => value is true ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => Equals(value, FlowDirection.RightToLeft);
}