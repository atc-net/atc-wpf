namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// Named groups of a type stack in that type's column; nested types sit side by side as before; a group box is headed by
/// its fields' GroupHeader, in the app's language, and follows a switch of the language.
/// </summary>
[Collection(nameof(FormatCultureTestGroup))]
public sealed class LabelControlsFormGroupLayoutTests : IDisposable
{
    private static readonly CultureInfo EnUs = CultureInfo.GetCultureInfo("en-US");
    private static readonly CultureInfo DaDk = CultureInfo.GetCultureInfo("da-DK");

    private readonly CultureInfo originalUiCulture = CultureManager.UiCulture;

    public void Dispose()
    {
        CultureManager.UiCulture = originalUiCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void NamedGroups_StackInTheTypesColumn()
    {
        // Arrange
        var form = new LabelControlsForm();
        form.AddColumn(ModelToLabelControlExtractor.Extract(new ContactModel()));

        // Act
        var column = Assert.Single(Assert.Single(form.Rows!).Columns!);
        column.UseGroupBox = true;
        var panel = (StackPanel)column.GeneratePanel();

        // Assert
        Assert.True(form.HasMultiGroupIdentifiers());
        Assert.Equal(Orientation.Horizontal, panel.Orientation);
        var stack = Assert.IsAssignableFrom<Panel>(Assert.Single(panel.Children.Cast<UIElement>()));
        var boxes = stack.Children.OfType<GroupBox>().ToList();
        Assert.Equal(2, boxes.Count);
        panel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        panel.Arrange(new Rect(panel.DesiredSize));
        Assert.True(boxes[1].TranslatePoint(default, panel).Y >= boxes[0].TranslatePoint(new Point(0, boxes[0].ActualHeight), panel).Y);
    }

    [StaFact]
    public void NestedTypes_StillSitSideBySide_WithTheirHeightsAsBefore()
    {
        // Arrange
        var form = new LabelControlsForm();
        form.AddColumn(ModelToLabelControlExtractor.Extract(new Account()));

        // Act
        var row = Assert.Single(form.Rows!);
        foreach (var column in row.Columns!)
        {
            column.UseGroupBox = true;
        }

        // Assert
        Assert.Equal(
            "288|216|288",
            string.Join("|", row.Columns!.Select(x => x.CalculateHeight())));
        Assert.True(form.HasMultiGroupIdentifiers());
    }

    [StaFact]
    public void AGroupBoxHeader_FollowsASwitch_AlsoFromAWorkerThread()
    {
        // Arrange
        CultureManager.UiCulture = EnUs;
        var form = new LabelControlsForm();
        form.AddColumn(ModelToLabelControlExtractor.Extract(new ContactModel()));
        var column = Assert.Single(Assert.Single(form.Rows!).Columns!);
        column.UseGroupBox = true;
        var groupBoxes = GroupBoxes(column.GeneratePanel());
        var contact = groupBoxes[1];
        Assert.Equal("Contact", contact.Header);

        // Act
        var worker = new Thread(() => CultureManager.UiCulture = DaDk);
        worker.Start();
        worker.Join();

        // Assert
        Assert.True(DispatcherPump.Until(() => "Kontakt".Equals(contact.Header)));
        Assert.Equal("ContactModel", groupBoxes[0].Header);
    }

    [StaFact]
    public void AHandBuiltGroup_IsHeadedByItsIdentifier_OrItsGroupHeader()
    {
        // Arrange
        var column = new LabelControlsFormColumn(
            [
                new LabelTextBox { GroupIdentifier = "Personal", LabelText = "Name" },
                new LabelTextBox { GroupIdentifier = "Work", GroupHeader = "Arbejde", LabelText = "Company" },
            ])
        {
            UseGroupBox = true,
        };

        // Act
        var groupBoxes = GroupBoxes(column.GeneratePanel());

        // Assert
        Assert.Equal("Personal|Arbejde", string.Join("|", groupBoxes.Select(x => x.Header)));
    }

    [StaFact]
    public void StackedBoxes_AddToTheHeight()
    {
        // Arrange
        var form = new LabelControlsForm();
        form.AddColumn(ModelToLabelControlExtractor.Extract(new ContactModel()));
        var stacked = Assert.Single(Assert.Single(form.Rows!).Columns!);
        stacked.UseGroupBox = true;
        var oneGroup = new LabelControlsFormColumn(
            [
                new LabelTextBox { GroupIdentifier = "G", LabelText = "A" },
                new LabelTextBox { GroupIdentifier = "G", LabelText = "B" },
                new LabelTextBox { GroupIdentifier = "G", LabelText = "C" },
            ])
        {
            UseGroupBox = true,
        };

        // Act & Assert
        Assert.True(stacked.CalculateHeight() > oneGroup.CalculateHeight());
    }

    [StaFact]
    public void EveryColumnsLastGroupBox_ReachesTheBottomOfTheRow()
    {
        // Act & Assert: one group per column (nested models), a stack beside a taller column, and hand-built groups
        AssertLastBoxesEndTogether(ModelToLabelControlExtractor.Extract(new Account()));
        AssertLastBoxesEndTogether(ModelToLabelControlExtractor.Extract(new StackedAndNestedModel()));
        AssertLastBoxesEndTogether(
            [
                new LabelTextBox { GroupIdentifier = "Personal", LabelText = "First name" },
                new LabelTextBox { GroupIdentifier = "Personal", LabelText = "Last name" },
                new LabelTextBox { GroupIdentifier = "Personal", LabelText = "Nickname" },
                new LabelTextBox { GroupIdentifier = "Work", LabelText = "Company" },
            ]);
    }

    [StaFact]
    public void AColumnWithOneGroup_HoldsItsGroupBoxAsBefore()
    {
        // Arrange
        var column = new LabelControlsFormColumn(
            [
                new LabelTextBox { GroupIdentifier = "Personal", LabelText = "Name" },
            ])
        {
            UseGroupBox = true,
        };

        // Act
        var panel = (StackPanel)column.GeneratePanel();

        // Assert
        Assert.Equal(Orientation.Horizontal, panel.Orientation);
        Assert.IsType<GroupBox>(Assert.Single(panel.Children.Cast<UIElement>()));
    }

    private static void AssertLastBoxesEndTogether(
        IList<ILabelControlBase> fields)
    {
        var form = new LabelControlsForm();
        form.AddColumn(fields);

        foreach (var column in Assert.Single(form.Rows!).Columns!)
        {
            column.UseGroupBox = true;
        }

        var root = form.GeneratePanel();
        root.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
        root.Arrange(new Rect(root.DesiredSize));

        var row = (Panel)Assert.Single(root.Children.Cast<UIElement>());
        var bottoms = row.Children
            .Cast<DependencyObject>()
            .Select(x => GroupBoxes(x)[^1])
            .Select(x => System.Math.Round(x.TranslatePoint(new Point(0, x.ActualHeight), row).Y, 2))
            .ToList();
        Assert.True(bottoms.Count > 1);
        Assert.All(bottoms, x => Assert.InRange(x, bottoms[0] - 0.5, bottoms[0] + 0.5));
    }

    private static List<GroupBox> GroupBoxes(DependencyObject element)
    {
        var result = new List<GroupBox>();

        foreach (var child in LogicalTreeHelper.GetChildren(element).OfType<DependencyObject>())
        {
            if (child is GroupBox groupBox)
            {
                result.Add(groupBox);
            }
            else
            {
                result.AddRange(GroupBoxes(child));
            }
        }

        return result;
    }

    private sealed class StackedAndNestedModel
    {
        public string Name { get; set; } = string.Empty;

        [Display(GroupName = "Contact", ResourceType = typeof(FakeTexts))]
        public string Email { get; set; } = string.Empty;

        public TallAddress Home { get; set; } = new();
    }

    private sealed class TallAddress
    {
        public string Street { get; set; } = string.Empty;

        public string Number { get; set; } = string.Empty;

        public string Floor { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Region { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;
    }

    private sealed class ContactModel
    {
        public string Name { get; set; } = string.Empty;

        [Display(GroupName = "Contact", ResourceType = typeof(FakeTexts))]
        public string Email { get; set; } = string.Empty;

        [Display(GroupName = "Contact", ResourceType = typeof(FakeTexts))]
        public string Phone { get; set; } = string.Empty;
    }
}