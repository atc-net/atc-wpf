namespace Atc.Wpf.MarkupExtensions;

/// <summary>
/// Markup Extension: EnumToArrayBindingSourceExtension.
/// </summary>
/// <seealso cref="MarkupExtension" />
/// <remarks>
/// The texts ([LocalizedDescription] and the first item) are in the app's language,
/// <see cref="Translation.CultureManager.UiCulture"/>, and follow a switch of it: as the source of a binding
/// (<c>{Binding Source={atc:...}}</c>), on a property and in a style setter the list is made again in the new language.
/// <see cref="ProvideValue"/> called in code gives the list once, in the current UI culture.
/// </remarks>
/// <example>
///     <![CDATA[<ComboBox ItemsSource="{Binding Source={local:EnumToArrayBindingSourceExtension {x:Type local:TheEnum}}}"/>]]>
/// </example>
// ReSharper disable RedundantOverload.Global
[SuppressMessage("Blocker Code Smell", "S3427:Method overloads with default parameter values should not overlap ", Justification = "WPF markup need to have overload constructors in order to work.")]
public sealed class EnumToArrayBindingSourceExtension : MarkupExtension
{
    private Type? enumType;

    /// <summary>
    /// Initializes a new instance of the <see cref="EnumToArrayBindingSourceExtension"/> class.
    /// </summary>
    public EnumToArrayBindingSourceExtension()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EnumToArrayBindingSourceExtension"/> class.
    /// </summary>
    /// <param name="enumType">Type of the enum.</param>
    public EnumToArrayBindingSourceExtension(Type enumType)
        : this(
            enumType,
            DropDownFirstItemType.None,
            includeDefault: false,
            useDescriptionAttribute: true,
            SortDirectionType.None)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EnumToArrayBindingSourceExtension"/> class.
    /// </summary>
    /// <param name="enumType">Type of the enum.</param>
    /// <param name="firstItemType">Type of the first item.</param>
    public EnumToArrayBindingSourceExtension(
        Type enumType,
        DropDownFirstItemType firstItemType = DropDownFirstItemType.None)
        : this(
            enumType,
            firstItemType,
            includeDefault: false,
            useDescriptionAttribute: true,
            SortDirectionType.None)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EnumToArrayBindingSourceExtension"/> class.
    /// </summary>
    /// <param name="enumType">Type of the enum.</param>
    /// <param name="firstItemType">First type of the item.</param>
    /// <param name="includeDefault">if set to <see langword="true" /> [include default].</param>
    /// <param name="useDescriptionAttribute">if set to <see langword="true" /> [use description attribute].</param>
    public EnumToArrayBindingSourceExtension(
        Type enumType,
        DropDownFirstItemType firstItemType = DropDownFirstItemType.None,
        bool includeDefault = false,
        bool useDescriptionAttribute = true)
        : this(
            enumType,
            firstItemType,
            includeDefault,
            useDescriptionAttribute,
            SortDirectionType.None)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EnumToArrayBindingSourceExtension"/> class.
    /// </summary>
    /// <param name="enumType">Type of the enum.</param>
    /// <param name="firstItemType">First type of the item.</param>
    /// <param name="includeDefault">if set to <see langword="true" /> [include default].</param>
    /// <param name="useDescriptionAttribute">if set to <see langword="true" /> [use description attribute].</param>
    /// <param name="sortDirectionType">Type of the sort direction.</param>
    public EnumToArrayBindingSourceExtension(
        Type enumType,
        DropDownFirstItemType firstItemType = DropDownFirstItemType.None,
        bool includeDefault = false,
        bool useDescriptionAttribute = true,
        SortDirectionType sortDirectionType = SortDirectionType.None)
    {
        EnumType = enumType;
        FirstItemType = firstItemType;
        IncludeDefault = includeDefault;
        UseDescriptionAttribute = useDescriptionAttribute;
        SortDirectionType = sortDirectionType;
    }

    /// <summary>
    /// Gets or sets the type of the enum.
    /// </summary>
    /// <value>
    /// The type of the enum.
    /// </value>
    /// <exception cref="ArgumentException">Type must be for an Enum.</exception>
    public Type? EnumType
    {
        get => enumType;
        set
        {
            if (value == enumType)
            {
                return;
            }

            if (value is not null)
            {
                var type = Nullable.GetUnderlyingType(value) ?? value;
                if (!type.IsEnum)
                {
                    throw new UnexpectedTypeException($"Type {type.FullName} is not a enumerated type");
                }
            }

            enumType = value;
        }
    }

    /// <summary>
    /// Gets or sets the first type of the item.
    /// </summary>
    /// <value>
    /// The first type of the item. The default is <see cref="DropDownFirstItemType.None"/>.
    /// </value>
    public DropDownFirstItemType FirstItemType { get; set; } = DropDownFirstItemType.None;

    /// <summary>
    /// Gets or sets a value indicating whether [include default].
    /// </summary>
    /// <value>
    ///   <see langword="true" /> if [include default]; otherwise, <see langword="false" />.
    /// </value>
    public bool IncludeDefault { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether [use description attribute].
    /// </summary>
    /// <value>
    /// <see langword="true" /> if [use description attribute]; otherwise, <see langword="false" />. The default is
    /// <see langword="true" /> with every constructor, so the property syntax shows the same texts as the positional one.
    /// </value>
    public bool UseDescriptionAttribute { get; set; } = true;

    /// <summary>
    /// Gets or sets the type of the sort direction.
    /// </summary>
    /// <value>
    /// The type of the sort direction.
    /// </value>
    public SortDirectionType SortDirectionType { get; set; } = SortDirectionType.None;

    /// <summary>
    /// Provides the value: in XAML a value that follows a switch of <see cref="Translation.CultureManager.UiCulture"/>
    /// (a data provider for <c>{Binding Source=...}</c>, a binding for a property or a style setter); in code, with no
    /// service provider, the array of texts itself.
    /// </summary>
    /// <param name="serviceProvider">The service provider.</param>
    /// <exception cref="InvalidOperationException">The EnumType must be specified.</exception>
    public override object ProvideValue(IServiceProvider serviceProvider)
        => EnumBindingSourceProvider.ProvideValue(
            this,
            serviceProvider,
            GetEnumValues);

    private Array GetEnumValues()
    {
        if (enumType is null)
        {
            throw new InvalidOperationException("The EnumType must be specified.");
        }

        var actualEnumType = Nullable.GetUnderlyingType(enumType) ?? enumType;
        var enumValues = EnumHelper.ConvertEnumToArray(
            actualEnumType,
            FirstItemType,
            UseDescriptionAttribute,
            IncludeDefault,
            SortDirectionType);

        if (actualEnumType == enumType)
        {
            return enumValues;
        }

        // For a nullable enum the first slot stands for "no value" and stays null. The converted array holds
        // the enum names, not the enum values, so the new array must use the same element type.
        var tempArray = Array.CreateInstance(
            enumValues.GetType().GetElementType()!,
            enumValues.Length + 1);
        Array.Copy(
            enumValues,
            sourceIndex: 0,
            tempArray,
            destinationIndex: 1,
            enumValues.Length);
        return tempArray;
    }
}