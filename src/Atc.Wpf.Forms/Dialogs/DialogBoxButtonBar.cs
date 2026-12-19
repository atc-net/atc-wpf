namespace Atc.Wpf.Forms.Dialogs;

/// <summary>
/// The button row of the dialog boxes, built from <see cref="DialogBoxSettings"/>: the affirmative button, the
/// negative button when <see cref="DialogBoxSettings.ShowNegativeButton"/> is set and the Cancel button when
/// <see cref="DialogBoxSettings.ShowCancelButton"/> is set. Enter clicks <see cref="DialogBoxSettings.DefaultButton"/>;
/// Escape clicks Cancel, or the negative button when there is no Cancel button.
/// </summary>
/// <remarks>
/// In the Fluent look (<see cref="AtcLooks.FindLook"/>, found when the buttons are built and again when the bar loads)
/// the buttons are Fluent's: the default button shows the accent of the Fluent button style and the others its standard
/// look, unless the settings give a button brushes of the app's own or the question is destructive
/// (<see cref="DialogBoxSettings.IsDestructive"/>). They share the bar's width evenly, 8 apart
/// (<c>AtcApps.Fluent.Spacing.DialogButton</c>), at the height and padding of the Fluent button style; the copy button
/// keeps its place before them. In the Classic look the buttons are centered, 20 apart, 100 wide at least and 30 high.
/// </remarks>
public sealed partial class DialogBoxButtonBar : ContentControl
{
    /// <summary>
    /// The automation id of the affirmative button.
    /// </summary>
    public const string AffirmativeButtonAutomationId = "DialogBoxAffirmativeButton";

    /// <summary>
    /// The automation id of the negative button.
    /// </summary>
    public const string NegativeButtonAutomationId = "DialogBoxNegativeButton";

    /// <summary>
    /// The automation id of the Cancel button.
    /// </summary>
    public const string CancelButtonAutomationId = "DialogBoxCancelButton";

    /// <summary>
    /// The automation id of the copy button.
    /// </summary>
    public const string CopyButtonAutomationId = "DialogBoxCopyButton";

    private const string CopyIconData =
        "M16,1 L4,1 C2.9,1 2,1.9 2,3 L2,17 L4,17 L4,3 L16,3 Z M19,5 L8,5 C6.9,5 6,5.9 6,7 L6,21 C6,22.1 6.9,23 8,23 " +
        "L19,23 C20.1,23 21,22.1 21,21 L21,7 C21,5.9 20.1,5 19,5 Z M19,21 L8,21 L8,7 L19,7 Z";

    private const string CopiedIconData = "M9,16.17 L4.83,12 L3.41,13.41 L9,19 L21,7 L19.59,5.59 Z";

    private const double ClassicSpacing = 20;
    private const double ClassicButtonMinWidth = 100;
    private const double ClassicButtonHeight = 30;
    private const double ClassicCopyButtonSize = 30;
    private const string FluentSpacingResourceKey = "AtcApps.Fluent.Spacing.DialogButton";
    private const string FluentControlHeightResourceKey = "AtcApps.Fluent.Height.Control";

    /// <summary>
    /// The brushes of the Fluent base button's standard look, which the implicit Button style's IsDefault trigger
    /// replaces with the accent.
    /// </summary>
    private static readonly (DependencyProperty Property, string ResourceKey)[] FluentStandardButtonBrushes =
    [
        (Control.BackgroundProperty, "AtcApps.Brushes.Fluent.ControlFillDefault"),
        (Control.BorderBrushProperty, "AtcApps.Brushes.Fluent.ControlStrokeDefault"),
        (Control.ForegroundProperty, "AtcApps.Brushes.Fluent.TextPrimary"),
        (ControlsHelper.FocusBorderBrushProperty, "AtcApps.Brushes.Fluent.ControlStrokeDefault"),
        (ControlsHelper.MouseOverBackgroundBrushProperty, "AtcApps.Brushes.Fluent.ControlFillSecondary"),
        (ControlsHelper.MouseOverBorderBrushProperty, "AtcApps.Brushes.Fluent.ControlStrokeDefault"),
        (ControlsHelper.MouseOverForegroundBrushProperty, "AtcApps.Brushes.Fluent.TextPrimary"),
        (ControlsHelper.PressedBackgroundBrushProperty, "AtcApps.Brushes.Fluent.ControlFillTertiary"),
        (ControlsHelper.PressedBorderBrushProperty, "AtcApps.Brushes.Fluent.ControlStrokeDefault"),
    ];

    private static readonly TimeSpan CopiedFeedbackDuration = TimeSpan.FromSeconds(1.5);
    private static readonly Thickness ClassicButtonPadding = new(10, 0, 10, 0);

    /// <summary>
    /// The look the buttons are laid out in, or <see langword="null"/> when there are none.
    /// </summary>
    private AtcLook? buttonsLook;

    /// <summary>
    /// Whether <see cref="FrameworkElement.HorizontalAlignment"/> is the bar's own (centered), not one its owner gave it.
    /// </summary>
    private bool hasOwnAlignment;

    private bool isSettingAlignment;

    /// <summary>
    /// Gets or sets the settings that give the buttons, their texts and colors and the default button.
    /// </summary>
    [DependencyProperty(GeneratePartialHooks = true)]
    private DialogBoxSettings? settings;

    /// <summary>
    /// Initializes a new instance of the <see cref="DialogBoxButtonBar"/> class.
    /// </summary>
    public DialogBoxButtonBar()
    {
        SetOwnAlignment(HorizontalAlignment.Center);
        VerticalAlignment = VerticalAlignment.Center;
        Focusable = false;
        IsTabStop = false;
        Loaded += OnLoaded;
    }

    /// <summary>
    /// Occurs when one of the buttons is clicked.
    /// </summary>
    public event EventHandler<DialogBoxButtonClickedEventArgs>? ButtonClicked;

    /// <summary>
    /// Occurs when the copy button (shown with <see cref="DialogBoxSettings.ShowCopyButton"/>) is clicked. The
    /// dialog copies its text; the button shows a check mark for a moment.
    /// </summary>
    public event EventHandler? CopyClicked;

    /// <summary>
    /// Gets the button shown for <paramref name="button"/>, or <see langword="null"/> when it is not shown.
    /// </summary>
    /// <param name="button">The dialog box button.</param>
    /// <returns>The button, or <see langword="null"/>.</returns>
    public Button? GetButton(DialogBoxButton button)
        => (Content as Panel)?.Children
            .OfType<Button>()
            .FirstOrDefault(x => x.Tag is DialogBoxButton tag && tag == button);

    /// <summary>
    /// Gets the copy button, or <see langword="null"/> when it is not shown.
    /// </summary>
    /// <returns>The copy button, or <see langword="null"/>.</returns>
    public Button? GetCopyButton()
        => (Content as Panel)?.Children
            .OfType<Button>()
            .FirstOrDefault(x => AutomationProperties.GetAutomationId(x) == CopyButtonAutomationId);

    /// <inheritdoc />
    protected override void OnPropertyChanged(
        DependencyPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.Property == HorizontalAlignmentProperty && !isSettingAlignment)
        {
            hasOwnAlignment = false;
        }
    }

    partial void OnSettingsChanged(
        DialogBoxSettings? oldValue,
        DialogBoxSettings? newValue)
        => BuildButtons();

    /// <summary>
    /// The bar may have been built before it was in a window with the Fluent look, or moved to a window with another
    /// look: the buttons it has (which a dialog may have changed meanwhile) take the look found now.
    /// </summary>
    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        if (buttonsLook is { } look &&
            AtcLooks.FindLook(this) is var current &&
            current != look)
        {
            ApplyLook(current);
        }
    }

    private void BuildButtons()
    {
        var barSettings = Settings;
        if (barSettings is null)
        {
            buttonsLook = null;
            Content = null;
            return;
        }

        if (barSettings.ShowButtonIcons is { } showButtonIcons)
        {
            DialogFooter.SetShowButtonIcons(this, showButtonIcons);
        }
        else
        {
            ClearValue(DialogFooter.ShowButtonIconsProperty);
        }

        var children = new List<Button>();

        if (barSettings.ShowCopyButton)
        {
            children.Add(CreateCopyButton());
        }

        children.Add(CreateButton(DialogBoxButton.Affirmative, barSettings.AffirmativeButtonText, barSettings.AffirmativeButtonIcon, AffirmativeButtonAutomationId));

        if (barSettings.ShowNegativeButton)
        {
            children.Add(CreateButton(DialogBoxButton.Negative, barSettings.NegativeButtonText, barSettings.NegativeButtonIcon, NegativeButtonAutomationId));
        }

        if (barSettings.ShowCancelButton)
        {
            children.Add(CreateButton(DialogBoxButton.Cancel, barSettings.CancelButtonText, barSettings.CancelButtonIcon, CancelButtonAutomationId));
        }

        var buttons = children.Where(x => x.Tag is DialogBoxButton).ToList();
        var defaultButton = buttons.Find(x => (DialogBoxButton)x.Tag == barSettings.DefaultButton) ?? buttons[0];
        defaultButton.IsDefault = true;

        var cancelButton = buttons.Find(x => (DialogBoxButton)x.Tag == DialogBoxButton.Cancel) ??
                           buttons.Find(x => (DialogBoxButton)x.Tag == DialogBoxButton.Negative);
        if (cancelButton is not null)
        {
            cancelButton.IsCancel = true;
        }

        PlaceButtons(children, AtcLooks.FindLook(this), barSettings);
    }

    /// <summary>
    /// Lays out the buttons the bar has in <paramref name="look"/>.
    /// </summary>
    private void ApplyLook(AtcLook look)
    {
        if (Settings is not { } barSettings || Content is not Panel panel)
        {
            return;
        }

        var children = panel.Children.OfType<Button>().ToList();
        panel.Children.Clear();
        PlaceButtons(children, look, barSettings);
    }

    private void PlaceButtons(
        List<Button> children,
        AtcLook look,
        DialogBoxSettings barSettings)
    {
        Panel panel = look == AtcLook.Fluent
            ? CreateFluentPanel()
            : new Atc.Wpf.Controls.Layouts.UniformSpacingPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = ClassicSpacing,
            };

        foreach (var child in children)
        {
            if (child.Tag is DialogBoxButton button)
            {
                StyleButton(child, button, look, barSettings);
            }
            else
            {
                StyleCopyButton(child, look);
            }

            panel.Children.Add(child);
        }

        if (hasOwnAlignment)
        {
            SetOwnAlignment(look == AtcLook.Fluent ? HorizontalAlignment.Stretch : HorizontalAlignment.Center);
        }

        buttonsLook = look;
        Content = panel;
    }

    private static DialogBoxButtonPanel CreateFluentPanel()
    {
        var panel = new DialogBoxButtonPanel();
        panel.SetResourceReference(DialogBoxButtonPanel.SpacingProperty, FluentSpacingResourceKey);
        return panel;
    }

    /// <summary>
    /// In the Classic look a button has the size and the brushes of the settings. In the Fluent look the Fluent button
    /// style gives its size and brushes, unless the settings give it brushes of the app's own or it is the action of a
    /// destructive question. In a destructive question the default button that is not the action (No, unless the app
    /// chose another) keeps <see cref="Button.IsDefault"/> but shows the standard button look instead of the accent, so
    /// only the danger button is filled.
    /// </summary>
    private static void StyleButton(
        Button result,
        DialogBoxButton button,
        AtcLook look,
        DialogBoxSettings barSettings)
    {
        var isAffirmative = button == DialogBoxButton.Affirmative;

        foreach (var (property, _) in FluentStandardButtonBrushes)
        {
            result.ClearValue(property);
        }

        if (look == AtcLook.Fluent)
        {
            result.ClearValue(MinWidthProperty);
            result.ClearValue(HeightProperty);
            result.ClearValue(Control.PaddingProperty);

            var keepsBrushes = isAffirmative
                ? barSettings.IsDestructive || barSettings.HasOwnAffirmativeButtonBrush
                : barSettings.HasOwnNegativeButtonBrush;

            if (!keepsBrushes)
            {
                if (barSettings.IsDestructive && result.IsDefault)
                {
                    foreach (var (property, resourceKey) in FluentStandardButtonBrushes)
                    {
                        result.SetResourceReference(property, resourceKey);
                    }
                }

                return;
            }
        }
        else
        {
            result.MinWidth = ClassicButtonMinWidth;
            result.Height = ClassicButtonHeight;
            result.Padding = ClassicButtonPadding;
        }

        result.Background = isAffirmative
            ? barSettings.AffirmativeButtonBackground
            : barSettings.NegativeButtonBackground;
        result.Foreground = isAffirmative
            ? barSettings.AffirmativeButtonForeground
            : barSettings.NegativeButtonForeground;
    }

    /// <summary>
    /// The copy button is square: 30 in the Classic look, the height of a Fluent control in the Fluent look.
    /// </summary>
    private static void StyleCopyButton(
        Button button,
        AtcLook look)
    {
        if (look == AtcLook.Fluent)
        {
            button.SetResourceReference(WidthProperty, FluentControlHeightResourceKey);
            button.SetResourceReference(HeightProperty, FluentControlHeightResourceKey);
            return;
        }

        button.Width = ClassicCopyButtonSize;
        button.Height = ClassicCopyButtonSize;
    }

    private void SetOwnAlignment(HorizontalAlignment alignment)
    {
        isSettingAlignment = true;

        try
        {
            HorizontalAlignment = alignment;
        }
        finally
        {
            isSettingAlignment = false;
        }

        hasOwnAlignment = true;
    }

    private Button CreateButton(
        DialogBoxButton button,
        string text,
        Geometry? icon,
        string automationId)
    {
        var result = new Button
        {
            Tag = button,
            Content = text,
        };

        if (icon is not null)
        {
            DialogFooter.SetButtonIcon(result, icon);
        }

        AutomationProperties.SetAutomationId(result, automationId);
        result.Click += (_, _) => ButtonClicked?.Invoke(this, new DialogBoxButtonClickedEventArgs(button));
        return result;
    }

    private Button CreateCopyButton()
    {
        var icon = new System.Windows.Shapes.Path
        {
            Data = Geometry.Parse(CopyIconData),
            Stretch = Stretch.Uniform,
            Width = 16,
            Height = 16,
        };

        var button = new Button
        {
            Padding = new Thickness(0),
            Content = icon,
            ToolTip = Atc.Wpf.Resources.Miscellaneous.CopyToClipboard,
        };

        // The icon takes the button's text color, so it suits the light and the dark theme.
        icon.SetBinding(
            System.Windows.Shapes.Shape.FillProperty,
            new Binding(nameof(Foreground)) { Source = button });

        AutomationProperties.SetAutomationId(button, CopyButtonAutomationId);
        AutomationProperties.SetName(button, Atc.Wpf.Resources.Miscellaneous.CopyToClipboard);

        var feedbackTimer = new System.Windows.Threading.DispatcherTimer { Interval = CopiedFeedbackDuration };
        feedbackTimer.Tick += (_, _) =>
        {
            feedbackTimer.Stop();
            icon.Data = Geometry.Parse(CopyIconData);
        };

        button.Click += (_, _) =>
        {
            CopyClicked?.Invoke(this, EventArgs.Empty);
            icon.Data = Geometry.Parse(CopiedIconData);
            feedbackTimer.Stop();
            feedbackTimer.Start();
        };

        return button;
    }
}