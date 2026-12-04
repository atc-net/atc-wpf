namespace Atc.Wpf.Forms.Tests.Dialogs;

/// <summary>
/// <see cref="DialogBoxButtonBar"/> shows the buttons the settings ask for, makes the chosen one the default (Enter),
/// maps Escape to Cancel or the negative button, and reports clicks.
/// </summary>
public sealed class DialogBoxButtonBarTests
{
    [StaTheory]
    [InlineData(DialogBoxType.Ok, true, false, false)]
    [InlineData(DialogBoxType.OkCancel, true, true, false)]
    [InlineData(DialogBoxType.YesNo, true, true, false)]
    [InlineData(DialogBoxType.YesNoCancel, true, true, true)]
    public void ShowsTheButtonsOfTheDialogType(
        DialogBoxType type,
        bool affirmative,
        bool negative,
        bool cancel)
    {
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(type) };

        Assert.Equal(affirmative, sut.GetButton(DialogBoxButton.Affirmative) is not null);
        Assert.Equal(negative, sut.GetButton(DialogBoxButton.Negative) is not null);
        Assert.Equal(cancel, sut.GetButton(DialogBoxButton.Cancel) is not null);
    }

    [StaFact]
    public void YesNoCancel_EscapeClicksCancel_AndEnterClicksYes()
    {
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.YesNoCancel) };

        Assert.True(sut.GetButton(DialogBoxButton.Affirmative)!.IsDefault);
        Assert.True(sut.GetButton(DialogBoxButton.Cancel)!.IsCancel);
        Assert.False(sut.GetButton(DialogBoxButton.Negative)!.IsCancel);
    }

    [StaFact]
    public void YesNo_EscapeClicksNo()
    {
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.YesNo) };

        Assert.True(sut.GetButton(DialogBoxButton.Negative)!.IsCancel);
    }

    [StaFact]
    public void DefaultButtonNegative_MakesNoTheDefault()
    {
        var settings = new DialogBoxSettings(DialogBoxType.YesNo) { DefaultButton = DialogBoxButton.Negative };

        var sut = new DialogBoxButtonBar { Settings = settings };

        Assert.True(sut.GetButton(DialogBoxButton.Negative)!.IsDefault);
        Assert.False(sut.GetButton(DialogBoxButton.Affirmative)!.IsDefault);
    }

    [StaFact]
    public void ADefaultButtonThatIsNotShown_FallsBackToTheAffirmativeButton()
    {
        var settings = new DialogBoxSettings(DialogBoxType.Ok) { DefaultButton = DialogBoxButton.Cancel };

        var sut = new DialogBoxButtonBar { Settings = settings };

        Assert.True(sut.GetButton(DialogBoxButton.Affirmative)!.IsDefault);
    }

    [StaFact]
    public void CustomTexts_AreShown()
    {
        var settings = new DialogBoxSettings(DialogBoxType.YesNoCancel)
        {
            AffirmativeButtonText = "Save",
            NegativeButtonText = "Don't save",
            CancelButtonText = "Keep editing",
        };

        var sut = new DialogBoxButtonBar { Settings = settings };

        Assert.Equal("Save", sut.GetButton(DialogBoxButton.Affirmative)!.Content);
        Assert.Equal("Don't save", sut.GetButton(DialogBoxButton.Negative)!.Content);
        Assert.Equal("Keep editing", sut.GetButton(DialogBoxButton.Cancel)!.Content);
    }

    [StaFact]
    public void ClickingAButton_RaisesButtonClickedWithIt()
    {
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.YesNoCancel) };
        DialogBoxButton? clicked = null;
        sut.ButtonClicked += (_, e) => clicked = e.Button;

        sut.GetButton(DialogBoxButton.Cancel)!.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));

        Assert.Equal(DialogBoxButton.Cancel, clicked);
    }

    [StaFact]
    public void CopyButton_IsShownOnlyWhenAsked_AndIsNeitherDefaultNorCancel()
    {
        Assert.Null(new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.Ok) }.GetCopyButton());

        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.Ok) { ShowCopyButton = true } };

        var copy = sut.GetCopyButton();
        Assert.NotNull(copy);
        Assert.False(copy.IsDefault);
        Assert.False(copy.IsCancel);
        Assert.True(sut.GetButton(DialogBoxButton.Affirmative)!.IsDefault);
    }

    [StaFact]
    public void ClickingTheCopyButton_RaisesCopyClicked_AndNoButtonClicked()
    {
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.Ok) { ShowCopyButton = true } };
        var copied = 0;
        var clicked = 0;
        sut.CopyClicked += (_, _) => copied++;
        sut.ButtonClicked += (_, _) => clicked++;

        sut.GetCopyButton()!.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));

        Assert.Equal(1, copied);
        Assert.Equal(0, clicked);
    }

    [StaFact]
    public void Buttons_GetTheIconsOfTheDialogType_AndKeepTheirText()
    {
        var okCancel = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.OkCancel) };
        var yesNoCancel = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.YesNoCancel) };

        Assert.Same(Atc.Wpf.Theming.Controls.DialogButtonIcons.Ok, Atc.Wpf.Theming.Controls.DialogFooter.GetButtonIcon(okCancel.GetButton(DialogBoxButton.Affirmative)!));
        Assert.Same(Atc.Wpf.Theming.Controls.DialogButtonIcons.Cancel, Atc.Wpf.Theming.Controls.DialogFooter.GetButtonIcon(okCancel.GetButton(DialogBoxButton.Negative)!));
        Assert.Same(Atc.Wpf.Theming.Controls.DialogButtonIcons.Yes, Atc.Wpf.Theming.Controls.DialogFooter.GetButtonIcon(yesNoCancel.GetButton(DialogBoxButton.Affirmative)!));
        Assert.Same(Atc.Wpf.Theming.Controls.DialogButtonIcons.No, Atc.Wpf.Theming.Controls.DialogFooter.GetButtonIcon(yesNoCancel.GetButton(DialogBoxButton.Negative)!));
        Assert.Same(Atc.Wpf.Theming.Controls.DialogButtonIcons.Cancel, Atc.Wpf.Theming.Controls.DialogFooter.GetButtonIcon(yesNoCancel.GetButton(DialogBoxButton.Cancel)!));
        Assert.Equal(Atc.Wpf.Resources.Word.Ok, okCancel.GetButton(DialogBoxButton.Affirmative)!.Content);
    }

    [StaFact]
    public void ButtonIcon_SetToNull_GivesTheButtonNoIcon()
    {
        var sut = new DialogBoxButtonBar
        {
            Settings = new DialogBoxSettings(DialogBoxType.OkCancel) { AffirmativeButtonText = "Save", AffirmativeButtonIcon = null },
        };

        Assert.Null(Atc.Wpf.Theming.Controls.DialogFooter.GetButtonIcon(sut.GetButton(DialogBoxButton.Affirmative)!));
    }

    [StaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void ShowButtonIcons_FromTheSettings_IsSetOnTheBar(bool show)
    {
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.Ok) { ShowButtonIcons = show } };

        Assert.Equal(show, Atc.Wpf.Theming.Controls.DialogFooter.GetShowButtonIcons(sut.GetButton(DialogBoxButton.Affirmative)!));
    }

    [StaFact]
    public void ShowButtonIcons_NotSet_FollowsTheElementsAbove()
    {
        var host = new StackPanel();
        Atc.Wpf.Theming.Controls.DialogFooter.SetShowButtonIcons(host, value: true);
        var sut = new DialogBoxButtonBar { Settings = new DialogBoxSettings(DialogBoxType.Ok) };
        host.Children.Add(sut);

        Assert.True(Atc.Wpf.Theming.Controls.DialogFooter.GetShowButtonIcons(sut.GetButton(DialogBoxButton.Affirmative)!));
    }
}