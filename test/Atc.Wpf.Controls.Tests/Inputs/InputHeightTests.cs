namespace Atc.Wpf.Controls.Tests.Inputs;

/// <summary>
/// Every themed input box is as high with a value as without one (26 px), so a form doesn't jump when a field is
/// filled in or cleared. A selector's flag once made it 1 px higher while a country or language was shown.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class InputHeightTests : WpfTestBase
{
    [StaFact]
    public void EveryInput_HasTheSameHeight_WithAndWithoutAValue()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        var resources = new ResourceDictionary();

        foreach (var uri in new[]
                 {
                     "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Default.xaml",
                     "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Themes/Light.Blue.xaml",
                     "pack://application:,,,/Atc.Wpf.Controls;component/Styles/Controls.xaml",
                 })
        {
            resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(uri, UriKind.Absolute) });
        }

        var textBox = new TextBox();
        var comboBox = new ComboBox { ItemsSource = new[] { "Red", "Green" } };
        var country = new CountrySelector();
        var language = new LanguageSelector();
        var fontFamily = new FontFamilySelector();
        var color = new Atc.Wpf.Theming.Controls.Selectors.WellKnownColorSelector();
        var fontSize = new FontSizeSelector();
        var decimalBox = new DecimalBox();
        var passwordBox = new PasswordBox();
        var datePicker = new DatePicker();
        var days = new Dictionary<string, string>(StringComparer.Ordinal) { ["mo"] = "Monday", ["tu"] = "Tuesday" };
        var multiSelect = new MultiSelectComboBox { Items = days };
        var tokenBox = new TokenBox { Items = days };
        var treeSelect = new TreeSelectComboBox { Nodes = [new CheckTreeNode("dk", "Denmark")] };
        var cascader = new CascaderComboBox { Nodes = [new CheckTreeNode("dk", "Denmark")] };
        var multiColumn = new MultiColumnComboBox
        {
            ItemsSource = new[] { new { Key = "1", Name = "One" }, new { Key = "2", Name = "Two" } },
            KeyMemberPath = "Key",
            DisplayMemberPath = "Name",
        };
        var panel = new StackPanel { Width = 300 };

        foreach (var element in new FrameworkElement[] { textBox, comboBox, country, language, fontFamily, color, fontSize, decimalBox, passwordBox, datePicker, multiSelect, tokenBox, treeSelect, cascader, multiColumn })
        {
            panel.Children.Add(element);
        }

        var window = new Window
        {
            Resources = resources,
            Content = panel,
            Width = 400,
            Height = 800,
            Left = -10000,
            Top = -10000,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
        };

        try
        {
            window.Show();
            ThemedHost.Pump();
            var lines = new List<string>();

            void Measure(
                string name,
                FrameworkElement element,
                Action setValue,
                Action clearValue)
            {
                setValue();
                ThemedHost.Pump();
                var withValue = element.ActualHeight;
                clearValue();
                ThemedHost.Pump();
                var without = element.ActualHeight;
                if (!withValue.IsEqual(26) || !without.IsEqual(26))
                {
                    lines.Add($"{name}: with a value {withValue:0.##} px, empty {without:0.##} px");
                }
            }

            static ComboBox Inner(FrameworkElement e)
                => e.FindChildren<ComboBox>().Single();

            Measure("TextBox", textBox, () => textBox.Text = "Hello", () => textBox.Text = string.Empty);
            Measure("ComboBox", comboBox, () => comboBox.SelectedIndex = 0, () => comboBox.SelectedItem = null);
            Measure("CountrySelector", country, () => Inner(country).SelectedIndex = 1, () => Inner(country).SelectedItem = null);
            Measure("LanguageSelector", language, () => Inner(language).SelectedIndex = 1, () => Inner(language).SelectedItem = null);
            Measure("FontFamilySelector", fontFamily, () => Inner(fontFamily).SelectedIndex = 1, () => Inner(fontFamily).SelectedItem = null);
            Measure("WellKnownColorSelector", color, () => Inner(color).SelectedIndex = 1, () => Inner(color).SelectedItem = null);
            Measure("FontSizeSelector", fontSize, () => fontSize.SelectedFontSize = 12, () => fontSize.SelectedFontSize = null);
            Measure("DecimalBox", decimalBox, () => decimalBox.Value = 5, () => decimalBox.Value = null);
            Measure("PasswordBox", passwordBox, () => passwordBox.Password = "secret", () => passwordBox.Password = string.Empty);
            Measure("DatePicker", datePicker, () => datePicker.SelectedDate = new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Local), () => datePicker.SelectedDate = null);
            Measure("MultiSelectComboBox", multiSelect, () => multiSelect.SelectedKeys = ["mo", "tu"], () => multiSelect.SelectedKeys = []);
            Measure("TokenBox", tokenBox, () => tokenBox.SelectedKeys = ["mo", "tu"], () => tokenBox.SelectedKeys = []);
            Measure("TreeSelectComboBox", treeSelect, () => treeSelect.SelectedKeys = ["dk"], () => treeSelect.SelectedKeys = []);
            Measure("CascaderComboBox", cascader, () => cascader.SelectedKeys = ["dk"], () => cascader.SelectedKeys = []);
            Measure("MultiColumnComboBox", multiColumn, () => multiColumn.SelectedKeys = ["1"], () => multiColumn.SelectedKeys = []);

            Assert.True(lines.Count == 0, string.Join(Environment.NewLine, lines));
        }
        finally
        {
            window.Close();
        }
    }
}