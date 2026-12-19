namespace Atc.Wpf.Theming.Controls;

/// <summary>
/// The button footer of a dialog box: a bar in the theme's second background with an accent line on top, holding
/// its children in a centered row. Place it with <c>DockPanel.Dock="Bottom"</c> and put the buttons (or a
/// button bar) inside; collapsed buttons take no space. In the Fluent look it is the command space of a Windows 11
/// content dialog: stretched (<see cref="Control.HorizontalContentAlignment"/> <see cref="HorizontalAlignment.Stretch"/>),
/// its visible children share its width evenly and a lone button takes the end half. In the Classic look a stretched
/// footer places its children as <see cref="HorizontalAlignment.Left"/> does.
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

    /// <summary>
    /// Identifies the ButtonIcon attached property: set it on a button to show an icon (see
    /// <see cref="DialogButtonIcons"/>) before its text when <see cref="ShowButtonIconsProperty"/> is
    /// <see langword="true"/>. The button's <see cref="ContentControl.Content"/> stays its text.
    /// </summary>
    public static readonly DependencyProperty ButtonIconProperty = DependencyProperty.RegisterAttached(
        "ButtonIcon",
        typeof(Geometry),
        typeof(DialogFooter),
        new PropertyMetadata(defaultValue: null, OnButtonIconChanged));

    /// <summary>
    /// Identifies the ShowButtonIcons attached property: whether buttons with a ButtonIcon show it before their text
    /// (Icon + Text) or show only their text. It is inherited, so it can be set on a footer, a window or any element
    /// above the buttons. A footer starts with <see cref="DefaultShowButtonIcons"/>.
    /// </summary>
    public static readonly DependencyProperty ShowButtonIconsProperty = DependencyProperty.RegisterAttached(
        "ShowButtonIcons",
        typeof(bool),
        typeof(DialogFooter),
        new FrameworkPropertyMetadata(BooleanBoxes.FalseBox, FrameworkPropertyMetadataOptions.Inherits));

    private static readonly DependencyProperty UsesButtonIconTemplateProperty = DependencyProperty.RegisterAttached(
        "UsesButtonIconTemplate",
        typeof(bool),
        typeof(DialogFooter),
        new PropertyMetadata(BooleanBoxes.FalseBox));

    /// <summary>
    /// The look's marker (<c>AtcApps.Look</c>) found from the footer, as a resource reference: the footer's panel
    /// shares the width only in the Fluent look, and measures anew when the look changes.
    /// </summary>
    private static readonly DependencyProperty LookProperty = DependencyProperty.Register(
        "Look",
        typeof(object),
        typeof(DialogFooter),
        new PropertyMetadata(defaultValue: null, OnLayoutPropertyChanged));

    private static readonly DataTemplate ButtonIconTemplate = CreateButtonIconTemplate();

    static DialogFooter()
    {
        OverrideDefaultStyleKey();
        FocusableProperty.OverrideMetadata(typeof(DialogFooter), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));
        IsTabStopProperty.OverrideMetadata(typeof(DialogFooter), new FrameworkPropertyMetadata(BooleanBoxes.FalseBox));

        var panel = new ItemsPanelTemplate(new FrameworkElementFactory(typeof(DialogFooterPanel)));
        panel.Seal();
        ItemsPanelProperty.OverrideMetadata(typeof(DialogFooter), new FrameworkPropertyMetadata(panel));

        // Stretched in the Fluent look, the panel shares the width among the children: it measures them anew when that
        // changes.
        HorizontalContentAlignmentProperty.OverrideMetadata(
            typeof(DialogFooter),
            new FrameworkPropertyMetadata(HorizontalAlignment.Left, OnLayoutPropertyChanged));
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DialogFooter"/> class.
    /// </summary>
    public DialogFooter()
    {
        SetCurrentValue(ShowButtonIconsProperty, BooleanBoxes.Box(DefaultShowButtonIcons));
        SetResourceReference(LookProperty, Atc.Wpf.Theming.Theming.AtcLooks.LookKey);
    }

    /// <summary>
    /// Gets or sets a value indicating whether every footer (and every in-window dialog) starts with icons on its
    /// buttons. Set it once at application start-up; a footer's own <see cref="ShowButtonIcons"/> wins. Default
    /// <see langword="false"/> (text only).
    /// </summary>
    public static bool DefaultShowButtonIcons { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether buttons with a ButtonIcon show it before their text.
    /// </summary>
    public bool ShowButtonIcons
    {
        get => (bool)GetValue(ShowButtonIconsProperty);
        set => SetValue(ShowButtonIconsProperty, BooleanBoxes.Box(value));
    }

    /// <summary>
    /// Gets the icon shown before the text of <paramref name="element"/>.
    /// </summary>
    /// <param name="element">The button.</param>
    /// <returns>The icon, or <see langword="null"/>.</returns>
    public static Geometry? GetButtonIcon(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (Geometry?)element.GetValue(ButtonIconProperty);
    }

    /// <summary>
    /// Sets the icon shown before the text of <paramref name="element"/>, e.g. <see cref="DialogButtonIcons.Ok"/>.
    /// A button with its own <see cref="ContentControl.ContentTemplate"/> keeps it and shows no icon.
    /// </summary>
    /// <param name="element">The button.</param>
    /// <param name="value">The icon, or <see langword="null"/> for none.</param>
    public static void SetButtonIcon(
        DependencyObject element,
        Geometry? value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(ButtonIconProperty, value);
    }

    /// <summary>
    /// Gets a value indicating whether buttons in <paramref name="element"/> show their ButtonIcon.
    /// </summary>
    /// <param name="element">The element.</param>
    /// <returns><see langword="true"/> for Icon + Text; <see langword="false"/> for text only.</returns>
    public static bool GetShowButtonIcons(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (bool)element.GetValue(ShowButtonIconsProperty);
    }

    /// <summary>
    /// Sets whether buttons in <paramref name="element"/> (and the elements in it) show their ButtonIcon.
    /// </summary>
    /// <param name="element">The element, e.g. a window, a footer or a button.</param>
    /// <param name="value"><see langword="true"/> for Icon + Text; <see langword="false"/> for text only.</param>
    public static void SetShowButtonIcons(
        DependencyObject element,
        bool value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(ShowButtonIconsProperty, BooleanBoxes.Box(value));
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
    protected override AutomationPeer OnCreateAutomationPeer()
        => new DialogFooterAutomationPeer(this);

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

    private static void OnButtonIconChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not ButtonBase control)
        {
            return;
        }

        var usesTemplate = (bool)control.GetValue(UsesButtonIconTemplateProperty);

        if (e.NewValue is null)
        {
            if (usesTemplate)
            {
                control.ClearValue(ContentControl.ContentTemplateProperty);
                control.ClearValue(UsesButtonIconTemplateProperty);
            }

            return;
        }

        if (!usesTemplate &&
            control.ReadLocalValue(ContentControl.ContentTemplateProperty) == DependencyProperty.UnsetValue)
        {
            control.ContentTemplate = ButtonIconTemplate;
            control.SetValue(UsesButtonIconTemplateProperty, BooleanBoxes.TrueBox);
        }
    }

    private static DataTemplate CreateButtonIconTemplate()
    {
        // The button, not the nearest content control: a themed button template wraps its content in one.
        var button = new RelativeSource(RelativeSourceMode.FindAncestor, typeof(ButtonBase), 1);

        var path = new FrameworkElementFactory(typeof(Path));
        path.SetBinding(Path.DataProperty, new Binding { Path = new PropertyPath(ButtonIconProperty), RelativeSource = button });

        // The inherited text color, so the icon follows the hover color and the disabled look of the text.
        path.SetBinding(Shape.StrokeProperty, new Binding { Path = new PropertyPath(TextElement.ForegroundProperty), RelativeSource = RelativeSource.Self });
        path.SetValue(Shape.StrokeThicknessProperty, 2d);
        path.SetValue(Shape.StrokeStartLineCapProperty, PenLineCap.Round);
        path.SetValue(Shape.StrokeEndLineCapProperty, PenLineCap.Round);
        path.SetValue(Shape.StrokeLineJoinProperty, PenLineJoin.Round);

        var box = new FrameworkElementFactory(typeof(Grid));
        box.SetValue(WidthProperty, 24d);
        box.SetValue(HeightProperty, 24d);
        box.AppendChild(path);

        var icon = new FrameworkElementFactory(typeof(Viewbox));
        icon.Name = "PART_ButtonIcon";
        icon.SetValue(WidthProperty, 14d);
        icon.SetValue(HeightProperty, 14d);
        icon.SetValue(MarginProperty, new Thickness(0, 0, 6, 0));
        icon.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center);

        // A check mark or an arrow keeps its direction in a right-to-left dialog; only its place moves.
        icon.SetValue(FlowDirectionProperty, FlowDirection.LeftToRight);
        icon.SetBinding(
            VisibilityProperty,
            new Binding
            {
                Path = new PropertyPath(ShowButtonIconsProperty),
                RelativeSource = button,
                Converter = new BooleanToVisibilityConverter(),
                FallbackValue = Visibility.Collapsed,
            });
        icon.AppendChild(box);

        var text = new FrameworkElementFactory(typeof(ContentPresenter));
        text.SetBinding(ContentPresenter.ContentProperty, new Binding());
        text.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center);
        text.SetValue(ContentPresenter.RecognizesAccessKeyProperty, true);

        var row = new FrameworkElementFactory(typeof(StackPanel));
        row.SetValue(StackPanel.OrientationProperty, Orientation.Horizontal);
        row.AppendChild(icon);
        row.AppendChild(text);

        var template = new DataTemplate { VisualTree = row };
        template.Seal();
        return template;
    }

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

    /// <summary>
    /// Gets a value indicating whether the look found from the footer is <see cref="AtcLook.Fluent"/>.
    /// </summary>
    internal bool IsFluentLook
        => GetValue(LookProperty) is AtcLook.Fluent;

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