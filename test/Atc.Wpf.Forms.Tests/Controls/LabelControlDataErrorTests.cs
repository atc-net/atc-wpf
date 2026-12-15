namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// A Label control shows the first error its bindings report (a view model's <see cref="INotifyDataErrorInfo"/>, a
/// validation rule, a conversion) as <see cref="LabelControlBase.DataErrorText"/>, counts it in
/// <see cref="LabelControl.IsValid"/>, and has no red frame. Its own rule message wins in
/// <see cref="LabelControl.ActualValidationText"/>; a note does not.
/// </summary>
public sealed class LabelControlDataErrorTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void DataErrorText_ShowsTheFirstErrorOfABinding()
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        var sut = CreateBound(vm);

        Assert.Equal(string.Empty, sut.DataErrorText);
        Assert.True(sut.IsValid());

        // Act
        vm.SetErrors(nameof(DataErrorsViewModel.Value), "Too short");

        // Assert
        Assert.Equal("Too short", sut.DataErrorText);
        Assert.Equal("Too short", sut.ActualValidationText);
        Assert.False(sut.IsValid());
    }

    [StaFact]
    public void DataErrorText_FollowsAChangedMessage_WhileTheFieldStaysInvalid()
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        var sut = CreateBound(vm);
        vm.SetErrors(nameof(DataErrorsViewModel.Value), "A");

        // Act
        vm.SetErrors(nameof(DataErrorsViewModel.Value), "B");

        // Assert
        Assert.Equal("B", sut.DataErrorText);
        Assert.Equal("B", sut.ActualValidationText);
    }

    [StaFact]
    public void DataErrorText_NextErrorShows_WhenTheFirstGoes()
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        var sut = CreateBound(vm);
        vm.SetErrors(nameof(DataErrorsViewModel.Value), "A", "B");
        Assert.Equal("A", sut.DataErrorText);

        // Act
        vm.SetErrors(nameof(DataErrorsViewModel.Value), "B");

        // Assert
        Assert.Equal("B", sut.DataErrorText);
    }

    [StaFact]
    public void DataErrorText_Empties_WhenTheErrorsAreCleared()
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        var sut = CreateBound(vm);
        vm.SetErrors(nameof(DataErrorsViewModel.Value), "A");

        // Act
        vm.ClearErrors(nameof(DataErrorsViewModel.Value));

        // Assert
        Assert.Equal(string.Empty, sut.DataErrorText);
        Assert.Equal(string.Empty, sut.ActualValidationText);
        Assert.True(sut.IsValid());
    }

    [StaFact]
    public void DataErrorText_SkipsErrorsWithoutText_ButTheFieldStaysInvalid()
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        var sut = CreateBound(vm);

        // Act & Assert
        vm.SetErrors(nameof(DataErrorsViewModel.Value), string.Empty, "B");
        Assert.Equal("B", sut.DataErrorText);

        vm.SetErrors(nameof(DataErrorsViewModel.Value), string.Empty);
        Assert.Equal(string.Empty, sut.DataErrorText);
        Assert.False(sut.IsValid());
    }

    [StaFact]
    public void ActualValidationText_TheFieldsOwnMessageWins()
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        var sut = CreateBound(vm);
        sut.ValidationText = "Own";

        // Act & Assert
        vm.SetErrors(nameof(DataErrorsViewModel.Value), "VM");
        Assert.Equal("Own", sut.ActualValidationText);

        sut.ValidationText = string.Empty;
        Assert.Equal("VM", sut.ActualValidationText);
    }

    [StaFact]
    public void ActualValidationText_AViewModelErrorWinsOverANote()
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        var sut = CreateBound(vm);
        sut.IsValidationTextNote = true;
        sut.ValidationText = "Note";
        Assert.Equal("Note", sut.ActualValidationText);

        // Act & Assert
        vm.SetErrors(nameof(DataErrorsViewModel.Value), "VM");
        Assert.Equal("VM", sut.ActualValidationText);

        vm.ClearErrors(nameof(DataErrorsViewModel.Value));
        Assert.Equal("Note", sut.ActualValidationText);
    }

    [StaFact]
    public void ErrorTemplate_IsNoneForLabelControls_ButStaysForOtherControls()
    {
        Assert.Null(Validation.GetErrorTemplate(new LabelControl()));
        Assert.Null(Validation.GetErrorTemplate(new LabelCheckBox()));
        Assert.NotNull(Validation.GetErrorTemplate(new TextBox()));
    }

    [StaFact]
    public void ErrorTemplate_IsWpfsFrame_WhileTheMessageRowIsHidden_AndTheAppsOwnStillWins()
    {
        // Arrange
        var sut = new LabelControl();
        var own = new ControlTemplate();

        // Act & Assert
        sut.HideAreas = LabelControlHideAreasType.Validation;
        Assert.Same(Validation.GetErrorTemplate(new TextBox()), Validation.GetErrorTemplate(sut));

        sut.HideAreas = LabelControlHideAreasType.Information;
        Assert.Null(Validation.GetErrorTemplate(sut));

        Validation.SetErrorTemplate(sut, own);
        sut.HideAreas = LabelControlHideAreasType.All;
        Assert.Same(own, Validation.GetErrorTemplate(sut));

        // An app's {x:Null}: no frame at all, also with the row hidden, whichever of the two is set first.
        var noneFirst = new LabelControl();
        Validation.SetErrorTemplate(noneFirst, null);
        noneFirst.HideAreas = LabelControlHideAreasType.Validation;
        Assert.Null(Validation.GetErrorTemplate(noneFirst));

        var hiddenFirst = new LabelControl { HideAreas = LabelControlHideAreasType.Validation };
        Validation.SetErrorTemplate(hiddenFirst, null);
        Assert.Null(Validation.GetErrorTemplate(hiddenFirst));
    }

    [StaFact]
    public void AnAppsOwnField_WhoseRowShowsItsValidationText_ShowsAViewModelError_AndItsOwnMessageWins()
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        var field = new AppField { DataContext = vm, Width = 300 };
        BindTag(field);
        using var host = OffScreenHost.Show(field);

        // Act
        vm.SetErrors(nameof(DataErrorsViewModel.Value), "From the view model");
        host.Settle();

        // Assert
        Assert.Equal("From the view model", field.Row.ActualValidationText);
        Assert.True(ShowsText(field, "From the view model"));

        // Act & Assert: the field's own message wins, as in Atc's fields.
        field.ValidationText = "Own rule";
        host.Settle();
        Assert.Equal("Own rule", field.Row.ActualValidationText);

        field.ValidationText = string.Empty;
        vm.ClearErrors(nameof(DataErrorsViewModel.Value));
        host.Settle();
        Assert.Equal(string.Empty, field.Row.ActualValidationText);
    }

    [StaFact]
    public void IsValidExtension_LabelCheckBoxWithAViewModelError_IsFalse()
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        var box = new LabelCheckBox { DataContext = vm };
        BindTag(box);
        Assert.True(((ILabelControlBase)box).IsValid());

        // Act
        vm.SetErrors(nameof(DataErrorsViewModel.Value), "Required");

        // Assert
        Assert.False(((ILabelControlBase)box).IsValid());
        Assert.Equal("Required", box.DataErrorText);
    }

    [StaFact]
    public void DataErrorText_ErrorRaisedOnAnotherThread_ShowsOnTheUiThread()
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        var sut = CreateBound(vm);

        // Act
        Task.Run(() => vm.SetErrors(nameof(DataErrorsViewModel.Value), "Late")).Wait();

        // Assert
        Assert.True(DispatcherPump.Until(() => string.Equals(sut.DataErrorText, "Late", StringComparison.Ordinal)));
        Assert.False(sut.IsValid());
    }

    [StaFact]
    public void DataErrorText_NewDataContextWithoutErrors_Empties()
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        var sut = CreateBound(vm);
        vm.SetErrors(nameof(DataErrorsViewModel.Value), "A");

        // Act
        sut.DataContext = new DataErrorsViewModel();

        // Assert
        Assert.Equal(string.Empty, sut.DataErrorText);
        Assert.True(sut.IsValid());
    }

    [StaFact]
    public void LabelControl_BoundToALongLivedViewModelWithErrors_IsCollected()
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        vm.SetErrors(nameof(DataErrorsViewModel.Value), "A");

        // Act
        var reference = ControlLeakProbe.Create(() =>
        {
            var control = CreateBound(vm);
            Assert.Equal("A", control.DataErrorText);
            return control;
        });

        // Assert
        Assert.True(ControlLeakProbe.IsCollected(reference));
        GC.KeepAlive(vm);
    }

    [StaFact]
    public void LabelControl_WhoseErrorsWereCleared_IsCollected()
    {
        // Arrange
        var vm = new DataErrorsViewModel();

        // Act: without errors the control's Validation.Errors is WPF's one shared empty collection.
        var reference = ControlLeakProbe.Create(() =>
        {
            var control = CreateBound(vm);
            vm.SetErrors(nameof(DataErrorsViewModel.Value), "A");
            vm.ClearErrors(nameof(DataErrorsViewModel.Value));
            Assert.Equal(string.Empty, control.DataErrorText);
            return control;
        });

        // Assert
        Assert.True(ControlLeakProbe.IsCollected(reference));
        GC.KeepAlive(vm);
    }

    private static LabelControl CreateBound(DataErrorsViewModel vm)
    {
        var control = new LabelControl { DataContext = vm };
        BindTag(control);
        return control;
    }

    private static void BindTag(FrameworkElement element)
        => element.SetBinding(
            FrameworkElement.TagProperty,
            new Binding(nameof(DataErrorsViewModel.Value)) { Mode = BindingMode.TwoWay });

    private static bool ShowsText(
        FrameworkElement element,
        string text)
        => element
            .FindChildren<TextBlock>(forceUsingTheVisualTreeHelper: true)
            .Any(x => x.IsVisible && string.Equals(x.Text, text, StringComparison.Ordinal));

    /// <summary>
    /// An application's own field, written as Atc's were before they showed a view model's errors: a LabelContent as
    /// its content, with the row bound to the field's ValidationText.
    /// </summary>
    private sealed class AppField : LabelControl
    {
        public AppField()
        {
            Row = new LabelContent { Content = new TextBox() };
            Row.SetBinding(ValidationTextProperty, new Binding(nameof(ValidationText)) { Source = this });
            Content = Row;
        }

        public LabelContent Row { get; }
    }
}