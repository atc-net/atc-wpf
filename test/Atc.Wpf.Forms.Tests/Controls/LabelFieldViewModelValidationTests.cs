namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// Label fields bound to a view model on Atc.XamlToolkit's <see cref="Atc.XamlToolkit.Mvvm.ObservableValidator"/> show
/// its errors where they show their own: the message row, the red border and the tooltip. The field's own message
/// wins, and an error never keeps the user's input from reaching the view model.
/// </summary>
[Collection(nameof(FormatCultureTestGroup))]
public sealed class LabelFieldViewModelValidationTests : IDisposable
{
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void LabelTextBox_ViewModelError_ShowsInTheRowTheBorderAndTheToolTip()
    {
        // Arrange
        UseEnglishUi();
        var vm = new PersonViewModel();
        var sut = Bound(new LabelTextBox { Width = 300 }, LabelTextBox.TextProperty, nameof(PersonViewModel.Name), vm);
        using var host = OffScreenHost.Show(sut);

        // Act
        sut.Text = "ab";
        host.Settle();

        // Assert
        var inner = InnerTextBox(sut);
        Assert.Equal("At least 3 letters", sut.ActualValidationText);
        Assert.True(Atc.Wpf.Helpers.TextBoxHelper.GetHasValidationError(inner));
        Assert.Equal("At least 3 letters", Atc.Wpf.Helpers.TextBoxHelper.GetToolTipText(inner));
        Assert.False(sut.IsValid());
    }

    [StaFact]
    public void LabelTextBox_OwnRuleMessageWins_ThenTheViewModelsShows()
    {
        // Arrange
        UseEnglishUi();
        var vm = new PersonViewModel();
        var sut = Bound(
            new LabelTextBox { IsMandatory = true, TriggerOnlyOnLostFocus = false, Width = 300 },
            LabelTextBox.TextProperty,
            nameof(PersonViewModel.Name),
            vm);
        using var host = OffScreenHost.Show(sut);

        // Act & Assert
        sut.Text = "x";
        sut.Text = string.Empty;
        host.Settle();
        Assert.Equal("Field is required", sut.ActualValidationText);

        sut.Text = "ab";
        host.Settle();
        Assert.Equal("At least 3 letters", sut.ActualValidationText);
    }

    [StaFact]
    public void LabelTextBox_ClearedWithTheClearButton_ShowsTheViewModelsRequiredMessage()
    {
        // Arrange
        UseEnglishUi();
        var vm = new PersonViewModel();
        var sut = Bound(
            new LabelTextBox { IsMandatory = true, TriggerOnlyOnLostFocus = false, Width = 300 },
            LabelTextBox.TextProperty,
            nameof(PersonViewModel.Name),
            vm);
        using var host = OffScreenHost.Show(sut);
        sut.Text = "Anna";
        host.Settle();

        // Act
        Click(host, ClearButtonOf(InnerTextBox(sut)));

        // Assert
        Assert.Equal(string.Empty, sut.Text);
        Assert.Equal(string.Empty, sut.ValidationText);
        Assert.Equal("Name is required", sut.ActualValidationText);
        Assert.False(sut.IsValid());
    }

    [StaFact]
    public void LabelTextBox_TextThatIsNotANumber_ShowsWpfsConversionError()
    {
        // Arrange
        UseEnglishUi();
        var vm = new PersonViewModel();
        var sut = Bound(new LabelTextBox { Width = 300 }, LabelTextBox.TextProperty, nameof(PersonViewModel.Age), vm);
        using var host = OffScreenHost.Show(sut);

        // Act
        sut.Text = "abc";
        host.Settle();

        // Assert
        Assert.False(string.IsNullOrEmpty(sut.ActualValidationText));
        Assert.False(sut.IsValid());
        Assert.Null(Validation.GetErrorTemplate(sut));
    }

    [StaFact]
    public void LabelIntegerBox_ValueOutsideTheViewModelsRange_ShowsItsMessage()
    {
        // Arrange
        var vm = new PersonViewModel();
        var sut = Bound(
            new LabelIntegerBox { Minimum = 0, Maximum = 100, Width = 300 },
            LabelIntegerBox.ValueProperty,
            nameof(PersonViewModel.Count),
            vm);
        using var host = OffScreenHost.Show(sut);

        // Act
        sut.Value = 11;
        host.Settle();

        // Assert
        Assert.Equal(11, vm.Count);
        Assert.Equal("1 to 10", sut.ActualValidationText);
        Assert.False(sut.IsValid());
    }

    [StaFact]
    public void LabelComboBox_MissingKey_ShowsTheViewModelsMessage()
    {
        // Arrange
        var vm = new PersonViewModel();
        var sut = Bound(
            new LabelComboBox
            {
                Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["DK"] = "Denmark", ["SE"] = "Sweden" },
                Width = 300,
            },
            LabelComboBox.SelectedKeyProperty,
            nameof(PersonViewModel.CountryKey),
            vm);
        using var host = OffScreenHost.Show(sut);

        // Act & Assert
        vm.ValidateAll();
        host.Settle();
        Assert.Equal("Pick a country", sut.ActualValidationText);

        sut.SelectedKey = "DK";
        host.Settle();
        Assert.Equal("DK", vm.CountryKey);
        Assert.Equal(string.Empty, sut.ActualValidationText);
        Assert.True(sut.IsValid());
    }

    [StaFact]
    public void LabelDatePicker_TypedDateStillReachesTheViewModel_WhileItHasAnError()
    {
        // Arrange
        var christmasEve = new DateTime(2026, 12, 24, 0, 0, 0, DateTimeKind.Unspecified);
        var text = new LabelDatePicker { CustomCulture = EnUs, SelectedDate = christmasEve }.Text;
        var vm = new PersonViewModel();
        var sut = Bound(
            new LabelDatePicker { CustomCulture = EnUs, Width = 300 },
            LabelDatePicker.SelectedDateProperty,
            nameof(PersonViewModel.StartDate),
            vm);
        using var host = OffScreenHost.Show(sut);
        vm.RequireFutureStart("Must be in the future");
        host.Settle();
        Assert.Equal("Must be in the future", sut.ActualValidationText);

        // Act
        sut.Text = text;
        host.Settle();

        // Assert
        Assert.Equal(christmasEve, sut.SelectedDate);
        Assert.Equal(christmasEve, vm.StartDate);
    }

    [StaFact]
    public void LabelCheckBox_TermsNotAccepted_ShowsTheViewModelsMessage()
    {
        // Arrange
        var vm = new PersonViewModel();
        var sut = Bound(new LabelCheckBox { Width = 300 }, LabelCheckBox.IsCheckedProperty, nameof(PersonViewModel.AcceptTerms), vm);
        using var host = OffScreenHost.Show(sut);

        // Act & Assert
        vm.ValidateAll();
        host.Settle();
        Assert.True(ShowsText(sut, "Accept the terms"));
        Assert.False(((ILabelControlBase)sut).IsValid());

        sut.IsChecked = true;
        host.Settle();
        Assert.False(ShowsText(sut, "Accept the terms"));
        Assert.True(((ILabelControlBase)sut).IsValid());
    }

    [StaFact]
    public void ErrorsAllClearedAtOnce_LeaveEveryField()
    {
        // Arrange
        UseEnglishUi();
        var vm = new PersonViewModel();
        var name = Bound(new LabelTextBox { Width = 300 }, LabelTextBox.TextProperty, nameof(PersonViewModel.Name), vm);
        var count = Bound(new LabelIntegerBox { Width = 300 }, LabelIntegerBox.ValueProperty, nameof(PersonViewModel.Count), vm);
        var terms = Bound(new LabelCheckBox { Width = 300 }, LabelCheckBox.IsCheckedProperty, nameof(PersonViewModel.AcceptTerms), vm);
        var form = new StackPanel { Children = { name, count, terms } };
        using var host = OffScreenHost.Show(form);
        vm.Count = 0;
        vm.ValidateAll();
        host.Settle();
        Assert.Equal("Name is required", name.ActualValidationText);
        Assert.Equal("1 to 10", count.ActualValidationText);
        Assert.True(ShowsText(terms, "Accept the terms"));

        // Act
        vm.ClearAll();
        host.Settle();

        // Assert
        Assert.Equal(string.Empty, name.ActualValidationText);
        Assert.Equal(string.Empty, count.ActualValidationText);
        Assert.False(ShowsText(terms, "Accept the terms"));
        Assert.True(name.IsValid());
        Assert.True(count.IsValid());
        Assert.True(((ILabelControlBase)terms).IsValid());
    }

    private static T Bound<T>(
        T field,
        DependencyProperty property,
        string path,
        PersonViewModel vm)
        where T : FrameworkElement
    {
        field.DataContext = vm;
        field.SetBinding(
            property,
            new Binding(path) { Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
        return field;
    }

    private static bool ShowsText(
        FrameworkElement field,
        string text)
        => field
            .FindChildren<TextBlock>(forceUsingTheVisualTreeHelper: true)
            .Any(x => x.IsVisible && string.Equals(x.Text, text, StringComparison.Ordinal));

    private static TextBox InnerTextBox(LabelTextBox field)
        => field.FindChildren<TextBox>().Single();

    private static Button ClearButtonOf(TextBox textBox)
        => textBox.FindChildren<Button>(forceUsingTheVisualTreeHelper: true)
            .Single(x => string.Equals(x.Name, "PART_ClearTextButton", StringComparison.Ordinal));

    /// <summary>
    /// The clear buttons ask whether they can clear again, as after any input in an app, then one is clicked.
    /// </summary>
    private static void Click(
        OffScreenHost host,
        Button button)
    {
        System.Windows.Input.CommandManager.InvalidateRequerySuggested();
        host.Settle();

        ((IInvokeProvider)new ButtonAutomationPeer(button).GetPattern(PatternInterface.Invoke)!).Invoke();
        host.Settle();
    }

    private static void UseEnglishUi()
        => Thread.CurrentThread.CurrentUICulture = EnUs;
}