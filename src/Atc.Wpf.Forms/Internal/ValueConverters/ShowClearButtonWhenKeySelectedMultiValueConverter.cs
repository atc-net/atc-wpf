namespace Atc.Wpf.Forms.Internal.ValueConverters;

/// <summary>
/// MultiValueConverter: whether a <see cref="LabelComboBox"/> shows its clear button: [0] the clear button is wanted,
/// [1] the selected key. A "please select" or blank first item stands for no selection, so with it selected there is
/// nothing to clear.
/// </summary>
internal sealed class ShowClearButtonWhenKeySelectedMultiValueConverter : IMultiValueConverter
{
    private static readonly string PleaseSelectKey = DropDownFirstItemTypeHelper
        .GetEnumGuid(DropDownFirstItemType.PleaseSelect)
        .ToString();

    private static readonly string BlankKey = DropDownFirstItemTypeHelper
        .GetEnumGuid(DropDownFirstItemType.Blank)
        .ToString();

    public static readonly ShowClearButtonWhenKeySelectedMultiValueConverter Instance = new();

    public object Convert(
        object[] values,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(values);

        return values.Length >= 2 &&
               values[0] is true &&
               values[1] is string { Length: > 0 } key &&
               !string.Equals(key, PleaseSelectKey, StringComparison.OrdinalIgnoreCase) &&
               !string.Equals(key, BlankKey, StringComparison.OrdinalIgnoreCase);
    }

    public object[] ConvertBack(
        object value,
        Type[] targetTypes,
        object parameter,
        CultureInfo culture)
        => throw new NotSupportedException("This is a one-way converter.");
}