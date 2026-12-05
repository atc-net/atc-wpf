namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// The answer to a question shown with <see cref="IDialogBoxService.ShowQuestion"/>: the button the user clicked and
/// whether "Don't ask again" was ticked.
/// </summary>
/// <param name="Button">
/// The button the user clicked, or <see langword="null"/> when the dialog was closed without an answer. Escape
/// answers Cancel, or the negative button when there is no Cancel button; in a dialog shown inside the window the
/// close button answers the same. The close button of a dialog window gives <see langword="null"/>.
/// </param>
/// <param name="IsDontAskAgainChecked">
/// True when "Don't ask again" (shown with <see cref="DialogBoxSettings.ShowDontAskAgain"/>) was ticked and the
/// dialog gave a button; false otherwise.
/// </param>
public sealed record DialogBoxResult(
    DialogBoxButton? Button,
    bool IsDontAskAgainChecked)
{
    /// <summary>
    /// Gets a value indicating whether the user answered with the affirmative button, such as OK or Yes.
    /// </summary>
    public bool IsAffirmative
        => Button == DialogBoxButton.Affirmative;
}