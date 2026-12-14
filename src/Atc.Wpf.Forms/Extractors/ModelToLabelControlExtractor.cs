// ReSharper disable InvertIf
// ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
namespace Atc.Wpf.Forms.Extractors;

/// <summary>
/// Creates label controls from the public properties of a model object.
/// </summary>
[SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
public static class ModelToLabelControlExtractor
{
    /// <summary>
    /// The maximum number of nested model levels the extractor descends into below the root model.
    /// Nested models deeper than this are skipped, so a self-referencing type cannot recurse forever.
    /// </summary>
    public const int MaxNestingDepth = 8;

    /// <summary>
    /// Makes the label control for a property from the property and its value.
    /// </summary>
    private delegate ILabelControlBase CreateLabelControl(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly);

    /// <summary>
    /// Creates a label control for each supported public property of the model, including nested complex types.
    /// </summary>
    /// <remarks>
    /// A <c>[Flags]</c> enum property and a collection of an enum become a <see cref="LabelMultiSelectComboBox"/>, and a
    /// collection of <see cref="string"/> becomes a <see cref="LabelTokenBox"/> that accepts any value. Supported
    /// collections are arrays, <see cref="List{T}"/>, <see cref="HashSet{T}"/> and the collection interfaces they
    /// implement. Other collection properties (any other type implementing <see cref="IEnumerable"/>, such as a
    /// dictionary) and indexed properties are skipped. Nested models are followed at most <see cref="MaxNestingDepth"/>
    /// levels below the root model; deeper models are skipped instead of being extracted, so a
    /// self-referencing type cannot recurse forever. Each property's getter is called once; a property whose getter
    /// throws is left out, with a trace warning that names it. A property hidden by a derived property of the same name
    /// (<c>new</c>) is left out for the derived one.
    /// <para>
    /// The model's attributes say how it is shown, with texts that have a resource type read in the app's language and
    /// read again when it changes: a field's label comes from <see cref="DisplayAttribute.Name"/> or
    /// <see cref="DisplayNameAttribute"/> and its watermark from <see cref="DisplayAttribute.Prompt"/>;
    /// <see cref="DisplayAttribute.Order"/> orders the properties of a type; a property with
    /// <see cref="DisplayAttribute.GroupName"/> gets a group of its own, headed by that name; a nested model's group is
    /// headed by the nested property's display name, else by its class's <see cref="DisplayNameAttribute"/>; and
    /// <c>AutoGenerateField = false</c> leaves a property out. Each field carries the path of its property
    /// (<see cref="LabelControlBase.ModelPropertyPath"/>), so it writes back there whatever its label says.
    /// </para>
    /// </remarks>
    /// <typeparam name="T">The model type.</typeparam>
    /// <param name="model">The model to read properties and values from.</param>
    /// <param name="includeReadOnly">If <see langword="true"/>, properties without a setter are included as read-only controls; otherwise they are skipped.</param>
    /// <param name="groupIdentifier">The group identifier assigned to the created controls.</param>
    /// <returns>The created label controls.</returns>
    public static IList<ILabelControlBase> Extract<T>(
        [DisallowNull] T model,
        bool includeReadOnly = true,
        string groupIdentifier = "")
    {
        ArgumentNullException.ThrowIfNull(model);

        return ExtractType(
            model,
            includeReadOnly,
            groupIdentifier,
            string.Empty,
            GetTypeHeader(model.GetType()),
            depth: 0);
    }

    private static IList<ILabelControlBase> ExtractType<T>(
        [DisallowNull] T model,
        bool includeReadOnly,
        string groupIdentifier,
        string parentGroupIdentifier,
        Func<string>? typeHeader,
        int depth)
    {
        ArgumentNullException.ThrowIfNull(model);

        var labelControls = new List<ILabelControlBase>();

        var type = model.GetType();
        var typeGroupIdentifier = GetTypeGroupIdentifier(model, groupIdentifier, parentGroupIdentifier);

        foreach (var propertyInfo in GetPropertiesOncePerName(type).OrderBy(ModelDisplay.GetOrder))
        {
            if (propertyInfo.GetMethod == null ||
                propertyInfo.GetIndexParameters().Length > 0 ||
                propertyInfo.HasIgnoreDisplayAttribute() ||
                ModelDisplay.IsHidden(propertyInfo))
            {
                continue;
            }

            var isReadOnly = false;

            if (includeReadOnly)
            {
                if (propertyInfo.GetSetMethod() == null)
                {
                    isReadOnly = true;
                }
            }
            else
            {
                if (propertyInfo.GetSetMethod() == null)
                {
                    continue;
                }
            }

            var createLabelControl = ChooseLabelControl(propertyInfo);
            if (createLabelControl is not null)
            {
                if (TryGetPropertyValue(model, type, propertyInfo, out var value))
                {
                    var labelControl = createLabelControl(propertyInfo, value, typeGroupIdentifier, isReadOnly);
                    PlaceInGroup(labelControl, propertyInfo, typeGroupIdentifier, typeHeader);
                    labelControls.Add(labelControl);
                }

                continue;
            }

            if (IsCollectionType(propertyInfo.PropertyType))
            {
                Trace.TraceWarning($"ModelToLabelControlHelper is skipping collection property: {type.Name}.{propertyInfo.Name}");
                continue;
            }

            if (!propertyInfo.PropertyType.IsPrimitive &&
                !IsFrameworkType(propertyInfo.PropertyType))
            {
                if (depth >= MaxNestingDepth)
                {
                    Trace.TraceWarning($"ModelToLabelControlHelper is skipping nested property deeper than {MaxNestingDepth} levels: {type.Name}.{propertyInfo.Name}");
                    continue;
                }

                if (!TryGetPropertyValue(model, type, propertyInfo, out var subModel) ||
                    ExtractComplexType(subModel, includeReadOnly, propertyInfo, labelControls, typeGroupIdentifier, depth + 1))
                {
                    continue;
                }
            }

            Trace.TraceWarning($"ModelToLabelControlHelper is not supporting dataType yet: {propertyInfo.PropertyType}");
        }

        return labelControls;
    }

    /// <summary>
    /// Puts a field made from a property in its group: a property with <see cref="DisplayAttribute.GroupName"/> gets a
    /// group of its own under its type's group, headed by that name; any other field is headed as its type's group is.
    /// </summary>
    private static void PlaceInGroup(
        ILabelControlBase labelControl,
        PropertyInfo propertyInfo,
        string typeGroupIdentifier,
        Func<string>? typeHeader)
    {
        if (labelControl is not LabelControlBase { ModelTexts: { } modelTexts } field)
        {
            return;
        }

        if (ModelDisplay.GetGroupName(propertyInfo) is { } groupName)
        {
            field.GroupIdentifier = $"{typeGroupIdentifier}.{groupName.Key}";
            modelTexts.ColumnGroupIdentifier = typeGroupIdentifier;
            modelTexts.GroupHeaderSource = () => ModelDisplay.GetGroupName(propertyInfo)?.Text ?? groupName.Key;
        }
        else
        {
            modelTexts.GroupHeaderSource = typeHeader;
        }

        field.RefreshModelTexts();
    }

    /// <summary>
    /// Gets where a model type's group heading comes from: its class's <see cref="DisplayNameAttribute"/>, read again on
    /// each switch of the language; null when it has none.
    /// </summary>
    private static Func<string>? GetTypeHeader(Type type)
        => ModelDisplay.GetTypeLabel(type).Length > 0
            ? () => ModelDisplay.GetTypeLabel(type)
            : null;

    /// <summary>
    /// Gets where a nested model's group heading comes from: the nested property's display name, else its type's.
    /// </summary>
    private static Func<string>? GetNestedHeader(
        PropertyInfo propertyInfo,
        Type nestedType)
        => ModelDisplay.HasDisplayName(propertyInfo)
            ? () => ModelDisplay.GetLabel(propertyInfo)
            : GetTypeHeader(nestedType);

    /// <summary>
    /// Gets the public instance properties of a type in their order, each name once: a property hidden by a derived
    /// property of the same name (<c>new</c>, which reflection lists too) is left out for the derived one, as the form's
    /// values are written back by name.
    /// </summary>
    private static IEnumerable<PropertyInfo> GetPropertiesOncePerName(Type type)
    {
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        var byName = new Dictionary<string, PropertyInfo>(properties.Length, StringComparer.Ordinal);

        foreach (var property in properties)
        {
            if (!byName.TryGetValue(property.Name, out var other) ||
                (property.DeclaringType is { } declaringType &&
                 other.DeclaringType is { } otherDeclaringType &&
                 declaringType.IsSubclassOf(otherDeclaringType)))
            {
                byName[property.Name] = property;
            }
        }

        return properties.Where(x => ReferenceEquals(byName[x.Name], x));
    }

    /// <summary>
    /// Reads a property's value with its own getter, once. A getter that throws (a model that is not ready, a computed
    /// value that fails) leaves the property out, with a trace warning, instead of ending the extraction: a control
    /// without the value would show one the model doesn't have, and the form would write it back.
    /// </summary>
    private static bool TryGetPropertyValue(
        object model,
        Type type,
        PropertyInfo propertyInfo,
        out object? value)
    {
        try
        {
            value = propertyInfo.GetValue(model);
            return true;
        }
        catch (TargetInvocationException ex)
        {
            Trace.TraceWarning($"ModelToLabelControlHelper is skipping property whose getter threw: {type.Name}.{propertyInfo.Name}: {ex.InnerException?.Message}");
            value = null;
            return false;
        }
    }

    private static bool IsCollectionType(Type type)
        => type != typeof(string) &&
           typeof(IEnumerable).IsAssignableFrom(type);

    /// <summary>
    /// A type of .NET or WPF (<c>System.*</c>, such as <see cref="TimeSpan"/>, <see cref="Version"/> or
    /// <see cref="CultureInfo"/>) that has no control of its own is not a nested model of the app: it is skipped
    /// instead of being taken apart into its properties (whose getters may throw). A struct with settable parts,
    /// such as <see cref="Point"/> or <see cref="Thickness"/>, is still taken apart into a field per part.
    /// </summary>
    private static bool IsFrameworkType(Type type)
    {
        var nonNullableType = Nullable.GetUnderlyingType(type) ?? type;
        var typeNamespace = nonNullableType.Namespace;
        var isFramework = typeNamespace is not null &&
                          (typeNamespace.Equals("System", StringComparison.Ordinal) ||
                           typeNamespace.StartsWith("System.", StringComparison.Ordinal) ||
                           typeNamespace.Equals("Microsoft", StringComparison.Ordinal) ||
                           typeNamespace.StartsWith("Microsoft.", StringComparison.Ordinal));
        if (!isFramework)
        {
            return false;
        }

        return !nonNullableType.IsValueType ||
               !Array.Exists(
                   nonNullableType.GetProperties(BindingFlags.Public | BindingFlags.Instance),
                   x => x.CanWrite && x.SetMethod?.IsPublic == true && x.GetIndexParameters().Length == 0);
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "OK - errorHandler will handle it")]
    private static bool ExtractComplexType(
        object? subModel,
        bool includeReadOnly,
        PropertyInfo propertyInfo,
        List<ILabelControlBase> labelControls,
        string typeGroupIdentifier,
        int depth)
    {
        if (subModel is not null)
        {
            labelControls.AddRange(
                ExtractType(
                    subModel,
                    includeReadOnly,
                    propertyInfo.Name,
                    typeGroupIdentifier,
                    GetNestedHeader(propertyInfo, subModel.GetType()),
                    depth));

            return true;
        }

        var nonNullableType = propertyInfo.PropertyType.GetNonNullableType();
        if (nonNullableType is not null)
        {
            object? newSubModel = null;

            try
            {
                newSubModel = Activator.CreateInstance(nonNullableType);
            }
            catch
            {
                // Skip
            }

            if (newSubModel is not null)
            {
                labelControls.AddRange(
                    ExtractType(
                        newSubModel,
                        includeReadOnly,
                        propertyInfo.Name,
                        typeGroupIdentifier,
                        GetNestedHeader(propertyInfo, newSubModel.GetType()),
                        depth));

                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Chooses the label control for a property by its type, before its value is read.
    /// </summary>
    /// <returns>What makes the control, or <see langword="null"/> when the type has no control of its own.</returns>
    private static CreateLabelControl? ChooseLabelControl(
        PropertyInfo propertyInfo)
    {
        var propertyType = propertyInfo.PropertyType;

        if (MultiSelectPropertyHelper.IsFlagsEnum(propertyType))
        {
            return CreateLabelMultiSelectComboBox;
        }

        if (propertyType.GetNonNullableType().IsEnum)
        {
            return CreateLabelEnumPicker;
        }

        if (propertyType == typeof(bool) ||
            propertyType == typeof(bool?))
        {
            return CreateLabelCheckBox;
        }

        if (propertyType == typeof(decimal) ||
            propertyType == typeof(decimal?) ||
            propertyType == typeof(double) ||
            propertyType == typeof(double?) ||
            propertyType == typeof(float) ||
            propertyType == typeof(float?))
        {
            return CreateLabelDecimalBox;
        }

        if (propertyType == typeof(Point2D) ||
            propertyType == typeof(Point2D?))
        {
            return CreateLabelDecimalXyBox;
        }

        if (IntegralTypeHelper.IsWideIntegralType(propertyType))
        {
            return CreateLabelWideIntegerBox;
        }

        if (propertyType == typeof(int) ||
            propertyType == typeof(int?) ||
            propertyType == typeof(uint) ||
            propertyType == typeof(uint?) ||
            propertyType == typeof(long) ||
            propertyType == typeof(long?) ||
            propertyType == typeof(ulong) ||
            propertyType == typeof(ulong?) ||
            propertyType == typeof(short) ||
            propertyType == typeof(short?) ||
            propertyType == typeof(ushort) ||
            propertyType == typeof(ushort?))
        {
            return CreateLabelIntegerBox;
        }

        if (propertyType == typeof(Size) ||
            propertyType == typeof(Size?))
        {
            return CreateLabelPixelSizeBox;
        }

        if (propertyType == typeof(string) ||
            propertyType == typeof(Guid) ||
            propertyType == typeof(Guid?))
        {
            return CreateLabelTextBox;
        }

        if (propertyType == typeof(DateTime) ||
            propertyType == typeof(DateTime?) ||
            propertyType == typeof(DateTimeOffset) ||
            propertyType == typeof(DateTimeOffset?))
        {
            return CreateLabelDateTimePicker;
        }

        if (propertyType == typeof(DateOnly) ||
            propertyType == typeof(DateOnly?))
        {
            return CreateLabelDatePicker;
        }

        if (propertyType == typeof(TimeOnly) ||
            propertyType == typeof(TimeOnly?))
        {
            return CreateLabelTimePicker;
        }

        if (propertyType == typeof(DirectoryInfo))
        {
            return CreateLabelDirectoryPicker;
        }

        if (propertyType == typeof(FileInfo))
        {
            return CreateLabelFilePicker;
        }

        if (propertyType == typeof(Color) ||
            propertyType == typeof(Color?))
        {
            return CreateLabelColorSelector;
        }

        if (propertyType == typeof(CultureInfo))
        {
            if (propertyInfo.GetName().Contains("Country", StringComparison.OrdinalIgnoreCase))
            {
                return CreateLabelCountrySelector;
            }

            if (propertyInfo.GetName().Contains("Language", StringComparison.OrdinalIgnoreCase))
            {
                return CreateLabelLanguageSelector;
            }
        }

        if (MultiSelectPropertyHelper.TryGetCollectionElementType(propertyType, out var elementType))
        {
            if (elementType.IsEnum)
            {
                return CreateLabelMultiSelectComboBox;
            }

            return CreateLabelTokenBox;
        }

        return null;
    }

    private static string GetTypeGroupIdentifier<T>(
        T model,
        string groupIdentifier,
        string parentGroupIdentifier)
    {
        ArgumentNullException.ThrowIfNull(model);

        var type = model.GetType();

        if (string.IsNullOrEmpty(parentGroupIdentifier))
        {
            return string.IsNullOrEmpty(groupIdentifier)
                ? type.Name
                : groupIdentifier;
        }

        return string.IsNullOrEmpty(groupIdentifier)
            ? $"{parentGroupIdentifier}.{type.Name}"
            : $"{parentGroupIdentifier}.{groupIdentifier}";
    }

    /// <summary>
    /// Gets the local clock time of a <see cref="DateTimeOffset"/> for a date-time picker, clamped to the
    /// <see cref="DateTime"/> range at its ends.
    /// </summary>
    private static DateTime ToLocalDateTime(DateTimeOffset value)
    {
        var offset = TimeZoneInfo.Local.GetUtcOffset(value.UtcDateTime);
        var localTicks = value.UtcTicks + offset.Ticks;
        if (localTicks < DateTime.MinValue.Ticks)
        {
            return DateTime.MinValue;
        }

        return localTicks > DateTime.MaxValue.Ticks
            ? DateTime.MaxValue
            : new DateTime(localTicks, DateTimeKind.Unspecified);
    }

    private static LabelComboBox CreateLabelEnumPicker(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
    {
        string? selectedKey = null;

        if (value is not null)
        {
            selectedKey = value.ToString()!;
        }

        return LabelControlFactory.CreateLabelEnumPicker(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            selectedKey);
    }

    private static LabelMultiSelectComboBox CreateLabelMultiSelectComboBox(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
        => LabelControlFactory.CreateLabelMultiSelectComboBox(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            MultiSelectPropertyHelper.GetSelectedKeys(value));

    private static LabelTokenBox CreateLabelTokenBox(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
        => LabelControlFactory.CreateLabelTokenBox(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            MultiSelectPropertyHelper.GetSelectedKeys(value));

    private static LabelCheckBox CreateLabelCheckBox(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
    {
        bool? isChecked = null;

        if (value is not null &&
            bool.TryParse(
                value.ToString(),
                out var result))
        {
            isChecked = result;
        }

        return LabelControlFactory.CreateLabelCheckBox(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            isChecked);
    }

    private static LabelDecimalBox CreateLabelDecimalBox(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
    {
        var number = value switch
        {
            decimal dec => dec,
            double dub => NumberClampHelper.ToDecimal(dub),
            float flo => NumberClampHelper.ToDecimal(flo),
            _ => 0,
        };

        return LabelControlFactory.CreateLabelDecimalBox(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            propertyInfo.PropertyType,
            number);
    }

    private static LabelDecimalXyBox CreateLabelDecimalXyBox(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
    {
        decimal valueX = 0;
        decimal valueY = 0;

        switch (value)
        {
            case Size size:
                valueX = NumberClampHelper.ToDecimal(size.Width);
                valueY = NumberClampHelper.ToDecimal(size.Height);
                break;
            case Point2D point2D:
                valueX = NumberClampHelper.ToDecimal(point2D.X);
                valueY = NumberClampHelper.ToDecimal(point2D.Y);
                break;
        }

        return LabelControlFactory.CreateLabelDecimalXyBox(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            propertyInfo.PropertyType,
            valueX,
            valueY);
    }

    private static LabelIntegerBox CreateLabelIntegerBox(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
    {
        int? number = null;

        if (value is not null &&
            int.TryParse(
                value.ToString(),
                NumberStyles.Any,
                GlobalizationConstants.EnglishCultureInfo,
                out var result))
        {
            number = result;
        }

        return LabelControlFactory.CreateLabelIntegerBox(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            propertyInfo.PropertyType,
            number);
    }

    /// <summary>
    /// Creates a whole-number <see cref="LabelDecimalBox"/> for a <see cref="uint"/>, <see cref="long"/> or
    /// <see cref="ulong"/> property, whose values do not all fit in the <see cref="int"/> of a <see cref="LabelIntegerBox"/>.
    /// </summary>
    private static LabelDecimalBox CreateLabelWideIntegerBox(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
    {
        var number = value switch
        {
            uint u => u,
            long l => l,
            ulong ul => ul,
            _ => 0m,
        };

        return LabelControlFactory.CreateLabelDecimalBox(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            propertyInfo.PropertyType,
            number);
    }

    private static LabelPixelSizeBox CreateLabelPixelSizeBox(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
    {
        var valueWidth = 0;
        var valueHeight = 0;

        switch (value)
        {
            case Size size:
                valueWidth = NumberClampHelper.ToInt32(size.Width);
                valueHeight = NumberClampHelper.ToInt32(size.Height);
                break;
        }

        return LabelControlFactory.CreateLabelPixelSizeBox(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            propertyInfo.PropertyType,
            valueWidth,
            valueHeight);
    }

    private static LabelTextBox CreateLabelTextBox(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
    {
        var text = string.Empty;

        if (value is not null)
        {
            text = value.ToString()!;
        }

        return LabelControlFactory.CreateLabelTextBox(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            text);
    }

    private static LabelDateTimePicker CreateLabelDateTimePicker(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
    {
        var dateTime = value switch
        {
            DateTime d => d,
            DateTimeOffset dateTimeOffset => ToLocalDateTime(dateTimeOffset),
            _ => (DateTime?)null,
        };

        return LabelControlFactory.CreateLabelDateTimePicker(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            dateTime);
    }

    private static LabelDatePicker CreateLabelDatePicker(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
        => LabelControlFactory.CreateLabelDatePicker(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            value as DateOnly?);

    private static LabelTimePicker CreateLabelTimePicker(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
        => LabelControlFactory.CreateLabelTimePicker(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            value as TimeOnly?);

    private static LabelDirectoryPicker CreateLabelDirectoryPicker(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
        => LabelControlFactory.CreateLabelDirectoryPicker(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            value as DirectoryInfo);

    private static LabelFilePicker CreateLabelFilePicker(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
        => LabelControlFactory.CreateLabelFilePicker(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            value as FileInfo);

    private static LabelWellKnownColorSelector CreateLabelColorSelector(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
    {
        string? defaultColorName = null;

        if (value is not null)
        {
            var colorCode = value.ToString()!;
            if ("#00000000".Equals(colorCode, StringComparison.Ordinal))
            {
                defaultColorName = ((int)DropDownFirstItemType.PleaseSelect).ToString(GlobalizationConstants.EnglishCultureInfo);
            }
            else
            {
                var colorName = ColorHelper.GetColorNameFromHex(colorCode);
                defaultColorName = colorName ?? ((int)DropDownFirstItemType.PleaseSelect).ToString(GlobalizationConstants.EnglishCultureInfo);
            }
        }

        return LabelControlFactory.CreateLabelWellKnownColorSelector(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            defaultColorName);
    }

    private static LabelCountrySelector CreateLabelCountrySelector(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
        => LabelControlFactory.CreateLabelCountrySelector(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            GetCultureKey(value));

    private static LabelLanguageSelector CreateLabelLanguageSelector(
        PropertyInfo propertyInfo,
        object? value,
        string groupIdentifier,
        bool isReadOnly)
        => LabelControlFactory.CreateLabelLanguageSelector(
            propertyInfo,
            groupIdentifier,
            isReadOnly,
            GetCultureKey(value));

    private static string? GetCultureKey(object? value)
    {
        if (value is null)
        {
            return null;
        }

        var cultureInfo = new CultureInfo(value.ToString()!);
        return cultureInfo.LCID.ToString(GlobalizationConstants.EnglishCultureInfo);
    }
}