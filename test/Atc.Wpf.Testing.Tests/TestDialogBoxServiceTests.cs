namespace Atc.Wpf.Testing.Tests;

public sealed class TestDialogBoxServiceTests
{
    [Fact]
    public void ShowQuestion_IsRecordedWithItsSettings()
    {
        var token = TestContext.Current.CancellationToken;

        StaRunner.Run(async () =>
        {
            // Arrange
            var dialogs = new TestDialogBoxService();
            var settings = DialogBoxSettings.Create(DialogBoxType.YesNoCancel);
            settings.TitleBarText = "Unsaved changes";

            // Act
            await dialogs.ShowQuestion(settings, "Save the plan?", token).ConfigureAwait(true);

            // Assert
            var question = dialogs.LastQuestion!;
            question.Kind.Should().Be(DialogQuestionKind.Question);
            question.Title.Should().Be("Unsaved changes");
            question.Message.Should().Be("Save the plan?");
            question.Settings.Should().BeSameAs(settings);
        });
    }

    [Fact]
    public void ShowQuestion_ByDefault_AnswersNoWithoutTheTick()
    {
        var token = TestContext.Current.CancellationToken;

        StaRunner.Run(async () =>
        {
            // Arrange
            var dialogs = new TestDialogBoxService();

            // Act
            var result = await dialogs.ShowQuestion(
                DialogBoxSettings.Create(DialogBoxType.YesNo),
                "Remove Ann?",
                token).ConfigureAwait(true);

            // Assert
            result.Should().Be(new DialogBoxResult(DialogBoxButton.Negative, IsDontAskAgainChecked: false));
            dialogs.LastQuestion!.Answer.Should().Be(result);
        });
    }

    [Fact]
    public void ShowQuestion_AnswersWithTheChosenButtonAndTick()
    {
        var token = TestContext.Current.CancellationToken;

        StaRunner.Run(async () =>
        {
            // Arrange
            var dialogs = new TestDialogBoxService
            {
                QuestionAnswer = new DialogBoxResult(DialogBoxButton.Cancel, IsDontAskAgainChecked: true),
            };

            // Act
            var result = await dialogs.ShowQuestion(
                DialogBoxSettings.Create(DialogBoxType.YesNoCancel),
                "Save the plan?",
                token).ConfigureAwait(true);

            // Assert
            result.Button.Should().Be(DialogBoxButton.Cancel);
            result.IsDontAskAgainChecked.Should().BeTrue();
        });
    }

    [Fact]
    public void ShowQuestion_AnswerForWinsPerQuestion()
    {
        var token = TestContext.Current.CancellationToken;

        StaRunner.Run(async () =>
        {
            // Arrange
            var dialogs = new TestDialogBoxService
            {
                QuestionAnswer = new DialogBoxResult(DialogBoxButton.Negative, IsDontAskAgainChecked: false),
                QuestionAnswerFor = q => q.Message.Contains("Save", StringComparison.Ordinal)
                    ? new DialogBoxResult(DialogBoxButton.Affirmative, IsDontAskAgainChecked: false)
                    : new DialogBoxResult(DialogBoxButton.Cancel, IsDontAskAgainChecked: false),
            };
            var settings = DialogBoxSettings.Create(DialogBoxType.YesNoCancel);

            // Act
            var save = await dialogs.ShowQuestion(settings, "Save the plan?", token).ConfigureAwait(true);
            var close = await dialogs.ShowQuestion(settings, "Close the plan?", token).ConfigureAwait(true);

            // Assert
            save.IsAffirmative.Should().BeTrue();
            close.Button.Should().Be(DialogBoxButton.Cancel);
        });
    }

    [Fact]
    public void ShowQuestion_KeptOpenUntilAnswered()
    {
        var token = TestContext.Current.CancellationToken;

        StaRunner.Run(async () =>
        {
            // Arrange
            var dialogs = new TestDialogBoxService { KeepsQuestionsOpen = true };

            // Act
            var asked = dialogs.ShowQuestion(
                DialogBoxSettings.Create(DialogBoxType.YesNoCancel),
                "Save the plan?",
                token);
            var open = dialogs.OpenQuestions.Should().ContainSingle().Subject;
            var waitedFirst = asked.IsCompleted;
            open.AnswerQuestion(new DialogBoxResult(DialogBoxButton.Affirmative, IsDontAskAgainChecked: true));

            // Assert
            waitedFirst.Should().BeFalse("the question is open until the test answers it");
            open.Question.Kind.Should().Be(DialogQuestionKind.Question);
            (await asked.ConfigureAwait(true)).Should().Be(new DialogBoxResult(DialogBoxButton.Affirmative, IsDontAskAgainChecked: true));
            dialogs.LastQuestion!.Answer.Should().Be(new DialogBoxResult(DialogBoxButton.Affirmative, IsDontAskAgainChecked: true));
            dialogs.OpenQuestions.Should().BeEmpty();
        });
    }

    [Fact]
    public void ShowQuestion_KeptOpen_RefusesAnAnswerOfAnotherKind()
    {
        var token = TestContext.Current.CancellationToken;

        StaRunner.Run(() =>
        {
            // Arrange
            var dialogs = new TestDialogBoxService { KeepsQuestionsOpen = true };
            _ = dialogs.ShowQuestion(
                DialogBoxSettings.Create(DialogBoxType.YesNo),
                "Remove Ann?",
                token);
            var open = dialogs.OpenQuestions.Single();

            // Act
            var act = () => open.Answer(answer: true);

            // Assert
            act.Should().Throw<InvalidOperationException>().WithMessage("*AnswerQuestion*");
            open.IsOpen.Should().BeTrue();
        });
    }

    [Fact]
    public void ShowConfirmationWithSettings_IsAConfirmation()
    {
        var token = TestContext.Current.CancellationToken;

        StaRunner.Run(async () =>
        {
            // Arrange
            var dialogs = new TestDialogBoxService { ConfirmAnswer = true };
            var settings = DialogBoxSettings.CreateDestructive("Remove");
            settings.TitleBarText = "Remove user";

            // Act
            var answer = await dialogs.ShowConfirmation(settings, "Remove Ann?", token).ConfigureAwait(true);

            // Assert
            answer.Should().BeTrue();
            var question = dialogs.LastQuestion!;
            question.Kind.Should().Be(DialogQuestionKind.Confirmation);
            question.Title.Should().Be("Remove user");
            question.Message.Should().Be("Remove Ann?");
            question.Settings.Should().BeSameAs(settings);
            question.DefaultToNo.Should().BeTrue("the destructive settings make No the default button");
            question.Answer.Should().Be(true);
        });
    }

    [Fact]
    public async Task ShowFontPicker_AnswersFontAnswerAndRecordsTheInitialFont()
    {
        // Arrange
        var initial = new FontDescription { Size = 12 };
        var chosen = new FontDescription { Size = 18 };
        var dialogs = new TestDialogBoxService { FontAnswer = chosen };

        // Act
        var font = await dialogs.ShowFontPicker("Font", initial, TestContext.Current.CancellationToken);

        // Assert
        font.Should().BeSameAs(chosen);
        var question = dialogs.LastQuestion!;
        question.Kind.Should().Be(DialogQuestionKind.FontPicker);
        question.Title.Should().Be("Font");
        question.InitialFont.Should().BeSameAs(initial);
        question.Answer.Should().BeSameAs(chosen);
    }

    [Fact]
    public async Task ShowFontPicker_ByDefault_IsCancelled()
    {
        // Arrange
        var dialogs = new TestDialogBoxService();

        // Act
        var font = await dialogs.ShowFontPicker("Font", cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        font.Should().BeNull();
    }

    [Fact]
    public async Task ShowFontPicker_KeptOpenUntilAnswered()
    {
        // Arrange
        var chosen = new FontDescription { Size = 18 };
        var dialogs = new TestDialogBoxService { KeepsQuestionsOpen = true };

        // Act
        var asked = dialogs.ShowFontPicker("Font", cancellationToken: TestContext.Current.CancellationToken);
        var open = dialogs.OpenQuestions.Single();
        var waitedFirst = asked.IsCompleted;
        open.AnswerFont(chosen);

        // Assert
        waitedFirst.Should().BeFalse();
        (await asked).Should().BeSameAs(chosen);
        dialogs.LastQuestion!.Answer.Should().BeSameAs(chosen);
    }

    [Fact]
    public async Task ShowInputForm_AnswersInputFormAnswer()
    {
        // Arrange
        var form = new LabelControlsForm();
        var dialogs = new TestDialogBoxService { InputFormAnswer = true };

        // Act
        var answer = await dialogs.ShowInputForm("New user", form, TestContext.Current.CancellationToken);

        // Assert
        answer.Should().BeTrue();
        var question = dialogs.LastQuestion!;
        question.Kind.Should().Be(DialogQuestionKind.InputForm);
        question.Title.Should().Be("New user");
        question.Form.Should().BeSameAs(form);
    }

    [Fact]
    public async Task ShowInputForm_ByDefault_IsCancelled()
    {
        // Arrange
        var dialogs = new TestDialogBoxService();

        // Act
        var answer = await dialogs.ShowInputForm("New user", new LabelControlsForm(), TestContext.Current.CancellationToken);

        // Assert
        answer.Should().BeFalse();
    }

    [Fact]
    public async Task AsIDialogService_BehavesAsTestDialogService()
    {
        // Arrange
        IDialogService dialogs = new TestDialogBoxService { InputAnswer = "Kitchen" };

        // Act
        var text = await dialogs.ShowInput("Name", "Plan name", cancellationToken: TestContext.Current.CancellationToken);
        var yes = await dialogs.ConfirmAction("Remove", "Remove Ann?", "Remove", TestContext.Current.CancellationToken);

        // Assert
        text.Should().Be("Kitchen");
        yes.Should().BeFalse();
        ((TestDialogBoxService)dialogs).Questions.Select(x => x.Kind).Should().Equal(
            DialogQuestionKind.Input,
            DialogQuestionKind.ConfirmAction);
    }

    [Fact]
    public void CancelledToken_CancelsTheQuestion()
    {
        StaRunner.Run(async () =>
        {
            // Arrange
            var dialogs = new TestDialogBoxService();
            using var cancellation = new CancellationTokenSource();
            await cancellation.CancelAsync().ConfigureAwait(true);

            // Act
            var question = () => dialogs.ShowQuestion(DialogBoxSettings.Create(DialogBoxType.YesNo), "Remove Ann?", cancellation.Token);
            var font = () => dialogs.ShowFontPicker("Font", cancellationToken: cancellation.Token);
            var form = () => dialogs.ShowInputForm("New user", new LabelControlsForm(), cancellation.Token);

            // Assert
            await question.Should().ThrowAsync<OperationCanceledException>().ConfigureAwait(true);
            await font.Should().ThrowAsync<OperationCanceledException>().ConfigureAwait(true);
            await form.Should().ThrowAsync<OperationCanceledException>().ConfigureAwait(true);
            dialogs.Questions.Should().HaveCount(3);
        });
    }

    [Fact]
    public void KeptOpen_CancelledToken_CancelsTheOpenQuestion()
    {
        StaRunner.Run(async () =>
        {
            // Arrange
            var dialogs = new TestDialogBoxService { KeepsQuestionsOpen = true };
            using var cancellation = new CancellationTokenSource();

            // Act
            var asked = dialogs.ShowQuestion(DialogBoxSettings.Create(DialogBoxType.YesNo), "Remove Ann?", cancellation.Token);
            await cancellation.CancelAsync().ConfigureAwait(true);

            // Assert
            await ((Func<Task<DialogBoxResult>>)(() => asked)).Should().ThrowAsync<OperationCanceledException>().ConfigureAwait(true);
            dialogs.OpenQuestions.Should().BeEmpty();
        });
    }
}