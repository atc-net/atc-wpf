namespace Atc.Wpf.Controls.Navigation;

/// <summary>
/// Exposes a <see cref="NavigationViewItem"/> to UI Automation as a selectable, invokable list item; an item with child
/// items can be expanded and collapsed too.
/// </summary>
public class NavigationViewItemAutomationPeer : ButtonBaseAutomationPeer, IInvokeProvider, ISelectionItemProvider, IExpandCollapseProvider
{
    /// <summary>
    /// What GetPositionInSet and GetSizeOfSet give when AutomationProperties sets nothing.
    /// </summary>
    private const int NotSet = -1;

    /// <summary>Initializes a new instance of the <see cref="NavigationViewItemAutomationPeer"/> class.</summary>
    public NavigationViewItemAutomationPeer(NavigationViewItem owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    public bool IsSelected
        => ((NavigationViewItem)Owner).IsSelected;

    /// <inheritdoc />
    public IRawElementProviderSimple? SelectionContainer
        => FindNavigationView((NavigationViewItem)Owner) is { } view &&
           CreatePeerForElement(view) is { } peer
            ? ProviderFromPeer(peer)
            : null;

    /// <inheritdoc />
    /// <remarks><see cref="ExpandCollapseState.LeafNode"/> for an item without child items.</remarks>
    public ExpandCollapseState ExpandCollapseState
    {
        get
        {
            var item = (NavigationViewItem)Owner;
            if (!item.HasMenuItems)
            {
                return ExpandCollapseState.LeafNode;
            }

            return item.IsExpanded
                ? ExpandCollapseState.Expanded
                : ExpandCollapseState.Collapsed;
        }
    }

    /// <inheritdoc />
    /// <remarks>The ExpandCollapse pattern is offered only by an item with child items.</remarks>
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface switch
        {
            PatternInterface.Invoke or PatternInterface.SelectionItem => this,
            PatternInterface.ExpandCollapse when ((NavigationViewItem)Owner).HasMenuItems => this,
            _ => base.GetPattern(patternInterface),
        };

    /// <inheritdoc />
    public void Invoke()
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }

        ((NavigationViewItem)Owner).AutomationInvoke();
    }

    /// <inheritdoc />
    public void Select()
        => Invoke();

    /// <inheritdoc />
    public void AddToSelection()
        => throw new InvalidOperationException("A NavigationView has a single selected item.");

    /// <inheritdoc />
    public void RemoveFromSelection()
        => throw new InvalidOperationException("A NavigationView has a single selected item.");

    /// <inheritdoc />
    public void Expand()
        => SetIsExpanded(isExpanded: true);

    /// <inheritdoc />
    public void Collapse()
        => SetIsExpanded(isExpanded: false);

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(NavigationViewItem);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.ListItem;

    /// <inheritdoc />
    /// <remarks>The item's place among the items it is listed with: its parent's child items, or the view's items or
    /// footer items. A place set with <see cref="AutomationProperties.PositionInSetProperty"/> wins.</remarks>
    protected override int GetPositionInSetCore()
    {
        var position = base.GetPositionInSetCore();
        if (position != NotSet)
        {
            return position;
        }

        var index = ((NavigationViewItem)Owner).GetSiblings().IndexOf((NavigationViewItem)Owner);
        return index >= 0
            ? index + 1
            : position;
    }

    /// <inheritdoc />
    /// <remarks>The number of items the item is listed with. A number set with
    /// <see cref="AutomationProperties.SizeOfSetProperty"/> wins.</remarks>
    protected override int GetSizeOfSetCore()
    {
        var size = base.GetSizeOfSetCore();
        if (size != NotSet)
        {
            return size;
        }

        var siblings = ((NavigationViewItem)Owner).GetSiblings();
        return siblings.Count > 0
            ? siblings.Count
            : size;
    }

    private static NavigationView? FindNavigationView(NavigationViewItem item)
    {
        if (item.OwnerView is { } view)
        {
            return view;
        }

        var current = VisualTreeHelper.GetParent(item);
        while (current is not null and not NavigationView)
        {
            current = VisualTreeHelper.GetParent(current);
        }

        return current as NavigationView;
    }

    private void SetIsExpanded(bool isExpanded)
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }

        var item = (NavigationViewItem)Owner;
        if (!item.HasMenuItems)
        {
            throw new InvalidOperationException("An item without child items can't be expanded or collapsed.");
        }

        item.SetCurrentValue(NavigationViewItem.IsExpandedProperty, isExpanded);
    }
}