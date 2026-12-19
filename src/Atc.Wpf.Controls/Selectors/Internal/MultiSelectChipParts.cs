#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.Selectors;

/// <summary>
/// The parts of a chip row that the multi-select drop-downs (<see cref="MultiSelectChips"/>) and the
/// <see cref="TokenBox"/> share: the "+N" element and the names of the remove buttons.
/// </summary>
internal static class MultiSelectChipParts
{
    /// <summary>
    /// Creates the small chip that shows "+N".
    /// </summary>
    /// <returns>The chip, which takes no focus and no hits (its button does).</returns>
    public static DataDisplay.Chip CreateOverflowChip()
        => new()
        {
            Size = ChipSize.Small,
            Padding = new Thickness(6, 1, 6, 1),
            Focusable = false,
            IsHitTestVisible = false,
        };

    /// <summary>
    /// Creates the "+N" element: a button that shows the chip and nothing else.
    /// </summary>
    /// <param name="overflowChip">The chip from <see cref="CreateOverflowChip"/>.</param>
    /// <param name="margin">The margin around the button.</param>
    /// <returns>The button; the owner handles its click.</returns>
    public static Button CreateOverflowButton(
        DataDisplay.Chip overflowChip,
        Thickness margin)
        => new()
        {
            Content = overflowChip,
            Template = new ControlTemplate(typeof(Button))
            {
                VisualTree = new FrameworkElementFactory(typeof(ContentPresenter)),
            },
            Focusable = false,
            IsTabStop = false,
            Cursor = Cursors.Hand,
            Margin = margin,
            VerticalAlignment = VerticalAlignment.Center,
        };

    /// <summary>
    /// Shows how many chips are hidden, and names them in the tooltip and to UI Automation.
    /// </summary>
    /// <param name="overflowChip">The "+N" chip.</param>
    /// <param name="overflowButton">The "+N" button.</param>
    /// <param name="items">The items of all chips, in display order; the hidden ones are at the end.</param>
    /// <param name="hidden">How many chips are hidden; 0 or less clears the element.</param>
    public static void ShowOverflow(
        DataDisplay.Chip overflowChip,
        Button overflowButton,
        IReadOnlyList<MultiSelectChipItem> items,
        int hidden)
    {
        if (hidden <= 0)
        {
            overflowChip.Content = string.Empty;
            AutomationProperties.SetName(overflowButton, string.Empty);
            overflowButton.ToolTip = null;
            return;
        }

        var names = items
            .Skip(System.Math.Max(0, items.Count - hidden))
            .Select(x => x.DisplayValue)
            .ToList();

        overflowChip.Content = string.Format(CultureInfo.CurrentCulture, Atc.Wpf.Resources.Miscellaneous.MoreCount1, hidden);
        AutomationProperties.SetName(overflowButton, string.Join(", ", names));
        overflowButton.ToolTip = string.Join(Environment.NewLine, names);
    }

    /// <summary>
    /// Names the remove button of each built-in chip of the panel "Remove {name}".
    /// </summary>
    /// <param name="panel">The panel whose chips are named; chips from an app's template are left alone.</param>
    /// <returns>
    /// <see langword="true"/> when every chip is named; <see langword="false"/> when a chip has no template yet, so
    /// the owner names them again when it is measured.
    /// </returns>
    public static bool NameRemoveButtons(Panel panel)
    {
        var allNamed = true;

        foreach (var chip in panel.Children.OfType<DataDisplay.Chip>())
        {
            if (chip.DataContext is not MultiSelectChipItem item)
            {
                continue;
            }

            if (chip.Template is null)
            {
                allNamed = false;
                continue;
            }

            chip.ApplyTemplate();

            if (chip.Template.FindName("PART_RemoveButton", chip) is Button removeButton)
            {
                AutomationProperties.SetName(
                    removeButton,
                    string.Format(CultureInfo.CurrentCulture, Atc.Wpf.Resources.Miscellaneous.Remove1, item.DisplayValue));
            }
            else
            {
                allNamed = false;
            }
        }

        return allNamed;
    }
}