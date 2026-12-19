namespace Atc.Wpf.Testing;

/// <summary>
/// Which <see cref="IDialogService"/> method asked a <see cref="DialogQuestion"/>.
/// </summary>
public enum DialogQuestionKind
{
    /// <summary>
    /// <see cref="IDialogService.ShowInformation"/>.
    /// </summary>
    Information,

    /// <summary>
    /// <see cref="IDialogService.ShowWarning"/>.
    /// </summary>
    Warning,

    /// <summary>
    /// <see cref="IDialogService.ShowError"/>.
    /// </summary>
    Error,

    /// <summary>
    /// A Yes/No question: <see cref="IDialogService.ShowConfirmation(string, string, CancellationToken)"/> or its
    /// overload with <c>defaultToNo</c>.
    /// </summary>
    Confirmation,

    /// <summary>
    /// <see cref="IDialogService.ConfirmAction"/>: a question before an action that cannot be undone.
    /// </summary>
    ConfirmAction,

    /// <summary>
    /// <see cref="IDialogService.ShowOkCancel"/>.
    /// </summary>
    OkCancel,

    /// <summary>
    /// <see cref="IDialogService.ShowInput(string, string, string?, CancellationToken)"/> or its overload with a check.
    /// </summary>
    Input,

    /// <summary>
    /// <see cref="IDialogService.ShowColorPicker"/>.
    /// </summary>
    ColorPicker,

    /// <summary>
    /// <see cref="IDialogBoxService.ShowQuestion"/>: a question with the buttons and texts of its
    /// <see cref="DialogQuestion.Settings"/>, answered with the clicked button and the "Don't ask again" tick.
    /// </summary>
    Question,

    /// <summary>
    /// <see cref="IDialogBoxService.ShowFontPicker"/>: a font picker, answered with the chosen font or
    /// <see langword="null"/> when cancelled.
    /// </summary>
    FontPicker,

    /// <summary>
    /// <see cref="IDialogBoxService.ShowInputForm"/>: an input form (<see cref="DialogQuestion.Form"/>), answered with
    /// <see langword="true"/> for OK.
    /// </summary>
    InputForm,
}