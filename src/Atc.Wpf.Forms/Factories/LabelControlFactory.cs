// ReSharper disable InvertIf
namespace Atc.Wpf.Forms.Factories;

/// <summary>
/// Creates label controls for form fields, either from a model property (using its name and data annotations) or from explicit values.
/// </summary>
public static class LabelControlFactory
{
    /// <summary>
    /// Creates a <see cref="LabelComboBox"/> listing the values of the property's enum type, labeled with the property name and mandatory when it has a <c>[Required]</c> attribute.
    /// </summary>
    public static LabelComboBox CreateLabelEnumPicker(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        string? selectedKey)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        var control = CreateLabelEnumPicker(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            selectedKey,
            propertyInfo.PropertyType);

        return WithModelTexts(control, propertyInfo, groupIdentifier, watermarkProperty: null);
    }

    /// <summary>
    /// Creates a <see cref="LabelComboBox"/> listing the values of an enum type after a "please select" item, skipping values named None, Unknown and Default.
    /// </summary>
    public static LabelComboBox CreateLabelEnumPicker(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        string? selectedKey,
        Type inputDataType)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(inputDataType);

        var control = new LabelComboBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            Items = new Dictionary<string, string>(StringComparer.Ordinal),
        };

        const DropDownFirstItemType firstItem = DropDownFirstItemType.PleaseSelect;
        control.Items.Add(
            DropDownFirstItemTypeHelper
                .GetEnumGuid(firstItem)
                .ToString(),
            firstItem.GetDescription());

        var nonNullableType = inputDataType.GetNonNullableType();
        foreach (Enum enumValue in nonNullableType.GetEnumValues())
        {
            var key = enumValue.ToString();
            if (key.Equals("None", StringComparison.Ordinal) ||
                key.Equals("Unknown", StringComparison.Ordinal) ||
                key.Equals("Default", StringComparison.Ordinal))
            {
                continue;
            }

            control.Items.Add(
                key,
                enumValue
                    .GetDescription()
                    .NormalizePascalCase());
        }

        if (selectedKey is not null)
        {
            control.SelectedKey = selectedKey;
        }

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelCheckListBox"/> with the given label, items and ticked keys.
    /// </summary>
    /// <param name="groupIdentifier">The group identifier.</param>
    /// <param name="labelText">The label text.</param>
    /// <param name="isReadOnly">Whether the list is read-only (disabled).</param>
    /// <param name="isMandatory">Whether at least one key must be ticked.</param>
    /// <param name="items">The items, keyed by their selection key, with their display value.</param>
    /// <param name="selectedKeys">The keys ticked initially, or <see langword="null"/> for none.</param>
    /// <returns>The created control.</returns>
    public static LabelCheckListBox CreateLabelCheckListBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        IDictionary<string, string> items,
        IEnumerable<string>? selectedKeys)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(items);

        var control = new LabelCheckListBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            Items = new Dictionary<string, string>(items, StringComparer.Ordinal),
            SelectedKeys = CreateKeys(selectedKeys),
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelMultiSelectComboBox"/> with the given label, items and ticked keys.
    /// </summary>
    /// <param name="groupIdentifier">The group identifier.</param>
    /// <param name="labelText">The label text.</param>
    /// <param name="isReadOnly">Whether the drop-down is read-only (disabled).</param>
    /// <param name="isMandatory">Whether at least one key must be ticked.</param>
    /// <param name="items">The items, keyed by their selection key, with their display value.</param>
    /// <param name="selectedKeys">The keys ticked initially, or <see langword="null"/> for none.</param>
    /// <returns>The created control.</returns>
    public static LabelMultiSelectComboBox CreateLabelMultiSelectComboBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        IDictionary<string, string> items,
        IEnumerable<string>? selectedKeys)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(items);

        var control = new LabelMultiSelectComboBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            Items = new Dictionary<string, string>(items, StringComparer.Ordinal),
            SelectedKeys = CreateKeys(selectedKeys),
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelMultiSelectComboBox"/> for a <c>[Flags]</c> enum property or a collection-of-enum
    /// property (an array, <see cref="List{T}"/>, <see cref="HashSet{T}"/> or one of their collection interfaces).
    /// The items are the enum values: for a <c>[Flags]</c> enum the single flags (no zero and no combined values),
    /// otherwise every value except None, Unknown and Default. The label is the property name; <c>[Required]</c>
    /// makes it mandatory and <c>[MaxLength]</c> or <c>[Length]</c> sets <c>MaxSelectionCount</c>.
    /// </summary>
    /// <param name="propertyInfo">The property.</param>
    /// <param name="groupIdentifier">The group identifier.</param>
    /// <param name="isReadOnly">Whether the drop-down is read-only (disabled).</param>
    /// <param name="selectedKeys">The names of the values ticked initially, or <see langword="null"/> for none.</param>
    /// <returns>The created control, with <c>InputDataType</c> set to the property type.</returns>
    /// <exception cref="ArgumentException">The property is neither a <c>[Flags]</c> enum nor a supported collection of an enum.</exception>
    public static LabelMultiSelectComboBox CreateLabelMultiSelectComboBox(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        IEnumerable<string>? selectedKeys)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        Type enumType;

        if (MultiSelectPropertyHelper.IsFlagsEnum(propertyInfo.PropertyType))
        {
            enumType = propertyInfo.PropertyType.GetNonNullableType();
        }
        else if (MultiSelectPropertyHelper.TryGetCollectionElementType(propertyInfo.PropertyType, out var elementType) &&
                 elementType.IsEnum)
        {
            enumType = elementType;
        }
        else
        {
            throw new ArgumentException(
                $"The property {propertyInfo.Name} must be a [Flags] enum or a collection of an enum.",
                nameof(propertyInfo));
        }

        var control = CreateLabelMultiSelectComboBox(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            MultiSelectPropertyHelper.GetEnumItems(enumType),
            selectedKeys);

        control.InputDataType = propertyInfo.PropertyType;
        control.MaxSelectionCount = MultiSelectPropertyHelper.GetMaxSelectionCount(propertyInfo);

        return WithModelTexts(control, propertyInfo, groupIdentifier, watermarkProperty: null);
    }

    /// <summary>
    /// Creates a <see cref="LabelTokenBox"/> with the given label, known values and tokens.
    /// </summary>
    /// <param name="groupIdentifier">The group identifier.</param>
    /// <param name="labelText">The label text.</param>
    /// <param name="isReadOnly">Whether the field is read-only (disabled).</param>
    /// <param name="isMandatory">Whether at least one token is required.</param>
    /// <param name="items">The known values, keyed by their selection key, with their display value.</param>
    /// <param name="selectedKeys">The tokens initially, or <see langword="null"/> for none.</param>
    /// <param name="allowCreate">Whether text that matches no item becomes a new token.</param>
    /// <returns>The created control.</returns>
    public static LabelTokenBox CreateLabelTokenBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        IDictionary<string, string> items,
        IEnumerable<string>? selectedKeys,
        bool allowCreate = false)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(items);

        var control = new LabelTokenBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            AllowCreate = allowCreate,
            Items = new Dictionary<string, string>(items, StringComparer.Ordinal),
            SelectedKeys = CreateKeys(selectedKeys),
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelTokenBox"/> for a collection-of-string property (an array, <see cref="List{T}"/>,
    /// <see cref="HashSet{T}"/> or one of their collection interfaces). It has no items and accepts any typed value
    /// as a token. The label is the property name; <c>[Required]</c> makes it mandatory and <c>[MaxLength]</c> or
    /// <c>[Length]</c> sets <c>MaxSelectionCount</c>.
    /// </summary>
    /// <param name="propertyInfo">The property.</param>
    /// <param name="groupIdentifier">The group identifier.</param>
    /// <param name="isReadOnly">Whether the field is read-only (disabled).</param>
    /// <param name="selectedKeys">The tokens initially, or <see langword="null"/> for none.</param>
    /// <returns>The created control, with <c>InputDataType</c> set to the property type.</returns>
    public static LabelTokenBox CreateLabelTokenBox(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        IEnumerable<string>? selectedKeys)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        var control = CreateLabelTokenBox(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            new Dictionary<string, string>(StringComparer.Ordinal),
            selectedKeys,
            allowCreate: true);

        control.InputDataType = propertyInfo.PropertyType;
        control.MaxSelectionCount = MultiSelectPropertyHelper.GetMaxSelectionCount(propertyInfo);

        return WithModelTexts(control, propertyInfo, groupIdentifier, watermarkProperty: null);
    }

    /// <summary>
    /// Creates a <see cref="LabelTreeSelectComboBox"/> with the given label, tree and ticked keys.
    /// </summary>
    /// <param name="groupIdentifier">The group identifier.</param>
    /// <param name="labelText">The label text.</param>
    /// <param name="isReadOnly">Whether the drop-down is read-only (disabled).</param>
    /// <param name="isMandatory">Whether at least one key must be ticked.</param>
    /// <param name="nodes">The root nodes.</param>
    /// <param name="selectedKeys">The keys ticked initially, or <see langword="null"/> for none.</param>
    /// <param name="checkedKeysStrategy">Which ticked nodes the selected keys hold.</param>
    /// <returns>The created control.</returns>
    public static LabelTreeSelectComboBox CreateLabelTreeSelectComboBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        IEnumerable<CheckTreeNode> nodes,
        IEnumerable<string>? selectedKeys,
        CheckedKeysStrategy checkedKeysStrategy = CheckedKeysStrategy.Leaves)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(nodes);

        var control = new LabelTreeSelectComboBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            CheckedKeysStrategy = checkedKeysStrategy,
            Nodes = new ObservableCollection<CheckTreeNode>(nodes),
            SelectedKeys = CreateKeys(selectedKeys),
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelCascaderComboBox"/> with the given label, tree and ticked keys.
    /// </summary>
    /// <param name="groupIdentifier">The group identifier.</param>
    /// <param name="labelText">The label text.</param>
    /// <param name="isReadOnly">Whether the drop-down is read-only (disabled).</param>
    /// <param name="isMandatory">Whether at least one key must be ticked.</param>
    /// <param name="nodes">The root nodes (the first column).</param>
    /// <param name="selectedKeys">The keys ticked initially, or <see langword="null"/> for none.</param>
    /// <param name="checkedKeysStrategy">Which ticked nodes the selected keys hold.</param>
    /// <returns>The created control.</returns>
    public static LabelCascaderComboBox CreateLabelCascaderComboBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        IEnumerable<CheckTreeNode> nodes,
        IEnumerable<string>? selectedKeys,
        CheckedKeysStrategy checkedKeysStrategy = CheckedKeysStrategy.Parents)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(nodes);

        var control = new LabelCascaderComboBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            CheckedKeysStrategy = checkedKeysStrategy,
            Nodes = new ObservableCollection<CheckTreeNode>(nodes),
            SelectedKeys = CreateKeys(selectedKeys),
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelMultiColumnComboBox"/> with the given label, items and ticked keys. Without explicit
    /// columns, the grid shows one text column per public property of the items.
    /// </summary>
    /// <param name="groupIdentifier">The group identifier.</param>
    /// <param name="labelText">The label text.</param>
    /// <param name="isReadOnly">Whether the drop-down is read-only (disabled).</param>
    /// <param name="isMandatory">Whether at least one key must be ticked.</param>
    /// <param name="itemsSource">The objects shown as rows.</param>
    /// <param name="keyMemberPath">The (dotted) property path of an item's key.</param>
    /// <param name="displayMemberPath">The (dotted) property path of an item's display value.</param>
    /// <param name="selectedKeys">The keys ticked initially, or <see langword="null"/> for none.</param>
    /// <returns>The created control.</returns>
    public static LabelMultiColumnComboBox CreateLabelMultiColumnComboBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        IEnumerable itemsSource,
        string keyMemberPath,
        string displayMemberPath,
        IEnumerable<string>? selectedKeys)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(itemsSource);

        var control = new LabelMultiColumnComboBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            AutoGenerateColumns = true,
            KeyMemberPath = keyMemberPath,
            DisplayMemberPath = displayMemberPath,
            SelectedKeys = CreateKeys(selectedKeys),
            ItemsSource = itemsSource,
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelChipGroup"/> with the given label, items and selected keys.
    /// </summary>
    /// <param name="groupIdentifier">The group identifier.</param>
    /// <param name="labelText">The label text.</param>
    /// <param name="isReadOnly">Whether the chips are read-only (disabled).</param>
    /// <param name="isMandatory">Whether at least one key must be selected.</param>
    /// <param name="items">The items, keyed by their selection key, with their display value.</param>
    /// <param name="selectedKeys">The keys selected initially, or <see langword="null"/> for none.</param>
    /// <returns>The created control.</returns>
    public static LabelChipGroup CreateLabelChipGroup(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        IDictionary<string, string> items,
        IEnumerable<string>? selectedKeys)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(items);

        var control = new LabelChipGroup
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            Items = new Dictionary<string, string>(items, StringComparer.Ordinal),
            SelectedKeys = CreateKeys(selectedKeys),
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelCheckBox"/> labeled with the property name.
    /// </summary>
    public static LabelCheckBox CreateLabelCheckBox(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        bool? value)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        var control = new LabelCheckBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = propertyInfo.Name.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsChecked = value ?? false,
        };

        return WithModelTexts(control, propertyInfo, groupIdentifier, watermarkProperty: null);
    }

    /// <summary>
    /// Creates a <see cref="LabelCheckBox"/> with the given label and value.
    /// </summary>
    public static LabelCheckBox CreateLabelCheckBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool? value)
    {
        ArgumentNullException.ThrowIfNull(labelText);

        var control = new LabelCheckBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsChecked = value ?? false,
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelDecimalBox"/> for the property, using its name as label, its description as watermark, <c>[Required]</c> for mandatory and <c>[Range]</c> for minimum and maximum.
    /// </summary>
    public static LabelDecimalBox CreateLabelDecimalBox(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        Type inputType,
        decimal value)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        decimal? minimum = null;
        decimal? maximum = null;

        var customAttributes = propertyInfo
            .GetCustomAttributes()
            .ToArray();

        if (customAttributes.Any())
        {
            var rangeLengthAttribute = customAttributes.FirstOrDefault(x => x.GetType() == typeof(RangeAttribute));
            if (rangeLengthAttribute is not null)
            {
                minimum = NumberClampHelper.ToDecimal(((RangeAttribute)rangeLengthAttribute).Minimum);
                maximum = NumberClampHelper.ToDecimal(((RangeAttribute)rangeLengthAttribute).Maximum);
            }
        }

        var isIntegralType = IntegralTypeHelper.TryGetBounds(inputType, out var typeMinimum, out var typeMaximum);
        if (isIntegralType)
        {
            minimum = minimum.HasValue ? System.Math.Max(minimum.Value, typeMinimum) : typeMinimum;
            maximum = maximum.HasValue ? System.Math.Min(maximum.Value, typeMaximum) : typeMaximum;
        }

        var control = CreateLabelDecimalBox(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            propertyInfo.GetDescription(),
            inputType,
            value,
            minimum,
            maximum);

        if (isIntegralType)
        {
            control.DecimalPlaces = 0;
        }

        return WithModelTexts(control, propertyInfo, groupIdentifier, LabelDecimalBox.WatermarkTextProperty);
    }

    /// <summary>
    /// Creates a <see cref="LabelDecimalBox"/> with the given label, watermark, value and optional minimum and maximum.
    /// </summary>
    public static LabelDecimalBox CreateLabelDecimalBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        string watermarkText,
        Type inputDataType,
        decimal? value,
        decimal? minimum,
        decimal? maximum)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(watermarkText);

        var control = new LabelDecimalBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            Value = value ?? 0,
            WatermarkText = watermarkText.NormalizePascalCase(),
        };

        if (minimum.HasValue)
        {
            control.Minimum = minimum.Value;
        }

        if (maximum.HasValue)
        {
            control.Maximum = maximum.Value;
        }

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelDecimalXyBox"/> for the property, using its name as label, <c>[Required]</c> for mandatory and <c>[Range]</c> for minimum and maximum.
    /// </summary>
    public static LabelDecimalXyBox CreateLabelDecimalXyBox(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        Type inputType,
        decimal valueX,
        decimal valueY)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        decimal? minimum = null;
        decimal? maximum = null;

        var customAttributes = propertyInfo
            .GetCustomAttributes()
            .ToArray();

        if (customAttributes.Any())
        {
            var rangeLengthAttribute = customAttributes.FirstOrDefault(x => x.GetType() == typeof(RangeAttribute));
            if (rangeLengthAttribute is not null)
            {
                minimum = NumberClampHelper.ToDecimal(((RangeAttribute)rangeLengthAttribute).Minimum);
                maximum = NumberClampHelper.ToDecimal(((RangeAttribute)rangeLengthAttribute).Maximum);
            }
        }

        var control = CreateLabelDecimalXyBox(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            inputType,
            valueX,
            valueY,
            minimum,
            maximum);

        return WithModelTexts(control, propertyInfo, groupIdentifier, watermarkProperty: null);
    }

    /// <summary>
    /// Creates a <see cref="LabelDecimalXyBox"/> with the given label, X and Y values, and optional minimum and maximum.
    /// </summary>
    public static LabelDecimalXyBox CreateLabelDecimalXyBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        Type inputDataType,
        decimal? valueX,
        decimal? valueY,
        decimal? minimum,
        decimal? maximum)
    {
        ArgumentNullException.ThrowIfNull(labelText);

        var control = new LabelDecimalXyBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            ValueX = valueX ?? 0,
            ValueY = valueY ?? 0,
        };

        if (minimum.HasValue)
        {
            control.Minimum = minimum.Value;
        }

        if (maximum.HasValue)
        {
            control.Maximum = maximum.Value;
        }

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelDecimalSizeBox"/> for the property, using its name as label, <c>[Required]</c> for mandatory and <c>[Range]</c> for minimum and maximum.
    /// </summary>
    public static LabelDecimalSizeBox CreateLabelDecimalSizeBox(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        Type inputType,
        decimal valueWidth,
        decimal valueHeight)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        decimal? minimum = null;
        decimal? maximum = null;

        var rangeAttribute = propertyInfo.GetCustomAttribute<RangeAttribute>();
        if (rangeAttribute is not null)
        {
            minimum = NumberClampHelper.ToDecimal(rangeAttribute.Minimum);
            maximum = NumberClampHelper.ToDecimal(rangeAttribute.Maximum);
        }

        var control = CreateLabelDecimalSizeBox(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            inputType,
            valueWidth,
            valueHeight,
            minimum,
            maximum);

        return WithModelTexts(control, propertyInfo, groupIdentifier, watermarkProperty: null);
    }

    /// <summary>
    /// Creates a <see cref="LabelDecimalSizeBox"/> with the given label, width and height values, and optional minimum and maximum.
    /// </summary>
    public static LabelDecimalSizeBox CreateLabelDecimalSizeBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        Type inputDataType,
        decimal? valueWidth,
        decimal? valueHeight,
        decimal? minimum,
        decimal? maximum)
    {
        ArgumentNullException.ThrowIfNull(labelText);

        var control = new LabelDecimalSizeBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            ValueWidth = valueWidth ?? 0,
            ValueHeight = valueHeight ?? 0,
        };

        if (minimum.HasValue)
        {
            control.Minimum = minimum.Value;
        }

        if (maximum.HasValue)
        {
            control.Maximum = maximum.Value;
        }

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelIntegerBox"/> for the property, using its name as label, its description as watermark, <c>[Required]</c> for mandatory and <c>[Range]</c> for minimum and maximum.
    /// </summary>
    public static LabelIntegerBox CreateLabelIntegerBox(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        Type inputType,
        int? value)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        int? minimum = null;
        int? maximum = null;

        var customAttributes = propertyInfo
            .GetCustomAttributes()
            .ToArray();

        if (customAttributes.Any())
        {
            var rangeLengthAttribute = customAttributes.FirstOrDefault(x => x.GetType() == typeof(RangeAttribute));
            if (rangeLengthAttribute is not null)
            {
                minimum = NumberClampHelper.ToInt32(((RangeAttribute)rangeLengthAttribute).Minimum);
                maximum = NumberClampHelper.ToInt32(((RangeAttribute)rangeLengthAttribute).Maximum);
            }
        }

        if (IntegralTypeHelper.TryGetBounds(inputType, out var typeMinimum, out var typeMaximum))
        {
            var intMinimum = (int)System.Math.Max(typeMinimum, int.MinValue);
            var intMaximum = (int)System.Math.Min(typeMaximum, int.MaxValue);
            minimum = minimum.HasValue ? System.Math.Max(minimum.Value, intMinimum) : intMinimum;
            maximum = maximum.HasValue ? System.Math.Min(maximum.Value, intMaximum) : intMaximum;
        }

        var control = CreateLabelIntegerBox(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            propertyInfo.GetDescription(),
            inputType,
            value,
            minimum,
            maximum);

        return WithModelTexts(control, propertyInfo, groupIdentifier, LabelIntegerBox.WatermarkTextProperty);
    }

    /// <summary>
    /// Creates a <see cref="LabelIntegerBox"/> with the given label, watermark, value and optional minimum and maximum.
    /// </summary>
    public static LabelIntegerBox CreateLabelIntegerBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        string watermarkText,
        Type inputDataType,
        int? value,
        int? minimum,
        int? maximum)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(watermarkText);

        var control = new LabelIntegerBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            Value = value ?? 0,
            WatermarkText = watermarkText.NormalizePascalCase(),
        };

        if (minimum.HasValue)
        {
            control.Minimum = minimum.Value;
        }

        if (maximum.HasValue)
        {
            control.Maximum = maximum.Value;
        }

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelPixelSizeBox"/> for the property, using its name as label, <c>[Required]</c> for mandatory and <c>[Range]</c> for minimum and maximum.
    /// </summary>
    public static LabelPixelSizeBox CreateLabelPixelSizeBox(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        Type inputType,
        int valueWidth,
        int valueHeight)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        int? minimum = null;
        int? maximum = null;

        var customAttributes = propertyInfo
            .GetCustomAttributes()
            .ToArray();

        if (customAttributes.Any())
        {
            var rangeLengthAttribute = customAttributes.FirstOrDefault(x => x.GetType() == typeof(RangeAttribute));
            if (rangeLengthAttribute is not null)
            {
                minimum = NumberClampHelper.ToInt32(((RangeAttribute)rangeLengthAttribute).Minimum);
                maximum = NumberClampHelper.ToInt32(((RangeAttribute)rangeLengthAttribute).Maximum);
            }
        }

        var control = CreateLabelPixelSizeBox(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            inputType,
            valueWidth,
            valueHeight,
            minimum,
            maximum);

        return WithModelTexts(control, propertyInfo, groupIdentifier, watermarkProperty: null);
    }

    /// <summary>
    /// Creates a <see cref="LabelPixelSizeBox"/> with the given label, width and height values, and optional minimum and maximum.
    /// </summary>
    public static LabelPixelSizeBox CreateLabelPixelSizeBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        Type inputDataType,
        int? valueWidth,
        int? valueHeight,
        int? minimum,
        int? maximum)
    {
        ArgumentNullException.ThrowIfNull(labelText);

        var control = new LabelPixelSizeBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            ValueWidth = valueWidth ?? 0,
            ValueHeight = valueHeight ?? 0,
        };

        if (minimum.HasValue)
        {
            control.Minimum = minimum.Value;
        }

        if (maximum.HasValue)
        {
            control.Maximum = maximum.Value;
        }

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelTextBox"/> for the property, using its name as label, its description as watermark, <c>[Required]</c> for mandatory, and <c>[MinLength]</c>, <c>[MaxLength]</c> and <c>[RegularExpression]</c> for validation.
    /// </summary>
    public static LabelTextBox CreateLabelTextBox(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        string value)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        uint? minLength = null;
        uint? maxLength = null;
        string? regexPattern = null;

        var customAttributes = propertyInfo
            .GetCustomAttributes()
            .ToArray();

        if (customAttributes.Any())
        {
            var minLengthAttribute = customAttributes.FirstOrDefault(x => x.GetType() == typeof(MinLengthAttribute));
            if (minLengthAttribute is not null)
            {
                minLength = (uint)((MinLengthAttribute)minLengthAttribute).Length;
            }

            var maxLengthAttribute = customAttributes.FirstOrDefault(x => x.GetType() == typeof(MaxLengthAttribute));
            if (maxLengthAttribute is not null)
            {
                maxLength = (uint)((MaxLengthAttribute)maxLengthAttribute).Length;
            }

            var regexAttribute =
                customAttributes.FirstOrDefault(x => x.GetType() == typeof(RegularExpressionAttribute));
            if (regexAttribute is not null)
            {
                regexPattern = ((RegularExpressionAttribute)regexAttribute).Pattern;
            }
        }

        var control = CreateLabelTextBox(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            propertyInfo.GetDescription(),
            propertyInfo.PropertyType,
            value,
            minLength,
            maxLength,
            regexPattern);

        return WithModelTexts(control, propertyInfo, groupIdentifier, LabelTextBox.WatermarkTextProperty);
    }

    /// <summary>
    /// Creates a <see cref="LabelTextBox"/> with the given label, watermark, text and optional length and regular-expression validation.
    /// </summary>
    public static LabelTextBox CreateLabelTextBox(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        string watermarkText,
        Type inputDataType,
        string? value,
        uint? minLength,
        uint? maxLength,
        string? regexPattern)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(watermarkText);

        var control = new LabelTextBox
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            Text = value ?? string.Empty,
            WatermarkText = watermarkText.NormalizePascalCase(),
        };

        if (minLength.HasValue)
        {
            control.MinLength = minLength.Value;
        }

        if (maxLength.HasValue)
        {
            control.MaxLength = maxLength.Value;
        }

        if (regexPattern is not null)
        {
            control.RegexPattern = regexPattern;
        }

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelDateTimePicker"/> for the property, using its name as label, its description as watermark and <c>[Required]</c> for mandatory.
    /// </summary>
    public static LabelDateTimePicker CreateLabelDateTimePicker(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        DateTime? value)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        var control = CreateLabelDateTimePicker(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            propertyInfo.GetDescription(),
            propertyInfo.PropertyType,
            value);

        return WithModelTexts(control, propertyInfo, groupIdentifier, LabelDateTimePicker.WatermarkDateTextProperty);
    }

    /// <summary>
    /// Creates a <see cref="LabelDateTimePicker"/> with the given label, date watermark, value and optional selectable date range.
    /// </summary>
    public static LabelDateTimePicker CreateLabelDateTimePicker(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        string watermarkText,
        Type inputDataType,
        DateTime? value,
        DateTime? minDateTime = null,
        DateTime? maxDateTime = null)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(watermarkText);

        var control = new LabelDateTimePicker
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            SelectedDate = value,
            WatermarkDateText = watermarkText.NormalizePascalCase(),
            WatermarkTimeText = string.Empty,
        };

        if (minDateTime.HasValue)
        {
            control.DisplayDateStart = minDateTime;
        }

        if (maxDateTime.HasValue)
        {
            control.DisplayDateEnd = maxDateTime;
        }

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelDatePicker"/> for the property, using its name as label, its description as watermark and <c>[Required]</c> for mandatory.
    /// </summary>
    public static LabelDatePicker CreateLabelDatePicker(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        DateOnly? value)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        var control = CreateLabelDatePicker(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            propertyInfo.GetDescription(),
            propertyInfo.PropertyType,
            value);

        return WithModelTexts(control, propertyInfo, groupIdentifier, LabelDatePicker.WatermarkTextProperty);
    }

    /// <summary>
    /// Creates a <see cref="LabelDatePicker"/> with the given label, watermark, value and optional selectable date range.
    /// </summary>
    public static LabelDatePicker CreateLabelDatePicker(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        string watermarkText,
        Type inputDataType,
        DateOnly? value,
        DateOnly? minDate = null,
        DateOnly? maxDate = null)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(watermarkText);

        var control = new LabelDatePicker
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            SelectedDate = value is null
                ? null
                : new DateTime(
                    value.Value.Year,
                    value.Value.Month,
                    value.Value.Day,
                    0,
                    0,
                    0,
                    DateTimeKind.Unspecified),
            WatermarkText = watermarkText.NormalizePascalCase(),
        };

        if (minDate.HasValue)
        {
            control.DisplayDateStart = new DateTime(
                minDate.Value.Year,
                minDate.Value.Month,
                minDate.Value.Day,
                0,
                0,
                0,
                DateTimeKind.Unspecified);
        }

        if (maxDate.HasValue)
        {
            control.DisplayDateEnd = new DateTime(
                maxDate.Value.Year,
                maxDate.Value.Month,
                maxDate.Value.Day,
                0,
                0,
                0,
                DateTimeKind.Unspecified);
        }

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelTimePicker"/> for the property, using its name as label, its description as watermark and <c>[Required]</c> for mandatory.
    /// </summary>
    public static LabelTimePicker CreateLabelTimePicker(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        TimeOnly? value)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        var control = CreateLabelTimePicker(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            propertyInfo.GetDescription(),
            propertyInfo.PropertyType,
            value);

        return WithModelTexts(control, propertyInfo, groupIdentifier, LabelTimePicker.WatermarkTextProperty);
    }

    /// <summary>
    /// Creates a <see cref="LabelTimePicker"/> with the given label, watermark and value.
    /// </summary>
    public static LabelTimePicker CreateLabelTimePicker(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        string watermarkText,
        Type inputDataType,
        TimeOnly? value)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(watermarkText);

        var control = new LabelTimePicker
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            SelectedTime = value is null
                ? null
                : new DateTime(
                    DateTime.MinValue.Year,
                    DateTime.MinValue.Month,
                    DateTime.MinValue.Day,
                    value.Value.Hour,
                    value.Value.Minute,
                    value.Value.Second,
                    DateTimeKind.Unspecified),
            WatermarkText = watermarkText.NormalizePascalCase(),
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelDirectoryPicker"/> for the property, using its name as label, its description as watermark and <c>[Required]</c> for mandatory.
    /// </summary>
    public static LabelDirectoryPicker CreateLabelDirectoryPicker(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        DirectoryInfo? value)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        var control = CreateLabelDirectoryPicker(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            propertyInfo.GetDescription(),
            propertyInfo.PropertyType,
            value);

        return WithModelTexts(control, propertyInfo, groupIdentifier, LabelDirectoryPicker.WatermarkTextProperty);
    }

    /// <summary>
    /// Creates a <see cref="LabelDirectoryPicker"/> with the given label, watermark and value.
    /// </summary>
    public static LabelDirectoryPicker CreateLabelDirectoryPicker(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        string watermarkText,
        Type inputDataType,
        DirectoryInfo? value)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(watermarkText);

        var control = new LabelDirectoryPicker
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            Value = value,
            WatermarkText = watermarkText.NormalizePascalCase(),
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelFilePicker"/> for the property, using its name as label, its description as watermark and <c>[Required]</c> for mandatory.
    /// </summary>
    public static LabelFilePicker CreateLabelFilePicker(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        FileInfo? value)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        var control = CreateLabelFilePicker(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute(),
            propertyInfo.GetDescription(),
            propertyInfo.PropertyType,
            value);

        return WithModelTexts(control, propertyInfo, groupIdentifier, LabelFilePicker.WatermarkTextProperty);
    }

    /// <summary>
    /// Creates a <see cref="LabelFilePicker"/> with the given label, watermark and value.
    /// </summary>
    public static LabelFilePicker CreateLabelFilePicker(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        string watermarkText,
        Type inputDataType,
        FileInfo? value)
    {
        ArgumentNullException.ThrowIfNull(labelText);
        ArgumentNullException.ThrowIfNull(watermarkText);

        var control = new LabelFilePicker
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            Value = value,
            WatermarkText = watermarkText.NormalizePascalCase(),
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelWellKnownColorSelector"/> for the property, labeled with its name and mandatory when it has <c>[Required]</c> or is not nullable.
    /// </summary>
    public static LabelWellKnownColorSelector CreateLabelWellKnownColorSelector(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        string? defaultColorName)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        var control = CreateLabelWellKnownColorSelector(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute() || !propertyInfo.IsNullable(),
            propertyInfo.PropertyType,
            defaultColorName);

        return WithModelTexts(control, propertyInfo, groupIdentifier, watermarkProperty: null);
    }

    /// <summary>
    /// Creates a <see cref="LabelWellKnownColorSelector"/> with a "please select" first item and the given label and default color name.
    /// </summary>
    public static LabelWellKnownColorSelector CreateLabelWellKnownColorSelector(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        Type inputDataType,
        string? defaultColorName)
    {
        ArgumentNullException.ThrowIfNull(labelText);

        var control = new LabelWellKnownColorSelector
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            DropDownFirstItemType = DropDownFirstItemType.PleaseSelect,
            DefaultColorName = defaultColorName ?? string.Empty,
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelCountrySelector"/> for the property, labeled with its name and mandatory when it has <c>[Required]</c> or is not nullable.
    /// </summary>
    public static LabelCountrySelector CreateLabelCountrySelector(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        string? defaultCultureIdentifier)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        var control = CreateLabelCountrySelector(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute() || !propertyInfo.IsNullable(),
            propertyInfo.PropertyType,
            defaultCultureIdentifier);

        return WithModelTexts(control, propertyInfo, groupIdentifier, watermarkProperty: null);
    }

    /// <summary>
    /// Creates a <see cref="LabelCountrySelector"/> listing all countries after a "please select" item, with the given label and default culture; it does not change the UI culture on selection.
    /// </summary>
    public static LabelCountrySelector CreateLabelCountrySelector(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        Type inputDataType,
        string? defaultCultureIdentifier)
    {
        ArgumentNullException.ThrowIfNull(labelText);

        var control = new LabelCountrySelector
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            DropDownFirstItemType = DropDownFirstItemType.PleaseSelect,
            DefaultCultureIdentifier = defaultCultureIdentifier ?? string.Empty,
            UseOnlySupportedCountries = false,
            SwitchesUiCulture = false,
        };

        return control;
    }

    /// <summary>
    /// Creates a <see cref="LabelLanguageSelector"/> for the property, labeled with its name and mandatory when it has <c>[Required]</c> or is not nullable.
    /// </summary>
    public static LabelLanguageSelector CreateLabelLanguageSelector(
        PropertyInfo propertyInfo,
        string groupIdentifier,
        bool isReadOnly,
        string? defaultCultureIdentifier)
    {
        ArgumentNullException.ThrowIfNull(propertyInfo);

        var control = CreateLabelLanguageSelector(
            groupIdentifier,
            propertyInfo.Name,
            isReadOnly,
            propertyInfo.HasRequiredAttribute() || !propertyInfo.IsNullable(),
            propertyInfo.PropertyType,
            defaultCultureIdentifier);

        return WithModelTexts(control, propertyInfo, groupIdentifier, watermarkProperty: null);
    }

    /// <summary>
    /// Creates a <see cref="LabelLanguageSelector"/> listing all languages after a "please select" item, with the given label and default culture; it does not change the UI culture on selection.
    /// </summary>
    public static LabelLanguageSelector CreateLabelLanguageSelector(
        string groupIdentifier,
        string labelText,
        bool isReadOnly,
        bool isMandatory,
        Type inputDataType,
        string? defaultCultureIdentifier)
    {
        ArgumentNullException.ThrowIfNull(labelText);

        var control = new LabelLanguageSelector
        {
            GroupIdentifier = groupIdentifier,
            LabelText = labelText.NormalizePascalCase(),
            IsEnabled = !isReadOnly,
            IsMandatory = isMandatory,
            InputDataType = inputDataType,
            DropDownFirstItemType = DropDownFirstItemType.PleaseSelect,
            DefaultCultureIdentifier = defaultCultureIdentifier ?? string.Empty,
            UseOnlySupportedLanguages = false,
            SwitchesUiCulture = false,
        };

        return control;
    }

    /// <summary>
    /// Ties a field made from a model property to that property: the field carries the path it writes back to (the part of
    /// the group identifier after its first dot, then the property name, as the writer reads a key) and takes its label
    /// and watermark from the property's attributes, in the app's language, also after a switch of the language.
    /// </summary>
    private static T WithModelTexts<T>(
        T control,
        PropertyInfo propertyInfo,
        string? groupIdentifier,
        DependencyProperty? watermarkProperty)
        where T : LabelControlBase
    {
        var indexOfFirstDot = groupIdentifier?.IndexOf('.', StringComparison.Ordinal) ?? -1;
        control.ModelPropertyPath = indexOfFirstDot == -1
            ? propertyInfo.Name
            : $"{groupIdentifier![(indexOfFirstDot + 1)..]}.{propertyInfo.Name}";
        control.AttachModelTexts(new ModelFieldTexts(propertyInfo, watermarkProperty));

        return control;
    }

    /// <summary>
    /// Creates a control-owned key collection: a bulk change made by the control raises a single notification.
    /// </summary>
    private static Atc.Wpf.Collections.ObservableCollectionEx<string> CreateKeys(
        IEnumerable<string>? selectedKeys)
    {
        var keys = new Atc.Wpf.Collections.ObservableCollectionEx<string>();
        keys.AddRange(selectedKeys ?? []);
        return keys;
    }
}