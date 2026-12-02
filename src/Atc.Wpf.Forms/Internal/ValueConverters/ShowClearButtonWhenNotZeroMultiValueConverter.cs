namespace Atc.Wpf.Forms.Internal.ValueConverters;

/// <summary>
/// MultiValueConverter: whether a number box shows its clear button: [0] the clear button is wanted, [1] the number.
/// Clearing such a box gives 0, so at 0 (or with no number) there is nothing to clear and the button is hidden.
/// </summary>
internal sealed class ShowClearButtonWhenNotZeroMultiValueConverter : IMultiValueConverter
{
    public static readonly ShowClearButtonWhenNotZeroMultiValueConverter Instance = new();

    public object Convert(
        object[] values,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(values);

        var show = values.Length > 0 && values[0] is true;
        var number = values.Length > 1 ? values[1] : null;
        var notZero = number switch
        {
            decimal d => d != 0m,
            int i => i != 0,
            double x => !x.IsZero(),
            _ => false,
        };

        return show && notZero;
    }

    public object[] ConvertBack(
        object value,
        Type[] targetTypes,
        object parameter,
        CultureInfo culture)
        => throw new NotSupportedException("This is a one-way converter.");
}