namespace Atc.Wpf.Components.Flyouts;

/// <summary>
/// Keeps <see cref="Flyout.ParentFontSize"/> and <see cref="FlyoutPresenter.ParentFontSize"/>: the font size of the
/// element a flyout or flyout presenter is placed in, followed from the element it is placed in now.
/// </summary>
/// <remarks>
/// A binding that looks for an element above (<see cref="RelativeSourceMode.FindAncestor"/>) can't serve here: one
/// made while the control is placed nowhere, as a flyout attached to an element is until it opens, fails with a
/// binding error and never looks again, and one that found an element keeps reading it after the control moves.
/// This binding is made again with the element itself as its source each time the control's visual parent changes.
/// </remarks>
internal static class FlyoutParentFontSize
{
    internal static readonly DependencyPropertyKey PropertyKey = DependencyProperty.RegisterAttachedReadOnly(
        "ParentFontSize",
        typeof(double),
        typeof(FlyoutParentFontSize),
        new FrameworkPropertyMetadata(SystemFonts.MessageFontSize));

    private static readonly DependencyProperty SourceProperty = DependencyProperty.RegisterAttached(
        "ParentFontSizeSource",
        typeof(double),
        typeof(FlyoutParentFontSize),
        new PropertyMetadata(SystemFonts.MessageFontSize, OnSourceChanged));

    /// <summary>
    /// Follows the font size of the element <paramref name="control"/> is placed in now, or the system's message font
    /// size while it is placed nowhere.
    /// </summary>
    /// <param name="control">The flyout or flyout presenter, after its visual parent changed.</param>
    internal static void Follow(FrameworkElement control)
    {
        var parent = VisualTreeHelper.GetParent(control);
        while (parent is not null and not FrameworkElement)
        {
            parent = VisualTreeHelper.GetParent(parent);
        }

        if (parent is null)
        {
            BindingOperations.ClearBinding(control, SourceProperty);
            return;
        }

        BindingOperations.SetBinding(
            control,
            SourceProperty,
            new Binding
            {
                Source = parent,
                Path = new PropertyPath(TextElement.FontSizeProperty),
                Mode = BindingMode.OneWay,
            });
    }

    private static void OnSourceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => d.SetValue(PropertyKey, e.NewValue);
}