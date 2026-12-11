namespace Atc.Wpf.Components.Dialogs.Helpers;

/// <summary>
/// Provides helper methods for creating and displaying InputDialogBox.
/// </summary>
public static class InputDialogBoxHelper
{
    /// <summary>
    /// Requests text input from the user through an input dialog box.
    /// </summary>
    /// <param name="titleBarText">The text to display in the dialog box title bar.</param>
    /// <param name="labelText">The label text to display above the input field.</param>
    /// <param name="textValue">The initial text value to display in the input field. If <see langword="null" />, the field will be empty.</param>
    /// <param name="isMandatory">A value indicating whether the input field is mandatory. If <see langword="true" />, the field must contain a value for the dialog to be accepted.</param>
    /// <param name="minLength">The minimum required length of the input text. Default is 3 characters.</param>
    /// <returns>
    /// The text entered by the user if the dialog was accepted; otherwise, <see langword="null" /> if the dialog was cancelled or no valid input was provided.
    /// </returns>
    /// <remarks>
    /// This method creates an <see cref="InputDialogBox"/> with a <see cref="LabelTextBox"/> control configured with the specified parameters.
    /// The dialog is owned by the application's active window, so one asked for from a second window belongs to it, otherwise by the main
    /// window (<see cref="DialogService.GetOwnerWindow"/>); it is unowned when there is neither.
    /// </remarks>
    public static string? RequestText(
        string titleBarText,
        string labelText,
        string? textValue = null,
        bool isMandatory = true,
        uint minLength = 3)
    {
        var labelTextBox = new LabelTextBox
        {
            LabelText = labelText,
            IsMandatory = isMandatory,
            MinLength = minLength,
        };

        if (textValue is not null)
        {
            labelTextBox.Text = textValue;
        }

        // InputDialogBox accepts a missing owner and then opens unowned.
        return Show(new InputDialogBox(
            GetOwnerWindow()!,
            titleBarText,
            labelTextBox));
    }

    /// <summary>
    /// Requests a text that <paramref name="validate"/> accepts, such as a number: its error shows under the box while the user types,
    /// and OK is off until it accepts the text.
    /// </summary>
    /// <example>
    /// <code>
    /// var angle = InputDialogBoxHelper.RequestText(
    ///     "Rotate",
    ///     "Angle",
    ///     "90",
    ///     text => double.TryParse(text, out _) ? null : Atc.Wpf.Components.Resources.Miscellaneous.EnterANumber);
    /// </code>
    /// </example>
    /// <param name="titleBarText">The text to display in the dialog box title bar.</param>
    /// <param name="labelText">The label text to display above the input field.</param>
    /// <param name="textValue">The text to start with; <see langword="null" /> for an empty field.</param>
    /// <param name="validate">Returns the error for a refused text, or <see langword="null" /> or empty for an accepted one.</param>
    /// <returns>The accepted text, or <see langword="null" /> when the dialog was cancelled.</returns>
    /// <remarks>
    /// The dialog is owned by the application's active window, otherwise by the main window (<see cref="DialogService.GetOwnerWindow"/>);
    /// it is unowned when there is neither.
    /// </remarks>
    public static string? RequestText(
        string titleBarText,
        string labelText,
        string? textValue,
        Func<string, string?> validate)
    {
        ArgumentNullException.ThrowIfNull(validate);

        var labelTextBox = new LabelTextBox
        {
            LabelText = labelText,
            Text = textValue ?? string.Empty,
        };

        // InputDialogBox accepts a missing owner and then opens unowned.
        return Show(new InputDialogBox(
            GetOwnerWindow()!,
            titleBarText,
            labelTextBox,
            validate));
    }

    /// <summary>
    /// Gets the window the dialog is owned by: the application's active window, otherwise the main window
    /// (<see cref="DialogService.GetOwnerWindow"/>), or <see langword="null"/> when there is no application or window
    /// (tray-only, during startup, or hosted in another UI framework).
    /// </summary>
    internal static Window? GetOwnerWindow()
        => DialogService.GetOwnerWindow();

    private static string? Show(InputDialogBox dialogBox)
    {
        var dialogResult = dialogBox.ShowDialog();
        if (!dialogResult.HasValue || !dialogResult.Value)
        {
            return null;
        }

        return dialogBox.Data is LabelTextBox dialogBoxData
            ? dialogBoxData.Text
            : null;
    }
}