namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// Every Label control of Forms shows an error its bindings report (here a view model's
/// <see cref="INotifyDataErrorInfo"/> error) in its own message row, counts it as invalid, has no red frame and
/// makes no binding errors; the error goes again when the view model clears it.
/// </summary>
public sealed class LabelControlDataErrorContractTests : IDisposable
{
    private const string Message = "From the view model";

    /// <summary>
    /// Base classes of the fields, and a pair of selectors shown side by side: no message row of their own.
    /// </summary>
    private static readonly Type[] WithoutARow =
    [
        typeof(LabelControl),
        typeof(LabelNumberControl),
        typeof(LabelDecimalNumberControl),
        typeof(LabelIntegerNumberControl),
        typeof(LabelThemeAndAccentColorSelectors),
    ];

    /// <summary>
    /// FontPicker.xaml takes a StaticResource from the application's theme, which a test process has no application for.
    /// </summary>
    private static readonly Type[] NeedsTheApplicationsTheme =
    [
        typeof(LabelFontPicker),
    ];

    public static TheoryData<Type> FieldTypes
    {
        get
        {
            var data = new TheoryData<Type>();

            foreach (var type in FieldTypeList())
            {
                data.Add(type);
            }

            return data;
        }
    }

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [MemberData(nameof(FieldTypes))]
    public void AViewModelError_IsShownInTheRow_AndMakesTheFieldInvalid(
        Type type)
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        ArgumentNullException.ThrowIfNull(type);
        var field = (LabelControlBase)Activator.CreateInstance(type)!;
        field.DataContext = vm;
        field.SetBinding(
            FrameworkElement.TagProperty,
            new Binding(nameof(DataErrorsViewModel.Value)) { Mode = BindingMode.TwoWay });

        using var host = OffScreenHost.Show(field);
        using var capture = BindingTraceCapture.Start();
        Assert.True(((ILabelControlBase)field).IsValid(), $"{type.Name} is invalid before any error.");

        // Act
        vm.SetErrors(nameof(DataErrorsViewModel.Value), Message);
        host.Settle();

        // Assert
        Assert.False(((ILabelControlBase)field).IsValid(), $"{type.Name} is valid with a view model error.");
        Assert.True(ShowsMessage(field), $"{type.Name} does not show the view model's error.");
        Assert.Null(Validation.GetErrorTemplate(field));
        Assert.Empty(capture.Events);

        // Act: cleared again.
        vm.ClearErrors(nameof(DataErrorsViewModel.Value));
        host.Settle();

        // Assert
        Assert.True(((ILabelControlBase)field).IsValid(), $"{type.Name} stays invalid after the error is cleared.");
        Assert.False(ShowsMessage(field), $"{type.Name} still shows the cleared error.");
    }

    [StaTheory]
    [MemberData(nameof(FieldTypes))]
    public void WithTheMessageRowHidden_AViewModelError_GetsWpfsFrame(Type type)
    {
        // Arrange
        var vm = new DataErrorsViewModel();
        ArgumentNullException.ThrowIfNull(type);
        var field = (LabelControlBase)Activator.CreateInstance(type)!;
        field.HideAreas = LabelControlHideAreasType.All;
        field.DataContext = vm;
        field.SetBinding(
            FrameworkElement.TagProperty,
            new Binding(nameof(DataErrorsViewModel.Value)) { Mode = BindingMode.TwoWay });
        using var host = OffScreenHost.Show(field);

        // Act
        vm.SetErrors(nameof(DataErrorsViewModel.Value), Message);
        host.Settle();

        // Assert
        Assert.True(
            System.Windows.Documents.AdornerLayer.GetAdornerLayer(field)?.GetAdorners(field) is { Length: > 0 },
            $"{type.Name} shows nothing for a view model's error with its message row hidden.");
    }

    [StaFact]
    public void EveryLabelTypeLeftOut_HasNoMessageRow_OrNeedsTheApplicationsTheme()
    {
        foreach (var type in WithoutARow)
        {
            var control = (LabelControlBase)Activator.CreateInstance(type)!;
            Assert.False(control.Content is LabelContent, $"{type.Name} has a LabelContent.");
        }

        foreach (var type in FieldTypeList())
        {
            var control = (LabelControlBase)Activator.CreateInstance(type)!;
            Assert.True(
                control is LabelContent || control.Content is LabelContent,
                $"{type.Name} has no LabelContent.");
        }
    }

    private static IEnumerable<Type> FieldTypeList()
        => AllLabelTypes().Except(WithoutARow).Except(NeedsTheApplicationsTheme);

    private static IEnumerable<Type> AllLabelTypes()
        => typeof(LabelControlBase).Assembly
            .GetExportedTypes()
            .Where(x => x.IsSubclassOf(typeof(LabelControlBase)) &&
                        !x.IsAbstract &&
                        x.GetConstructor(Type.EmptyTypes) is not null)
            .OrderBy(x => x.Name, StringComparer.Ordinal);

    private static bool ShowsMessage(FrameworkElement field)
        => field
            .FindChildren<TextBlock>(forceUsingTheVisualTreeHelper: true)
            .Any(x => x.IsVisible && string.Equals(x.Text, Message, StringComparison.Ordinal));
}