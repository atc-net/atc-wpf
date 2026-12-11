namespace Atc.Wpf.Testing.Tests;

public sealed class TestDialogServiceTests
{
    [Fact]
    public async Task Each_method_is_recorded_as_itself_with_its_texts()
    {
        // Arrange
        IDialogService dialogs = new TestDialogService();

        // Act
        await dialogs.ShowInformation("Saved", "The plan is saved.", TestContext.Current.CancellationToken);
        await dialogs.ShowWarning("Disk", "Little space left.", TestContext.Current.CancellationToken);
        await dialogs.ShowError("Failed", "The copy failed.", TestContext.Current.CancellationToken);
        await dialogs.ShowConfirmation("Close", "Close the plan?", TestContext.Current.CancellationToken);
        await dialogs.ShowConfirmation("Reset", "Reset the layout?", defaultToNo: true, TestContext.Current.CancellationToken);
        await dialogs.ConfirmAction("Remove", "Remove the user Ann?", "Remove", TestContext.Current.CancellationToken);
        await dialogs.ShowOkCancel("Import", "Import 3 files?", TestContext.Current.CancellationToken);
        await dialogs.ShowInput("Name", "Plan name", "Kitchen", TestContext.Current.CancellationToken);
        await dialogs.ShowColorPicker("Color", Colors.Red, TestContext.Current.CancellationToken);

        // Assert
        var questions = ((TestDialogService)dialogs).Questions;
        questions.Select(x => x.Kind).Should().Equal(
            DialogQuestionKind.Information,
            DialogQuestionKind.Warning,
            DialogQuestionKind.Error,
            DialogQuestionKind.Confirmation,
            DialogQuestionKind.Confirmation,
            DialogQuestionKind.ConfirmAction,
            DialogQuestionKind.OkCancel,
            DialogQuestionKind.Input,
            DialogQuestionKind.ColorPicker);
        questions[0].Should().Be(new DialogQuestion(DialogQuestionKind.Information, "Saved", "The plan is saved.") { Answer = true });
        questions[3].DefaultToNo.Should().BeFalse();
        questions[4].DefaultToNo.Should().BeTrue();
        questions[5].ActionText.Should().Be("Remove");
        questions[5].DefaultToNo.Should().BeTrue();
        questions[7].Message.Should().Be("Plan name");
        questions[7].DefaultValue.Should().Be("Kitchen");
        questions[8].InitialColor.Should().Be(Colors.Red);
    }

    [Fact]
    public async Task By_default_messages_are_answered_OK_questions_No_and_inputs_and_colors_cancelled()
    {
        // Arrange
        var dialogs = new TestDialogService();

        // Act
        var ok = await dialogs.ShowError("Failed", "The copy failed.", TestContext.Current.CancellationToken);
        var yes = await dialogs.ConfirmAction("Remove", "Remove Ann?", "Remove", TestContext.Current.CancellationToken);
        var okCancel = await dialogs.ShowOkCancel("Import", "Import?", TestContext.Current.CancellationToken);
        var text = await dialogs.ShowInput("Name", "Plan name", cancellationToken: TestContext.Current.CancellationToken);
        var color = await dialogs.ShowColorPicker("Color", cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        ok.Should().BeTrue();
        yes.Should().BeFalse();
        okCancel.Should().BeFalse();
        text.Should().BeNull();
        color.Should().BeNull();
    }

    [Fact]
    public async Task The_test_chooses_the_answers_also_per_question()
    {
        // Arrange
        var dialogs = new TestDialogService
        {
            ConfirmAnswer = true,
            ConfirmAnswerFor = x => !string.Equals(x.Title, "Delete everything", StringComparison.Ordinal),
            InputAnswer = "Hall",
            ColorAnswer = Colors.Teal,
        };

        // Act
        var removeAnn = await dialogs.ConfirmAction("Remove", "Remove Ann?", "Remove", TestContext.Current.CancellationToken);
        var deleteAll = await dialogs.ConfirmAction("Delete everything", "Delete every plan?", "Delete", TestContext.Current.CancellationToken);
        var text = await dialogs.ShowInput("Name", "Plan name", "Kitchen", TestContext.Current.CancellationToken);
        var color = await dialogs.ShowColorPicker("Color", cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        removeAnn.Should().BeTrue();
        deleteAll.Should().BeFalse();
        text.Should().Be("Hall");
        color.Should().Be(Colors.Teal);
        dialogs.Questions.Select(x => x.Answer).Should().Equal(true, false, "Hall", Colors.Teal);
    }

    [Fact]
    public async Task An_input_whose_check_refuses_the_answer_is_cancelled_with_the_error_recorded()
    {
        // Arrange
        var dialogs = new TestDialogService { InputAnswer = "Kitchen" };
        static string? Unused(string text) => string.Equals(text, "Kitchen", StringComparison.Ordinal) ? "The name is in use." : null;

        // Act
        var refused = await dialogs.ShowInput("Name", "Plan name", "Plan 1", Unused, TestContext.Current.CancellationToken);
        dialogs.InputAnswer = "Hall";
        var accepted = await dialogs.ShowInput("Name", "Plan name", "Plan 1", Unused, TestContext.Current.CancellationToken);

        // Assert
        refused.Should().BeNull();
        accepted.Should().Be("Hall");
        dialogs.Questions[0].HasValidation.Should().BeTrue();
        dialogs.Questions[0].ValidationError.Should().Be("The name is in use.");
        dialogs.Questions[1].ValidationError.Should().BeNull();
    }

    [Fact]
    public async Task A_cancelled_token_cancels_the_answer_after_the_question_is_recorded()
    {
        // Arrange
        var dialogs = new TestDialogService { ConfirmAnswer = true };
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        // Act
        var act = () => dialogs.ShowConfirmation("Close", "Close the plan?", cancellation.Token);

        // Assert
        await act.Should().ThrowAsync<OperationCanceledException>();
        dialogs.LastQuestion?.Kind.Should().Be(DialogQuestionKind.Confirmation);
    }

    [Fact]
    public async Task ClearQuestions_forgets_the_questions_and_keeps_the_answers()
    {
        // Arrange
        var dialogs = new TestDialogService { ConfirmAnswer = true };
        await dialogs.ShowConfirmation("Close", "Close the plan?", TestContext.Current.CancellationToken);

        // Act
        dialogs.ClearQuestions();

        // Assert
        dialogs.Questions.Should().BeEmpty();
        dialogs.LastQuestion.Should().BeNull();
        (await dialogs.ShowConfirmation("Close", "Close the plan?", TestContext.Current.CancellationToken)).Should().BeTrue();
    }
}