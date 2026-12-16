namespace Atc.Wpf.Testing;

/// <summary>
/// A question a <see cref="TestDialogService"/> keeps open (<see cref="TestDialogService.KeepsQuestionsOpen"/>): the
/// view model waits for its answer until the test gives one, so the test can check a busy state, a second call or a
/// cancel while the question is open.
/// </summary>
/// <remarks>
/// The answer goes to the view model inside the call that gives it when the view model awaits without a
/// synchronization context, otherwise at its dispatcher's next turn. Safe to use from any thread.
/// </remarks>
public sealed class OpenDialogQuestion
{
    private readonly TestDialogService owner;
    private readonly Type answerType;
    private readonly Func<string, string?>? validate;
    private readonly Func<object?, bool> complete;
    private readonly Func<CancellationToken, bool> cancel;
    private DialogQuestion question;

    internal OpenDialogQuestion(
        TestDialogService owner,
        DialogQuestion question,
        Type answerType,
        Func<string, string?>? validate,
        Func<object?, bool> complete,
        Func<CancellationToken, bool> cancel)
    {
        this.owner = owner;
        this.question = question;
        this.answerType = answerType;
        this.validate = validate;
        this.complete = complete;
        this.cancel = cancel;
    }

    /// <summary>
    /// Gets the question as it was asked; an input refused by its check has the check's error in
    /// <see cref="DialogQuestion.ValidationError"/>.
    /// </summary>
    public DialogQuestion Question
    {
        get
        {
            lock (owner.SyncLock)
            {
                return question;
            }
        }
    }

    /// <summary>
    /// Gets a value indicating whether the question still waits for its answer.
    /// </summary>
    public bool IsOpen
    {
        get
        {
            lock (owner.SyncLock)
            {
                return owner.IsOpen(this);
            }
        }
    }

    /// <summary>
    /// Answers a message (<see langword="true"/> is OK), a Yes/No or OK/Cancel question or a <c>ConfirmAction</c>.
    /// </summary>
    /// <param name="answer">The answer: <see langword="true"/> for OK, Yes or the action.</param>
    /// <exception cref="InvalidOperationException">The question is answered already, or it is an input or a color.</exception>
    public void Answer(bool answer)
        => Close(typeof(bool), answer, nameof(Answer));

    /// <summary>
    /// Answers an input, as its OK button would with this text; <see langword="null"/> answers it as Cancel would.
    /// </summary>
    /// <param name="text">The text, or <see langword="null"/> for Cancel.</param>
    /// <returns>
    /// <see langword="true"/> when the question is answered; <see langword="false"/> when its check refuses the text,
    /// as the OK button would stay off: the question stays open with the error in <see cref="Question"/>.
    /// </returns>
    /// <exception cref="InvalidOperationException">The question is answered already, or it is not an input.</exception>
    public bool AnswerInput(string? text)
    {
        if (text is not null && validate is not null)
        {
            var error = validate(text);
            if (!string.IsNullOrEmpty(error))
            {
                lock (owner.SyncLock)
                {
                    ThrowIfNotOpenFor(typeof(string), nameof(AnswerInput));
                    var refused = question with { ValidationError = error };
                    owner.Record(question, refused);
                    question = refused;
                }

                return false;
            }
        }

        Close(typeof(string), text, nameof(AnswerInput));
        return true;
    }

    /// <summary>
    /// Answers a color picker; <see langword="null"/> answers it as Cancel would.
    /// </summary>
    /// <param name="color">The color, or <see langword="null"/> for Cancel.</param>
    /// <exception cref="InvalidOperationException">The question is answered already, or it is not a color picker.</exception>
    public void AnswerColor(Color? color)
        => Close(typeof(Color?), color, nameof(AnswerColor));

    /// <summary>
    /// Answers a question asked with <see cref="IDialogBoxService.ShowQuestion"/>: the clicked button and the
    /// "Don't ask again" tick.
    /// </summary>
    /// <param name="result">The answer.</param>
    /// <exception cref="InvalidOperationException">The question is answered already, or is of another kind.</exception>
    public void AnswerQuestion(DialogBoxResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        Close(typeof(DialogBoxResult), result, nameof(AnswerQuestion));
    }

    /// <summary>
    /// Answers a font picker with the chosen font, or cancels it with <see langword="null"/>.
    /// </summary>
    /// <param name="font">The chosen font.</param>
    /// <exception cref="InvalidOperationException">The question is answered already, or is of another kind.</exception>
    public void AnswerFont(FontDescription? font)
        => Close(typeof(FontDescription), font, nameof(AnswerFont));

    /// <summary>
    /// Cancels the question, as a cancelled token would: the view model's await throws a
    /// <see cref="OperationCanceledException"/>. Nothing happens when it is answered already.
    /// </summary>
    public void Cancel()
        => CancelBy(CancellationToken.None);

    internal void CancelBy(CancellationToken cancellationToken)
    {
        lock (owner.SyncLock)
        {
            if (!owner.IsOpen(this))
            {
                return;
            }

            owner.Forget(this);
        }

        cancel(cancellationToken);
    }

    private void Close(
        Type type,
        object? answer,
        string method)
    {
        lock (owner.SyncLock)
        {
            ThrowIfNotOpenFor(type, method);
            var answered = question with { ValidationError = null, Answer = answer };
            owner.Record(question, answered);
            question = answered;
            owner.Forget(this);
        }

        complete(answer);
    }

    private static string AnswerMethodFor(Type answerType)
    {
        if (answerType == typeof(string))
        {
            return nameof(AnswerInput);
        }

        if (answerType == typeof(Color?))
        {
            return nameof(AnswerColor);
        }

        if (answerType == typeof(DialogBoxResult))
        {
            return nameof(AnswerQuestion);
        }

        return answerType == typeof(FontDescription)
            ? nameof(AnswerFont)
            : nameof(Answer);
    }

    private void ThrowIfNotOpenFor(
        Type type,
        string method)
    {
        if (!owner.IsOpen(this))
        {
            throw new InvalidOperationException($"The question '{question.Title}' is answered already.");
        }

        if (type != answerType)
        {
            throw new InvalidOperationException(
                $"The question '{question.Title}' is a {question.Kind} question: answer it with {AnswerMethodFor(answerType)}, not {method}.");
        }
    }
}