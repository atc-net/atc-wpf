#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.Selectors;

/// <summary>
/// The chips of a multi-select drop-down (<see cref="MultiSelectComboBox"/>, <see cref="TreeSelectComboBox"/>,
/// <see cref="CascaderComboBox"/> and <see cref="MultiColumnComboBox"/>) in <see cref="MultiSelectDisplayMode.Chips"/>
/// mode: one chip per ticked item, and a "+N" element for the chips that are not shown.
/// </summary>
internal sealed class MultiSelectChips
{
    /// <summary>
    /// In one-line chips mode, no more chip elements than this are created (more never fit on one line).
    /// </summary>
    private const int MaxOneLineChipElements = 100;

    private readonly UIElement owner;
    private readonly Action<string> removeKey;
    private readonly Action toggleDropDown;
    private readonly Action openDropDown;
    private readonly List<MultiSelectChipItem> items = [];
    private readonly DataDisplay.Chip overflowChip;
    private string? signature;
    private int lastOverflowHidden = -1;
    private bool areRemoveButtonsNamed = true;

    /// <summary>
    /// Initializes a new instance of the <see cref="MultiSelectChips"/> class.
    /// </summary>
    /// <param name="owner">The drop-down; its automation peer is told when the chips change.</param>
    /// <param name="removeKey">Unticks a key, for a chip's remove button and Backspace.</param>
    /// <param name="toggleDropDown">Opens or closes the pop-up, for a press on a chip.</param>
    /// <param name="openDropDown">Opens the pop-up, for a click on the "+N" element.</param>
    public MultiSelectChips(
        UIElement owner,
        Action<string> removeKey,
        Action toggleDropDown,
        Action openDropDown)
    {
        this.owner = owner;
        this.removeKey = removeKey;
        this.toggleDropDown = toggleDropDown;
        this.openDropDown = openDropDown;

        overflowChip = MultiSelectChipParts.CreateOverflowChip();
        OverflowButton = MultiSelectChipParts.CreateOverflowButton(overflowChip, new Thickness(0, 1, 0, 1));
        OverflowButton.Click += OnOverflowClick;

        Panel = new MultiSelectChipPanel
        {
            UpdateOverflow = OnUpdateOverflow,
        };
        Panel.Children.Add(OverflowButton);
    }

    /// <summary>
    /// Gets the panel holding the chips and the "+N" element.
    /// </summary>
    public MultiSelectChipPanel Panel { get; }

    /// <summary>
    /// Gets the "+N" element (a button showing a small chip; its automation name lists the hidden names).
    /// </summary>
    public Button OverflowButton { get; }

    /// <summary>
    /// Gets the text of the "+N" chip.
    /// </summary>
    public string OverflowText
        => overflowChip.Content as string ?? string.Empty;

    /// <summary>
    /// Gets the items of the chips, one per ticked item.
    /// </summary>
    public IReadOnlyList<MultiSelectChipItem> Items
        => items;

    /// <summary>
    /// Gets how many times the chips were built (for change-storm tests).
    /// </summary>
    public int RebuildCount { get; private set; }

    /// <summary>
    /// Makes the next <see cref="Update"/> build the chips again, also when the ticked items are the same (their look
    /// or texts changed).
    /// </summary>
    public void Invalidate()
        => signature = null;

    /// <summary>
    /// Shows the chips in the drop-down's box in chips mode, and the summary text otherwise; the chips are built again
    /// only when the ticked items, their texts or what can be removed changed since the last time.
    /// </summary>
    /// <param name="host">The box's content host.</param>
    /// <param name="summary">The summary text shown when not in chips mode.</param>
    /// <param name="isChipsMode">Whether the drop-down is in <see cref="MultiSelectDisplayMode.Chips"/> mode.</param>
    /// <param name="getTicked">The ticked items in display order; read only in chips mode.</param>
    /// <param name="chipTemplate">The app's chip template, or <see langword="null"/> for the built-in chip.</param>
    /// <param name="wrap">Whether the chips wrap over several lines.</param>
    /// <param name="maxVisible">The most chips shown on one line, or <see langword="null"/> for as many as fit.</param>
    public void Update(
        ContentPresenter host,
        TextBlock summary,
        bool isChipsMode,
        Func<IReadOnlyList<(string Key, string Text, bool CanRemove)>> getTicked,
        DataTemplate? chipTemplate,
        bool wrap,
        int? maxVisible)
    {
        host.IsHitTestVisible = isChipsMode;
        var content = isChipsMode ? (object)Panel : summary;
        if (!ReferenceEquals(host.Content, content))
        {
            host.Content = content;
        }

        if (!isChipsMode)
        {
            if (items.Count > 0)
            {
                items.Clear();
                Panel.ClearChips();
                signature = null;
            }

            return;
        }

        var ticked = getTicked();
        var newSignature = string.Join(
            "\u001f",
            ticked.Select(x => x.Key + "\u001e" + x.Text + "\u001e" + (x.CanRemove ? "1" : "0")));
        if (string.Equals(newSignature, signature, StringComparison.Ordinal))
        {
            return;
        }

        signature = newSignature;
        RebuildCount++;
        items.Clear();
        items.AddRange(ticked.Select(x => new MultiSelectChipItem(x.Key, x.Text, x.CanRemove, removeKey)));

        Panel.ClearChips();
        var elementCount = wrap
            ? items.Count
            : System.Math.Min(items.Count, maxVisible is { } max ? System.Math.Max(0, max) : MaxOneLineChipElements);
        for (var i = 0; i < elementCount; i++)
        {
            Panel.AddChip(CreateChipElement(items[i], chipTemplate));
        }

        lastOverflowHidden = -1;
        Panel.IsWrapping = wrap;
        Panel.MaxVisibleChips = maxVisible;
        Panel.TotalCount = items.Count;
        areRemoveButtonsNamed = MultiSelectChipParts.NameRemoveButtons(Panel);

        if (UIElementAutomationPeer.FromElement(owner) is { } peer)
        {
            peer.ResetChildrenCache();
        }
    }

    /// <summary>
    /// Names the remove buttons of chips that had no template when they were built (call it when the owner is
    /// measured).
    /// </summary>
    public void NameRemoveButtonsIfNeeded()
    {
        if (!areRemoveButtonsNamed)
        {
            areRemoveButtonsNamed = MultiSelectChipParts.NameRemoveButtons(Panel);
        }
    }

    /// <summary>
    /// Returns the automation peers of what the shown chips offer: the remove buttons of the built-in chips, the
    /// elements of chips from the app's template, and the "+N" element when chips are hidden.
    /// </summary>
    /// <returns>The peers, in display order.</returns>
    public List<AutomationPeer> GetAutomationPeers()
    {
        var peers = new List<AutomationPeer>();
        NameRemoveButtonsIfNeeded();

        var chipCount = Panel.ChipCount;
        for (var i = 0; i < Panel.VisibleCount && i < chipCount; i++)
        {
            var element = Panel.Children[i];
            if (element is DataDisplay.Chip chip)
            {
                if (chip.CanRemove &&
                    chip.Template?.FindName("PART_RemoveButton", chip) is Button removeButton &&
                    UIElementAutomationPeer.CreatePeerForElement(removeButton) is { } removePeer)
                {
                    peers.Add(removePeer);
                }
            }
            else if (UIElementAutomationPeer.CreatePeerForElement(element) is { } elementPeer)
            {
                peers.Add(elementPeer);
            }
            else if (element is FrameworkElement frameworkElement)
            {
                // A chip from the app's template is a ContentPresenter, which has no peer of its own.
                peers.AddRange(new FrameworkElementAutomationPeer(frameworkElement).GetChildren() ?? []);
            }
        }

        if (Panel.HiddenCount > 0 &&
            UIElementAutomationPeer.CreatePeerForElement(OverflowButton) is { } overflowPeer)
        {
            peers.Add(overflowPeer);
        }

        return peers;
    }

    /// <summary>
    /// Unticks the last chip that can be removed (Backspace in a closed drop-down).
    /// </summary>
    /// <returns><see langword="true"/> when a chip was removed.</returns>
    public bool RemoveLast()
    {
        var last = items.LastOrDefault(x => x.CanRemove);
        if (last is null)
        {
            return false;
        }

        removeKey(last.Key);
        return true;
    }

    private FrameworkElement CreateChipElement(
        MultiSelectChipItem item,
        DataTemplate? chipTemplate)
    {
        if (chipTemplate is not null)
        {
            return new ContentPresenter
            {
                Content = item,
                ContentTemplate = chipTemplate,
                VerticalAlignment = VerticalAlignment.Center,
            };
        }

        var chip = new DataDisplay.Chip
        {
            Variant = ChipVariant.Input,
            Size = ChipSize.Small,
            Content = item.DisplayValue,
            CanRemove = item.CanRemove,
            DataContext = item,
            Focusable = false,
            Padding = new Thickness(6, 0, 2, 0),
            Margin = new Thickness(0, 1, 3, 1),
            VerticalAlignment = VerticalAlignment.Center,
            ToolTip = item.DisplayValue,
        };
        AutomationProperties.SetName(chip, item.DisplayValue);
        chip.RemoveClick += (_, _) => removeKey(item.Key);
        chip.MouseLeftButtonDown += OnChipMouseLeftButtonDown;
        return chip;
    }

    private void OnUpdateOverflow(int hidden)
    {
        if (hidden == lastOverflowHidden)
        {
            return;
        }

        lastOverflowHidden = hidden;
        MultiSelectChipParts.ShowOverflow(overflowChip, OverflowButton, items, hidden);
    }

    private void OnChipMouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        // A press on the chip (not on its remove button, which handles the press itself) opens or closes the pop-up,
        // as a press anywhere else on the box does.
        toggleDropDown();
        e.Handled = true;
    }

    private void OnOverflowClick(
        object sender,
        RoutedEventArgs e)
    {
        openDropDown();
        e.Handled = true;
    }
}