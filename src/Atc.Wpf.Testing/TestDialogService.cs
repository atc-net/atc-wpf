namespace Atc.Wpf.Testing;

/// <summary>
/// An <see cref="IDialogService"/> for view model tests: it answers each question as the test says, without a window,
/// and records every question with its texts, so a test can check what was asked without a mocking library.
/// </summary>
/// <remarks>
/// <para>
/// It implements every member itself, the ones with a default implementation too, so a <c>ConfirmAction</c> is
/// recorded as one, not as the confirmation it falls back on.
/// </para>
/// <para>
/// Messages (information, warning, error) are answered OK. Yes/No, OK/Cancel and <c>ConfirmAction</c> are answered
/// with <see cref="ConfirmAnswer"/>, or with <see cref="ConfirmAnswerFor"/> when it is set; an input with
/// <see cref="InputAnswer"/>, a color with <see cref="ColorAnswer"/>. An input asked with a check is cancelled when the
/// check refuses the answer, as the OK button would stay off, and the error is recorded. A cancelled token cancels the
/// answer after the question is recorded. Safe to use from any thread.
/// </para>
/// <para>
/// With <see cref="KeepsQuestionsOpen"/> a question waits in <see cref="OpenQuestions"/> until the test answers it.
/// </para>
/// <para>
/// For a view model that takes an <see cref="IDialogBoxService"/> (questions with their own buttons, the font picker,
/// input forms), use <see cref="TestDialogBoxService"/>, which answers the same way.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// var dialogs = new TestDialogService { ConfirmAnswer = true };
/// var viewModel = new UsersViewModel(dialogs);
///
/// await viewModel.RemoveCommand.ExecuteAsync(ann);
///
/// var question = Assert.Single(dialogs.Questions);
/// Assert.Equal(DialogQuestionKind.ConfirmAction, question.Kind);
/// Assert.Equal("Remove", question.ActionText);
/// </code>
/// </example>
public class TestDialogService : IDialogService
{
    private readonly Lock syncLock = new();
    private readonly List<DialogQuestion> questions = [];
    private readonly List<OpenDialogQuestion> openQuestions = [];

    /// <summary>
    /// Gets or sets the answer to a Yes/No question, an OK/Cancel question and <c>ConfirmAction</c>:
    /// <see langword="false"/> (No, Cancel) by default.
    /// </summary>
    public bool ConfirmAnswer { get; set; }

    /// <summary>
    /// Gets or sets the answer per question, such as Yes to one title and No to another; it wins over
    /// <see cref="ConfirmAnswer"/>. The question it gets has no <see cref="DialogQuestion.Answer"/> yet.
    /// </summary>
    public Func<DialogQuestion, bool>? ConfirmAnswerFor { get; set; }

    /// <summary>
    /// Gets or sets the text an input is answered with; <see langword="null"/> (the default) cancels it.
    /// </summary>
    public string? InputAnswer { get; set; }

    /// <summary>
    /// Gets or sets the color the picker is answered with; <see langword="null"/> (the default) cancels it.
    /// </summary>
    public Color? ColorAnswer { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether a question stays open until the test answers it in
    /// <see cref="OpenQuestions"/>, instead of being answered at once with <see cref="ConfirmAnswer"/>,
    /// <see cref="InputAnswer"/> or <see cref="ColorAnswer"/>: so a test can check a busy state, a second call or a
    /// cancel while a question is open. <see langword="false"/> by default.
    /// </summary>
    public bool KeepsQuestionsOpen { get; set; }

    /// <summary>
    /// Gets the questions that wait for the test's answer, the first first
    /// (<see cref="KeepsQuestionsOpen"/>).
    /// </summary>
    public IReadOnlyList<OpenDialogQuestion> OpenQuestions
    {
        get
        {
            lock (syncLock)
            {
                return openQuestions.ToArray();
            }
        }
    }

    internal Lock SyncLock => syncLock;

    /// <summary>
    /// Gets the questions asked so far, the first first. A question kept open has no
    /// <see cref="DialogQuestion.Answer"/> until the test answers it.
    /// </summary>
    public IReadOnlyList<DialogQuestion> Questions
    {
        get
        {
            lock (syncLock)
            {
                return questions.ToArray();
            }
        }
    }

    /// <summary>
    /// Gets the last question asked, or <see langword="null"/> when none was.
    /// </summary>
    public DialogQuestion? LastQuestion
    {
        get
        {
            lock (syncLock)
            {
                return questions.Count == 0 ? null : questions[^1];
            }
        }
    }

    /// <summary>
    /// Forgets the questions asked so far, the open ones stay open; the answers stay.
    /// </summary>
    public void ClearQuestions()
    {
        lock (syncLock)
        {
            questions.Clear();
        }
    }

    /// <inheritdoc />
    public Task<bool> ShowInformation(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => Message(new DialogQuestion(DialogQuestionKind.Information, title, message), cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowWarning(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => Message(new DialogQuestion(DialogQuestionKind.Warning, title, message), cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowError(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => Message(new DialogQuestion(DialogQuestionKind.Error, title, message), cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowConfirmation(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => Confirm(new DialogQuestion(DialogQuestionKind.Confirmation, title, message), cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowConfirmation(
        string title,
        string message,
        bool defaultToNo,
        CancellationToken cancellationToken = default)
        => Confirm(new DialogQuestion(DialogQuestionKind.Confirmation, title, message) { DefaultToNo = defaultToNo }, cancellationToken);

    /// <inheritdoc />
    public Task<bool> ConfirmAction(
        string title,
        string message,
        string actionText,
        CancellationToken cancellationToken = default)
        => Confirm(
            new DialogQuestion(DialogQuestionKind.ConfirmAction, title, message) { ActionText = actionText, DefaultToNo = true },
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ShowOkCancel(
        string title,
        string message,
        CancellationToken cancellationToken = default)
        => Confirm(new DialogQuestion(DialogQuestionKind.OkCancel, title, message), cancellationToken);

    /// <inheritdoc />
    public Task<string?> ShowInput(
        string title,
        string label,
        string? defaultValue = null,
        CancellationToken cancellationToken = default)
        => ShowInput(title, label, defaultValue, validate: null, cancellationToken);

    /// <inheritdoc />
    public Task<string?> ShowInput(
        string title,
        string label,
        string? defaultValue,
        Func<string, string?>? validate,
        CancellationToken cancellationToken = default)
    {
        if (KeepsQuestionsOpen)
        {
            return KeepOpen<string?>(
                new DialogQuestion(DialogQuestionKind.Input, title, label)
                {
                    DefaultValue = defaultValue,
                    HasValidation = validate is not null,
                },
                validate,
                cancellationToken);
        }

        var answer = InputAnswer;
        var error = answer is not null && validate is not null ? validate(answer) : null;
        if (string.IsNullOrEmpty(error))
        {
            error = null;
        }

        var question = new DialogQuestion(DialogQuestionKind.Input, title, label)
        {
            DefaultValue = defaultValue,
            HasValidation = validate is not null,
            ValidationError = error,
        };

        return Answer(question, error is null ? answer : null, cancellationToken);
    }

    /// <inheritdoc />
    public Task<Color?> ShowColorPicker(
        string title,
        Color? initialColor = null,
        CancellationToken cancellationToken = default)
    {
        var question = new DialogQuestion(DialogQuestionKind.ColorPicker, title, string.Empty) { InitialColor = initialColor };

        return KeepsQuestionsOpen
            ? KeepOpen<Color?>(question, validate: null, cancellationToken)
            : Answer(question, ColorAnswer, cancellationToken);
    }

    internal bool IsOpen(OpenDialogQuestion open)
        => openQuestions.Contains(open);

    internal void Forget(OpenDialogQuestion open)
        => openQuestions.Remove(open);

    /// <summary>
    /// An open question's record follows it: the check's error while it is refused, then its answer.
    /// </summary>
    internal void Record(
        DialogQuestion recorded,
        DialogQuestion question)
    {
        var index = questions.FindLastIndex(x => ReferenceEquals(x, recorded));
        if (index >= 0)
        {
            questions[index] = question;
        }
    }

    private Task<bool> Message(
        DialogQuestion question,
        CancellationToken cancellationToken)
        => KeepsQuestionsOpen
            ? KeepOpen<bool>(question, validate: null, cancellationToken)
            : Answer(question, answer: true, cancellationToken);

    private protected Task<bool> Confirm(
        DialogQuestion question,
        CancellationToken cancellationToken)
        => KeepsQuestionsOpen
            ? KeepOpen<bool>(question, validate: null, cancellationToken)
            : Answer(question, ConfirmAnswerFor?.Invoke(question) ?? ConfirmAnswer, cancellationToken);

    private protected Task<T> KeepOpen<T>(
        DialogQuestion question,
        Func<string, string?>? validate,
        CancellationToken cancellationToken)
    {
        var source = new TaskCompletionSource<T>();
        var open = new OpenDialogQuestion(
            this,
            question,
            typeof(T),
            validate,
            answer => source.TrySetResult((T)answer!),
            token => source.TrySetCanceled(token));

        lock (syncLock)
        {
            questions.Add(question);
            openQuestions.Add(open);
        }

        if (cancellationToken.CanBeCanceled)
        {
            var registration = cancellationToken.Register(() => open.CancelBy(cancellationToken));
            _ = source.Task.ContinueWith(
                _ => registration.Dispose(),
                CancellationToken.None,
                TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
        }

        return source.Task;
    }

    private protected Task<T> Answer<T>(
        DialogQuestion question,
        T answer,
        CancellationToken cancellationToken)
    {
        lock (syncLock)
        {
            questions.Add(question with { Answer = answer });
        }

        return cancellationToken.IsCancellationRequested
            ? Task.FromCanceled<T>(cancellationToken)
            : Task.FromResult(answer);
    }
}