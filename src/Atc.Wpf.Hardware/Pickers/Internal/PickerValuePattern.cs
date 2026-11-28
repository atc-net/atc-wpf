namespace Atc.Wpf.Hardware.Pickers.Internal;

/// <summary>
/// The UI Automation Value pattern's <c>SetValue</c> that every hardware picker's automation peer shares.
/// </summary>
internal static class PickerValuePattern
{
    /// <summary>
    /// Selects the item whose first or second key matches <paramref name="value"/> (ignoring case);
    /// an empty value clears the selection.
    /// </summary>
    /// <typeparam name="TItem">The picker's item type.</typeparam>
    /// <param name="peer">The automation peer the value is set through.</param>
    /// <param name="picker">The picker.</param>
    /// <param name="valueProperty">The picker's <c>Value</c> property.</param>
    /// <param name="items">The items the picker currently lists.</param>
    /// <param name="value">The value to select.</param>
    /// <param name="firstKey">Gets the first key an item matches on.</param>
    /// <param name="secondKey">Gets the second key an item matches on.</param>
    /// <param name="refreshAsync">
    /// Refreshes the picker's list. Started when nothing matches, because the list may be older than the
    /// device, window or process asked for, so that a retry finds it.
    /// </param>
    /// <exception cref="ElementNotEnabledException">The picker is disabled.</exception>
    /// <exception cref="ArgumentException">No item matches <paramref name="value"/>.</exception>
    public static void SetValue<TItem>(
        AutomationPeer peer,
        DependencyObject picker,
        DependencyProperty valueProperty,
        IEnumerable<TItem> items,
        string value,
        Func<TItem, string> firstKey,
        Func<TItem, string> secondKey,
        Func<Task> refreshAsync)
        where TItem : class
    {
        if (!peer.IsEnabled())
        {
            throw new ElementNotEnabledException();
        }

        if (string.IsNullOrEmpty(value))
        {
            picker.SetCurrentValue(valueProperty, null);
            return;
        }

        var match = items.FirstOrDefault(item =>
            string.Equals(firstKey(item), value, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(secondKey(item), value, StringComparison.OrdinalIgnoreCase));

        if (match is null)
        {
            // The refresh reports its own errors through the picker's DeviceError event.
            _ = refreshAsync();

            throw new ArgumentException(
                $"No {picker.GetType().Name} item matches the value '{value}'. The list is being refreshed; try again.",
                nameof(value));
        }

        picker.SetCurrentValue(valueProperty, match);
    }
}