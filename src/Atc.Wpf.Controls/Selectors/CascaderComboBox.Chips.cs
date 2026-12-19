namespace Atc.Wpf.Controls.Selectors;

/// <content>
/// The chips display mode.
/// </content>
public partial class CascaderComboBox
{
    private readonly MultiSelectChips chips;

    /// <summary>
    /// Gets the panel holding the chips and the "+N" element in <see cref="MultiSelectDisplayMode.Chips"/> mode.
    /// </summary>
    internal MultiSelectChipPanel ChipPanel
        => chips.Panel;

    /// <summary>
    /// Gets the "+N" element (a button showing a small chip; its automation name lists the hidden names).
    /// </summary>
    internal Button OverflowButton
        => chips.OverflowButton;

    /// <summary>
    /// Gets the text of the "+N" chip.
    /// </summary>
    internal string OverflowText
        => chips.OverflowText;

    /// <summary>
    /// Returns the chips (one per key in <see cref="SelectedKeys"/>) of <see cref="MultiSelectDisplayMode.Chips"/> mode.
    /// </summary>
    internal IReadOnlyList<MultiSelectChipItem> GetChipItems()
        => chips.Items;

    /// <summary>
    /// Removes a key without opening the pop-up, as unticking its node does (with its children when linked), raising
    /// <see cref="SelectedKeysChanged"/> once. Does nothing for a disabled node.
    /// </summary>
    internal void RemoveKey(string key)
    {
        if (PartColumns.FindNode(key) is { IsEnabled: false })
        {
            return;
        }

        PartColumns.RemoveKey(key);
    }

    /// <summary>
    /// Returns the automation peers of what the shown chips offer and of the "+N" element.
    /// </summary>
    internal List<AutomationPeer> GetChipAutomationPeers()
        => DisplayMode == MultiSelectDisplayMode.Chips
            ? chips.GetAutomationPeers()
            : [];

    /// <inheritdoc />
    protected override Size MeasureOverride(Size constraint)
    {
        var size = base.MeasureOverride(constraint);
        chips.NameRemoveButtonsIfNeeded();
        return size;
    }

    private static void OnChipsInputChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (CascaderComboBox)d;
        control.chips.Invalidate();
        control.UpdateSummary();
    }

    private MultiSelectChips CreateChips()
        => new(
            this,
            RemoveKey,
            () => SetCurrentValue(IsDropDownOpenProperty, !IsDropDownOpen),
            () => SetCurrentValue(IsDropDownOpenProperty, true));

    private void UpdateChips()
        => chips.Update(
            PartSummaryHost,
            summaryTextBlock,
            DisplayMode == MultiSelectDisplayMode.Chips,
            GetTickedChips,
            ChipTemplate,
            ChipsWrap,
            MaxVisibleChips);

    private List<(string Key, string Text, bool CanRemove)> GetTickedChips()
        => ((IEnumerable<string>?)SelectedKeys ?? [])
            .Select(key => (Key: key, Text: GetDisplayText(key), CanRemove: PartColumns.FindNode(key)?.IsEnabled ?? true))
            .ToList();

    private bool RemoveLastChip()
        => chips.RemoveLast();
}