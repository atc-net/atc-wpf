namespace Atc.Wpf.Controls.Tests.DataDisplay;

[Collection(nameof(PackResourceTestGroup))]
public sealed class SegmentedTemplateTests : IDisposable
{
    public SegmentedTemplateTests()
    {
        // pack://application URIs need the Application type initialized.
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Vertical_stacks_the_segments_in_rows_with_separators_between(
        AtcLook look)
    {
        var sut = Realize(Create(), x => x.Orientation = Orientation.Vertical, look);
        var host = (Grid)sut.Template.FindName("PART_ItemsHost", sut);

        Assert.Equal(5, host.RowDefinitions.Count);
        Assert.Empty(host.ColumnDefinitions);
        Assert.Equal(0, Grid.GetRow(sut.Items[0]));
        Assert.Equal(4, Grid.GetRow(sut.Items[2]));
        Assert.Equal(0, Grid.GetColumn(sut.Items[2]));
        Assert.True(sut.Items[2].TranslatePoint(default, sut).Y > sut.Items[0].TranslatePoint(default, sut).Y);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Separate_pills_drop_the_outer_shape_and_give_each_segment_a_border(
        AtcLook look)
    {
        var sut = Realize(Create(), x => x.IsJoined = false, look);
        var outer = (Border)sut.Template.FindName("PART_Border", sut);
        var host = (Grid)sut.Template.FindName("PART_ItemsHost", sut);

        Assert.Equal(new Thickness(0), outer.BorderThickness);
        Assert.Equal(new Thickness(1), sut.Items[0].BorderThickness);
        Assert.Equal(3, host.Children.Count);
        Assert.Equal(4d, host.ColumnDefinitions[1].Width.Value);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Icon_only_hides_the_text_when_there_is_an_icon(AtcLook look)
    {
        var sut = Create();
        sut.Items[0].Icon = "A";
        sut = Realize(sut, x => x.IconOnly = true, look);

        Assert.Equal(Visibility.Collapsed, Content(sut.Items[0]).Visibility);
        Assert.Equal(Visibility.Visible, Content(sut.Items[1]).Visibility);
    }

    /// <summary>
    /// The Classic sizes are the chip's; the Fluent sizes are Fluent's caption, body and 16 px text, with a segment as
    /// tall as a Fluent control inside the track.
    /// </summary>
    [StaTheory]
    [InlineData(AtcLook.Classic, 11d, "8,4,8,4", 13d, "12,6,12,6", 15d, "16,8,16,8")]
    [InlineData(AtcLook.Fluent, 12d, "8,1,8,2", 14d, "12,3,12,4", 16d, "16,6,16,7")]
    public void Size_changes_font_size_and_padding_like_chip(
        AtcLook look,
        double smallFontSize,
        string smallPadding,
        double mediumFontSize,
        string mediumPadding,
        double largeFontSize,
        string largePadding)
    {
        var small = Realize(Create(), x => x.Size = SegmentedSize.Small, look);
        var large = Realize(Create(), x => x.Size = SegmentedSize.Large, look);
        var medium = Realize(Create(), _ => { }, look);

        Assert.Equal(smallFontSize, small.Items[0].FontSize);
        Assert.Equal(ParseThickness(smallPadding), small.Items[0].Padding);
        Assert.Equal(mediumFontSize, medium.Items[0].FontSize);
        Assert.Equal(ParseThickness(mediumPadding), medium.Items[0].Padding);
        Assert.Equal(largeFontSize, large.Items[0].FontSize);
        Assert.Equal(ParseThickness(largePadding), large.Items[0].Padding);
    }

    private static Segmented Create()
    {
        var sut = new Segmented { SelectionMode = SegmentedSelectionMode.Multiple };
        sut.Items.Add(new SegmentedItem { Key = "a", Content = "Alpha" });
        sut.Items.Add(new SegmentedItem { Key = "b", Content = "Beta" });
        sut.Items.Add(new SegmentedItem { Key = "c", Content = "Gamma" });
        return sut;
    }

    private static Segmented Realize(
        Segmented sut,
        Action<Segmented> configure,
        AtcLook look)
    {
        if (look == AtcLook.Fluent)
        {
            // The Fluent font sizes and paddings, as an app in the Fluent look has them.
            foreach (var path in new[] { "Styles/Fluent/Fonts.xaml", "Styles/Fluent/Sizes.xaml" })
            {
                sut.Resources.MergedDictionaries.Add(new ResourceDictionary
                {
                    Source = new Uri($"pack://application:,,,/Atc.Wpf.Theming;component/{path}", UriKind.Absolute),
                });
            }
        }

        var dictionary = new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/Atc.Wpf.Controls;component/" + ThemedHost.InLook("DataDisplay/Segmented.xaml", look), UriKind.Absolute),
        };
        sut.Style = (Style)dictionary["AtcApps.Styles.Segmented"];
        var itemStyle = (Style)dictionary["AtcApps.Styles.SegmentedItem"];

        foreach (var item in sut.Items)
        {
            item.Style = itemStyle;
        }

        configure(sut);
        sut.ApplyTemplate();
        sut.Measure(new Size(400, 400));
        sut.Arrange(new Rect(0, 0, 400, 400));
        sut.UpdateLayout();
        return sut;
    }

    private static Thickness ParseThickness(string text)
        => (Thickness)new ThicknessConverter().ConvertFromInvariantString(text)!;

    private static ContentPresenter Content(SegmentedItem item)
        => (ContentPresenter)item.Template.FindName("PART_Content", item);
}