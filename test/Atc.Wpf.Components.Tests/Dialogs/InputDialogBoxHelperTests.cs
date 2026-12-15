namespace Atc.Wpf.Components.Tests.Dialogs;

/// <summary>
/// <see cref="InputDialogBoxHelper.RequestText(string, string, string?, Func{string, string?})"/> asks for a text that a
/// check accepts: the error shows under the box and OK is off until the text is accepted.
/// </summary>
public sealed class InputDialogBoxHelperTests
{
    [StaFact]
    public void RequestText_with_a_check_shows_the_error_until_the_text_is_accepted_and_returns_it()
    {
        string? errorForTheStart = null;
        bool? okForTheStart = null;
        string? errorForANumber = null;
        bool? okForANumber = null;

        // The answer is given from inside the dialog's own message loop.
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(
            () =>
            {
                var dialog = Dialog();
                var box = (LabelTextBox)dialog.Data;
                var ok = dialog.ButtonBar.GetButton(DialogBoxButton.Affirmative)!;
                errorForTheStart = box.ValidationText;
                okForTheStart = ok.IsEnabled;

                box.Text = "90";
                errorForANumber = box.ValidationText;
                okForANumber = ok.IsEnabled;
                ok.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            },
            DispatcherPriority.ApplicationIdle);

        var text = InputDialogBoxHelper.RequestText(
            "Rotate",
            "Angle",
            "ninety",
            x => double.TryParse(x, NumberStyles.Float, CultureInfo.InvariantCulture, out _) ? null : "Enter a number.");

        Assert.Equal("Enter a number.", errorForTheStart);
        Assert.False(okForTheStart);
        Assert.Equal(string.Empty, errorForANumber);
        Assert.True(okForANumber);
        Assert.Equal("90", text);
    }

    /// <summary>
    /// The check decides alone: one that accepts an empty text is not overruled.
    /// </summary>
    [StaFact]
    public void RequestText_with_a_check_that_accepts_an_empty_text_returns_it()
    {
        bool? okForEmpty = null;
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(
            () =>
            {
                var ok = Dialog().ButtonBar.GetButton(DialogBoxButton.Affirmative)!;
                okForEmpty = ok.IsEnabled;
                ok.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
            },
            DispatcherPriority.ApplicationIdle);

        var text = InputDialogBoxHelper.RequestText("Note", "Note", textValue: null, _ => null);

        Assert.True(okForEmpty);
        Assert.Equal(string.Empty, text);
    }

    [StaFact]
    public void RequestText_with_a_check_returns_null_when_cancelled()
    {
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(
            () => Dialog().Close(),
            DispatcherPriority.ApplicationIdle);

        Assert.Null(InputDialogBoxHelper.RequestText("Rotate", "Angle", "90", _ => null));
    }

    /// <summary>
    /// This test's dialog: the sources are the whole process's, and other tests show dialogs on their own threads.
    /// </summary>
    private static InputDialogBox Dialog()
        => PresentationSource.CurrentSources
            .OfType<PresentationSource>()
            .Where(x => x.CheckAccess())
            .Select(x => x.RootVisual)
            .OfType<InputDialogBox>()
            .Single();
}