// ReSharper disable once CheckNamespace
namespace Atc.Wpf.Tests.ValueConverters;

public sealed class FirstNotNullMultiValueConverterTests
{
    private readonly FirstNotNullMultiValueConverter converter = new();

    [Fact]
    public void Convert_TheFirstSetValueWins()
        => Assert.Equal("override", Convert("override", "default"));

    [Fact]
    public void Convert_NullAndUnsetValue_AreSkipped()
    {
        Assert.Equal("default", Convert(null, "default"));
        Assert.Equal("default", Convert(DependencyProperty.UnsetValue, "default"));
        Assert.Equal(3, Convert(null, DependencyProperty.UnsetValue, 3, 4));
    }

    [Fact]
    public void Convert_NothingSet_ReturnsUnsetValue_SoTheFallbackApplies()
    {
        Assert.Same(DependencyProperty.UnsetValue, Convert(null, DependencyProperty.UnsetValue));
        Assert.Same(DependencyProperty.UnsetValue, Convert());
        Assert.Same(DependencyProperty.UnsetValue, converter.Convert((object[]?)null, typeof(object), parameter: null, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void Convert_EmptyString_IsSet_UnlessTreatedAsNull()
    {
        Assert.Equal(string.Empty, Convert(string.Empty, "default"));

        converter.TreatEmptyStringAsNull = true;

        Assert.Equal("default", Convert(string.Empty, "default"));
        Assert.Equal(" ", Convert(" ", "default"));
    }

    [Fact]
    public void Convert_OneValue()
    {
        Assert.Equal(5, converter.Convert(5, typeof(object), parameter: null, CultureInfo.InvariantCulture));
        Assert.Same(DependencyProperty.UnsetValue, converter.Convert((object?)null, typeof(object), parameter: null, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void ConvertBack_IsNotSupported()
        => Assert.Throws<NotSupportedException>(() => converter.ConvertBack("x", [typeof(string), typeof(string)], parameter: null, CultureInfo.InvariantCulture));

    [StaFact]
    public void MultiBinding_UsesTheOverride_ElseTheDefault_ElseTheFallback()
    {
        var source = new OverrideSource { Default = "grid" };
        var textBlock = new TextBlock();
        var multiBinding = new MultiBinding { Converter = FirstNotNullMultiValueConverter.Instance, FallbackValue = "none" };
        multiBinding.Bindings.Add(new Binding(nameof(OverrideSource.Override)) { Source = source });
        multiBinding.Bindings.Add(new Binding(nameof(OverrideSource.Default)) { Source = source });
        textBlock.SetBinding(TextBlock.TextProperty, multiBinding);

        Assert.Equal("grid", textBlock.Text);

        source.Override = "camera";
        Assert.Equal("camera", textBlock.Text);

        source.Override = null;
        source.Default = null;
        Assert.Equal("none", textBlock.Text);
    }

    private object? Convert(params object?[] values)
        => converter.Convert(values!, typeof(object), parameter: null, CultureInfo.InvariantCulture);

    private sealed class OverrideSource : INotifyPropertyChanged
    {
        private string? overrideValue;
        private string? defaultValue;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string? Override
        {
            get => overrideValue;
            set
            {
                overrideValue = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Override)));
            }
        }

        public string? Default
        {
            get => defaultValue;
            set
            {
                defaultValue = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Default)));
            }
        }
    }
}