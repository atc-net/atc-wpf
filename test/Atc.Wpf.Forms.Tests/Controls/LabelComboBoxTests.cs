namespace Atc.Wpf.Forms.Tests.Controls;

public sealed class LabelComboBoxTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void IsValid_MandatoryWithoutSelection_ReportsFieldIsRequired()
    {
        UseEnglishUi();
        var sut = new LabelComboBox { IsMandatory = true };

        Assert.False(sut.IsValid());
        Assert.Equal("Field is required", sut.ValidationText);
    }

    [StaFact]
    public void SelectedKey_Set_RaisesSelectorChangedWithOldAndNewKey()
    {
        UseEnglishUi();
        var sut = new LabelComboBox
        {
            LabelText = "Country",
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["DK"] = "Denmark", ["SE"] = "Sweden" },
            SelectedKey = "DK",
        };
        ValueChangedEventArgs<string?>? raised = null;
        sut.SelectorChanged += (_, e) => raised = e;

        sut.SelectedKey = "SE";

        Assert.NotNull(raised);
        Assert.Equal(sut.Identifier, raised.Identifier);
        Assert.Equal("DK", raised.OldValue);
        Assert.Equal("SE", raised.NewValue);
        Assert.True(sut.IsValid());
    }

    /// <summary>
    /// The valid counterpart of SelectorLostFocusInvalid, like the Valid/Invalid pair of the text fields.
    /// </summary>
    [StaFact]
    public void SelectedKey_SetToAValidKey_RaisesSelectorLostFocusValid()
    {
        UseEnglishUi();
        var sut = new LabelComboBox
        {
            IsMandatory = true,
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["DK"] = "Denmark", ["SE"] = "Sweden" },
            SelectedKey = "DK",
        };
        ValueChangedEventArgs<string?>? valid = null;
        var invalidRaised = false;
        sut.SelectorLostFocusValid += (_, e) => valid = e;
        sut.SelectorLostFocusInvalid += (_, _) => invalidRaised = true;

        sut.SelectedKey = "SE";

        Assert.NotNull(valid);
        Assert.Equal("DK", valid.OldValue);
        Assert.Equal("SE", valid.NewValue);
        Assert.False(invalidRaised);
    }

    [StaFact]
    public void SelectedKey_ClearedWhileMandatory_RaisesSelectorLostFocusInvalid()
    {
        UseEnglishUi();
        var sut = new LabelComboBox
        {
            IsMandatory = true,
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["DK"] = "Denmark" },
            SelectedKey = "DK",
        };
        var invalidRaised = false;
        var changedRaised = false;
        sut.SelectorLostFocusInvalid += (_, _) => invalidRaised = true;
        sut.SelectorChanged += (_, _) => changedRaised = true;

        sut.SelectedKey = string.Empty;

        Assert.True(invalidRaised);
        Assert.False(changedRaised);
        Assert.Equal("Field is required", sut.ValidationText);
    }

    [StaFact]
    public void SelectedKey_SetThroughTheInterface_RaisesTheInterfaceEvents()
    {
        UseEnglishUi();
        ILabelComboBoxBase sut = new LabelComboBox
        {
            IsMandatory = true,
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["DK"] = "Denmark", ["SE"] = "Sweden" },
            SelectedKey = "DK",
        };
        var raised = new List<string>();
        sut.SelectorChanged += (_, e) => raised.Add($"changed:{e.NewValue}");
        sut.SelectorLostFocusInvalid += (_, _) => raised.Add("invalid");

        sut.SelectedKey = "SE";
        sut.SelectedKey = string.Empty;

        Assert.Equal(["changed:SE", "invalid"], raised);
    }

    [StaFact]
    public void EnumPicker_MandatoryWithThePlaceholderSelected_ReportsFieldIsRequired()
    {
        UseEnglishUi();
        var sut = LabelControlFactory.CreateLabelEnumPicker(
            groupIdentifier: "Group",
            labelText: "Day",
            isReadOnly: false,
            isMandatory: true,
            selectedKey: nameof(DayOfWeek.Monday),
            typeof(DayOfWeek));
        var placeholderKey = Atc.Helpers.DropDownFirstItemTypeHelper
            .GetEnumGuid(Atc.DropDownFirstItemType.PleaseSelect)
            .ToString();
        Assert.True(sut.Items.ContainsKey(placeholderKey));
        var invalidRaised = false;
        var changedRaised = false;
        sut.SelectorLostFocusInvalid += (_, _) => invalidRaised = true;
        sut.SelectorChanged += (_, _) => changedRaised = true;

        sut.SelectedKey = placeholderKey;

        Assert.True(invalidRaised);
        Assert.False(changedRaised);
        Assert.False(sut.IsValid());
        Assert.Equal("Field is required", sut.ValidationText);
    }

    /// <summary>
    /// A view model rebuilds the texts of its items after a language change and keeps the chosen key.
    /// </summary>
    [StaFact]
    public void ReplacingItems_WithTheSameKeys_KeepsTheShownChoice()
    {
        var sut = new LabelComboBox
        {
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "One", ["b"] = "Two" },
            SelectedKey = "b",
        };
        var window = CreateWindow(sut);

        try
        {
            window.Show();
            window.UpdateLayout();
            var comboBox = sut.FindChildren<ComboBox>().Single();
            var changes = 0;
            sut.SelectorChanged += (_, _) => changes++;
            sut.SelectorLostFocusInvalid += (_, _) => changes++;

            sut.Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "Een", ["b"] = "Twee" };
            window.UpdateLayout();

            Assert.Equal("b", sut.SelectedKey);
            Assert.Equal(new KeyValuePair<string, string>("b", "Twee"), comboBox.SelectedItem);
            Assert.Equal(0, changes);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ReplacingItems_WithTheSameKeys_KeepsABoundKey()
    {
        var source = new KeySource { Key = "b" };
        var sut = new LabelComboBox
        {
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "One", ["b"] = "Two" },
        };
        BindingOperations.SetBinding(
            sut,
            LabelComboBox.SelectedKeyProperty,
            new Binding(nameof(KeySource.Key)) { Source = source, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
        var window = CreateWindow(sut);

        try
        {
            window.Show();
            window.UpdateLayout();

            sut.Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "Een", ["b"] = "Twee" };
            window.UpdateLayout();

            Assert.Equal("b", source.Key);
            Assert.Equal(new KeyValuePair<string, string>("b", "Twee"), sut.FindChildren<ComboBox>().Single().SelectedItem);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ReplacingItems_WithoutTheChosenKey_ShowsNoChoice()
    {
        var sut = new LabelComboBox
        {
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "One", ["b"] = "Two" },
            SelectedKey = "b",
        };
        var window = CreateWindow(sut);

        try
        {
            window.Show();
            window.UpdateLayout();
            var comboBox = sut.FindChildren<ComboBox>().Single();

            sut.Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "Een", ["c"] = "Drie" };
            window.UpdateLayout();

            Assert.Null(comboBox.SelectedItem);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// A view model that shows another object sets its items and its key together, then announces the items and then
    /// the key. Nothing was chosen, so nothing is written back: not the old key, not an empty one.
    /// </summary>
    [StaTheory]
    [InlineData("none")]
    [InlineData("db")]
    public void Showing_another_object_writes_no_key_back_to_the_source(
        string keyInBothLists)
    {
        var source = new ShownObject(
            new Dictionary<string, string>(StringComparer.Ordinal) { [keyInBothLists] = "First", ["old"] = "Old" },
            keyInBothLists == "none" ? "none" : "old");
        var sut = new LabelComboBox();
        BindingOperations.SetBinding(sut, LabelComboBox.ItemsProperty, new Binding(nameof(ShownObject.Items)) { Source = source });
        BindingOperations.SetBinding(
            sut,
            LabelComboBox.SelectedKeyProperty,
            new Binding(nameof(ShownObject.Key)) { Source = source, Mode = BindingMode.TwoWay, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
        var window = CreateWindow(sut);

        try
        {
            window.Show();
            window.UpdateLayout();
            source.Writes.Clear();

            source.Show(
                new Dictionary<string, string>(StringComparer.Ordinal) { [keyInBothLists] = "First", ["new"] = "New" },
                "new");
            window.UpdateLayout();

            Assert.Empty(source.Writes);
            Assert.Equal("new", source.Key);
            Assert.Equal("new", sut.SelectedKey);
            Assert.Equal(new KeyValuePair<string, string>("new", "New"), sut.FindChildren<ComboBox>().Single().SelectedItem);
        }
        finally
        {
            window.Close();
        }
    }

    private static Window CreateWindow(UIElement content)
        => new()
        {
            Width = 600,
            Height = 600,
            Left = -10000,
            Top = -10000,
            WindowStartupLocation = WindowStartupLocation.Manual,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
            Content = content,
        };

    private static void UseEnglishUi()
        => Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");

    private sealed class ShownObject(
        Dictionary<string, string> items,
        string key) : INotifyPropertyChanged
    {
        private string key = key;

        public event PropertyChangedEventHandler? PropertyChanged;

        public List<string?> Writes { get; } = [];

        public Dictionary<string, string> Items { get; private set; } = items;

        public string Key
        {
            get => key;
            set
            {
                Writes.Add(value);
                key = value;
            }
        }

        public void Show(
            Dictionary<string, string> newItems,
            string newKey)
        {
            Items = newItems;
            key = newKey;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Items)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Key)));
        }
    }

    private sealed class KeySource : INotifyPropertyChanged
    {
        private string? key;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string? Key
        {
            get => key;
            set
            {
                key = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Key)));
            }
        }
    }
}