namespace Atc.Wpf.Testing;

/// <summary>
/// An <see cref="IDialogBoxService"/> for view model tests: the <see cref="TestDialogService"/> answers for the
/// <see cref="IDialogService"/> members, and the dialog box members are answered and recorded the same way, without a
/// window: a question with its own buttons (<see cref="ShowQuestion"/>), a confirmation with settings, the font picker
/// and an input form.
/// </summary>
/// <remarks>
/// <para>
/// A question is answered with <see cref="QuestionAnswer"/> (the negative button, not ticked, unless the test says
/// otherwise), or with <see cref="QuestionAnswerFor"/> when it is set; a confirmation with settings as the other
/// confirmations, with <see cref="TestDialogService.ConfirmAnswer"/>; the font picker with <see cref="FontAnswer"/>
/// and an input form with <see cref="InputFormAnswer"/>. A question asked with settings is recorded with them
/// (<see cref="DialogQuestion.Settings"/>) and their title bar text as its title.
/// </para>
/// <para>
/// With <see cref="TestDialogService.KeepsQuestionsOpen"/> a question waits until the test answers it with
/// <see cref="OpenDialogQuestion.AnswerQuestion"/>, a font picker with <see cref="OpenDialogQuestion.AnswerFont"/>,
/// and a confirmation or an input form with <see cref="OpenDialogQuestion.Answer"/>.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// var dialogs = new TestDialogBoxService
/// {
///     QuestionAnswer = new DialogBoxResult(DialogBoxButton.Affirmative, IsDontAskAgainChecked: true),
/// };
/// var viewModel = new PlanViewModel(dialogs);
///
/// await viewModel.CloseCommand.ExecuteAsync(null);
///
/// var question = Assert.Single(dialogs.Questions);
/// Assert.Equal(DialogQuestionKind.Question, question.Kind);
/// Assert.True(question.Settings!.ShowCancelButton);
/// </code>
/// </example>
public sealed class TestDialogBoxService : TestDialogService, IDialogBoxService
{
    /// <summary>
    /// Gets or sets the answer to a question asked with <see cref="ShowQuestion"/>: the clicked button and the
    /// "Don't ask again" tick. The default is the negative button, not ticked.
    /// </summary>
    public DialogBoxResult QuestionAnswer { get; set; } = new(DialogBoxButton.Negative, IsDontAskAgainChecked: false);

    /// <summary>
    /// Gets or sets a function that answers each question asked with <see cref="ShowQuestion"/>, winning over
    /// <see cref="QuestionAnswer"/>.
    /// </summary>
    public Func<DialogQuestion, DialogBoxResult>? QuestionAnswerFor { get; set; }

    /// <summary>
    /// Gets or sets the font the font picker answers with; <see langword="null"/> (the default) cancels it.
    /// </summary>
    public FontDescription? FontAnswer { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether an input form is answered OK; the default is Cancel.
    /// </summary>
    public bool InputFormAnswer { get; set; }

    /// <inheritdoc />
    public Task<bool> ShowConfirmation(
        DialogBoxSettings settings,
        string message,
        CancellationToken cancellationToken = default)
        => Confirm(WithSettings(DialogQuestionKind.Confirmation, settings, message), cancellationToken);

    /// <inheritdoc />
    public Task<DialogBoxResult> ShowQuestion(
        DialogBoxSettings settings,
        string message,
        CancellationToken cancellationToken = default)
    {
        var question = WithSettings(DialogQuestionKind.Question, settings, message);

        return KeepsQuestionsOpen
            ? KeepOpen<DialogBoxResult>(question, validate: null, cancellationToken)
            : Answer(question, QuestionAnswerFor?.Invoke(question) ?? QuestionAnswer, cancellationToken);
    }

    /// <inheritdoc />
    public Task<FontDescription?> ShowFontPicker(
        string title,
        FontDescription? initialFont = null,
        CancellationToken cancellationToken = default)
    {
        var question = new DialogQuestion(DialogQuestionKind.FontPicker, title, string.Empty) { InitialFont = initialFont };

        return KeepsQuestionsOpen
            ? KeepOpen<FontDescription?>(question, validate: null, cancellationToken)
            : Answer(question, FontAnswer, cancellationToken);
    }

    /// <inheritdoc />
    public Task<bool> ShowInputForm(
        string title,
        ILabelControlsForm form,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(form);

        var question = new DialogQuestion(DialogQuestionKind.InputForm, title, string.Empty) { Form = form };

        return KeepsQuestionsOpen
            ? KeepOpen<bool>(question, validate: null, cancellationToken)
            : Answer(question, InputFormAnswer, cancellationToken);
    }

    private static DialogQuestion WithSettings(
        DialogQuestionKind kind,
        DialogBoxSettings settings,
        string message)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return new DialogQuestion(kind, settings.TitleBarText, message)
        {
            Settings = settings,
            DefaultToNo = settings.DefaultButton == DialogBoxButton.Negative,
        };
    }
}