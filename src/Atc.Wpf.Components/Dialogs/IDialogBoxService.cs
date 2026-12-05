namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// An <see cref="IDialogService"/> with the dialogs that use the types of Atc.Wpf.Forms: questions with
/// <see cref="DialogBoxSettings"/>, the font picker and input forms. <see cref="DialogService"/> shows them as
/// windows and <see cref="InWindowDialogService"/> inside the window.
/// </summary>
public interface IDialogBoxService : IDialogService
{
    /// <summary>
    /// Shows a confirmation dialog with the given settings: its title, button texts and default button, for
    /// example <see cref="DialogBoxButton.Negative"/> so that Enter answers No to a question that deletes something.
    /// </summary>
    /// <param name="settings">The dialog settings; <see cref="DialogBoxSettings.TitleBarText"/> is the title.</param>
    /// <param name="message">The question.</param>
    /// <param name="cancellationToken">Optional cancellation token. Cancelling it closes the dialog if it is open and cancels the returned task.</param>
    /// <returns>True if the user answered with the affirmative button, false otherwise.</returns>
    Task<bool> ShowConfirmation(
        DialogBoxSettings settings,
        string message,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Shows a question with the given settings and returns the button the user clicked and whether
    /// "Don't ask again" (<see cref="DialogBoxSettings.ShowDontAskAgain"/>) was ticked. Use it for a question with
    /// three buttons (<see cref="DialogBoxType.YesNoCancel"/>) or one the user can stop being asked.
    /// </summary>
    /// <param name="settings">The dialog settings; <see cref="DialogBoxSettings.TitleBarText"/> is the title.</param>
    /// <param name="message">The question.</param>
    /// <param name="cancellationToken">Optional cancellation token. Cancelling it closes the dialog if it is open and cancels the returned task.</param>
    /// <returns>The answer; its button is <see langword="null"/> when the dialog was closed without one.</returns>
    Task<DialogBoxResult> ShowQuestion(
        DialogBoxSettings settings,
        string message,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Shows a font picker dialog.
    /// </summary>
    /// <param name="title">The dialog title.</param>
    /// <param name="initialFont">The font selected when the dialog opens; the default font when omitted.</param>
    /// <param name="cancellationToken">Optional cancellation token. Cancelling it closes the dialog if it is open and cancels the returned task.</param>
    /// <returns>The selected font, or null if cancelled.</returns>
    Task<FontDescription?> ShowFontPicker(
        string title,
        FontDescription? initialFont = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Shows an input form in a dialog; OK closes it only when the form is valid.
    /// </summary>
    /// <param name="title">The dialog title.</param>
    /// <param name="form">The form to show; its controls hold the entered values afterwards.</param>
    /// <param name="cancellationToken">Optional cancellation token. Cancelling it closes the dialog if it is open and cancels the returned task.</param>
    /// <returns>True if the user confirmed a valid form, false otherwise.</returns>
    Task<bool> ShowInputForm(
        string title,
        ILabelControlsForm form,
        CancellationToken cancellationToken = default);
}