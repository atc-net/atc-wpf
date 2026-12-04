namespace Atc.Wpf.Theming.Controls;

/// <summary>
/// The button footer of a dialog box: a bar in the theme's second background with an accent line on top, holding
/// its children in a centered row. Place it with <c>DockPanel.Dock="Bottom"</c> and put the buttons (or a
/// button bar) inside; collapsed buttons take no space.
/// </summary>
/// <example>
/// <code language="xml">
/// &lt;atc:DialogFooter DockPanel.Dock="Bottom"&gt;
///     &lt;Button Content="OK" IsDefault="True" /&gt;
///     &lt;Button Content="Cancel" IsCancel="True" /&gt;
/// &lt;/atc:DialogFooter&gt;
/// </code>
/// </example>
[DefaultStyleKey]
public sealed partial class DialogFooter : ItemsControl
{
    /// <summary>
    /// Gets or sets the space between the children. Default 10.
    /// </summary>
    [DependencyProperty(
        DefaultValue = 10d,
        PropertyChangedCallback = nameof(OnLayoutPropertyChanged))]
    private double spacing;

    /// <summary>
    /// Gets or sets the minimum width given to buttons that set neither <see cref="FrameworkElement.MinWidth"/> nor
    /// <see cref="FrameworkElement.Width"/> on themselves (a value from a style is replaced). Default 90.
    /// </summary>
    [DependencyProperty(DefaultValue = 90d)]
    private double buttonMinWidth;

    /// <summary>
    /// Gets or sets the padding given to buttons that do not set <see cref="Control.Padding"/> on themselves (a value
    /// from a style is replaced). Default 12,0.
    /// </summary>
    [DependencyProperty(DefaultValue = "new Thickness(12, 0, 12, 0)")]
    private Thickness buttonPadding;

    /// <summary>
    /// Identifies the DialogResult attached property: set it on a button in the footer to close the dialog window
    /// with that result when the button is clicked, like OK in a dialog shown with <see cref="Window.ShowDialog"/>.
    /// </summary>
    public static readonly DependencyProperty DialogResultProperty = DependencyProperty.RegisterAttached(
        "DialogResult",
        typeof(bool?),
        typeof(DialogFooter),
        new PropertyMetadata(defaultValue: null, OnDialogResultChanged));

    static DialogFooter()
    {
        OverrideDefaultStyleKey();
        FocusableProperty.OverrideMetadata(typeof(DialogFooter), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));
        IsTabStopProperty.OverrideMetadata(typeof(DialogFooter), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        var panel = new ItemsPanelTemplate(new FrameworkElementFactory(typeof(DialogFooterPanel)));
        panel.Seal();
        ItemsPanelProperty.OverrideMetadata(typeof(DialogFooter), new FrameworkPropertyMetadata(panel));
    }

    /// <summary>
    /// Gets the result the dialog window closes with when <paramref name="element"/> is clicked.
    /// </summary>
    /// <param name="element">The button.</param>
    /// <returns>The dialog result, or <see langword="null"/> when the button does not close the dialog.</returns>
    public static bool? GetDialogResult(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (bool?)element.GetValue(DialogResultProperty);
    }

    /// <summary>
    /// Sets the result the dialog window closes with when <paramref name="element"/> is clicked. The button does not
    /// close the dialog when it has a command (the command decides) or when a click handler marks the click handled.
    /// Outside a dialog shown with <see cref="Window.ShowDialog"/> the click closes nothing.
    /// </summary>
    /// <param name="element">The button.</param>
    /// <param name="value">The dialog result, or <see langword="null"/> to not close the dialog.</param>
    public static void SetDialogResult(
        DependencyObject element,
        bool? value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(DialogResultProperty, value);
    }

    /// <inheritdoc />
    protected override bool IsItemItsOwnContainerOverride(object item)
        => item is UIElement;

    /// <inheritdoc />
    protected override DependencyObject GetContainerForItemOverride()
        => new ContentPresenter();

    /// <inheritdoc />
    protected override void PrepareContainerForItemOverride(
        DependencyObject element,
        object item)
    {
        base.PrepareContainerForItemOverride(element, item);

        if (element is not Button button)
        {
            return;
        }

        if (IsUnset(button, MinWidthProperty) && IsUnset(button, WidthProperty))
        {
            button.SetCurrentValue(MinWidthProperty, ButtonMinWidth);
        }

        if (IsUnset(button, PaddingProperty))
        {
            button.SetCurrentValue(PaddingProperty, ButtonPadding);
        }
    }

    private static bool IsUnset(
        DependencyObject element,
        DependencyProperty property)
        => DependencyPropertyHelper.GetValueSource(element, property).BaseValueSource
            is BaseValueSource.Default or BaseValueSource.DefaultStyle or BaseValueSource.ImplicitStyleReference or BaseValueSource.Style;

    private static void OnDialogResultChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not ButtonBase button)
        {
            return;
        }

        button.RemoveHandler(ButtonBase.ClickEvent, (RoutedEventHandler)OnDialogResultButtonClick);

        if (e.NewValue is bool)
        {
            button.AddHandler(ButtonBase.ClickEvent, (RoutedEventHandler)OnDialogResultButtonClick);
        }
    }

    private static void OnDialogResultButtonClick(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not ButtonBase button ||
            button.Command is not null ||
            GetDialogResult(button) is not { } result ||
            Window.GetWindow(button) is not { } window)
        {
            return;
        }

        // Close after the click has reached every handler, whatever order they were added in, so a Click handler
        // can still mark it handled (e.g. when validation fails) or close the dialog itself.
        _ = button.Dispatcher.BeginInvoke(
            DispatcherPriority.Send,
            () => CloseDialog(window, result, e));
    }

    private static void CloseDialog(
        Window window,
        bool result,
        RoutedEventArgs e)
    {
        if (e.Handled || !window.IsVisible)
        {
            return;
        }

        try
        {
            window.DialogResult = result;
        }
        catch (InvalidOperationException)
        {
            // Not shown as a dialog: nothing to close, as with IsCancel.
        }
    }

    private static void OnLayoutPropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => (d as DialogFooter)?.InvalidateItemsPanel();

    private void InvalidateItemsPanel()
    {
        if (ItemContainerGenerator.ContainerFromIndex(0) is UIElement first &&
            VisualTreeHelper.GetParent(first) is UIElement panel)
        {
            panel.InvalidateMeasure();
        }

        InvalidateMeasure();
    }
}