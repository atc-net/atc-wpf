namespace Atc.Wpf.Theming.Helpers;

/// <summary>
/// Provides routed commands used by the themed control templates.
/// </summary>
public static class AtcAppsCommands
{
    private static RoutedUICommand? clearControlCommand;
    private static RoutedUICommand? searchCommand;

    /// <summary>
    /// The control ClearControl is clearing on this thread right now, for IsClearing.
    /// </summary>
    [ThreadStatic]
    private static DependencyObject? controlBeingCleared;

    static AtcAppsCommands()
    {
        CommandManager.RegisterClassCommandBinding(
            typeof(Window),
            new CommandBinding(
                ClearControlCommand,
                (_, args) => ClearControl(args),
                (_, args) => CanClearControl(args)));
    }

    /// <summary>
    /// Gets the command that clears the content of a control that has the clear-text button enabled
    /// (text box, password box, rich text box, date picker or combo box).
    /// </summary>
    public static ICommand ClearControlCommand
        => clearControlCommand ??= new RoutedUICommand(
            "Clear",
            nameof(ClearControlCommand),
            typeof(AtcAppsCommands));

    /// <summary>
    /// Gets the search command.
    /// </summary>
    public static ICommand SearchCommand
        => searchCommand ??= new RoutedUICommand(
            "Search",
            nameof(SearchCommand),
            typeof(AtcAppsCommands));

    private static void CanClearControl(CanExecuteRoutedEventArgs args)
    {
        ArgumentNullException.ThrowIfNull(args);

        if (args.Handled)
        {
            return;
        }

        if (args.OriginalSource is not DependencyObject control ||
            !TextBoxHelper.GetClearTextButton(control))
        {
            return;
        }

        args.CanExecute = control switch
        {
            DatePicker datePicker => !ControlsHelper.GetIsReadOnly(datePicker),
            TextBoxBase textBox => !textBox.IsReadOnly,
            ComboBox comboBox => !comboBox.IsReadOnly,
            _ => true,
        };
    }

    /// <summary>
    /// Clears the content of the control that originated the command, when its clear-text button is enabled,
    /// and updates the binding source. While it clears, <see cref="IsClearing"/> says so for that control and the
    /// controls around it.
    /// </summary>
    /// <param name="args">The executed-command event data whose original source is the control to clear.</param>
    public static void ClearControl(ExecutedRoutedEventArgs args)
    {
        ArgumentNullException.ThrowIfNull(args);

        if (args.Handled)
        {
            return;
        }

        if (args.OriginalSource is not DependencyObject control ||
            !TextBoxHelper.GetClearTextButton(control))
        {
            return;
        }

        var clearedBefore = controlBeingCleared;
        controlBeingCleared = control;

        try
        {
            Clear(control);
        }
        finally
        {
            controlBeingCleared = clearedBefore;
        }
    }

    /// <summary>
    /// Determines whether <see cref="ClearControl"/> is clearing the control, or a control inside it, on this thread
    /// right now: its clear-text button was clicked. A control whose text or value changes can tell a clear by its own
    /// clear-text button from a change made any other way (typed away, set from code, or cleared by the clear-text button
    /// of another control whose value it follows).
    /// </summary>
    /// <param name="control">
    /// The control, such as a labeled text box whose inner text box has the clear-text button.
    /// </param>
    /// <returns>
    /// <see langword="true"/> while <see cref="ClearControl"/> clears the control or a control inside it;
    /// otherwise <see langword="false"/>.
    /// </returns>
    public static bool IsClearing(DependencyObject control)
    {
        ArgumentNullException.ThrowIfNull(control);

        for (var element = controlBeingCleared; element is not null; element = GetParent(element))
        {
            if (ReferenceEquals(element, control))
            {
                return true;
            }
        }

        return false;
    }

    private static DependencyObject? GetParent(DependencyObject element)
        => (element is Visual ? VisualTreeHelper.GetParent(element) : null) ??
           LogicalTreeHelper.GetParent(element);

    private static void Clear(DependencyObject control)
    {
        switch (control)
        {
            case RichTextBox richTextBox:
                richTextBox.Document?.Blocks.Clear();
                richTextBox.Selection
                    .Select(
                        richTextBox.CaretPosition,
                        richTextBox.CaretPosition);
                break;
            case DatePicker datePicker:
                datePicker.SetCurrentValue(
                    DatePicker.SelectedDateProperty,
                    value: null);
                datePicker.SetCurrentValue(
                    DatePicker.TextProperty,
                    string.Empty);
                datePicker.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
                break;
            case TextBox textBox:
                textBox.Clear();
                textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
                break;
            case PasswordBox passwordBox:
                passwordBox.Clear();
                passwordBox.GetBindingExpression(PasswordBoxBindingBehavior.PasswordProperty)?.UpdateSource();
                break;
            case ComboBox comboBox:
            {
                if (comboBox.IsEditable)
                {
                    comboBox.SetCurrentValue(
                        ComboBox.TextProperty,
                        string.Empty);
                    comboBox.GetBindingExpression(ComboBox.TextProperty)?.UpdateSource();
                }

                comboBox.SetCurrentValue(
                    Selector.SelectedItemProperty,
                    value: null);
                comboBox.GetBindingExpression(Selector.SelectedItemProperty)?.UpdateSource();

                break;
            }
        }
    }
}