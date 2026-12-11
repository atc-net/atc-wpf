namespace Atc.Wpf.Controls.Tests.Pickers;

/// <summary>
/// The pickers identify <c>DisplayValue</c> with a field named after it.
/// </summary>
public sealed class PickerDisplayValuePropertyTests
{
    [Theory]
    [InlineData(typeof(FilePicker))]
    [InlineData(typeof(DirectoryPicker))]
    public void DisplayValueProperty_IdentifiesDisplayValue(Type pickerType)
    {
        ArgumentNullException.ThrowIfNull(pickerType);

        var displayValueField = pickerType.GetField("DisplayValueProperty", BindingFlags.Public | BindingFlags.Static);

        Assert.NotNull(displayValueField);
        var property = Assert.IsType<DependencyProperty>(displayValueField.GetValue(null));
        Assert.Equal("DisplayValue", property.Name);
    }
}