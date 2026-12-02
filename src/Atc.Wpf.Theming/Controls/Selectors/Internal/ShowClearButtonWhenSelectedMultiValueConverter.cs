namespace Atc.Wpf.Theming.Controls.Selectors.Internal;

/// <summary>
/// MultiValueConverter: whether a selector shows its clear button: [0] the clear button is wanted, [1] the selected
/// key, [2] the <see cref="DropDownFirstItemType"/>. A "please select" or blank first item stands for no selection,
/// so with it selected there is nothing to clear.
/// </summary>
internal sealed class ShowClearButtonWhenSelectedMultiValueConverter : IMultiValueConverter
{
    public static readonly ShowClearButtonWhenSelectedMultiValueConverter Instance = new();

    public object Convert(
        object[] values,
        Type targetType,
        object parameter,
        CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Length < 2 || values[0] is not true || values[1] is not string { Length: > 0 } key)
        {
            return false;
        }

        return values.Length < 3 ||
               values[2] is not DropDownFirstItemType firstItemType ||
               firstItemType == DropDownFirstItemType.None ||
               !string.Equals(
                   key,
                   ((int)firstItemType).ToString(GlobalizationConstants.EnglishCultureInfo),
                   StringComparison.Ordinal);
    }

    public object[] ConvertBack(
        object value,
        Type[] targetTypes,
        object parameter,
        CultureInfo culture)
        => throw new NotSupportedException("This is a one-way converter.");
}