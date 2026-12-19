namespace Atc.Wpf.Theming.Tests.Controls;

/// <summary>
/// <see cref="DialogHeader"/>: the icon, title and subtitle are shown only when set, and content replaces the
/// title and the subtitle, in the template of each look.
/// </summary>
public sealed class DialogHeaderTests
{
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Header_WithOnlyATitle_HidesTheIconAndTheSubtitle(AtcLook look)
    {
        // Act
        var header = CreateHeader(new DialogHeader { Title = "Log Viewer" }, look);

        // Assert
        Part<TextBlock>(header, "PART_Title").Text.Should().Be("Log Viewer");
        Part<Image>(header, "PART_Icon").Visibility.Should().Be(Visibility.Collapsed);
        Part<TextBlock>(header, "PART_Subtitle").Visibility.Should().Be(Visibility.Collapsed);
        Part<ContentPresenter>(header, "PART_Content").Visibility.Should().Be(Visibility.Collapsed);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Header_WithIconAndSubtitle_ShowsThem(AtcLook look)
    {
        // Arrange
        var icon = new DrawingImage(new GeometryDrawing(Brushes.Red, pen: null, new RectangleGeometry(new Rect(0, 0, 8, 8))));

        // Act
        var header = CreateHeader(new DialogHeader { Title = "Log Viewer", Subtitle = "Check for updates", Icon = icon }, look);

        // Assert
        Part<Image>(header, "PART_Icon").Visibility.Should().Be(Visibility.Visible);
        Part<Image>(header, "PART_Icon").Width.Should().Be(32);
        Part<TextBlock>(header, "PART_Subtitle").Visibility.Should().Be(Visibility.Visible);
        Part<TextBlock>(header, "PART_Subtitle").Text.Should().Be("Check for updates");
        Part<TextBlock>(header, "PART_Title").FontSize.Should().Be(20);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Header_WithAnIconGeometry_DrawsIt(AtcLook look)
    {
        // Act
        var header = CreateHeader(new DialogHeader { Title = "Edit", IconGeometry = Geometry.Parse("M4,20 V16 L16,4") }, look);

        // Assert
        Part<Viewbox>(header, "PART_IconGeometry").Visibility.Should().Be(Visibility.Visible);
        Part<Image>(header, "PART_Icon").Visibility.Should().Be(Visibility.Collapsed);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Header_WithAnIconAndAGeometry_ShowsTheIcon(AtcLook look)
    {
        // Arrange
        var icon = new DrawingImage(new GeometryDrawing(Brushes.Red, pen: null, new RectangleGeometry(new Rect(0, 0, 8, 8))));

        // Act
        var header = CreateHeader(new DialogHeader { Title = "Edit", Icon = icon, IconGeometry = Geometry.Parse("M4,20 V16 L16,4") }, look);

        // Assert
        Part<Image>(header, "PART_Icon").Visibility.Should().Be(Visibility.Visible);
        Part<Viewbox>(header, "PART_IconGeometry").Visibility.Should().Be(Visibility.Collapsed);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Header_WithContent_ShowsTheContentInsteadOfTheTitles(
        AtcLook look)
    {
        // Act
        var header = CreateHeader(new DialogHeader { Title = "ignored", Content = new TextBlock { Text = "Own header" } }, look);

        // Assert
        Part<StackPanel>(header, "PART_Titles").Visibility.Should().Be(Visibility.Collapsed);
        Part<ContentPresenter>(header, "PART_Content").Visibility.Should().Be(Visibility.Visible);
    }

    private static DialogHeader CreateHeader(
        DialogHeader header,
        AtcLook look)
    {
        if (look == AtcLook.Classic)
        {
            header.Style = (Style)((ResourceDictionary)Application.LoadComponent(
                new Uri("/Atc.Wpf.Theming;component/Themes/Dialogs/DialogHeader.xaml", UriKind.Relative)))["AtcApps.Styles.DialogHeader"];
        }
        else
        {
            // The whole Fluent dictionary, for the sizes, fonts and brushes its style takes as dynamic resources.
            _ = typeof(Atc.Wpf.MarkupExtensions.StaticResourceExtension).Assembly;
            header.Resources = new ResourceDictionary { Source = AtcLooks.GetThemingDictionary(AtcLook.Fluent) };
            header.Style = Assert.IsType<Style>(header.Resources["AtcApps.Styles.DialogHeader"]);
        }

        header.ApplyTemplate();
        header.Measure(new Size(400, 100));
        header.Arrange(new Rect(0, 0, 400, 100));
        return header;
    }

    private static T Part<T>(
        DialogHeader header,
        string name)
        where T : FrameworkElement
        => (T)header.Template.FindName(name, header);
}