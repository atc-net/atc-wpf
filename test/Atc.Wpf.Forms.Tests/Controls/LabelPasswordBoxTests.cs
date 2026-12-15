namespace Atc.Wpf.Forms.Tests.Controls;

public sealed class LabelPasswordBoxTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    /// <summary>
    /// A password box in an input form must reach the form's values like a text box does.
    /// </summary>
    [StaFact]
    public void Form_GetKeyValues_includes_the_password()
    {
        var sut = new LabelPasswordBox
        {
            LabelText = "Password",
            Text = "s3cret",
        };
        var form = new LabelControlsForm();
        form.AddColumn(new List<ILabelControlBase> { sut });

        var keyValues = form.GetKeyValues();

        var entry = Assert.Single(keyValues);
        Assert.Equal("Password", entry.Key);
        Assert.Equal("s3cret", entry.Value);
    }

    /// <summary>
    /// Typing must not validate per key: MinLength="8" may not show an error after the first character,
    /// and the lost-focus events belong to leaving the field.
    /// </summary>
    [StaFact]
    public void Typing_does_not_validate_or_raise_the_lost_focus_events()
    {
        var sut = new LabelPasswordBox { LabelText = "Password", MinLength = 8 };
        var raised = new List<string>();
        sut.TextLostFocusValid += (_, _) => raised.Add("valid");
        sut.TextLostFocusInvalid += (_, _) => raised.Add("invalid");

        sut.Text = "a";
        sut.Text = "ab";

        Assert.Empty(raised);
        Assert.Equal(string.Empty, sut.ValidationText);
    }

    [StaFact]
    public void Leaving_the_field_validates_and_raises_one_event()
    {
        var sut = new LabelPasswordBox { LabelText = "Password", MinLength = 8 };
        var raised = new List<ValueChangedEventArgs<string?>>();
        sut.TextLostFocusInvalid += (_, e) => raised.Add(e);
        sut.RaiseEvent(new RoutedEventArgs(UIElement.GotFocusEvent));
        sut.Text = "abc";

        sut.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent));

        var args = Assert.Single(raised);
        Assert.Equal("Password", args.Identifier);
        Assert.Equal("abc", args.NewValue);
        Assert.False(string.IsNullOrEmpty(sut.ValidationText));
    }

    [StaFact]
    public void Leaving_the_field_with_a_valid_password_raises_the_valid_event()
    {
        var sut = new LabelPasswordBox { LabelText = "Password", MinLength = 3 };
        var raised = new List<ValueChangedEventArgs<string?>>();
        sut.TextLostFocusValid += (_, e) => raised.Add(e);
        sut.Text = "abcd";

        sut.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent));

        var args = Assert.Single(raised);
        Assert.Equal("Password", args.Identifier);
        Assert.Equal("abcd", args.NewValue);
    }

    [StaFact]
    public void An_error_clears_while_typing_once_the_password_is_long_enough()
    {
        var sut = new LabelPasswordBox { LabelText = "Password", MinLength = 3 };
        sut.Text = "a";
        sut.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent));
        Assert.False(string.IsNullOrEmpty(sut.ValidationText));

        sut.Text = "abc";

        Assert.Equal(string.Empty, sut.ValidationText);
    }

    [StaFact]
    public void IsValid_validates_without_raising_events()
    {
        var sut = new LabelPasswordBox { LabelText = "Password", MinLength = 3 };
        var raised = 0;
        sut.TextLostFocusValid += (_, _) => raised++;
        sut.TextLostFocusInvalid += (_, _) => raised++;
        sut.Text = "a";

        var isValid = sut.IsValid();

        Assert.False(isValid);
        Assert.Equal(0, raised);
    }

    /// <summary>
    /// The password must not be kept in a navigation journal.
    /// </summary>
    [Fact]
    public void Text_is_not_journaled()
    {
        var metadata = (FrameworkPropertyMetadata)LabelPasswordBox.TextProperty.GetMetadata(typeof(LabelPasswordBox));

        Assert.False(metadata.Journal);
    }

    [StaFact]
    public void ValidationFormat_checks_the_password_strength_on_leaving_the_field()
    {
        var sut = new LabelPasswordBox
        {
            LabelText = "Password",
            ValidationFormat = TextBoxValidationRuleType.PasswordStrong,
        };
        sut.Text = "weak";

        sut.RaiseEvent(new RoutedEventArgs(UIElement.LostFocusEvent));

        Assert.False(string.IsNullOrEmpty(sut.ValidationText));
        Assert.False(sut.IsValid());
    }
}