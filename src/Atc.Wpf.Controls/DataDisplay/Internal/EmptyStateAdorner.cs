#pragma warning disable IDE0130
namespace Atc.Wpf.Controls.DataDisplay;

/// <summary>
/// Lays the <see cref="EmptyState"/> content over the items area. It takes no clicks itself: a text is not hit-test
/// visible, so a click goes through to the control.
/// </summary>
internal sealed class EmptyStateAdorner : Adorner
{
    /// <summary>
    /// The adorner showing each element given as content. A ContentPresenter makes its content its visual child
    /// only when it is laid out, so an element given to two controls has no visual parent yet when the second shows.
    /// </summary>
    private static readonly ConditionalWeakTable<UIElement, EmptyStateAdorner> ElementOwners = new();

    private readonly ContentPresenter presenter;
    private TextBlock? textBlock;

    public EmptyStateAdorner(
        UIElement adornedElement,
        ItemsControl owner)
        : base(adornedElement)
    {
        // Clipped like the adorned element, so it never draws outside a scroll viewer around the control.
        IsClipEnabled = true;

        presenter = new ContentPresenter
        {
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(16),
        };
        TextElement.SetFontSize(presenter, 16d);
        presenter.SetResourceReference(TextElement.ForegroundProperty, "AtcApps.Brushes.Gray5");
        AddVisualChild(presenter);

        // The adorner layer is not under the control: take what the content would inherit from it.
        // (An Adorner binds its FlowDirection to the adorned element itself.)
        SetBinding(DataContextProperty, new Binding(nameof(DataContext)) { Source = owner });
        SetBinding(LanguageProperty, new Binding(nameof(Language)) { Source = owner });
    }

    /// <summary>
    /// Gets the presenter of the content.
    /// </summary>
    internal ContentPresenter Presenter => presenter;

    protected override int VisualChildrenCount => 1;

    public void Show(
        object content,
        DataTemplate? template)
    {
        if (template is null && content is string text)
        {
            textBlock ??= new TextBlock
            {
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                IsHitTestVisible = false,
            };
            textBlock.Text = text;

            if (!ReferenceEquals(presenter.Content, textBlock))
            {
                Clear();
                presenter.Content = textBlock;
            }

            return;
        }

        if (ReferenceEquals(presenter.Content, content) && ReferenceEquals(presenter.ContentTemplate, template))
        {
            return;
        }

        if (content is UIElement element && IsShownElsewhere(element))
        {
            TraceOnce.Warn(
                $"emptystate:shared:{content.GetType().FullName}",
                $"EmptyState: the {content.GetType().Name} given as content is shown in another place already (an element in a style is one element for every control using it). Give a text or a ContentTemplate instead.");
            Clear();
            return;
        }

        Clear();
        presenter.ContentTemplate = template;
        presenter.Content = content;

        if (content is UIElement shown)
        {
            ElementOwners.AddOrUpdate(shown, this);
        }
    }

    public void Clear()
    {
        if (presenter.Content is UIElement element &&
            ElementOwners.TryGetValue(element, out var owner) &&
            ReferenceEquals(owner, this))
        {
            _ = ElementOwners.Remove(element);
        }

        presenter.Content = null;
        presenter.ContentTemplate = null;
    }

    private bool IsShownElsewhere(UIElement element)
    {
        if (ElementOwners.TryGetValue(element, out var owner) &&
            !ReferenceEquals(owner, this) &&
            ReferenceEquals(owner.presenter.Content, element))
        {
            return true;
        }

        return VisualTreeHelper.GetParent(element) is { } parent && !ReferenceEquals(parent, presenter);
    }

    protected override Visual GetVisualChild(int index)
        => index == 0
            ? presenter
            : throw new ArgumentOutOfRangeException(nameof(index));

    protected override Size MeasureOverride(Size constraint)
    {
        var size = AdornedElement.RenderSize;
        presenter.Measure(size);
        return size;
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        presenter.Arrange(new Rect(finalSize));
        return finalSize;
    }
}