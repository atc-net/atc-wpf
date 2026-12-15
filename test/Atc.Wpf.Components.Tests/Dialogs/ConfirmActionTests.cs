namespace Atc.Wpf.Components.Tests.Dialogs;

/// <summary>
/// <see cref="InWindowDialogService.ConfirmAction"/> asks before an action that cannot be undone: the affirmative
/// button is named after the action and shown in the danger color, and No is the default answer.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class ConfirmActionTests
{
    private static readonly Color DangerFallback = Color.FromRgb(0xC8, 0x23, 0x33);

    [StaFact]
    public void The_action_is_on_a_danger_button_No_has_the_focus_and_the_action_answers_true()
    {
        using var window = FlyoutWindow.Show();
        var sut = new InWindowDialogService(new FlyoutService(window.Host));

        var task = sut.ConfirmAction("Users", "Remove the user Ann?", "Remove");
        var flyout = TopFlyout(window);
        var bar = Content(flyout).ButtonBar;
        var action = bar.GetButton(DialogBoxButton.Affirmative)!;
        var no = bar.GetButton(DialogBoxButton.Negative)!;

        Assert.Equal("Users", flyout.Header);
        Assert.Equal("Remove", action.Content);
        Assert.Equal(DangerFallback, Assert.IsType<SolidColorBrush>(action.Background).Color);
        Assert.True(no.IsDefault);
        Assert.True(FlyoutWindow.WaitUntil(() => no.IsKeyboardFocused), "No did not get the focus.");

        Click(flyout, DialogBoxButton.Affirmative);

        Assert.True(Result(task));
    }

    [StaFact]
    public void No_answers_false()
    {
        using var window = FlyoutWindow.Show();
        var sut = new InWindowDialogService(new FlyoutService(window.Host));

        var task = sut.ConfirmAction("Users", "Remove the user Ann?", "Remove");
        Click(TopFlyout(window), DialogBoxButton.Negative);

        Assert.False(Result(task));
    }

    [StaFact]
    public void No_is_in_the_language_in_use_when_the_question_is_shown()
    {
        using var window = FlyoutWindow.Show();
        var sut = new InWindowDialogService(new FlyoutService(window.Host));
        var uiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;

        try
        {
            // The app's language, as an app switches it: Atc's texts follow it from then on.
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");

            var task = sut.ConfirmAction("Brugere", "Fjern brugeren Ann?", "Fjern");
            var flyout = TopFlyout(window);

            Assert.Equal("Nej", Content(flyout).ButtonBar.GetButton(DialogBoxButton.Negative)!.Content);
            Click(flyout, DialogBoxButton.Negative);
            Assert.False(Result(task));
        }
        finally
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = uiCulture;
        }
    }

    [StaFact]
    public void Without_a_host_the_fallback_service_is_asked_the_same()
    {
        var fallback = Substitute.For<IDialogService>();
        fallback.ConfirmAction("Users", "Remove Ann?", "Remove", Arg.Any<CancellationToken>()).Returns(true);
        var sut = new InWindowDialogService(new FlyoutService(), fallback);

        Assert.True(sut.ConfirmAction("Users", "Remove Ann?", "Remove").Result);
    }

    [StaTheory]
    [InlineData("")]
    [InlineData(" ")]
    public void An_action_text_is_needed(string actionText)
    {
        var sut = new InWindowDialogService(new FlyoutService(), Substitute.For<IDialogService>());

        // Refused at once, before a task is made.
        Assert.ThrowsAny<ArgumentException>(() => { _ = sut.ConfirmAction("Users", "Remove Ann?", actionText); });
    }

    /// <summary>
    /// The top flyout once its open animation has finished: a flyout ignores a close while it is animating.
    /// </summary>
    private static Flyout TopFlyout(FlyoutWindow window)
    {
        Assert.True(FlyoutWindow.WaitUntil(() => window.Host.Items.Count > 0), "The dialog was not added to the host.");
        var flyout = Assert.IsType<Flyout>(window.Host.Items[^1]);
        var isAnimating = typeof(Flyout).GetField("isAnimating", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.True(
            FlyoutWindow.WaitUntil(() => flyout.IsOpen && !(bool)isAnimating.GetValue(flyout)!),
            "The dialog did not open.");
        return flyout;
    }

    private static InWindowDialogContent Content(Flyout flyout)
        => Assert.IsType<InWindowDialogContent>(flyout.Content);

    private static void Click(
        Flyout flyout,
        DialogBoxButton button)
    {
        var host = (FlyoutHost)ItemsControl.ItemsControlFromItemContainer(flyout)!;
        var count = host.Items.Count;
        Content(flyout).ButtonBar.GetButton(button)!.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
        Assert.True(FlyoutWindow.WaitUntil(() => host.Items.Count < count), "The dialog did not close.");
    }

    private static T Result<T>(Task<T> task)
    {
        Assert.True(FlyoutWindow.WaitUntil(() => task.IsCompleted), "The dialog task did not complete.");
        return task.Result;
    }
}