// ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
// ReSharper disable ForeachCanBeConvertedToQueryUsingAnotherGetEnumerator
// ReSharper disable LoopCanBeConvertedToQuery
namespace Atc.Wpf.Forms;

/// <summary>
/// A column of label controls in a <see cref="LabelControlsForm"/>.
/// </summary>
public sealed class LabelControlsFormColumn : ILabelControlsFormColumn
{
    private const int LabelControlsHeightForSpace = 20;
    private const int LabelControlsHeightForVertical = 98;
    private const int LabelControlsHeightForHorizontal = 72;

    /// <summary>
    /// Initializes a new instance of the <see cref="LabelControlsFormColumn"/> class.
    /// </summary>
    /// <param name="labelControls">The label controls in the column.</param>
    public LabelControlsFormColumn(IList<ILabelControlBase> labelControls)
    {
        ArgumentNullException.ThrowIfNull(labelControls);

        this.LabelControls = labelControls;
    }

    /// <inheritdoc />
    public bool UseGroupBox { get; set; }

    /// <inheritdoc />
    public Orientation ControlOrientation { get; set; }

    /// <inheritdoc />
    public int ControlWidth { get; set; }

    /// <inheritdoc />
    public IList<ILabelControlBase> LabelControls { get; }

    /// <inheritdoc />
    public void SetSettings(
        bool useGroupBox,
        Orientation controlOrientation,
        int controlWidth)
    {
        UseGroupBox = useGroupBox;
        ControlOrientation = controlOrientation;
        ControlWidth = controlWidth;

        foreach (var labelControl in LabelControls)
        {
            labelControl.Orientation = controlOrientation;
        }
    }

    /// <inheritdoc />
    public bool HasMultiGroupIdentifiers()
        => GetGroupIdentifiers()
            .Skip(1)
            .Any();

    /// <inheritdoc />
    public IList<string?> GetGroupIdentifiers()
        => LabelControls
            .Select(x => x.GroupIdentifier)
            .Distinct(StringComparer.Ordinal)
            .ToList();

    /// <inheritdoc />
    public IList<ILabelControlBase> GetLabelControlsByGroupIdentifier(
        string? groupIdentifier)
        => LabelControls
            .Where(x => x.GroupIdentifier == groupIdentifier)
            .ToList();

    /// <inheritdoc />
    public int CalculateHeight()
        => UseGroupBox
            ? CalculateHeightWithGroupBoxes()
            : CalculateHeightWithoutGroupBoxes();

    /// <inheritdoc />
    public Panel GeneratePanel()
        => UseGroupBox
            ? GeneratePanelWithGroupBoxes()
            : GeneratePanelWithoutGroupBoxes();

    /// <inheritdoc />
    public bool IsValid()
    {
        var isAllValid = true;

        foreach (var labelControl in LabelControls)
        {
            if (!labelControl.IsValid())
            {
                isAllValid = false;
            }
        }

        return isAllValid;
    }

    /// <inheritdoc />
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    public Dictionary<string, object> GetKeyValues()
    {
        if (LabelControls is null)
        {
            return new Dictionary<string, object>(StringComparer.Ordinal);
        }

        var result = new Dictionary<string, object>(StringComparer.Ordinal);

        foreach (var control in LabelControls)
        {
            if (!control.IsValid())
            {
                continue;
            }

            switch (control)
            {
                case LabelCheckBox labelCheckBox:
                    AddValue(result, control.GetFullIdentifier(), labelCheckBox.IsChecked);
                    break;
                case LabelToggleSwitch labelToggleSwitch:
                    AddValue(result, control.GetFullIdentifier(), labelToggleSwitch.IsOn);
                    break;
                case LabelComboBox labelComboBox:
                    AddComboBoxValue(result, labelComboBox);
                    break;
                case LabelCheckListBox labelCheckListBox:
                    AddValue(result, control.GetFullIdentifier(), GetSelectedKeysValue(control, labelCheckListBox.SelectedKeys));
                    break;
                case LabelMultiSelectComboBox labelMultiSelectComboBox:
                    AddValue(result, control.GetFullIdentifier(), GetSelectedKeysValue(control, labelMultiSelectComboBox.SelectedKeys));
                    break;
                case LabelChipGroup labelChipGroup:
                    AddValue(result, control.GetFullIdentifier(), GetSelectedKeysValue(control, labelChipGroup.SelectedKeys));
                    break;
                case LabelTokenBox labelTokenBox:
                    AddValue(result, control.GetFullIdentifier(), (labelTokenBox.SelectedKeys ?? []).ToList());
                    break;
                case LabelTreeSelectComboBox labelTreeSelectComboBox:
                    AddValue(result, control.GetFullIdentifier(), (labelTreeSelectComboBox.SelectedKeys ?? []).ToList());
                    break;
                case LabelCascaderComboBox labelCascaderComboBox:
                    AddValue(result, control.GetFullIdentifier(), (labelCascaderComboBox.SelectedKeys ?? []).ToList());
                    break;
                case LabelMultiColumnComboBox labelMultiColumnComboBox:
                    AddValue(result, control.GetFullIdentifier(), (labelMultiColumnComboBox.SelectedKeys ?? []).ToList());
                    break;
                case LabelDecimalBox labelDecimalBox:
                    AddNumberValue(result, control, labelDecimalBox.Value, labelDecimalBox.Value);
                    break;
                case LabelCurrencyBox labelCurrencyBox:
                    AddNumberValue(result, control, labelCurrencyBox.Value, labelCurrencyBox.Value);
                    break;
                case LabelDecimalXyBox labelDecimalXyBox:
                    AddValue(
                        result,
                        control.GetFullIdentifier(),
                        GetPointValue(
                            control,
                            (double)labelDecimalXyBox.ValueX,
                            (double)labelDecimalXyBox.ValueY));
                    break;
                case LabelIntegerXyBox labelIntegerXyBox:
                    AddValue(
                        result,
                        control.GetFullIdentifier(),
                        GetPointValue(
                            control,
                            labelIntegerXyBox.ValueX,
                            labelIntegerXyBox.ValueY));
                    break;
                case LabelDecimalSizeBox labelDecimalSizeBox:
                    AddValue(
                        result,
                        control.GetFullIdentifier(),
                        new Size(
                            (double)labelDecimalSizeBox.ValueWidth,
                            (double)labelDecimalSizeBox.ValueHeight));
                    break;
                case LabelIntegerBox labelIntegerBox:
                    AddNumberValue(result, control, labelIntegerBox.Value, labelIntegerBox.Value);
                    break;
                case LabelPixelSizeBox labelPixelSizeBox:
                    AddValue(
                        result,
                        control.GetFullIdentifier(),
                        new Size(
                            labelPixelSizeBox.ValueWidth,
                            labelPixelSizeBox.ValueHeight));
                    break;
                case LabelSlider labelSlider:
                    AddValue(result, control.GetFullIdentifier(), labelSlider.Value);
                    break;
                case LabelTextBox labelTextBox:
                    AddValue(result, control.GetFullIdentifier(), labelTextBox.Text);
                    break;
                case LabelPasswordBox labelPasswordBox:
                    AddValue(result, control.GetFullIdentifier(), labelPasswordBox.Text);
                    break;
                case LabelDateTimePicker labelDateTimePicker:
                    AddDateValue(result, control, labelDateTimePicker.SelectedDate);
                    break;
                case LabelDatePicker labelDatePicker:
                    AddDateValue(result, control, labelDatePicker.SelectedDate);
                    break;
                case LabelTimePicker labelTimePicker:
                    AddDateValue(result, control, labelTimePicker.SelectedTime);
                    break;
                case LabelDirectoryPicker labelDirectoryPicker:
                    if (labelDirectoryPicker.Value is not null)
                    {
                        AddValue(result, control.GetFullIdentifier(), labelDirectoryPicker.Value);
                    }

                    break;
                case LabelFilePicker labelFilePicker:
                    if (labelFilePicker.Value is not null)
                    {
                        AddValue(result, control.GetFullIdentifier(), labelFilePicker.Value);
                    }

                    break;
                case LabelCountrySelector labelCountrySelector:
                    if (NumberHelper.IsInt(labelCountrySelector.GetKey()))
                    {
                        AddValue(result, control.GetFullIdentifier(), new CultureInfo(NumberHelper.ParseToInt(labelCountrySelector.GetKey())));
                    }

                    break;
                case LabelLanguageSelector labelLanguageSelector:
                    if (labelLanguageSelector.GetCulture() is { } languageCulture)
                    {
                        AddValue(result, control.GetFullIdentifier(), languageCulture);
                    }

                    break;
                case LabelWellKnownColorSelector labelWellKnownColorSelector:
                    var color = ColorHelper.GetColorFromName(
                        labelWellKnownColorSelector.SelectedKey,
                        GlobalizationConstants.EnglishCultureInfo);
                    if (color is not null)
                    {
                        AddValue(result, control.GetFullIdentifier(), (Color)color);
                    }

                    break;
                case LabelColorPicker labelColorPicker:
                    AddColorPickerValue(result, labelColorPicker);
                    break;
                case LabelEndpointBox labelEndpointBox:
                    if (labelEndpointBox.Value is not null)
                    {
                        AddValue(result, control.GetFullIdentifier(), labelEndpointBox.Value);
                    }

                    break;
                case LabelTimeZonePicker labelTimeZonePicker:
                    if (labelTimeZonePicker.Value is not null)
                    {
                        object timeZoneValue = control.InputDataType == typeof(string)
                            ? labelTimeZonePicker.Value.Id
                            : labelTimeZonePicker.Value;
                        AddValue(result, control.GetFullIdentifier(), timeZoneValue);
                    }

                    break;
                case LabelFontPicker labelFontPicker:
                    AddFontPickerValue(result, labelFontPicker);
                    break;
                case LabelFontFamilySelector labelFontFamilySelector:
                    var fontFamilyKey = labelFontFamilySelector.GetKey();
                    if (!string.IsNullOrEmpty(fontFamilyKey))
                    {
                        object fontFamilyValue = control.InputDataType == typeof(FontFamily)
                            ? new FontFamily(fontFamilyKey)
                            : fontFamilyKey;
                        AddValue(result, control.GetFullIdentifier(), fontFamilyValue);
                    }

                    break;
                case LabelFontSizeSelector labelFontSizeSelector:
                    if (labelFontSizeSelector.SelectedFontSize is { } fontSize)
                    {
                        AddValue(result, control.GetFullIdentifier(), fontSize);
                    }

                    break;
                case LabelAccentColorSelector labelAccentColorSelector:
                    AddSelectorKey(
                        result,
                        control,
                        labelAccentColorSelector.FindChildren<AccentColorSelector>().FirstOrDefault()?.SelectedKey);
                    break;
                case LabelThemeSelector labelThemeSelector:
                    AddSelectorKey(
                        result,
                        control,
                        labelThemeSelector.FindChildren<ThemeSelector>().FirstOrDefault()?.SelectedKey);
                    break;
                case LabelContent labelContent:
                    if (labelContent.Content is FrameworkElement { DataContext: ViewModelBase } labelContentFrameworkElement)
                    {
                        var tag = labelContent.Tag?.ToString();
                        if (!string.IsNullOrEmpty(tag))
                        {
                            AddValue(result, tag, labelContentFrameworkElement.DataContext);
                        }
                    }

                    break;
            }
        }

        return result;
    }

    /// <summary>
    /// Sets a form value. Two controls with the same identifier map to the same model property, so the last one wins,
    /// as it does when the values are written to the model; the clash is traced as a warning.
    /// </summary>
    private static void AddValue(
        Dictionary<string, object> result,
        string key,
        object value)
    {
        if (result.ContainsKey(key))
        {
            Trace.TraceWarning($"{nameof(LabelControlsFormColumn)}: more than one control has the identifier '{key}'; the last value is used.");
        }

        result[key] = value;
    }

    /// <summary>
    /// Gets the value of an X/Y box: a <see cref="Point2D"/> for a <see cref="Point2D"/> property
    /// (see <see cref="ILabelControlBase.InputDataType"/>), otherwise a <see cref="Point"/>.
    /// </summary>
    private static object GetPointValue(
        ILabelControlBase control,
        double x,
        double y)
    {
        var inputDataType = control.InputDataType;
        var nonNullableType = inputDataType is null
            ? null
            : Nullable.GetUnderlyingType(inputDataType) ?? inputDataType;

        return nonNullableType == typeof(Point2D)
            ? new Point2D(x, y)
            : new Point(x, y);
    }

    /// <summary>
    /// Adds the value of a color picker: the brush for a <see cref="Brush"/> property
    /// (see <see cref="ILabelControlBase.InputDataType"/>), otherwise the color. An empty picker gives no value.
    /// </summary>
    private static void AddColorPickerValue(
        Dictionary<string, object> result,
        LabelColorPicker labelColorPicker)
    {
        var inputDataType = labelColorPicker.InputDataType;
        if (inputDataType is not null &&
            typeof(Brush).IsAssignableFrom(inputDataType))
        {
            if (labelColorPicker.BrushValue is not null)
            {
                AddValue(result, labelColorPicker.GetFullIdentifier(), labelColorPicker.BrushValue);
            }

            return;
        }

        if (labelColorPicker.ColorValue is { } color)
        {
            AddValue(result, labelColorPicker.GetFullIdentifier(), color);
        }
    }

    /// <summary>
    /// Adds the value of a font picker: the family for a <see cref="FontFamily"/> property
    /// (see <see cref="ILabelControlBase.InputDataType"/>), otherwise a <see cref="FontDescription"/> with every part
    /// of the font. A picker without a family gives no value.
    /// </summary>
    private static void AddFontPickerValue(
        Dictionary<string, object> result,
        LabelFontPicker labelFontPicker)
    {
        var fontFamily = labelFontPicker.SelectedFontFamily;
        if (fontFamily is null)
        {
            return;
        }

        object value = labelFontPicker.InputDataType == typeof(FontFamily)
            ? fontFamily
            : new FontDescription(
                fontFamily,
                labelFontPicker.SelectedFontSize,
                labelFontPicker.SelectedFontWeight,
                labelFontPicker.SelectedFontStyle,
                labelFontPicker.SelectedFontStretch,
                labelFontPicker.SelectedForegroundBrush,
                labelFontPicker.SelectedBackgroundBrush,
                labelFontPicker.SelectedTextDecorations);

        AddValue(result, labelFontPicker.GetFullIdentifier(), value);
    }

    /// <summary>
    /// Adds the key of a theme or accent selector, when one is chosen.
    /// </summary>
    private static void AddSelectorKey(
        Dictionary<string, object> result,
        ILabelControlBase control,
        string? selectedKey)
    {
        if (!string.IsNullOrEmpty(selectedKey))
        {
            AddValue(result, control.GetFullIdentifier(), selectedKey);
        }
    }

    /// <summary>
    /// Adds the selected key of a combo box. For an enum property (see <see cref="ILabelControlBase.InputDataType"/>)
    /// an empty or placeholder selection gives <see langword="null"/> for a nullable property and no value at all for
    /// a non-nullable one, so the model keeps its current value.
    /// </summary>
    private static void AddComboBoxValue(
        Dictionary<string, object> result,
        LabelComboBox labelComboBox)
    {
        var inputDataType = labelComboBox.InputDataType;
        var nonNullableType = inputDataType is null
            ? null
            : Nullable.GetUnderlyingType(inputDataType) ?? inputDataType;
        var selectedKey = labelComboBox.SelectedKey;

        if (nonNullableType is { IsEnum: true } &&
            (string.IsNullOrWhiteSpace(selectedKey) ||
             Guid.TryParse(selectedKey, out _)))
        {
            if (nonNullableType != inputDataType)
            {
                AddValue(result, labelComboBox.GetFullIdentifier(), null!);
            }

            return;
        }

        AddValue(result, labelComboBox.GetFullIdentifier(), selectedKey);
    }

    /// <summary>
    /// Adds the value of a number box. For an integral property (see <see cref="ILabelControlBase.InputDataType"/>)
    /// the value is written as a whole number, and a value outside the type's range is left out, so the model
    /// keeps its current value. Any other property gets <paramref name="controlValue"/> as is.
    /// </summary>
    private static void AddNumberValue(
        Dictionary<string, object> result,
        ILabelControlBase control,
        decimal value,
        object controlValue)
    {
        if (!IntegralTypeHelper.TryGetBounds(control.InputDataType, out _, out _))
        {
            AddValue(result, control.GetFullIdentifier(), controlValue);
            return;
        }

        if (IntegralTypeHelper.TryGetWholeNumber(value, control.InputDataType, out var integralValue))
        {
            // An int control value fits every type it edits; keep it so the dictionary still holds an int.
            AddValue(
                result,
                control.GetFullIdentifier(),
                controlValue is int ? controlValue : integralValue);
        }
    }

    /// <summary>
    /// Adds the value of a date or time picker, converted to the type of the edited property
    /// (see <see cref="ILabelControlBase.InputDataType"/>): <see cref="DateOnly"/>, <see cref="TimeOnly"/>,
    /// <see cref="DateTimeOffset"/> or <see cref="DateTime"/>. An empty picker gives <see langword="null"/> for a
    /// nullable property and no value at all for a non-nullable one, so the model keeps its current value.
    /// </summary>
    private static void AddDateValue(
        Dictionary<string, object> result,
        ILabelControlBase control,
        DateTime? selectedDate)
    {
        var inputDataType = control.InputDataType;

        if (selectedDate is null)
        {
            if (inputDataType is null ||
                !inputDataType.IsValueType ||
                Nullable.GetUnderlyingType(inputDataType) is not null)
            {
                AddValue(result, control.GetFullIdentifier(), null!);
            }

            return;
        }

        var value = selectedDate.Value;
        var nonNullableType = inputDataType is null
            ? typeof(DateTime)
            : Nullable.GetUnderlyingType(inputDataType) ?? inputDataType;

        object convertedValue;

        if (nonNullableType == typeof(DateOnly))
        {
            convertedValue = DateOnly.FromDateTime(value);
        }
        else if (nonNullableType == typeof(TimeOnly))
        {
            convertedValue = TimeOnly.FromDateTime(value);
        }
        else if (nonNullableType == typeof(DateTimeOffset))
        {
            convertedValue = ToDateTimeOffset(value);
        }
        else
        {
            convertedValue = value;
        }

        AddValue(result, control.GetFullIdentifier(), convertedValue);
    }

    /// <summary>
    /// Converts a picker's local clock time to a <see cref="DateTimeOffset"/>, clamping at the ends of the range
    /// where the local offset would move the instant outside <see cref="DateTimeOffset.MinValue"/>/<see cref="DateTimeOffset.MaxValue"/>.
    /// </summary>
    private static DateTimeOffset ToDateTimeOffset(DateTime value)
    {
        var localValue = DateTime.SpecifyKind(value, DateTimeKind.Local);
        var offset = TimeZoneInfo.Local.GetUtcOffset(localValue);
        var utcTicks = localValue.Ticks - offset.Ticks;
        if (utcTicks < DateTimeOffset.MinValue.UtcTicks)
        {
            return DateTimeOffset.MinValue;
        }

        if (utcTicks > DateTimeOffset.MaxValue.UtcTicks)
        {
            return DateTimeOffset.MaxValue;
        }

        return new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Unspecified), offset);
    }

    /// <summary>
    /// Gets the form value of a multi-select control: the combined flags when the control edits a <c>[Flags]</c> enum
    /// (see <see cref="ILabelControlBase.InputDataType"/>), otherwise the list of selected keys.
    /// </summary>
    private static object GetSelectedKeysValue(
        ILabelControlBase control,
        IEnumerable<string>? selectedKeys)
        => MultiSelectPropertyHelper.IsFlagsEnum(control.InputDataType)
            ? MultiSelectPropertyHelper.CombineFlags(control.InputDataType!, selectedKeys)
            : (selectedKeys ?? []).ToList();

    /// <summary>
    /// Calculates the column height when the controls are wrapped in group boxes, using the tallest group.
    /// </summary>
    /// <returns>The calculated height.</returns>
    public int CalculateHeightWithGroupBoxes()
    {
        var maxHeight = 0;

        foreach (var groupIdentifier in GetGroupIdentifiers())
        {
            var labelControls = LabelControls
                .Where(x => x.GroupIdentifier == groupIdentifier)
                .ToList();

            var heightForGroupIdentifiers = 0;

            foreach (var labelControl in labelControls)
            {
                if (labelControl.Orientation == Orientation.Vertical)
                {
                    heightForGroupIdentifiers += LabelControlsHeightForVertical;
                }
                else
                {
                    heightForGroupIdentifiers += LabelControlsHeightForHorizontal;
                }
            }

            if (labelControls.Count > 1)
            {
                maxHeight -= (labelControls.Count - 1) * LabelControlsHeightForSpace;
            }

            if (heightForGroupIdentifiers > maxHeight)
            {
                maxHeight = heightForGroupIdentifiers;
            }
        }

        return maxHeight;
    }

    /// <summary>
    /// Calculates the column height when the controls are not wrapped in group boxes.
    /// </summary>
    /// <returns>The calculated height.</returns>
    public int CalculateHeightWithoutGroupBoxes()
    {
        var maxHeight = 0;

        foreach (var labelControl in LabelControls)
        {
            if (labelControl.Orientation == Orientation.Vertical)
            {
                maxHeight += LabelControlsHeightForVertical;
            }
            else
            {
                maxHeight += LabelControlsHeightForHorizontal;
            }
        }

        if (LabelControls.Count > 1)
        {
            maxHeight -= (LabelControls.Count - 1) * LabelControlsHeightForSpace;
        }

        return maxHeight;
    }

    private Panel GeneratePanelWithGroupBoxes()
    {
        var stackPanel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
        };

        foreach (var groupIdentifier in GetGroupIdentifiers())
        {
            var stackPanelItems = new StackPanel
            {
                Orientation = Orientation.Vertical,
            };

            var groupBox = new GroupBox
            {
                Header = groupIdentifier,
                Margin = new Thickness(
                    5,
                    5,
                    5,
                    5),
            };

            var labelControls = LabelControls
                .Where(x => x.GroupIdentifier == groupIdentifier)
                .ToList();

            foreach (var labelControl in labelControls)
            {
                labelControl.Orientation = ControlOrientation;
                labelControl.Width = ControlWidth;
                stackPanelItems.Children.Add((UIElement)labelControl);
            }

            groupBox.Content = stackPanelItems;

            stackPanel.Children.Add(groupBox);
        }

        return stackPanel;
    }

    private Panel GeneratePanelWithoutGroupBoxes()
    {
        var stackPanel = new StackPanel
        {
            Orientation = Orientation.Vertical,
        };

        foreach (var labelControl in LabelControls)
        {
            labelControl.Orientation = ControlOrientation;
            labelControl.Width = ControlWidth;
            stackPanel.Children.Add((UIElement)labelControl);
        }

        return stackPanel;
    }

    /// <inheritdoc />
    public override string ToString()
        => $"{nameof(UseGroupBox)}: {UseGroupBox}, {nameof(ControlOrientation)}: {ControlOrientation}, {nameof(ControlWidth)}: {ControlWidth}, {nameof(LabelControls)}.Count: {LabelControls.Count}";
}