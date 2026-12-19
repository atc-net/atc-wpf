namespace Atc.Wpf.Tests.Dialogs;

public sealed class DialogServiceDefaultsTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ShowConfirmation_DefaultToNo_OnAServiceWithoutIt_AsksThePlainQuestion(
        bool defaultToNo)
    {
        IDialogService sut = new PlainDialogService();

        var answer = await sut.ShowConfirmation("Delete", "Delete?", defaultToNo, TestContext.Current.CancellationToken);

        Assert.True(answer);
        Assert.Equal("Delete|Delete?", ((PlainDialogService)sut).LastConfirmation);
    }

    [Fact]
    public async Task ConfirmAction_OnAServiceWithoutIt_AsksThePlainQuestion()
    {
        IDialogService sut = new PlainDialogService();

        var answer = await sut.ConfirmAction("Users", "Remove Ann?", "Remove", TestContext.Current.CancellationToken);

        Assert.True(answer);
        Assert.Equal("Users|Remove Ann?", ((PlainDialogService)sut).LastConfirmation);
    }

    [Fact]
    public async Task ShowInput_WithValidation_OnAServiceWithoutIt_ShowsTheErrorAndAsksAgainWithTheRefusedText()
    {
        var sut = new PlainDialogService();
        sut.InputAnswers.Enqueue("Main");
        sut.InputAnswers.Enqueue("Second");

        var answer = await ((IDialogService)sut).ShowInput(
            "New layout",
            "Name",
            "Layout 1",
            text => text == "Main" ? "The name is in use." : null,
            TestContext.Current.CancellationToken);

        Assert.Equal("Second", answer);
        Assert.Equal(["Layout 1", "Main"], sut.AskedWith, StringComparer.Ordinal);
        Assert.Equal(["New layout|The name is in use."], sut.Errors, StringComparer.Ordinal);
    }

    [Fact]
    public async Task ShowInput_WithValidation_OnAServiceWithoutIt_ReturnsNullWhenCancelled_WithoutChecking()
    {
        var sut = new PlainDialogService();
        sut.InputAnswers.Enqueue(null);
        var checkedTexts = new List<string>();

        var answer = await ((IDialogService)sut).ShowInput(
            "New layout",
            "Name",
            "Main",
            text =>
            {
                checkedTexts.Add(text);
                return "Refused";
            },
            TestContext.Current.CancellationToken);

        Assert.Null(answer);
        Assert.Empty(checkedTexts);
        Assert.Empty(sut.Errors);
    }

    [Fact]
    public async Task ShowInput_WithoutValidation_OnAServiceWithoutIt_ReturnsTheFirstAnswer()
    {
        var sut = new PlainDialogService();
        sut.InputAnswers.Enqueue("Main");

        var answer = await ((IDialogService)sut).ShowInput(
            "New layout",
            "Name",
            "Layout 1",
            validate: null,
            TestContext.Current.CancellationToken);

        Assert.Equal("Main", answer);
        Assert.Single(sut.AskedWith);
    }

    /// <summary>
    /// Implements only the members IDialogService had before the default-to-No overload, like an app's test fake.
    /// </summary>
    private sealed class PlainDialogService : IDialogService
    {
        public string? LastConfirmation { get; private set; }

        /// <summary>
        /// The answers ShowInput gives in turn; the default value when there are none left.
        /// </summary>
        public Queue<string?> InputAnswers { get; } = new();

        public List<string?> AskedWith { get; } = [];

        public List<string> Errors { get; } = [];

        public Task<bool> ShowInformation(
            string title,
            string message,
            CancellationToken cancellationToken = default)
            => Task.FromResult(true);

        public Task<bool> ShowWarning(
            string title,
            string message,
            CancellationToken cancellationToken = default)
            => Task.FromResult(true);

        public Task<bool> ShowError(
            string title,
            string message,
            CancellationToken cancellationToken = default)
        {
            Errors.Add($"{title}|{message}");
            return Task.FromResult(true);
        }

        public Task<bool> ShowConfirmation(
            string title,
            string message,
            CancellationToken cancellationToken = default)
        {
            LastConfirmation = $"{title}|{message}";
            return Task.FromResult(true);
        }

        public Task<bool> ShowOkCancel(
            string title,
            string message,
            CancellationToken cancellationToken = default)
            => Task.FromResult(true);

        public Task<string?> ShowInput(
            string title,
            string label,
            string? defaultValue = null,
            CancellationToken cancellationToken = default)
        {
            AskedWith.Add(defaultValue);
            return Task.FromResult(InputAnswers.Count > 0 ? InputAnswers.Dequeue() : defaultValue);
        }

        public Task<Color?> ShowColorPicker(
            string title,
            Color? initialColor = null,
            CancellationToken cancellationToken = default)
            => Task.FromResult(initialColor);
    }
}