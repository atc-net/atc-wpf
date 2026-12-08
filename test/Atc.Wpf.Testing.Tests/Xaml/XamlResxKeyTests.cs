namespace Atc.Wpf.Testing.Tests.Xaml;

public sealed class XamlResxKeyTests
{
    private static readonly IReadOnlyList<ResourceManager> AtcWpfResources
        = ResxResourceManagers.From(typeof(Atc.Wpf.Translation.ResxExtension).Assembly);

    [Fact]
    public void Resource_managers_are_made_for_every_resx_of_an_assembly()
    {
        var names = AtcWpfResources.Select(x => x.BaseName).ToList();

        Assert.Contains("Atc.Wpf.Resources.Word", names, StringComparer.Ordinal);
        Assert.Contains("Atc.Wpf.Resources.Miscellaneous", names, StringComparer.Ordinal);
        Assert.DoesNotContain(names, name => name.EndsWith(".g", StringComparison.Ordinal));
    }

    [Fact]
    public void An_existing_key_is_no_finding()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <StackPanel>
                <TextBlock Text="{atcTranslation:Resx ResxName=Atc.Wpf.Resources.Word, Key=Add}" />
                <TextBlock Text="{atcTranslation:Resx Key=About, ResxName=Atc.Wpf.Resources.Word}" />
                <TextBlock Text="{atcTranslation:Resx Atc.Wpf.Resources.Word, All}" />
                <TextBlock Text="{Binding Name, FallbackValue={atcTranslation:Resx ResxName=Atc.Wpf.Resources.Word, Key=Add}}" />
            </StackPanel>
            """);

        Assert.Empty(XamlRules.FindMissingResxKeys(folder.Folders, AtcWpfResources));
    }

    [Fact]
    public void A_missing_key_is_found_with_its_line()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <StackPanel>
                <TextBlock Text="{atcTranslation:Resx ResxName=Atc.Wpf.Resources.Word, Key=Addd}" />
            </StackPanel>
            """);

        var finding = Assert.Single(XamlRules.FindMissingResxKeys(folder.Folders, AtcWpfResources));

        Assert.Equal(9, finding.Line);
        Assert.StartsWith("Key=Addd is not in Atc.Wpf.Resources.Word", finding.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_resx_that_was_not_given_is_found()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """<TextBlock Text="{atcTranslation:Resx ResxName=MyApp.Resources.Translations, Key=Cameras}" />""");

        var finding = Assert.Single(XamlRules.FindMissingResxKeys(folder.Folders, AtcWpfResources));

        Assert.StartsWith("ResxName=MyApp.Resources.Translations is none of the resources given", finding.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_reference_without_a_name_or_key_is_found()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <StackPanel>
                <TextBlock Text="{atcTranslation:Resx Key=Add}" />
                <TextBlock Text="{atcTranslation:Resx ResxName=Atc.Wpf.Resources.Word}" />
            </StackPanel>
            """);

        var findings = XamlRules.FindMissingResxKeys(folder.Folders, AtcWpfResources);

        Assert.Equal(2, findings.Count);
        Assert.EndsWith("has no ResxName", findings[0].Message, StringComparison.Ordinal);
        Assert.EndsWith("has no Key", findings[1].Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Any_prefix_mapped_to_the_translations_counts_and_others_do_not()
    {
        using var folder = new XamlTestFolder();
        folder.Write("View.xaml", $$"""
            <UserControl xmlns="{{XamlTestFolder.Presentation}}"
                         xmlns:t="{{XamlTestFolder.Translations}}"
                         xmlns:clr="clr-namespace:Atc.Wpf.Translation;assembly=Atc.Wpf"
                         xmlns:other="clr-namespace:MyApp.Markup">
                <StackPanel>
                    <TextBlock Text="{t:Resx ResxName=Atc.Wpf.Resources.Word, Key=Missing1}" />
                    <TextBlock Text="{clr:ResxExtension ResxName=Atc.Wpf.Resources.Word, Key=Missing2}" />
                    <TextBlock Text="{other:Resx ResxName=Atc.Wpf.Resources.Word, Key=NotOurs}" />
                </StackPanel>
            </UserControl>
            """);

        var findings = XamlRules.FindMissingResxKeys(folder.Folders, AtcWpfResources);

        Assert.Equal(2, findings.Count);
        Assert.StartsWith("Key=Missing1", findings[0].Message, StringComparison.Ordinal);
        Assert.StartsWith("Key=Missing2", findings[1].Message, StringComparison.Ordinal);
    }

    [Fact]
    public void The_extension_written_as_an_element_counts()
    {
        using var folder = new XamlTestFolder();
        folder.View("View.xaml", """
            <TextBlock>
                <TextBlock.Text>
                    <atcTranslation:Resx ResxName="Atc.Wpf.Resources.Word" Key="Missing" />
                </TextBlock.Text>
            </TextBlock>
            """);

        var finding = Assert.Single(XamlRules.FindMissingResxKeys(folder.Folders, AtcWpfResources));

        Assert.Equal(10, finding.Line);
        Assert.StartsWith("Key=Missing is not in", finding.Message, StringComparison.Ordinal);
    }
}