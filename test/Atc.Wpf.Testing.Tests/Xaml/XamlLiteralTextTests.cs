namespace Atc.Wpf.Testing.Tests.Xaml;

public sealed class XamlLiteralTextTests
{
    [Fact]
    public void A_literal_text_is_found_with_its_line()
    {
        using var folder = new XamlTestFolder();
        folder.View("Views/UsersView.xaml", """
            <StackPanel>
                <Button Content="Remove user" />
            </StackPanel>
            """);

        var findings = XamlRules.FindLiteralTexts(folder.Folders);

        var finding = Assert.Single(findings);
        Assert.EndsWith("/Views/UsersView.xaml", finding.File, StringComparison.Ordinal);
        Assert.Equal(9, finding.Line);
        Assert.Contains("Content=\"Remove user\" is not translated", finding.Message, StringComparison.Ordinal);
        Assert.Contains("|Remove user|why' to the allow list", finding.Message, StringComparison.Ordinal);
        Assert.Equal($"{finding.File}:9: {finding.Message}", finding.ToString());
    }

    [Fact]
    public void Translated_texts_and_bindings_are_not_literals()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <StackPanel>
                <TextBlock Text="{atcTranslation:Resx ResxName=Atc.Wpf.Resources.Word, Key=Add}" />
                <TextBlock Text="{Binding Title}" ToolTip="{Binding Description}" />
                <TextBlock Text="  {Binding Name}" />
                <Button Content="{x:Static SystemParameters.CaptionHeight}" />
            </StackPanel>
            """);

        Assert.Empty(XamlRules.FindLiteralTexts(folder.Folders));
    }

    [Fact]
    public void A_value_escaped_with_braces_is_a_literal()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """<TextBlock Text="{}{0} cameras" />""");

        var finding = Assert.Single(XamlRules.FindLiteralTexts(folder.Folders));
        Assert.Contains("Text=\"{0} cameras\"", finding.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Element_text_and_property_elements_are_found()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <StackPanel>
                <TextBlock>Some   words
                    here</TextBlock>
                <Button>Save changes</Button>
                <TextBlock><Run>Hello</Run> <Bold>World</Bold></TextBlock>
                <Label>
                    <Label.Content>Name of the camera</Label.Content>
                </Label>
                <Border>Not text</Border>
            </StackPanel>
            """);

        var texts = XamlRules.FindLiteralTexts(folder.Folders).Select(x => x.Message).ToList();

        Assert.Equal(5, texts.Count);
        Assert.StartsWith("<TextBlock>\"Some words here\"", texts[0], StringComparison.Ordinal);
        Assert.StartsWith("<Button>\"Save changes\"", texts[1], StringComparison.Ordinal);
        Assert.StartsWith("<Run>\"Hello\"", texts[2], StringComparison.Ordinal);
        Assert.StartsWith("<Bold>\"World\"", texts[3], StringComparison.Ordinal);
        Assert.StartsWith("<Label.Content>\"Name of the camera\"", texts[4], StringComparison.Ordinal);
    }

    [Fact]
    public void Attached_properties_and_setters_are_found()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <StackPanel>
                <StackPanel.Resources>
                    <Style TargetType="Button">
                        <Setter Property="ToolTip" Value="Close the window" />
                        <Setter Property="atc:TextBoxHelper.Watermark" Value="Type to filter" />
                        <Setter Property="Background" Value="Red" />
                    </Style>
                </StackPanel.Resources>
                <Button AutomationProperties.Name="Close window" />
                <TextBox atc:TextBoxHelper.Watermark="Filter cameras" />
                <TextBox Name="FilterBox" AutomationProperties.AutomationId="FilterBox" />
            </StackPanel>
            """);

        var texts = XamlRules.FindLiteralTexts(folder.Folders).Select(x => x.Message).ToList();

        Assert.Equal(4, texts.Count);
        Assert.StartsWith("Setter ToolTip=\"Close the window\"", texts[0], StringComparison.Ordinal);
        Assert.StartsWith("Setter TextBoxHelper.Watermark=\"Type to filter\"", texts[1], StringComparison.Ordinal);
        Assert.StartsWith("AutomationProperties.Name=\"Close window\"", texts[2], StringComparison.Ordinal);
        Assert.StartsWith("TextBoxHelper.Watermark=\"Filter cameras\"", texts[3], StringComparison.Ordinal);
    }

    [Fact]
    public void Atcs_own_text_properties_are_found()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <StackPanel>
                <atc:EmptyStateMessage CommandText="Add a camera" />
                <Button atc:KeyboardShortcuts.Description="Open the help" atc:KeyboardShortcuts.Group="Help" />
                <atc:IconButton Badge="NEW" ConfirmLabel="Delete it" />
                <atc:Card Footer="Last seen today" />
                <atc:LabelToggleSwitch OnText="Running" OffText="Stopped" />
                <atc:BusyOverlay BusyContent="Loading cameras" />
                <atc:MultiSelectComboBox CountFormat="{}{0} cameras" />
                <TextBox atc:TextBoxHelper.Group="Not a text" />
                <atc:KeyboardShortcutEntry Key="Enter" KeysText="Ctrl+Wheel" Description="Zoom in" Group="Timeline" />
                <atc:Chip Group="Not a text" />
            </StackPanel>
            """);

        var texts = XamlRules.FindLiteralTexts(folder.Folders).Select(x => x.Message[..x.Message.IndexOf(" is not", StringComparison.Ordinal)]).ToList();

        Assert.Equal(
            [
                "CommandText=\"Add a camera\"",
                "KeyboardShortcuts.Description=\"Open the help\"",
                "KeyboardShortcuts.Group=\"Help\"",
                "Badge=\"NEW\"",
                "ConfirmLabel=\"Delete it\"",
                "Footer=\"Last seen today\"",
                "OnText=\"Running\"",
                "OffText=\"Stopped\"",
                "BusyContent=\"Loading cameras\"",
                "CountFormat=\"{0} cameras\"",
                "KeysText=\"Ctrl+Wheel\"",
                "Description=\"Zoom in\"",
                "Group=\"Timeline\"",
            ],
            texts);
    }

    [Fact]
    public void Texts_without_a_word_are_not_counted()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <StackPanel>
                <Button Content="X" />
                <Button Content="+" />
                <TextBlock Text="12.5" />
                <TextBlock Text="…" />
                <TextBlock Text="&#x27F3;" />
                <TextBlock Text="H" />
                <Button Content="M0,0 L10,10 Z" />
            </StackPanel>
            """);

        Assert.Empty(XamlRules.FindLiteralTexts(folder.Folders));
    }

    [Fact]
    public void What_only_a_designer_reads_is_left_out()
    {
        using var folder = new XamlTestFolder();
        folder.Write("View.xaml", $"""
            <UserControl xmlns="{XamlTestFolder.Presentation}"
                         xmlns:x="{XamlTestFolder.XamlNamespace}"
                         xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
                         xmlns:design="http://example.com/design"
                         mc:Ignorable="design">
                <StackPanel>
                    <TextBlock design:Text="Sample text" />
                    <design:Hint Text="Only for the designer" />
                    <x:Code><![CDATA[ var text = "Code text"; ]]></x:Code>
                </StackPanel>
            </UserControl>
            """);

        Assert.Empty(XamlRules.FindLiteralTexts(folder.Folders));
    }

    [Fact]
    public void The_allow_list_allows_a_text_in_its_file_only()
    {
        using var folder = new XamlTestFolder();
        folder.View("Views/MainView.xaml", """<TextBlock Text="AtcSoft Camera Wall" />""");
        folder.View("Views/OtherView.xaml", """<TextBlock Text="AtcSoft Camera Wall" />""");
        var allowList = XamlAllowList.Parse(
        [
            "# path|text|why",
            string.Empty,
            "Views/MainView.xaml|AtcSoft Camera Wall|the product name",
        ]);

        var finding = Assert.Single(XamlRules.FindLiteralTexts(folder.Folders, allowList));

        Assert.EndsWith("/Views/OtherView.xaml", finding.File, StringComparison.Ordinal);
        Assert.Equal(1, allowList.Count);
    }

    [Fact]
    public void An_entry_for_any_file_allows_the_text_everywhere()
    {
        using var folder = new XamlTestFolder();
        folder.View("A.xaml", """<TextBlock Text="HTTPS" />""");
        folder.View("B.xaml", """<TextBlock Text="HTTPS" />""");

        var allowList = XamlAllowList.Parse(["*|HTTPS|a protocol, the same in every language"]);

        Assert.Empty(XamlRules.FindLiteralTexts(folder.Folders, allowList));
    }

    [Fact]
    public void A_path_matches_only_at_a_folder_boundary()
    {
        using var folder = new XamlTestFolder();
        folder.View("BigView.xaml", """<TextBlock Text="Cameras" />""");

        var allowList = XamlAllowList.Parse(["View.xaml|Cameras|why"]);

        Assert.Single(XamlRules.FindLiteralTexts(folder.Folders, allowList));
    }

    [Fact]
    public void An_allow_list_line_without_a_reason_is_a_finding()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """<TextBlock Text="USB" />""");

        var allowList = XamlAllowList.Parse(["View.xaml|USB", "View.xaml|USB|  "], "literal-text-allowed.txt");
        var findings = XamlRules.FindLiteralTexts(folder.Folders, allowList);

        Assert.Equal(3, findings.Count);
        Assert.Equal(("literal-text-allowed.txt", 1), (findings[0].File, findings[0].Line));
        Assert.Contains("has no reason; write path|text|why", findings[0].Message, StringComparison.Ordinal);
        Assert.Equal(2, findings[1].Line);
        Assert.Contains("Text=\"USB\"", findings[2].Message, StringComparison.Ordinal);
    }

    [Fact]
    public void An_entry_whose_text_is_gone_is_a_finding()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """<TextBlock Text="USB" />""");

        var allowList = XamlAllowList.Parse(
        [
            "View.xaml|USB|a badge, the same in every language",
            "View.xaml|PoE|a badge, the same in every language",
            "Elsewhere/Other.xaml|RTSP|a protocol",
        ]);
        var finding = Assert.Single(XamlRules.FindLiteralTexts(folder.Folders, allowList));

        Assert.Equal(2, finding.Line);
        Assert.Contains("'View.xaml|PoE' is allowed, but the text is no longer in the file", finding.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void An_allow_list_is_read_from_a_file()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """<TextBlock Text="ONVIF" />""");
        var file = folder.Write("allowed.txt", "View.xaml|ONVIF|a protocol name\r\n");

        var allowList = XamlAllowList.Load(file);

        Assert.Empty(XamlRules.FindLiteralTexts(folder.Folders, allowList));
        Assert.Throws<FileNotFoundException>(() => XamlAllowList.Load(System.IO.Path.Combine(folder.Path, "missing.txt")));
    }

    [Fact]
    public void Options_add_properties_and_allowed_texts()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <StackPanel>
                <Button Tag="Shown as a badge" />
                <TextBlock Text="kWh" />
            </StackPanel>
            """);
        var options = new XamlLiteralTextOptions
        {
            IsAllowedText = text => text is "kWh",
        };
        options.Attributes.Add("Tag");

        var finding = Assert.Single(XamlRules.FindLiteralTexts(folder.Folders, options: options));

        Assert.StartsWith("Tag=\"Shown as a badge\"", finding.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Unit_symbols_with_or_without_a_number_are_no_texts_to_translate()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <StackPanel>
                <TextBlock Text="mm" />
                <TextBlock Text="0.5 mm" />
                <TextBlock Text="(ms)" />
                <TextBlock Text="km/h" />
                <TextBlock>kHz</TextBlock>
                <TextBlock Text="12 kWh / m²" />
                <TextBlock Text="Width in mm" />
            </StackPanel>
            """);

        var finding = Assert.Single(XamlRules.FindLiteralTexts(folder.Folders));

        Assert.StartsWith("Text=\"Width in mm\"", finding.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void The_unit_symbols_can_be_added_to_or_counted_after_all()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <StackPanel>
                <TextBlock Text="mm" />
                <TextBlock Text="12 Spur" />
            </StackPanel>
            """);
        var counted = new XamlLiteralTextOptions();
        counted.UnitSymbols.Clear();
        var added = new XamlLiteralTextOptions();
        added.UnitSymbols.Add("Spur");

        Assert.Equal(2, XamlRules.FindLiteralTexts(folder.Folders, options: counted).Count);
        Assert.Empty(XamlRules.FindLiteralTexts(folder.Folders, options: added));
    }

    [Fact]
    public void A_file_that_is_not_xml_is_a_finding()
    {
        using var folder = new XamlTestFolder();
        folder.Write("Broken.xaml", "<UserControl><TextBlock></UserControl>");

        var finding = Assert.Single(XamlRules.FindLiteralTexts(folder.Folders));

        Assert.Contains("is not well-formed XML", finding.Message, StringComparison.Ordinal);
        Assert.Equal(1, finding.Line);
    }

    [Fact]
    public void Build_output_and_dot_folders_are_left_out()
    {
        using var folder = new XamlTestFolder();
        folder.View("bin/Release/View.xaml", """<TextBlock Text="Copied view" />""");
        folder.View("obj/View.xaml", """<TextBlock Text="Generated view" />""");
        folder.View(".vs/View.xaml", """<TextBlock Text="Hidden view" />""");
        folder.View("Views/View.xaml", """<TextBlock Text="Real view" />""");

        var finding = Assert.Single(XamlRules.FindLiteralTexts(folder.Folders));

        Assert.Contains("Real view", finding.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_folder_that_does_not_exist_throws()
    {
        var missing = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "atc-xaml-rules", "missing-" + Guid.NewGuid().ToString("N"));

        Assert.Throws<DirectoryNotFoundException>(() => XamlRules.FindLiteralTexts([missing]));
    }

    [Fact]
    public void A_single_file_can_be_checked()
    {
        using var folder = new XamlTestFolder();
        var file = folder.View("View.xaml", """<TextBlock Text="Only this file" />""");
        folder.View("Other.xaml", """<TextBlock Text="Not this one" />""");

        Assert.Single(XamlRules.FindLiteralTexts([file]));
    }
}