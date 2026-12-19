namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// The mandatory asterisk and the information icon of a label control sit on the line they belong to, in each look,
/// whatever the height of the input: the asterisk beside the label text, the icon beside the input (in a horizontal
/// field the label and the input share a line). Fluent's inputs are taller than Classic's, and a field without its
/// validation row is shorter, so the parts can't be placed by a fixed distance from the field's top or bottom.
/// </summary>
public sealed class LabelControlMarkerPositionTests
{
    private const double Tolerance = 1.01;

    public LabelControlMarkerPositionTests()
    {
        _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    public static TheoryData<Atc.Wpf.Theming.AtcLook, Orientation, LabelControlHideAreasType> Layouts
    {
        get
        {
            var data = new TheoryData<Atc.Wpf.Theming.AtcLook, Orientation, LabelControlHideAreasType>();

            foreach (var look in new[] { Atc.Wpf.Theming.AtcLook.Classic, Atc.Wpf.Theming.AtcLook.Fluent })
            {
                foreach (var orientation in new[] { Orientation.Horizontal, Orientation.Vertical })
                {
                    data.Add(look, orientation, LabelControlHideAreasType.None);
                    data.Add(look, orientation, LabelControlHideAreasType.Validation);
                }
            }

            return data;
        }
    }

    [StaTheory]
    [MemberData(nameof(Layouts))]
    public void The_asterisk_and_the_information_icon_sit_on_their_line(
        Atc.Wpf.Theming.AtcLook look,
        Orientation orientation,
        LabelControlHideAreasType hideAreas)
    {
        var fields = new FrameworkElement[]
        {
            new LabelTextBox { LabelText = "Name", IsMandatory = true, InformationText = "Info", Orientation = orientation, HideAreas = hideAreas },
            new LabelComboBox { LabelText = "Name", IsMandatory = true, InformationText = "Info", Orientation = orientation, HideAreas = hideAreas },
            new LabelIntegerBox { LabelText = "Name", IsMandatory = true, InformationText = "Info", Orientation = orientation, HideAreas = hideAreas },
            new LabelDatePicker { LabelText = "Name", IsMandatory = true, InformationText = "Info", Orientation = orientation, HideAreas = hideAreas },
        };

        var panel = new StackPanel { Width = 500 };

        foreach (var field in fields)
        {
            panel.Children.Add(field);
        }

        using var host = OffScreenHost.Show(panel, new OffScreenHostOptions { Look = look, Width = 560, Height = 500 });
        host.Settle();

        var lines = new List<string>();

        foreach (var field in fields)
        {
            var content = Descendant<LabelContent>(field)
                          ?? throw new InvalidOperationException($"{field.GetType().Name} has no LabelContent.");
            var parts = ((Panel)VisualTreeHelper.GetChild(content, 0)).Children;
            var asterisk = parts.OfType<System.Windows.Shapes.Ellipse>().Single();
            var icon = parts.OfType<Atc.Wpf.Controls.Media.SvgImage>().Single();
            var input = (FrameworkElement)content.Template.FindName(
                orientation == Orientation.Horizontal ? "InputFieldHorizontal" : "InputFieldVertical",
                content);
            var label = ((Panel)input.Parent).Children.OfType<TextBlock>().First();

            var labelLine = Center(label, content);
            var inputLine = Center(input, content);
            var iconLine = orientation == Orientation.Horizontal ? labelLine : inputLine;

            Assert.True(asterisk.IsVisible, $"{field.GetType().Name}: the asterisk is not shown.");
            Assert.True(icon.IsVisible, $"{field.GetType().Name}: the information icon is not shown.");

            if (System.Math.Abs(Center(asterisk, content) - labelLine) > Tolerance)
            {
                lines.Add($"{field.GetType().Name}: the asterisk's centre is at {Center(asterisk, content):0.#} px, the label line's at {labelLine:0.#} px");
            }

            if (System.Math.Abs(Center(icon, content) - iconLine) > Tolerance)
            {
                lines.Add($"{field.GetType().Name}: the information icon's centre is at {Center(icon, content):0.#} px, its line's at {iconLine:0.#} px");
            }
        }

        Assert.True(lines.Count == 0, $"{look}, {orientation}, hidden {hideAreas}:{Environment.NewLine}{string.Join(Environment.NewLine, lines)}");
    }

    private static double Center(
        FrameworkElement element,
        Visual ancestor)
        => element.TransformToAncestor(ancestor).Transform(new Point(0, element.ActualHeight / 2)).Y;

    private static T? Descendant<T>(DependencyObject root)
        where T : DependencyObject
        => Descendants<T>(root).FirstOrDefault();

    private static IEnumerable<T> Descendants<T>(DependencyObject root)
        where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T match)
            {
                yield return match;
            }

            foreach (var nested in Descendants<T>(child))
            {
                yield return nested;
            }
        }
    }
}