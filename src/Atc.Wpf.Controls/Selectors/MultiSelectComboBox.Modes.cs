// ReSharper disable InvertIf
namespace Atc.Wpf.Controls.Selectors;

/// <content>
/// The chips display mode and the deferred (OK / Cancel) commit mode.
/// </content>
public partial class MultiSelectComboBox
{
    private readonly MultiSelectChips chips;
    private readonly SelectedKeysCleanup selectionCleanup;
    private ObservableCollection<string>? subscribedDisabledKeys;
    private ObservableCollectionEx<string>? draftKeys;
    private bool isCommitRequested;

    /// <summary>
    /// Gets the panel holding the chips and the "+N" element in <see cref="MultiSelectDisplayMode.Chips"/> mode.
    /// </summary>
    internal MultiSelectChipPanel ChipPanel
        => chips.Panel;

    /// <summary>
    /// Gets how many times the chips were rebuilt (for change-storm tests).
    /// </summary>
    internal int ChipRebuildCount
        => chips.RebuildCount;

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
    /// Gets a value indicating whether the pop-up is open with a draft of the ticks (<see cref="MultiSelectCommitMode.Deferred"/>).
    /// </summary>
    internal bool IsDrafting => draftKeys is not null;

    /// <summary>
    /// Returns the chips (one per ticked item, in item order) of <see cref="MultiSelectDisplayMode.Chips"/> mode.
    /// </summary>
    internal IReadOnlyList<MultiSelectChipItem> GetChipItems()
        => chips.Items;

    /// <summary>
    /// Unticks a key without opening the pop-up, raising <see cref="SelectedKeysChanged"/> once. Does nothing for a
    /// disabled key or a key that is not ticked.
    /// </summary>
    internal void RemoveKey(string key)
    {
        if (SelectedKeys is null ||
            !SelectedKeys.Contains(key, StringComparer.Ordinal) ||
            (DisabledKeys?.Contains(key, StringComparer.Ordinal) ?? false))
        {
            return;
        }

        if (draftKeys is null && PartCheckList.GetItem(key) is { } row)
        {
            // The list unticks it and raises one event, which is passed on.
            row.IsChecked = false;
            return;
        }

        var oldKeys = SelectedKeys.ToList();
        SelectedKeys.Remove(key);
        draftKeys?.Remove(key);
        UpdateSummary();
        RaiseSelectedKeysChanged(oldKeys, SelectedKeys.ToList());
    }

    /// <inheritdoc />
    protected override Size MeasureOverride(Size constraint)
    {
        var size = base.MeasureOverride(constraint);
        chips.NameRemoveButtonsIfNeeded();
        return size;
    }

    /// <summary>
    /// Returns the automation peers of what the shown chips offer and of the "+N" element.
    /// </summary>
    internal List<AutomationPeer> GetChipAutomationPeers()
        => DisplayMode == MultiSelectDisplayMode.Chips
            ? chips.GetAutomationPeers()
            : [];

    private static void OnItemsChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (MultiSelectComboBox)d;
        control.UpdateSummary();

        if (control.IsDrafting)
        {
            // The pop-up list cleans only the draft; the real selection drops its stale keys (one event) as well.
            control.selectionCleanup.Request(
                e.OldValue is Dictionary<string, string> oldItems
                    ? new HashSet<string>(oldItems.Keys, StringComparer.Ordinal)
                    : new HashSet<string>(StringComparer.Ordinal));
        }
    }

    /// <summary>
    /// Drops the keys gone from <see cref="Items"/> from the real selection while a deferred draft is open.
    /// </summary>
    private void CleanUpSelection(
        IReadOnlySet<string> oldItemKeys,
        bool canSelectNewItems)
    {
        if (SelectedKeys is not { } target)
        {
            return;
        }

        var oldKeys = target.ToList();
        var newKeys = KeySelectionHelper.GetSelectionAfterItemsChanged(
            oldKeys,
            oldItemKeys,
            Items,
            SelectNewItems && (canSelectNewItems || oldItemKeys.Count == 0),
            MaxSelectionCount);
        if (KeySelectionHelper.SetEquals(oldKeys, newKeys))
        {
            return;
        }

        WriteSelectedKeys(target, newKeys);
        UpdateSummary();
        RaiseSelectedKeysChanged(oldKeys, target.ToList());
    }

    private static void OnChipsInputChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (MultiSelectComboBox)d;
        control.chips.Invalidate();
        control.UpdateSummary();
    }

    private static void OnDisabledKeysChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var control = (MultiSelectComboBox)d;
        if (control.subscribedDisabledKeys is not null)
        {
            CollectionChangedEventManager.RemoveHandler(control.subscribedDisabledKeys, control.OnDisabledKeysCollectionChanged);
        }

        control.subscribedDisabledKeys = e.NewValue as ObservableCollection<string>;

        if (control.subscribedDisabledKeys is not null)
        {
            CollectionChangedEventManager.AddHandler(control.subscribedDisabledKeys, control.OnDisabledKeysCollectionChanged);
        }

        control.UpdateSummary();
    }

    private void OnDisabledKeysCollectionChanged(
        object? sender,
        NotifyCollectionChangedEventArgs e)
        => UpdateSummary();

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
    {
        if (Items is not { } source)
        {
            return [];
        }

        var selected = new HashSet<string>((IEnumerable<string>?)SelectedKeys ?? [], StringComparer.Ordinal);
        var disabled = new HashSet<string>((IEnumerable<string>?)DisabledKeys ?? [], StringComparer.Ordinal);
        return source
            .Where(x => selected.Contains(x.Key))
            .Select(x => (x.Key, Text: x.Value ?? string.Empty, CanRemove: !disabled.Contains(x.Key)))
            .ToList();
    }

    private bool RemoveLastChip()
        => chips.RemoveLast();

    private void ApplyFooterTexts()
    {
        PartOkButton.Content = Atc.Wpf.Resources.Word.Ok;
        PartCancelButton.Content = Atc.Wpf.Resources.Word.Cancel;
    }

    private void BeginDraft()
    {
        var isDeferred = CommitMode == MultiSelectCommitMode.Deferred;
        PartCommitFooter.Visibility = isDeferred ? Visibility.Visible : Visibility.Collapsed;

        if (!isDeferred || draftKeys is not null)
        {
            return;
        }

        draftKeys = new ObservableCollectionEx<string>();
        draftKeys.AddRange((IEnumerable<string>?)SelectedKeys ?? []);
        BindingOperations.ClearBinding(PartCheckList, CheckListBox.SelectedKeysProperty);
        PartCheckList.SetCurrentValue(CheckListBox.SelectedKeysProperty, draftKeys);
    }

    private void EndDraft()
    {
        var commit = isCommitRequested;
        isCommitRequested = false;

        if (draftKeys is null)
        {
            return;
        }

        var draft = draftKeys.ToList();
        draftKeys = null;
        var target = SelectedKeys;
        var oldKeys = target is null ? [] : target.ToList();
        var isChanged = commit && !KeySelectionHelper.SetEquals(oldKeys, draft);
        if (isChanged)
        {
            if (target is null)
            {
                target = new ObservableCollectionEx<string>();
                SetCurrentValue(SelectedKeysProperty, target);
            }

            // Written before the list points back at the real selection, so the list refreshes once.
            WriteSelectedKeys(target, draft);
        }

        // Point the list back at the real selection; this discards the draft.
        Forward(CheckListBox.SelectedKeysProperty, SelectedKeysProperty, BindingMode.TwoWay);

        if (!isChanged || target is null)
        {
            return;
        }

        UpdateSummary();
        RaiseSelectedKeysChanged(oldKeys, target.ToList());
    }

    private void CommitDraftAndClose()
    {
        isCommitRequested = IsDrafting;
        SetCurrentValue(IsDropDownOpenProperty, false);
        isCommitRequested = false;
    }

    private void OnOkClick(
        object sender,
        RoutedEventArgs e)
        => CommitDraftAndClose();

    private void OnCancelClick(
        object sender,
        RoutedEventArgs e)
        => SetCurrentValue(IsDropDownOpenProperty, false);

    private void WriteSelectedKeys(
        ObservableCollection<string> target,
        IReadOnlyList<string> newKeys)
    {
        isWritingSelectedKeys = true;

        try
        {
            KeySelectionHelper.ApplyInPlace(target, newKeys);
        }
        finally
        {
            isWritingSelectedKeys = false;
        }
    }
}