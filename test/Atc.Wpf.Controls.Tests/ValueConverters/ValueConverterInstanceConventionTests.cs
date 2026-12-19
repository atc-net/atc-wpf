namespace Atc.Wpf.Controls.Tests.ValueConverters;

/// <summary>
/// Every public value converter has a shared <c>Instance</c>, so it is used the same way everywhere:
/// <c>Converter={x:Static prefix:SomeValueConverter.Instance}</c>.
/// </summary>
public sealed class ValueConverterInstanceConventionTests
{
    /// <summary>
    /// Converters that are nothing without their own settings: declared as a resource, each with its settings.
    /// </summary>
    private static readonly HashSet<Type> ConvertersWithoutInstance =
    [
        typeof(Atc.Wpf.ValueConverters.MathValueConverter),
        typeof(Atc.Wpf.ValueConverters.BoolToObjectValueConverter),
        typeof(Atc.Wpf.Controls.Media.W3cSvg.SvgIconConverterExtension),
    ];

    public static TheoryData<string> Assemblies()
        => new(
            typeof(Atc.Wpf.ValueConverters.BoolToVisibilityVisibleValueConverter).Assembly.GetName().Name!,
            typeof(Atc.Wpf.Theming.ValueConverters.IsNiceWindowValueConverter).Assembly.GetName().Name!,
            typeof(Atc.Wpf.FontIcons.ValueConverters.FontIconImageSourceValueConverter).Assembly.GetName().Name!,
            typeof(Atc.Wpf.Controls.Zoom.ValueConverters.ZoomAdjustValueConverter).Assembly.GetName().Name!);

    [Theory]
    [MemberData(nameof(Assemblies))]
    public void Every_public_converter_has_a_shared_Instance(
        string assemblyName)
    {
        var converters = Assembly
            .Load(assemblyName)
            .GetExportedTypes()
            .Where(IsConverter)
            .Where(x => !ConvertersWithoutInstance.Contains(x))
            .ToList();

        Assert.NotEmpty(converters);
        Assert.Empty(converters.Where(x => !HasSharedInstance(x)).Select(x => x.FullName));
    }

    private static bool IsConverter(Type type)
        => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false } &&
           (typeof(IValueConverter).IsAssignableFrom(type) || typeof(IMultiValueConverter).IsAssignableFrom(type));

    private static bool HasSharedInstance(Type type)
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;

        var instanceType = type.GetField("Instance", flags)?.FieldType ??
                           type.GetProperty("Instance", flags)?.PropertyType;

        return instanceType is not null && IsConverter(instanceType);
    }
}