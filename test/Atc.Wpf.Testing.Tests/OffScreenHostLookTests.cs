namespace Atc.Wpf.Testing.Tests;

public sealed class OffScreenHostLookTests
{
    private const string FluentHeightKey = "AtcApps.Fluent.Height.Control";

    [Fact]
    public void The_classic_look_is_the_default()
        => new OffScreenHostOptions().Look.Should().Be(AtcLook.Classic);

    [Fact]
    public void A_view_in_the_fluent_look_gets_the_fluent_resources()
    {
        // Act
        var (fluentHeight, fluentContentSize, classicHeight, classicContentSize) = StaRunner.Run(() =>
        {
            using var fluent = OffScreenHost.Show(new Border(), new OffScreenHostOptions { Look = AtcLook.Fluent });
            using var classic = OffScreenHost.Show(new Border(), new OffScreenHostOptions());
            return (
                fluent.Window.TryFindResource(FluentHeightKey),
                fluent.Window.TryFindResource("AtcApps.Font.Size.Content"),
                classic.Window.TryFindResource(FluentHeightKey),
                classic.Window.TryFindResource("AtcApps.Font.Size.Content"));
        });

        // Assert
        fluentHeight.Should().Be(32d);
        fluentContentSize.Should().Be(14d);
        classicHeight.Should().BeNull();
        classicContentSize.Should().Be(12d);
    }

    [Fact]
    public void The_fluent_look_is_found_in_the_window_resources()
    {
        // Act
        var look = StaRunner.Run(() =>
        {
            using var host = OffScreenHost.Show(new Border(), new OffScreenHostOptions { Look = AtcLook.Fluent });
            return AtcLooks.GetLook(host.Window.Resources);
        });

        // Assert
        look.Should().Be(AtcLook.Fluent);
    }

    [Theory]
    [InlineData(AtcLook.Classic, "Controls.xaml", "Fluent.xaml")]
    [InlineData(AtcLook.Fluent, "Fluent.xaml", "Controls.xaml")]
    public void A_view_gets_the_controls_and_components_dictionaries_of_its_look(
        AtcLook look,
        string merged,
        string notMerged)
    {
        // Act: the dictionaries merged into the window itself (the Fluent ones merge Controls.xaml in turn).
        var sources = StaRunner.Run(() =>
        {
            using var host = OffScreenHost.Show(new Border(), new OffScreenHostOptions { Look = look });
            return host.Window.Resources.MergedDictionaries
                .Select(dictionary => dictionary.Source?.OriginalString)
                .OfType<string>()
                .ToList();
        });

        // Assert
        sources.Should().Contain("pack://application:,,,/Atc.Wpf.Controls;component/Styles/" + merged);
        sources.Should().Contain("pack://application:,,,/Atc.Wpf.Components;component/Styles/" + merged);
        sources.Should().NotContain("pack://application:,,,/Atc.Wpf.Controls;component/Styles/" + notMerged);
        sources.Should().NotContain("pack://application:,,,/Atc.Wpf.Components;component/Styles/" + notMerged);
    }
}