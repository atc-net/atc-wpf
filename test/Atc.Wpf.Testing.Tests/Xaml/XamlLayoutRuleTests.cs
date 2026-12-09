namespace Atc.Wpf.Testing.Tests.Xaml;

public sealed class XamlLayoutRuleTests
{
    [Fact]
    public void A_group_box_inside_a_group_box_is_found_once()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <StackPanel>
                <GroupBox Header="Camera">
                    <StackPanel>
                        <GroupBox Header="{atcTranslation:Resx ResxName=Atc.Wpf.Resources.Word, Key=Network}" />
                        <atc:GroupBoxExpander Header="Stream" />
                    </StackPanel>
                </GroupBox>
                <GroupBox Header="Side by side" />
            </StackPanel>
            """);

        var findings = XamlRules.FindNestedGroupBoxes(folder.Folders);

        Assert.Equal(2, findings.Count);
        Assert.Equal(11, findings[0].Line);
        Assert.Equal("GroupBox \"Network\" is inside GroupBox \"Camera\"; a group box holds no group box: put the groups in tabs", findings[0].Message);
        Assert.StartsWith("GroupBoxExpander \"Stream\" is inside GroupBox \"Camera\"", findings[1].Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_group_box_inside_a_view_shown_in_a_group_box_is_found()
    {
        using var folder = new XamlTestFolder();
        folder.View("Views/StreamPart.xaml", """<GroupBox Header="Stream" />""", "MyApp.Views.StreamPart");
        folder.View("Views/AudioPart.xaml", """<GroupBox Header="Audio" />""", "MyApp.Parts.AudioPart");
        folder.View(
            "Views/CameraView.xaml",
            """
            <GroupBox Header="Camera" xmlns:views="clr-namespace:MyApp.Views" xmlns:parts="clr-namespace:MyApp.Parts;assembly=MyApp">
                <StackPanel>
                    <views:StreamPart />
                    <parts:AudioPart />
                </StackPanel>
            </GroupBox>
            """);

        var findings = XamlRules.FindNestedGroupBoxes(folder.Folders);

        Assert.Equal(2, findings.Count);
        Assert.EndsWith("/Views/StreamPart.xaml", findings[0].File, StringComparison.Ordinal);
        Assert.Contains("/Views/CameraView.xaml:10)", findings[0].Message, StringComparison.Ordinal);
        Assert.EndsWith("/Views/AudioPart.xaml", findings[1].File, StringComparison.Ordinal);
        Assert.Contains("GroupBox \"Audio\" is inside GroupBox \"Camera\" > AudioPart (", findings[1].Message, StringComparison.Ordinal);
        Assert.Contains("/Views/CameraView.xaml:11)", findings[1].Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_view_is_followed_by_its_short_name_when_it_is_unique()
    {
        using var folder = new XamlTestFolder();
        folder.View("StreamPart.xaml", """<GroupBox Header="Stream" />""", "MyApp.Views.StreamPart");
        folder.View("CameraView.xaml", """<GroupBox Header="Camera"><local:StreamPart xmlns:local="https://example.com/myapp" /></GroupBox>""");

        Assert.Single(XamlRules.FindNestedGroupBoxes(folder.Folders));
    }

    [Fact]
    public void Views_that_show_each_other_stop()
    {
        using var folder = new XamlTestFolder();
        folder.View("APart.xaml", """<GroupBox Header="A" xmlns:v="clr-namespace:Views"><v:BPart /></GroupBox>""", "Views.APart");
        folder.View("BPart.xaml", """<GroupBox Header="B" xmlns:v="clr-namespace:Views"><v:APart /></GroupBox>""", "Views.BPart");

        var findings = XamlRules.FindNestedGroupBoxes(folder.Folders);

        Assert.Equal(2, findings.Count);
        Assert.EndsWith("/BPart.xaml", findings[0].File, StringComparison.Ordinal);
        Assert.StartsWith("GroupBox \"B\" is inside GroupBox \"A\" > BPart", findings[0].Message, StringComparison.Ordinal);
        Assert.EndsWith("/APart.xaml", findings[1].File, StringComparison.Ordinal);
        Assert.StartsWith("GroupBox \"A\" is inside GroupBox \"B\" > APart", findings[1].Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Own_group_types_can_be_given()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """<Expander Header="Outer"><Expander Header="Inner" /></Expander>""");

        Assert.Empty(XamlRules.FindNestedGroupBoxes(folder.Folders));
        Assert.Single(XamlRules.FindNestedGroupBoxes(folder.Folders, ["Expander"]));
    }

    [Fact]
    public void A_dialog_larger_than_the_limit_is_found()
    {
        using var folder = new XamlTestFolder();
        folder.Write("Dialogs/SettingsDialog.xaml", Window("Width=\"1600\" Height=\"700\" MinHeight=\"1100\""));

        var findings = XamlRules.FindOversizedDialogs(folder.Folders, 1500, 1000);

        Assert.Equal(2, findings.Count);
        Assert.Equal("Width=1600 is more than the main window's 1500", findings[0].Message);
        Assert.Equal("MinHeight=1100 is more than the main window's 1000", findings[1].Message);
        Assert.Equal(1, findings[0].Line);
    }

    [Fact]
    public void A_dialog_that_sizes_to_its_content_needs_a_maximum()
    {
        using var folder = new XamlTestFolder();
        folder.Write("Unlimited.xaml", Window("SizeToContent=\"WidthAndHeight\""));
        folder.Write("Limited.xaml", Window("SizeToContent=\"Height\" MaxHeight=\"900\" Width=\"500\""));
        folder.Write("ScreenLimited.xaml", Window("SizeToContent=\"WidthAndHeight\" MaxWidth=\"{x:Static SystemParameters.MaximizedPrimaryScreenWidth}\" MaxHeight=\"{x:Static SystemParameters.MaximizedPrimaryScreenHeight}\""));

        var findings = XamlRules.FindOversizedDialogs(folder.Folders, 1500, 1000);

        Assert.Equal(2, findings.Count);
        Assert.All(findings, finding => Assert.EndsWith("/Unlimited.xaml", finding.File, StringComparison.Ordinal));
        Assert.Equal("sizes its width to its content without a MaxWidth; set one of at most 1500", findings[0].Message);
        Assert.Equal("sizes its height to its content without a MaxHeight; set one of at most 1000", findings[1].Message);
    }

    [Fact]
    public void The_main_window_maximized_and_full_screen_windows_and_views_are_left_out()
    {
        using var folder = new XamlTestFolder();
        folder.Write("MainWindow.xaml", Window("Width=\"1600\" Height=\"1000\""));
        folder.Write("Wall.xaml", Window("Width=\"3840\" WindowState=\"Maximized\""));
        folder.Write("Player.xaml", """<atc:NiceWindow xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas" Width="3840" IsFullScreen="True" />""");
        folder.View("BigView.xaml", "<Grid Width=\"4000\" />");

        Assert.Empty(XamlRules.FindOversizedDialogs(folder.Folders, 1500, 1000));
    }

    [Fact]
    public void A_window_that_only_may_go_full_screen_is_checked_at_its_own_size()
    {
        using var folder = new XamlTestFolder();
        folder.Write("Player.xaml", """<atc:NiceWindow xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas" Width="3840" IsFullScreen="{Binding IsFullScreen}" />""");

        Assert.Single(XamlRules.FindOversizedDialogs(folder.Folders, 1500, 1000));
    }

    [Fact]
    public void Atc_dialog_boxes_count_as_windows()
    {
        using var folder = new XamlTestFolder();
        folder.Write("AboutDialogBox.xaml", """<atc:NiceDialogBox xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas" Width="2000" />""");

        Assert.Single(XamlRules.FindOversizedDialogs(folder.Folders, 1500, 1000));
    }

    [Fact]
    public void The_size_of_a_window_is_read()
    {
        using var folder = new XamlTestFolder();
        var main = folder.Write("MainWindow.xaml", Window("Width=\"1600\" Height=\"1000.5\""));
        var noHeight = folder.Write("Other.xaml", Window("Width=\"800\""));

        Assert.Equal(new Size(1600, 1000.5), XamlRules.ReadWindowSize(main));
        Assert.Null(XamlRules.ReadWindowSize(noHeight));
    }

    private static string Window(string attributes)
        => $"""<Window xmlns="{XamlTestFolder.Presentation}" {attributes}><Grid /></Window>""";
}