namespace Atc.Wpf.Forms.Tests.Dialogs;

/// <summary>
/// <see cref="DialogBoxSettings.IsDestructive"/> paints the affirmative button in the theme's danger color and makes
/// No the default; <see cref="DialogBoxSettings.CreateDestructive"/> asks Yes/No with the action on the button.
/// </summary>
public sealed class DialogBoxSettingsDestructiveTests
{
    private static readonly Color DangerFallback = Color.FromRgb(0xC8, 0x23, 0x33);

    [StaFact]
    public void CreateDestructive_AsksYesNo_WithTheActionOnTheAffirmativeButton_AndNoAsTheDefault()
    {
        var settings = DialogBoxSettings.CreateDestructive("Remove");

        Assert.True(settings.IsDestructive);
        Assert.Equal("Remove", settings.AffirmativeButtonText);
        Assert.Null(settings.AffirmativeButtonIcon);
        Assert.True(settings.ShowNegativeButton);
        Assert.False(settings.ShowCancelButton);
        Assert.Equal(DialogBoxButton.Negative, settings.DefaultButton);
        Assert.NotNull(settings.ContentSvgImage);
    }

    [StaTheory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void CreateDestructive_NeedsAnAction(string? actionText)
        => Assert.ThrowsAny<ArgumentException>(() => DialogBoxSettings.CreateDestructive(actionText!));

    [StaFact]
    public void WithoutATheme_TheDangerButtonIsRedWithWhiteText()
    {
        var settings = new DialogBoxSettings(DialogBoxType.YesNo) { IsDestructive = true };

        Assert.Equal(DangerFallback, settings.AffirmativeButtonBackground.Color);
        Assert.Equal(Colors.White, settings.AffirmativeButtonForeground.Color);
        Assert.NotEqual(DangerFallback, settings.NegativeButtonBackground.Color);
    }

    [StaFact]
    public void IsDestructive_ReplacesExplicitAffirmativeBrushes_WithTheDangerColor()
    {
        var settings = new DialogBoxSettings(DialogBoxType.YesNo)
        {
            AffirmativeButtonBackground = Brushes.Green,
        };

        settings.IsDestructive = true;

        Assert.Equal(DangerFallback, settings.AffirmativeButtonBackground.Color);
    }

    [StaFact]
    public void AnExplicitBrush_SetAfterIsDestructive_Wins()
    {
        var settings = new DialogBoxSettings(DialogBoxType.YesNo) { IsDestructive = true };

        settings.AffirmativeButtonBackground = Brushes.Orange;

        Assert.Same(Brushes.Orange, settings.AffirmativeButtonBackground);
    }

    [StaFact]
    public void AnExplicitDefaultButton_Wins_AndTurningIsDestructiveOff_MakesYesTheDefaultAgain()
    {
        var chosen = new DialogBoxSettings(DialogBoxType.YesNo)
        {
            IsDestructive = true,
            DefaultButton = DialogBoxButton.Affirmative,
        };
        var turnedOff = new DialogBoxSettings(DialogBoxType.YesNo) { IsDestructive = true };

        turnedOff.IsDestructive = false;

        Assert.Equal(DialogBoxButton.Affirmative, chosen.DefaultButton);
        Assert.Equal(DialogBoxButton.Affirmative, turnedOff.DefaultButton);
    }

    [StaFact]
    public void TheButtonBar_MakesNoTheDefaultAndCancel_AndPaintsTheActionInTheDangerColor()
    {
        var sut = new DialogBoxButtonBar { Settings = DialogBoxSettings.CreateDestructive("Remove") };

        var action = sut.GetButton(DialogBoxButton.Affirmative)!;
        var no = sut.GetButton(DialogBoxButton.Negative)!;

        Assert.Equal("Remove", action.Content);
        Assert.False(action.IsDefault);
        Assert.True(no.IsDefault);
        Assert.True(no.IsCancel);
        Assert.Equal(DangerFallback, Assert.IsType<SolidColorBrush>(action.Background).Color);
        Assert.Equal(Colors.White, Assert.IsType<SolidColorBrush>(action.Foreground).Color);
    }
}