namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// A view model that clears its errors with one <see cref="INotifyDataErrorInfo.ErrorsChanged"/> naming no property
/// (Atc.XamlToolkit 4.3's <c>ClearAllErrors</c>, and other validators) is not read again by WPF's bindings, so a Label
/// field reads its bindings again itself. It never replaces what the user typed: a value WPF could not convert and an
/// edit not yet written back stay.
/// </summary>
[Collection(nameof(FormatCultureTestGroup))]
public sealed class LabelFieldUnnamedErrorsChangedTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void ErrorsClearedWithAnUnnamedEvent_LeaveTheFields()
    {
        // Arrange
        var vm = new UnnamedErrorsViewModel();
        var name = Bound(new LabelTextBox { Width = 300 }, LabelTextBox.TextProperty, nameof(UnnamedErrorsViewModel.Name), vm);
        var count = Bound(new LabelIntegerBox { Width = 300 }, LabelIntegerBox.ValueProperty, nameof(UnnamedErrorsViewModel.Count), vm);
        using var host = OffScreenHost.Show(new StackPanel { Children = { name, count } });
        vm.SetError(nameof(UnnamedErrorsViewModel.Name), "Name is taken");
        vm.SetError(nameof(UnnamedErrorsViewModel.Count), "Too many");
        host.Settle();
        Assert.Equal("Name is taken", name.DataErrorText);
        Assert.Equal("Too many", count.DataErrorText);

        // Act
        vm.ClearAllWithoutNames();
        host.Settle();

        // Assert
        Assert.Equal(string.Empty, name.DataErrorText);
        Assert.Equal(string.Empty, count.DataErrorText);
        Assert.False(Validation.GetHasError(name));
        Assert.True(name.IsValid());
        Assert.True(count.IsValid());
    }

    [StaFact]
    public void ErrorsClearedWithAnUnnamedEventOnAnotherThread_LeaveTheField()
    {
        // Arrange
        var vm = new UnnamedErrorsViewModel();
        var sut = Bound(new LabelTextBox { Width = 300 }, LabelTextBox.TextProperty, nameof(UnnamedErrorsViewModel.Name), vm);
        using var host = OffScreenHost.Show(sut);
        vm.SetError(nameof(UnnamedErrorsViewModel.Name), "Name is taken");
        host.Settle();
        Assert.Equal("Name is taken", sut.DataErrorText);

        // Act
        Task.Run(vm.ClearAllWithoutNames).Wait(TestContext.Current.CancellationToken);
        host.Settle();

        // Assert
        Assert.Equal(string.Empty, sut.DataErrorText);
        Assert.True(sut.IsValid());
    }

    [StaFact]
    public void ValueThatCouldNotBeConverted_StaysAfterAnUnnamedClear()
    {
        // Arrange
        var vm = new UnnamedErrorsViewModel();
        var sut = Bound(new LabelTextBox { Width = 300 }, LabelTextBox.TextProperty, nameof(UnnamedErrorsViewModel.Count), vm);
        using var host = OffScreenHost.Show(sut);
        sut.Text = "abc";
        host.Settle();
        Assert.True(Validation.GetHasError(sut));

        // Act
        vm.ClearAllWithoutNames();
        host.Settle();

        // Assert
        Assert.Equal("abc", sut.Text);
        Assert.True(Validation.GetHasError(sut));
        Assert.Equal(5, vm.Count);
    }

    [StaFact]
    public void ValidationRuleError_StaysAfterAnUnnamedClear()
    {
        // Arrange
        var vm = new UnnamedErrorsViewModel();
        var sut = new LabelTextBox { Width = 300, DataContext = vm };
        var binding = new Binding(nameof(UnnamedErrorsViewModel.Name))
        {
            Mode = BindingMode.TwoWay,
            UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged,
        };
        binding.ValidationRules.Add(new RejectAfterUpdateValidationRule());
        sut.SetBinding(LabelTextBox.TextProperty, binding);
        using var host = OffScreenHost.Show(sut);
        sut.Text = "Grace";
        host.Settle();
        Assert.Equal("Grace", vm.Name);
        Assert.Equal("Not allowed", sut.DataErrorText);

        // Act
        vm.ClearAllWithoutNames();
        host.Settle();

        // Assert
        Assert.Equal("Not allowed", sut.DataErrorText);
        Assert.True(Validation.GetHasError(sut));
    }

    [StaFact]
    public void EditNotWrittenBack_StaysAfterAnUnnamedClear()
    {
        // Arrange
        var vm = new UnnamedErrorsViewModel();
        var sut = new LabelTextBox { Width = 300, DataContext = vm };
        sut.SetBinding(
            LabelTextBox.TextProperty,
            new Binding(nameof(UnnamedErrorsViewModel.Name)) { Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.Explicit });
        using var host = OffScreenHost.Show(sut);
        vm.SetError(nameof(UnnamedErrorsViewModel.Name), "Name is taken");
        host.Settle();
        sut.Text = "Grace";
        Assert.True(BindingOperations.GetBindingExpression(sut, LabelTextBox.TextProperty)!.IsDirty);

        // Act
        vm.ClearAllWithoutNames();
        host.Settle();

        // Assert
        Assert.Equal("Grace", sut.Text);
        Assert.Equal("Ada", vm.Name);
    }

    [StaFact]
    public void NamedEventForAnotherProperty_LeavesTheFieldAlone()
    {
        // Arrange
        var vm = new UnnamedErrorsViewModel();
        var sut = Bound(new LabelTextBox { Width = 300 }, LabelTextBox.TextProperty, nameof(UnnamedErrorsViewModel.Name), vm);
        using var host = OffScreenHost.Show(sut);
        vm.SetError(nameof(UnnamedErrorsViewModel.Name), "Name is taken");
        host.Settle();
        var reads = vm.NameReads;

        // Act
        vm.RaiseErrorsChanged(nameof(UnnamedErrorsViewModel.Count));
        host.Settle();

        // Assert
        Assert.Equal(reads, vm.NameReads);
        Assert.Equal("Name is taken", sut.DataErrorText);
    }

    private static T Bound<T>(
        T field,
        DependencyProperty property,
        string path,
        UnnamedErrorsViewModel vm)
        where T : FrameworkElement
    {
        field.DataContext = vm;
        field.SetBinding(
            property,
            new Binding(path) { Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
        return field;
    }

    /// <summary>
    /// Rejects every value once it has been written to the view model.
    /// </summary>
    private sealed class RejectAfterUpdateValidationRule : ValidationRule
    {
        public RejectAfterUpdateValidationRule()
            : base(ValidationStep.UpdatedValue, validatesOnTargetUpdated: false)
        {
        }

        public override System.Windows.Controls.ValidationResult Validate(
            object value,
            CultureInfo cultureInfo)
            => new(isValid: false, errorContent: "Not allowed");
    }
}