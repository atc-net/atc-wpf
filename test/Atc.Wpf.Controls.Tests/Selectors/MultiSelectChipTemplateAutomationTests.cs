namespace Atc.Wpf.Controls.Tests.Selectors;

/// <summary>
/// The four multi-select drop-downs show chips from an app's own <c>ChipTemplate</c>; a screen reader finds what the
/// template shows, as it finds the remove buttons of the built-in chips.
/// </summary>
public sealed class MultiSelectChipTemplateAutomationTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(nameof(MultiSelectComboBox))]
    [InlineData(nameof(TreeSelectComboBox))]
    [InlineData(nameof(CascaderComboBox))]
    [InlineData(nameof(MultiColumnComboBox))]
    public void A_chip_from_the_apps_template_shows_its_button_to_UI_Automation(
        string controlName)
    {
        var sut = Create(controlName);
        Layout(sut);
        var peer = UIElementAutomationPeer.CreatePeerForElement(sut);
        peer.ResetChildrenCache();

        var buttons = (peer.GetChildren() ?? [])
            .Where(x => x.GetAutomationControlType() == AutomationControlType.Button)
            .Select(x => x.GetName())
            .ToList();

        Assert.Equal(["Open Alpha", "Open Bravo"], buttons);
    }

    private static Control Create(string controlName)
    {
        Control control = controlName switch
        {
            nameof(MultiSelectComboBox) => new MultiSelectComboBox
            {
                Items = new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["a"] = "Alpha",
                    ["b"] = "Bravo",
                    ["c"] = "Charlie",
                },
                SelectedKeys = ["a", "b"],
                DisplayMode = MultiSelectDisplayMode.Chips,
                ChipTemplate = CreateButtonChipTemplate(),
            },
            nameof(TreeSelectComboBox) => new TreeSelectComboBox
            {
                Nodes = CreateNodes(),
                SelectedKeys = ["a", "b"],
                DisplayMode = MultiSelectDisplayMode.Chips,
                ChipTemplate = CreateButtonChipTemplate(),
            },
            nameof(CascaderComboBox) => new CascaderComboBox
            {
                Nodes = CreateNodes(),
                SelectedKeys = ["a", "b"],
                DisplayMode = MultiSelectDisplayMode.Chips,
                ChipTemplate = CreateButtonChipTemplate(),
            },
            nameof(MultiColumnComboBox) => CreateMultiColumn(),
            _ => throw new ArgumentOutOfRangeException(nameof(controlName), controlName, message: null),
        };

        return control;
    }

    private static MultiColumnComboBox CreateMultiColumn()
    {
        var sut = new MultiColumnComboBox
        {
            KeyMemberPath = nameof(Row.Key),
            DisplayMemberPath = nameof(Row.Name),
            DisplayMode = MultiSelectDisplayMode.Chips,
            ChipTemplate = CreateButtonChipTemplate(),
        };
        sut.Columns.Add(new DataGridTextColumn { Header = "Name", Binding = new Binding(nameof(Row.Name)) });
        sut.ItemsSource = new List<Row>
        {
            new("a", "Alpha"),
            new("b", "Bravo"),
            new("c", "Charlie"),
        };
        sut.SelectedKeys = ["a", "b"];
        return sut;
    }

    private static System.Collections.ObjectModel.ObservableCollection<CheckTreeNode> CreateNodes()
        =>
        [
            new CheckTreeNode("a", "Alpha"),
            new CheckTreeNode("b", "Bravo"),
            new CheckTreeNode("c", "Charlie"),
        ];

    /// <summary>
    /// A chip that is a button named "Open &lt;name&gt;".
    /// </summary>
    private static DataTemplate CreateButtonChipTemplate()
    {
        var button = new FrameworkElementFactory(typeof(Button));
        button.SetBinding(
            AutomationProperties.NameProperty,
            new Binding(nameof(MultiSelectChipItem.DisplayValue)) { StringFormat = "Open {0}" });
        button.SetBinding(ContentControl.ContentProperty, new Binding(nameof(MultiSelectChipItem.DisplayValue)));
        return new DataTemplate { VisualTree = button };
    }

    private static void Layout(Control sut)
    {
        sut.Width = 600;
        sut.Measure(new Size(600, double.PositiveInfinity));
        sut.Arrange(new Rect(sut.DesiredSize));
        sut.UpdateLayout();
    }

    private sealed record Row(
        string Key,
        string Name);
}