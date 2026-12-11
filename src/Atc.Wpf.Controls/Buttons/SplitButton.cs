namespace Atc.Wpf.Controls.Buttons;

/// <summary>A button with a primary action and a dropdown arrow that opens a popup with secondary content.</summary>
[DefaultStyleKey]
public partial class SplitButton : ContentControl
{
    /// <summary>Occurs when the primary action part of the button is clicked.</summary>
    [RoutedEvent(RoutingStrategy.Bubble)]
    private static readonly RoutedEvent click;

    /// <summary>
    /// The command of the primary action. While it can't execute, the action part is disabled and neither
    /// <see cref="Click"/> nor the command runs.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnCommandChanged))]
    private ICommand? command;

    /// <summary>The parameter passed to <see cref="Command"/>.</summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnCommandParameterChanged))]
    private object? commandParameter;

    [DependencyProperty]
    private object? dropdownContent;

    [DependencyProperty]
    private DataTemplate? dropdownContentTemplate;

    [DependencyProperty(DefaultValue = false, Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, GeneratePartialHooks = true)]
    private bool isDropdownOpen;

    [DependencyProperty]
    private CornerRadius cornerRadius;

    [TemplatePartField("PART_ActionButton")]
    private Button? actionButton;

    [TemplatePartField("PART_DropdownButton")]
    private Button? dropdownButton;

    [TemplatePartField("PART_Popup")]
    private Popup? popup;

    static SplitButton()
    {
        OverrideDefaultStyleKey();
        StyleCheck.Register(typeof(SplitButton));
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (actionButton is not null)
        {
            actionButton.Click -= OnActionButtonClick;
        }

        if (dropdownButton is not null)
        {
            dropdownButton.Click -= OnDropdownButtonClick;
        }

        if (popup is not null)
        {
            popup.Closed -= OnPopupClosed;
        }

        ResolveTemplateParts();

        if (actionButton is not null)
        {
            actionButton.Click += OnActionButtonClick;
        }

        if (dropdownButton is not null)
        {
            dropdownButton.Click += OnDropdownButtonClick;
        }

        if (popup is not null)
        {
            popup.Closed += OnPopupClosed;
        }

        UpdateActionButtonState();
    }

    /// <summary>
    /// Runs the primary action: raises <see cref="Click"/> and executes <see cref="Command"/>, or does nothing
    /// while the command can't execute.
    /// </summary>
    internal void ExecutePrimaryAction()
    {
        var primaryCommand = Command;
        var parameter = CommandParameter;
        if (primaryCommand is not null &&
            !primaryCommand.CanExecute(parameter))
        {
            return;
        }

        RaiseEvent(new RoutedEventArgs(ClickEvent, this));
        primaryCommand?.Execute(parameter);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new SplitButtonAutomationPeer(this);

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        ArgumentNullException.ThrowIfNull(e);

        base.OnKeyDown(e);

        if (e.Handled)
        {
            return;
        }

        // A key pressed with Alt arrives as Key.System, with the real key in SystemKey.
        var isSystemKey = e.Key == Key.System;
        var key = isSystemKey ? e.SystemKey : e.Key;
        var isAltDown = isSystemKey || Keyboard.Modifiers.HasFlag(ModifierKeys.Alt);

        e.Handled = HandleKey(key, isAltDown, e.OriginalSource);
    }

    private static void OnCommandChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var splitButton = (SplitButton)d;

        // The event manager holds the handler weakly, so a long-lived command doesn't keep the button alive.
        if (e.OldValue is ICommand oldCommand)
        {
            CanExecuteChangedEventManager.RemoveHandler(oldCommand, splitButton.OnCanExecuteChanged);
        }

        if (e.NewValue is ICommand newCommand)
        {
            CanExecuteChangedEventManager.AddHandler(newCommand, splitButton.OnCanExecuteChanged);
        }

        splitButton.UpdateActionButtonState();
    }

    private static void OnCommandParameterChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((SplitButton)d).UpdateActionButtonState();

    private static DependencyObject? GetRouteParent(DependencyObject child)
        => (child is Visual or System.Windows.Media.Media3D.Visual3D
               ? VisualTreeHelper.GetParent(child)
               : null)
           ?? LogicalTreeHelper.GetParent(child);

    private bool HandleKey(
        Key key,
        bool isAltDown,
        object? originalSource)
    {
        switch (key)
        {
            // Keys typed in the drop-down content belong to that content.
            case Key.Enter or Key.Space when !IsInDropdownContent(originalSource):
                ExecutePrimaryAction();
                return true;
            case Key.Down or Key.Up when isAltDown:
            case Key.F4 when !isAltDown:
                SetCurrentValue(IsDropdownOpenProperty, !IsDropdownOpen);
                return true;
            case Key.Escape when IsDropdownOpen:
                SetCurrentValue(IsDropdownOpenProperty, false);
                return true;
            default:
                return false;
        }
    }

    private bool IsInDropdownContent(object? originalSource)
    {
        if (popup?.Child is not { } popupChild ||
            originalSource is not DependencyObject element)
        {
            return false;
        }

        for (var current = element; current is not null; current = GetRouteParent(current))
        {
            if (ReferenceEquals(current, popupChild))
            {
                return true;
            }

            if (ReferenceEquals(current, this))
            {
                return false;
            }
        }

        return false;
    }

    private void OnCanExecuteChanged(
        object? sender,
        EventArgs e)
        => UpdateActionButtonState();

    private void UpdateActionButtonState()
    {
        if (actionButton is null)
        {
            return;
        }

        var canExecute = Command?.CanExecute(CommandParameter) ?? true;
        actionButton.SetCurrentValue(IsEnabledProperty, canExecute);
    }

    private void OnActionButtonClick(
        object sender,
        RoutedEventArgs e)
    {
        ExecutePrimaryAction();
    }

    private void OnDropdownButtonClick(
        object sender,
        RoutedEventArgs e)
    {
        SetCurrentValue(IsDropdownOpenProperty, !IsDropdownOpen);
    }

    private void OnPopupClosed(
        object? sender,
        EventArgs e)
    {
        SetCurrentValue(IsDropdownOpenProperty, false);
    }

    partial void OnIsDropdownOpenChanged(
        bool oldValue,
        bool newValue)
    {
        if (popup is not null)
        {
            popup.IsOpen = newValue;
        }

        if (UIElementAutomationPeer.FromElement(this) is SplitButtonAutomationPeer peer)
        {
            peer.RaiseExpandCollapseStateChanged(oldValue, newValue);
        }
    }
}