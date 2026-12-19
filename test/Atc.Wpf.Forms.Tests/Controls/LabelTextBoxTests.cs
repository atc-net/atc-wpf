namespace Atc.Wpf.Forms.Tests.Controls;

public sealed class LabelTextBoxTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void IsValid_MandatoryAndEmpty_ReportsFieldIsRequired()
    {
        UseEnglishUi();
        var sut = new LabelTextBox { IsMandatory = true };

        Assert.False(sut.IsValid());
        Assert.Equal("Field is required", sut.ValidationText);
    }

    [StaFact]
    public void IsValid_OptionalAndEmpty_IsValid()
    {
        UseEnglishUi();
        var sut = new LabelTextBox { IsMandatory = false };

        Assert.True(sut.IsValid());
        Assert.Equal(string.Empty, sut.ValidationText);
    }

    [StaFact]
    public void Text_ShorterThanMinLength_ReportsTheMinimum()
    {
        UseEnglishUi();
        var sut = new LabelTextBox
        {
            MinLength = 3,
            TriggerOnlyOnLostFocus = false,
        };

        sut.Text = "ab";

        Assert.Equal("Min. length: 3", sut.ValidationText);
        Assert.False(sut.IsValid());
    }

    [StaFact]
    public void Text_LongerThanMaxLength_ReportsTheMaximum()
    {
        UseEnglishUi();
        var sut = new LabelTextBox
        {
            MaxLength = 5,
            TriggerOnlyOnLostFocus = false,
        };

        sut.Text = "abcdef";

        Assert.Equal("Max. length: 5", sut.ValidationText);
    }

    [StaFact]
    public void Text_WithNotAllowedCharacters_ListsOnlyTheCharactersUsed()
    {
        UseEnglishUi();
        var sut = new LabelTextBox
        {
            CharactersNotAllowed = "#!$",
            TriggerOnlyOnLostFocus = false,
        };

        sut.Text = "a#b!c";

        Assert.Equal("Not allowed: # !", sut.ValidationText);
    }

    [StaFact]
    public void Text_NotMatchingRegexPattern_ReportsTheMismatch()
    {
        UseEnglishUi();
        var sut = new LabelTextBox
        {
            RegexPattern = "^[0-9]+$",
            TriggerOnlyOnLostFocus = false,
        };

        sut.Text = "12a";

        Assert.Equal("Regular expression don't match", sut.ValidationText);
    }

    /// <summary>
    /// A pattern that isn't a valid regular expression is a mistake in the app: it is traced and left out of the
    /// check, instead of throwing from the text change.
    /// </summary>
    [StaFact]
    public void Text_WithAnInvalidRegexPattern_DoesNotThrow()
    {
        UseEnglishUi();
        var sut = new LabelTextBox
        {
            RegexPattern = "[unclosed",
            TriggerOnlyOnLostFocus = false,
        };

        var exception = Record.Exception(() => sut.Text = "abc");

        Assert.Null(exception);
        Assert.Equal(string.Empty, sut.ValidationText);
    }

    [StaFact]
    public void Text_RegexPatternByDefault_IgnoresCase()
    {
        UseEnglishUi();
        var sut = new LabelTextBox
        {
            RegexPattern = @"^[A-Z]{3}-\d{4}$",
            TriggerOnlyOnLostFocus = false,
        };

        sut.Text = "abc-1234";

        Assert.Equal(string.Empty, sut.ValidationText);
    }

    [StaFact]
    public void Text_RegexPatternOptionsWithoutIgnoreCase_ChecksTheCase()
    {
        UseEnglishUi();
        var sut = new LabelTextBox
        {
            RegexPattern = @"^[A-Z]{3}-\d{4}$",
            RegexPatternOptions = System.Text.RegularExpressions.RegexOptions.None,
            TriggerOnlyOnLostFocus = false,
        };

        sut.Text = "abc-1234";

        Assert.Equal("Regular expression don't match", sut.ValidationText);
    }

    [StaFact]
    public void Text_RegexPatternChanged_UsesTheNewPattern()
    {
        UseEnglishUi();
        var sut = new LabelTextBox
        {
            RegexPattern = "^[0-9]+$",
            TriggerOnlyOnLostFocus = false,
        };
        sut.Text = "12";

        sut.RegexPattern = "^[a-z]+$";
        sut.Text = "123";

        Assert.Equal("Regular expression don't match", sut.ValidationText);
    }

    [StaFact]
    public void Text_BecomingValidAgain_ClearsTheMessage()
    {
        UseEnglishUi();
        var sut = new LabelTextBox
        {
            MinLength = 3,
            TriggerOnlyOnLostFocus = false,
        };
        sut.Text = "ab";

        sut.Text = "abc";

        Assert.Equal(string.Empty, sut.ValidationText);
    }

    [StaFact]
    public void TriggerOnlyOnLostFocus_TypingInvalidText_DefersTheMessageUntilValidated()
    {
        UseEnglishUi();
        var sut = new LabelTextBox
        {
            MinLength = 3,
            TriggerOnlyOnLostFocus = true,
        };

        sut.Text = "ab";
        var whileTyping = sut.ValidationText;
        var isValid = sut.IsValid();

        Assert.Equal(string.Empty, whileTyping);
        Assert.False(isValid);
        Assert.Equal("Min. length: 3", sut.ValidationText);
    }

    [StaFact]
    public void Text_Changed_RaisesTextChangedWithOldAndNewValue()
    {
        UseEnglishUi();
        var sut = new LabelTextBox { Text = "old" };
        RoutedPropertyChangedEventArgs<string>? raised = null;
        sut.AddHandler(
            LabelTextBox.TextChangedEvent,
            new RoutedPropertyChangedEventHandler<string>((_, e) => raised = e));

        sut.Text = "new";

        Assert.NotNull(raised);
        Assert.Equal("old", raised.OldValue);
        Assert.Equal("new", raised.NewValue);
    }

    [StaFact]
    public void TextLostFocusValid_AfterAnEdit_CarriesTheOldAndNewText()
    {
        UseEnglishUi();
        var sut = new LabelTextBox { LabelText = "Name", Text = "old" };
        ValueChangedEventArgs<string?>? raised = null;
        sut.TextLostFocusValid += (_, e) => raised = e;
        FocusEvents.GotFocus(sut);
        sut.Text = "hello";

        FocusEvents.LostFocus(sut);

        Assert.NotNull(raised);
        Assert.Equal(sut.Identifier, raised.Identifier);
        Assert.Equal("old", raised.OldValue);
        Assert.Equal("hello", raised.NewValue);
    }

    [StaFact]
    public void TextLostFocusInvalid_AfterAnEdit_CarriesTheOldAndNewText()
    {
        UseEnglishUi();
        var sut = new LabelTextBox { MinLength = 3, Text = "old" };
        ValueChangedEventArgs<string?>? raised = null;
        sut.TextLostFocusInvalid += (_, e) => raised = e;
        FocusEvents.GotFocus(sut);
        sut.Text = "ab";

        FocusEvents.LostFocus(sut);

        Assert.NotNull(raised);
        Assert.Equal("old", raised.OldValue);
        Assert.Equal("ab", raised.NewValue);
        Assert.Equal("Min. length: 3", sut.ValidationText);
    }

    private static void UseEnglishUi()
        => Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
}