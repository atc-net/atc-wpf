namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// Every Label control with a value must give it to the form (GetKeyValues), so it reaches
/// LabelControlsFormToModelWriter and an input form's result.
/// </summary>
public sealed class LabelControlsFormValueTests : IDisposable
{
    /// <summary>
    /// Controls that hold no value of their own: a caption, a host for other content (its value is the content's view
    /// model, given only with a Tag), and the two-selector panel that applies the theme at once.
    /// </summary>
    private static readonly HashSet<Type> ControlsWithoutAFormValue =
    [
        typeof(LabelTextInfo),
        typeof(LabelContent),
        typeof(LabelThemeAndAccentColorSelectors),
    ];

    /// <summary>
    /// These give a value too, but can't be checked here: LabelThemeSelector gives its theme like
    /// LabelAccentColorSelector, but choosing a theme needs an application, and LabelFontPicker (a FontDescription)
    /// can't be created without the application theme. The writer's round trip of a FontDescription is checked in
    /// LabelControlsFormToModelWriterValueTypeTests.
    /// </summary>
    private static readonly HashSet<Type> ControlsWithAValueNotCheckedHere =
    [
        typeof(LabelThemeSelector),
        typeof(LabelFontPicker),
    ];

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    public static TheoryData<string> ControlsWithAValue
        => new(FormValueCases.Keys.Order(StringComparer.Ordinal));

    private static Dictionary<string, (Func<ILabelControlBase> Create, object? Expected)> FormValueCases
        => new(StringComparer.Ordinal)
        {
            [nameof(LabelCurrencyBox)] = (
                () => new LabelCurrencyBox { LabelText = "Price", Value = 12.5m },
                12.5m),
            [nameof(LabelIntegerXyBox)] = (
                () => new LabelIntegerXyBox { LabelText = "Position", ValueX = 3, ValueY = 4 },
                new Point(3, 4)),
            [nameof(LabelDecimalXyBox)] = (
                () => new LabelDecimalXyBox { LabelText = "Position", ValueX = 1.5m, ValueY = 2.5m },
                new Point(1.5, 2.5)),
            [nameof(LabelColorPicker)] = (
                () => new LabelColorPicker { LabelText = "Color", ColorValue = Colors.Red },
                Colors.Red),
            [nameof(LabelEndpointBox)] = (
                () => new LabelEndpointBox { LabelText = "Endpoint", Value = new Uri("https://example.com:8443") },
                new Uri("https://example.com:8443")),
            [nameof(LabelTimeZonePicker)] = (
                () => new LabelTimeZonePicker { LabelText = "Zone", Value = TimeZoneInfo.Utc },
                TimeZoneInfo.Utc),
            [nameof(LabelFontFamilySelector)] = (
                () => new LabelFontFamilySelector { LabelText = "Family", SelectedKey = "Arial" },
                "Arial"),
            [nameof(LabelFontSizeSelector)] = (
                () => new LabelFontSizeSelector { LabelText = "Size", SelectedFontSize = 14 },
                14d),
            [nameof(LabelAccentColorSelector)] = (
                () => WithInnerKey<LabelAccentColorSelector, Atc.Wpf.Theming.Controls.Selectors.AccentColorSelector>(
                    new LabelAccentColorSelector { LabelText = "Accent" },
                    (selector, key) => selector.SelectedKey = key,
                    "Blue"),
                "Blue"),
            [nameof(LabelCheckBox)] = (
                () => new LabelCheckBox { LabelText = "Enabled", IsChecked = true },
                true),
            [nameof(LabelToggleSwitch)] = (
                () => new LabelToggleSwitch { LabelText = "Enabled", IsOn = true },
                true),
            [nameof(LabelTextBox)] = (
                () => new LabelTextBox { LabelText = "Name", Text = "Ada" },
                "Ada"),
            [nameof(LabelPasswordBox)] = (
                () => new LabelPasswordBox { LabelText = "Password", Text = "s3cret" },
                "s3cret"),
            [nameof(LabelIntegerBox)] = (
                () => new LabelIntegerBox { LabelText = "Count", Value = 7 },
                7),
            [nameof(LabelDecimalBox)] = (
                () => new LabelDecimalBox { LabelText = "Amount", Value = 2.5m },
                2.5m),
            [nameof(LabelSlider)] = (
                () => new LabelSlider { LabelText = "Level", Value = 30 },
                30),
            [nameof(LabelPixelSizeBox)] = (
                () => new LabelPixelSizeBox { LabelText = "Size", ValueWidth = 640, ValueHeight = 480 },
                new Size(640, 480)),
            [nameof(LabelDecimalSizeBox)] = (
                () => new LabelDecimalSizeBox { LabelText = "Size", ValueWidth = 1.5m, ValueHeight = 2m },
                new Size(1.5, 2)),
            [nameof(LabelIPAddressBox)] = (
                () => new LabelIPAddressBox { LabelText = "Address", Text = "10.0.0.1" },
                "10.0.0.1"),
            [nameof(LabelIPRangeBox)] = (
                () => new LabelIPRangeBox { LabelText = "Range", Text = "10.0.0.0/24" },
                "10.0.0.0/24"),
            [nameof(LabelMacAddressBox)] = (
                () => new LabelMacAddressBox { LabelText = "Mac", Text = "00-11-22-33-44-55" },
                "00-11-22-33-44-55"),
        };

    [StaTheory]
    [MemberData(nameof(ControlsWithAValue))]
    public void GetKeyValues_GivesTheControlsValue(string controlName)
    {
        // Arrange
        var (create, expected) = FormValueCases[controlName];
        var control = create();
        var form = new LabelControlsForm();
        form.AddColumn(new List<ILabelControlBase> { control });

        // Act
        var keyValues = form.GetKeyValues();

        // Assert
        var entry = Assert.Single(keyValues);
        Assert.Equal(control.GetFullIdentifier(), entry.Key);
        Assert.Equal(expected, entry.Value);
    }

    [StaFact]
    public void GetKeyValues_DecimalXyBoxForAPoint2D_GivesAPoint2D()
    {
        // Arrange
        var control = new LabelDecimalXyBox
        {
            LabelText = "Position",
            InputDataType = typeof(Point2D),
            ValueX = 1.5m,
            ValueY = 2.5m,
        };
        var form = new LabelControlsForm();
        form.AddColumn(new List<ILabelControlBase> { control });

        // Act
        var keyValues = form.GetKeyValues();

        // Assert
        Assert.Equal(new Point2D(1.5, 2.5), Assert.Single(keyValues).Value);
    }

    [StaFact]
    public void GetKeyValues_IntegerXyBoxForAPoint2D_GivesAPoint2D()
    {
        // Arrange
        var control = new LabelIntegerXyBox
        {
            LabelText = "Position",
            InputDataType = typeof(Point2D),
            ValueX = 3,
            ValueY = 4,
        };
        var form = new LabelControlsForm();
        form.AddColumn(new List<ILabelControlBase> { control });

        // Act
        var keyValues = form.GetKeyValues();

        // Assert
        Assert.Equal(new Point2D(3, 4), Assert.Single(keyValues).Value);
    }

    [StaFact]
    public void GetKeyValues_TwoControlsWithTheSameIdentifier_KeepsTheLastValue()
    {
        // Arrange
        var form = new LabelControlsForm();
        form.AddColumn(new List<ILabelControlBase>
        {
            new LabelTextBox { LabelText = "Name", Text = "First" },
            new LabelTextBox { LabelText = "Name", Text = "Second" },
        });

        // Act
        var keyValues = form.GetKeyValues();

        // Assert
        Assert.Equal("Second", Assert.Single(keyValues).Value);
    }

    [StaFact]
    public void GetKeyValues_TwoColumnsWithTheSameIdentifier_KeepsTheLastValue()
    {
        // Arrange
        var form = new LabelControlsForm();
        form.AddColumn(new List<ILabelControlBase> { new LabelTextBox { LabelText = "Name", Text = "First" } });
        form.AddColumn(new List<ILabelControlBase> { new LabelTextBox { LabelText = "Name", Text = "Second" } });

        // Act
        var keyValues = form.GetKeyValues();

        // Assert
        Assert.Equal("Second", Assert.Single(keyValues).Value);
    }

    [Fact]
    public void EveryLabelControl_HasAFormValueCase()
    {
        // A new Label control must give its value to the form, or be listed as one without a value.
        var covered = new HashSet<string>(FormValueCases.Keys, StringComparer.Ordinal);
        var missing = typeof(LabelControlsForm).Assembly
            .GetExportedTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } &&
                        typeof(ILabelControlBase).IsAssignableFrom(t) &&
                        t != typeof(LabelControlBase) &&
                        t != typeof(LabelControl) &&
                        !ControlsWithoutAFormValue.Contains(t) &&
                        !ControlsWithAValueNotCheckedHere.Contains(t) &&
                        !IsCoveredByTheMultiSelectTests(t) &&
                        !covered.Contains(t.Name))
            .Select(t => t.Name)
            .Order(StringComparer.Ordinal)
            .ToList();

        Assert.Empty(missing);
    }

    /// <summary>
    /// The multi-select, combo box, picker, date and culture controls have form-value tests of their own.
    /// </summary>
    private static bool IsCoveredByTheMultiSelectTests(Type type)
        => type == typeof(LabelComboBox) ||
           type == typeof(LabelCheckListBox) ||
           type == typeof(LabelMultiSelectComboBox) ||
           type == typeof(LabelChipGroup) ||
           type == typeof(LabelTokenBox) ||
           type == typeof(LabelTreeSelectComboBox) ||
           type == typeof(LabelCascaderComboBox) ||
           type == typeof(LabelMultiColumnComboBox) ||
           type == typeof(LabelDirectoryPicker) ||
           type == typeof(LabelFilePicker) ||
           type == typeof(LabelDatePicker) ||
           type == typeof(LabelDateTimePicker) ||
           type == typeof(LabelTimePicker) ||
           type == typeof(LabelCountrySelector) ||
           type == typeof(LabelLanguageSelector) ||
           type == typeof(LabelWellKnownColorSelector) ||
           type == typeof(LabelDecimalNumberControl) ||
           type == typeof(LabelIntegerNumberControl) ||
           type == typeof(LabelNumberControl);

    private static TControl WithInnerKey<TControl, TSelector>(
        TControl control,
        Action<TSelector, string> setKey,
        string key)
        where TControl : DependencyObject
        where TSelector : DependencyObject
    {
        var selector = control.FindChildren<TSelector>().First();
        setKey(selector, key);
        return control;
    }
}