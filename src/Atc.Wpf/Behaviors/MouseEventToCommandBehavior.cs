namespace Atc.Wpf.Behaviors;

/// <summary>
/// Provides attached properties that execute commands on left/right mouse clicks and double-clicks of a <see cref="UIElement"/>.
/// </summary>
/// <remarks>
/// <para>
/// A click is a press and a release of the button on the element, as on a button: the click command runs on the release,
/// not when the pointer left the element or moved further than the system's drag distance between the two (the start of a
/// drag), and not for the second press of a double-click. A double-click therefore runs the click command once (for the
/// first press) and the double-click command once (on the second press).
/// </para>
/// <para>
/// <c>CommandParameter</c> is passed to every command.
/// </para>
/// </remarks>
[SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "OK.")]
public sealed partial class MouseEventToCommandBehavior : Behavior<UIElement>
{
    /// <summary>
    /// Identifies the CommandParameter attached property.
    /// </summary>
    public static readonly DependencyProperty CommandParameterProperty =
        DependencyProperty.RegisterAttached(
            "CommandParameter",
            typeof(object),
            typeof(MouseEventToCommandBehavior),
            new PropertyMetadata(propertyChangedCallback: null));

    /// <summary>
    /// Sets the value of the CommandParameter attached property.
    /// </summary>
    public static void SetCommandParameter(
        DependencyObject element,
        object value)
        => element.SetValue(CommandParameterProperty, value);

    /// <summary>
    /// Gets the value of the CommandParameter attached property.
    /// </summary>
    public static object GetCommandParameter(DependencyObject element)
        => element.GetValue(CommandParameterProperty);

    /// <summary>
    /// The point of a left press that can still become a click, until its release.
    /// </summary>
    private static readonly DependencyProperty PendingLeftPressProperty =
        DependencyProperty.RegisterAttached(
            "PendingLeftPress",
            typeof(Point?),
            typeof(MouseEventToCommandBehavior),
            new PropertyMetadata(defaultValue: null));

    /// <summary>
    /// The point of a right press that can still become a click, until its release.
    /// </summary>
    private static readonly DependencyProperty PendingRightPressProperty =
        DependencyProperty.RegisterAttached(
            "PendingRightPress",
            typeof(Point?),
            typeof(MouseEventToCommandBehavior),
            new PropertyMetadata(defaultValue: null));

    /// <summary>
    /// Gets or sets the value of the LeftClickCommand attached property.
    /// </summary>
    [AttachedProperty(PropertyChangedCallback = nameof(OnLeftClickCommandChanged), NullElementHandling = NullElementHandling.None)]
    private static ICommand leftClickCommand;

    /// <summary>
    /// Gets or sets the value of the LeftDoubleClickCommand attached property.
    /// </summary>
    [AttachedProperty(PropertyChangedCallback = nameof(OnLeftDoubleClickCommandChanged), NullElementHandling = NullElementHandling.None)]
    private static ICommand leftDoubleClickCommand;

    /// <summary>
    /// Gets or sets the value of the RightClickCommand attached property.
    /// </summary>
    [AttachedProperty(PropertyChangedCallback = nameof(OnRightClickCommandChanged), NullElementHandling = NullElementHandling.None)]
    private static ICommand rightClickCommand;

    /// <summary>
    /// Gets or sets the value of the RightDoubleClickCommand attached property.
    /// </summary>
    [AttachedProperty(PropertyChangedCallback = nameof(OnRightDoubleClickCommandChanged), NullElementHandling = NullElementHandling.None)]
    private static ICommand rightDoubleClickCommand;

    private static void OnLeftClickCommandChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not UIElement element)
        {
            return;
        }

        element.PreviewMouseLeftButtonDown -= OnLeftPress;
        element.PreviewMouseLeftButtonUp -= OnLeftClick;
        element.ClearValue(PendingLeftPressProperty);
        UpdateLeaveHandler(element);

        if (e.NewValue is ICommand)
        {
            element.PreviewMouseLeftButtonDown += OnLeftPress;
            element.PreviewMouseLeftButtonUp += OnLeftClick;
        }
    }

    private static void OnLeftDoubleClickCommandChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not UIElement element)
        {
            return;
        }

        element.PreviewMouseLeftButtonDown -= OnLeftDoubleClick;

        if (e.NewValue is ICommand)
        {
            element.PreviewMouseLeftButtonDown += OnLeftDoubleClick;
        }
    }

    private static void OnRightClickCommandChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not UIElement element)
        {
            return;
        }

        element.PreviewMouseRightButtonDown -= OnRightPress;
        element.PreviewMouseRightButtonUp -= OnRightClick;
        element.ClearValue(PendingRightPressProperty);
        UpdateLeaveHandler(element);

        if (e.NewValue is ICommand)
        {
            element.PreviewMouseRightButtonDown += OnRightPress;
            element.PreviewMouseRightButtonUp += OnRightClick;
        }
    }

    private static void OnRightDoubleClickCommandChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not UIElement element)
        {
            return;
        }

        element.PreviewMouseRightButtonDown -= OnRightDoubleClick;

        if (e.NewValue is ICommand)
        {
            element.PreviewMouseRightButtonDown += OnRightDoubleClick;
        }
    }

    private static void OnLeftPress(
        object sender,
        MouseButtonEventArgs e)
        => RememberPress(sender, e, PendingLeftPressProperty);

    private static void OnRightPress(
        object sender,
        MouseButtonEventArgs e)
        => RememberPress(sender, e, PendingRightPressProperty);

    /// <summary>
    /// Listens for the pointer leaving the element while a click command is set, to forget a press there.
    /// </summary>
    private static void UpdateLeaveHandler(UIElement element)
    {
        element.MouseLeave -= OnLeave;

        if (GetLeftClickCommand(element) is not null ||
            GetRightClickCommand(element) is not null)
        {
            element.MouseLeave += OnLeave;
        }
    }

    private static void OnLeave(
        object sender,
        MouseEventArgs e)
    {
        if (sender is not UIElement element)
        {
            return;
        }

        element.ClearValue(PendingLeftPressProperty);
        element.ClearValue(PendingRightPressProperty);
    }

    /// <summary>
    /// Remembers a first press, which becomes a click on its release; a second press (a double-click) forgets it.
    /// </summary>
    private static void RememberPress(
        object sender,
        MouseButtonEventArgs e,
        DependencyProperty pendingPressProperty)
    {
        if (sender is not UIElement element)
        {
            return;
        }

        if (e.ClickCount == 1)
        {
            element.SetValue(pendingPressProperty, e.GetPosition(element));
        }
        else
        {
            element.ClearValue(pendingPressProperty);
        }
    }

    /// <summary>
    /// Takes the remembered press for a release: whether it is a click (pressed on the element and released near the
    /// press point, so not the start of a drag).
    /// </summary>
    private static bool TakeClick(
        UIElement element,
        MouseButtonEventArgs e,
        DependencyProperty pendingPressProperty)
    {
        if (element.GetValue(pendingPressProperty) is not Point pressPoint)
        {
            return false;
        }

        element.ClearValue(pendingPressProperty);

        var releasePoint = e.GetPosition(element);
        return System.Math.Abs(releasePoint.X - pressPoint.X) < SystemParameters.MinimumHorizontalDragDistance &&
               System.Math.Abs(releasePoint.Y - pressPoint.Y) < SystemParameters.MinimumVerticalDragDistance;
    }

    private static void OnLeftClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (sender is not UIElement element ||
            !TakeClick(element, e, PendingLeftPressProperty))
        {
            return;
        }

        var command = GetLeftClickCommand(element);
        var commandParameter = GetCommandParameter(element);

        if (command is not null &&
            command.CanExecute(commandParameter))
        {
            command.Execute(commandParameter);
        }
    }

    private static void OnLeftDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (sender is not DependencyObject element)
        {
            return;
        }

        if (!IsDoubleClick(e))
        {
            return;
        }

        var command = GetLeftDoubleClickCommand(element);
        var commandParameter = GetCommandParameter(element);

        if (command is not null &&
            command.CanExecute(commandParameter))
        {
            command.Execute(commandParameter);
        }
    }

    private static void OnRightClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (sender is not UIElement element ||
            !TakeClick(element, e, PendingRightPressProperty))
        {
            return;
        }

        var command = GetRightClickCommand(element);
        var commandParameter = GetCommandParameter(element);

        if (command is not null &&
            command.CanExecute(commandParameter))
        {
            command.Execute(commandParameter);
        }
    }

    private static void OnRightDoubleClick(
        object sender,
        MouseButtonEventArgs e)
    {
        if (sender is not DependencyObject element)
        {
            return;
        }

        if (!IsDoubleClick(e))
        {
            return;
        }

        var command = GetRightDoubleClickCommand(element);
        var commandParameter = GetCommandParameter(element);

        if (command is not null &&
            command.CanExecute(commandParameter))
        {
            command.Execute(commandParameter);
        }
    }

    /// <summary>
    /// A double-click is the second press of the same button within the system double-click
    /// time and distance, which the input system reports through <see cref="MouseButtonEventArgs.ClickCount"/>.
    /// Per-button, so a left press followed by a right press is never a double-click.
    /// </summary>
    private static bool IsDoubleClick(MouseButtonEventArgs e)
        => e.ClickCount == 2;
}