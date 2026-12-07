#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Exposes one dot of a <see cref="Carousel"/> to UI Automation as a radio button named "Slide 3", with its position
/// ("3 of 5"). The dot of the slide shown is the selected one, and selecting a dot goes to its slide.
/// </summary>
internal sealed class CarouselIndicatorAutomationPeer : FrameworkElementAutomationPeer, ISelectionItemProvider
{
    public CarouselIndicatorAutomationPeer(CarouselIndicator owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    public bool IsSelected
        => Dot.Index == Dot.Owner.SelectedIndex;

    /// <inheritdoc />
    public IRawElementProviderSimple? SelectionContainer
        => CreatePeerForElement(Dot.Owner) is { } peer
            ? ProviderFromPeer(peer)
            : null;

    private CarouselIndicator Dot => (CarouselIndicator)Owner;

    /// <inheritdoc />
    public override object? GetPattern(PatternInterface patternInterface)
        => patternInterface == PatternInterface.SelectionItem
            ? this
            : base.GetPattern(patternInterface);

    /// <inheritdoc />
    public void Select()
    {
        if (!IsEnabled())
        {
            throw new ElementNotEnabledException();
        }

        Dot.Owner.GoToSlide(Dot.Index);
    }

    /// <inheritdoc />
    public void AddToSelection()
    {
        if (!IsSelected)
        {
            throw new InvalidOperationException("A carousel shows one slide; use Select.");
        }
    }

    /// <inheritdoc />
    public void RemoveFromSelection()
    {
        if (IsSelected)
        {
            throw new InvalidOperationException("A carousel always shows a slide; select another one instead.");
        }
    }

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.RadioButton;

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(CarouselIndicator);

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = System.Windows.Automation.AutomationProperties.GetName(Dot);
        if (!string.IsNullOrEmpty(name))
        {
            return name;
        }

        return string.Format(
            CultureInfo.CurrentCulture,
            Atc.Wpf.Controls.Resources.Miscellaneous.Slide1,
            Dot.Index + 1);
    }

    /// <inheritdoc />
    protected override int GetPositionInSetCore()
        => Dot.Index + 1;

    /// <inheritdoc />
    protected override int GetSizeOfSetCore()
        => Dot.Owner.Items.Count;
}