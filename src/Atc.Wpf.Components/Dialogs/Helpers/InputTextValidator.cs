namespace Atc.Wpf.Components.Dialogs.Helpers;

/// <summary>
/// Checks the text of an input dialog's <see cref="LabelTextBox"/> with the caller's callback while the user types:
/// the error it returns shows as the box's <see cref="LabelControl.ValidationText"/> and the OK button is off
/// until it returns <see langword="null"/> or an empty text.
/// </summary>
internal sealed class InputTextValidator
{
    private readonly LabelTextBox textBox;
    private readonly Func<string, string?> validate;
    private readonly Func<Button?> acceptButton;
    private string? shownError;

    public InputTextValidator(
        LabelTextBox textBox,
        Func<string, string?> validate,
        Func<Button?> acceptButton)
    {
        this.textBox = textBox ?? throw new ArgumentNullException(nameof(textBox));
        this.validate = validate ?? throw new ArgumentNullException(nameof(validate));
        this.acceptButton = acceptButton ?? throw new ArgumentNullException(nameof(acceptButton));

        // After the box's own checks: they run first and clear the validation text when the text passes them.
        textBox.AddHandler(LabelTextBox.TextChangedEvent, new RoutedEventHandler(OnTextChanged));
        textBox.AddHandler(UIElement.LostFocusEvent, new RoutedEventHandler(OnTextChanged), handledEventsToo: true);
        textBox.Loaded += OnTextChanged;

        Validate();
    }

    /// <summary>
    /// Gets the error of the last check, or <see langword="null"/> when the text was accepted.
    /// </summary>
    public string? Error => shownError;

    /// <summary>
    /// Checks the text: shows the error under the box and turns the OK button off, or clears both.
    /// </summary>
    /// <returns><see langword="true"/> when the callback accepts the text.</returns>
    public bool Validate()
    {
        var error = validate(textBox.Text ?? string.Empty);

        if (string.IsNullOrEmpty(error))
        {
            // Only clear the text this check put there, not an error of the box's own rules.
            if (shownError is not null &&
                string.Equals(textBox.ValidationText, shownError, StringComparison.Ordinal))
            {
                textBox.ValidationText = string.Empty;
            }

            shownError = null;
        }
        else
        {
            shownError = error;
            textBox.ValidationText = error;
        }

        if (acceptButton() is { } button)
        {
            button.IsEnabled = shownError is null;
        }

        return shownError is null;
    }

    private void OnTextChanged(
        object sender,
        RoutedEventArgs e)
        => Validate();
}