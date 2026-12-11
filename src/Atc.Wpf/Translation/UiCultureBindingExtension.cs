namespace Atc.Wpf.Translation;

/// <summary>
/// A one-way binding whose converter runs again when <see cref="CultureManager.UiCulture"/> changes, so a text a
/// converter makes (a word the server sends, shown through a resx) follows a language switch like
/// <c>{atcTranslation:Resx}</c> does.
/// </summary>
/// <remarks>
/// <para>
/// A plain <c>{Binding Status, Converter=...}</c> runs its converter only when the value changes, so after a switch it
/// keeps the old language until the list is filled again. This binding runs it again on every switch, with
/// <see cref="CultureManager.UiCulture"/> as the converter's culture; a <see cref="StringFormat"/> is applied after it
/// in the element's own culture, as WPF does.
/// </para>
/// <para>
/// It is one-way only. Every such binding follows one source of the language, weakly: no binding keeps its element
/// alive. A switch from another thread is shown on each element's own thread.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// &lt;TextBlock Text="{atcTranslation:UiCultureBinding Status, Converter={x:Static local:ServerTextConverter.Instance}}" /&gt;
/// </code>
/// </example>
[MarkupExtensionReturnType(typeof(object))]
public sealed class UiCultureBindingExtension : MarkupExtension
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UiCultureBindingExtension"/> class.
    /// </summary>
    public UiCultureBindingExtension()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UiCultureBindingExtension"/> class with a path.
    /// </summary>
    /// <param name="path">The path of the value, as in <c>{Binding path}</c>.</param>
    public UiCultureBindingExtension(string path)
        => Path = new PropertyPath(path, Array.Empty<object>());

    /// <summary>
    /// Gets or sets the path of the value.
    /// </summary>
    public PropertyPath? Path { get; set; }

    /// <summary>
    /// Gets or sets the object the path starts from, instead of the data context.
    /// </summary>
    public object? Source { get; set; }

    /// <summary>
    /// Gets or sets the name of the element the path starts from, instead of the data context.
    /// </summary>
    public string? ElementName { get; set; }

    /// <summary>
    /// Gets or sets where the path starts relative to the element, instead of the data context.
    /// </summary>
    public RelativeSource? RelativeSource { get; set; }

    /// <summary>
    /// Gets or sets the converter, run again on every language switch with <see cref="CultureManager.UiCulture"/> as
    /// its culture.
    /// </summary>
    public IValueConverter? Converter { get; set; }

    /// <summary>
    /// Gets or sets the parameter given to <see cref="Converter"/>.
    /// </summary>
    public object? ConverterParameter { get; set; }

    /// <summary>
    /// Gets or sets a format applied to the converted value, in the element's culture.
    /// </summary>
    public string? StringFormat { get; set; }

    /// <summary>
    /// Gets or sets the value shown when the value can't be read.
    /// </summary>
    public object? FallbackValue { get; set; }

    /// <summary>
    /// Gets or sets the value shown for <see langword="null"/>.
    /// </summary>
    public object? TargetNullValue { get; set; }

    /// <summary>
    /// Makes the binding.
    /// </summary>
    /// <param name="serviceProvider">The XAML services; <see langword="null"/> gives the <see cref="MultiBinding"/> itself, for <c>SetBinding</c> in code.</param>
    /// <returns>The binding's value for XAML, or the binding.</returns>
    public override object ProvideValue(IServiceProvider serviceProvider)
    {
        var value = new Binding { Mode = BindingMode.OneWay };

        if (Path is not null)
        {
            value.Path = Path;
        }

        if (Source is not null)
        {
            value.Source = Source;
        }
        else if (ElementName is not null)
        {
            value.ElementName = ElementName;
        }
        else if (RelativeSource is not null)
        {
            value.RelativeSource = RelativeSource;
        }

        var binding = new MultiBinding
        {
            Mode = BindingMode.OneWay,
            Converter = new UiCultureBindingConverter(Converter, StringFormat),
            ConverterParameter = ConverterParameter,
        };

        if (FallbackValue is not null)
        {
            binding.FallbackValue = FallbackValue;
        }

        if (TargetNullValue is not null)
        {
            binding.TargetNullValue = TargetNullValue;
        }

        binding.Bindings.Add(value);
        binding.Bindings.Add(new Binding(nameof(UiCultureSource.Culture))
        {
            Source = UiCultureSource.Instance,
            Mode = BindingMode.OneWay,
        });

        return binding.ProvideValue(serviceProvider);
    }
}