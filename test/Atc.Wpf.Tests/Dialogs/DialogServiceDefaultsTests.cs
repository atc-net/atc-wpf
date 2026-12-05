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

    // Implements only the members IDialogService had before the default-to-No overload, like an app's test fake.
    private sealed class PlainDialogService : IDialogService
    {
        public string? LastConfirmation { get; private set; }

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
            => Task.FromResult(true);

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
            => Task.FromResult(defaultValue);

        public Task<Color?> ShowColorPicker(
            string title,
            Color? initialColor = null,
            CancellationToken cancellationToken = default)
            => Task.FromResult(initialColor);
    }
}