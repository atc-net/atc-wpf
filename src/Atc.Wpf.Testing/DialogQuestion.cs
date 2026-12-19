namespace Atc.Wpf.Testing;

/// <summary>
/// A question a view model asked through <see cref="TestDialogService"/>, and what it was answered.
/// </summary>
/// <param name="Kind">Which method asked it.</param>
/// <param name="Title">The dialog's title.</param>
/// <param name="Message">The message or question; for an input, the label of the box.</param>
public sealed record DialogQuestion(
    DialogQuestionKind Kind,
    string Title,
    string Message)
{
    /// <summary>
    /// Gets the text of the affirmative button of <see cref="DialogQuestionKind.ConfirmAction"/>, such as "Remove".
    /// </summary>
    public string? ActionText { get; init; }

    /// <summary>
    /// Gets a value indicating whether No was the default button: always for
    /// <see cref="DialogQuestionKind.ConfirmAction"/>, and for a <see cref="DialogQuestionKind.Confirmation"/> asked so.
    /// </summary>
    public bool DefaultToNo { get; init; }

    /// <summary>
    /// Gets the text the input box started with.
    /// </summary>
    public string? DefaultValue { get; init; }

    /// <summary>
    /// Gets a value indicating whether the input was asked with a check of its text.
    /// </summary>
    public bool HasValidation { get; init; }

    /// <summary>
    /// Gets the error the check gave the answer, which kept OK off so the question was cancelled; <see langword="null"/>
    /// when it accepted it.
    /// </summary>
    public string? ValidationError { get; init; }

    /// <summary>
    /// Gets the color the picker started with.
    /// </summary>
    public Color? InitialColor { get; init; }

    /// <summary>
    /// Gets the settings of a question asked with them (<see cref="IDialogBoxService.ShowQuestion"/> and
    /// <see cref="IDialogBoxService.ShowConfirmation(DialogBoxSettings, string, CancellationToken)"/>): the buttons, their
    /// texts and the default button. The title is their <see cref="DialogBoxSettings.TitleBarText"/>.
    /// </summary>
    public DialogBoxSettings? Settings { get; init; }

    /// <summary>
    /// Gets the font a font picker started with.
    /// </summary>
    public FontDescription? InitialFont { get; init; }

    /// <summary>
    /// Gets the form an input form showed. A test that keeps questions open can fill it in before it answers.
    /// </summary>
    public ILabelControlsForm? Form { get; init; }

    /// <summary>
    /// Gets what the question was answered: a <see cref="bool"/>, the input's text, a <see cref="Color"/>, or
    /// <see langword="null"/> for a cancelled input or color.
    /// </summary>
    public object? Answer { get; init; }
}