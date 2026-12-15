namespace Atc.Wpf.Controls.Tests.ValueConverters;

/// <summary>
/// Atc.XamlToolkit's value-converters schema URL names its converters from 4.1.1 on (before, only the CLR form found
/// them). src/Atc.Wpf/ValueConverters/@Readme.md shows both forms.
/// </summary>
public sealed class ToolkitValueConverterSchemaTests
{
    private const string Xaml =
        """
        <ResourceDictionary
            xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
            xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
            xmlns:atcToolkitValueConverters="https://github.com/atc-net/atc-xaml-toolkit/tree/main/schemas/value-converters">
            <atcToolkitValueConverters:BoolToInverseBoolValueConverter x:Key="Converter" />
        </ResourceDictionary>
        """;

    [StaFact]
    public void The_toolkit_schema_url_finds_its_converters_in_xaml()
    {
        // XAML looks the schema up in the loaded assemblies.
        _ = typeof(Atc.XamlToolkit.ValueConverters.BoolToInverseBoolValueConverter).Assembly;

        var resources = (ResourceDictionary)XamlReader.Parse(Xaml);

        Assert.IsType<Atc.XamlToolkit.ValueConverters.BoolToInverseBoolValueConverter>(resources["Converter"]);
    }
}