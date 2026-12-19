namespace Atc.Wpf.Controls.Tests.DataDisplay;

/// <summary>
/// A segment chosen while its row has no template yet (a row in a collapsed part of a view is never measured) has no
/// parent: its selected look must not depend on finding the row up the visual tree.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class SegmentedEarlySelectionTests : IDisposable
{
    public SegmentedEarlySelectionTests()
    {
        // pack://application URIs need the Application type initialized.
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void A_segment_chosen_before_the_row_has_its_template_has_the_selected_look_without_a_binding_error(
        AtcLook look)
    {
        var sut = CreateStyled(look);
        using var capture = BindingTraceCapture.Start();

        sut.SelectedIndex = 0;
        PumpUntilIdle();

        Assert.Null(VisualTreeHelper.GetParent(sut.Items[0]));
        Assert.True(sut.Items[0].IsSelected);
        Assert.Same(Brushes.Red, sut.Items[0].Foreground);
        Assert.DoesNotContain(capture.Events, x => x.Message.Contains(nameof(Segmented), StringComparison.Ordinal));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Once_the_row_is_shown_the_chosen_segment_has_the_row_brushes(
        AtcLook look)
    {
        var sut = CreateStyled(look);
        sut.SelectedIndex = 0;
        PumpUntilIdle();

        using var capture = BindingTraceCapture.Start();
        sut.Measure(new Size(400, 100));
        sut.Arrange(new Rect(0, 0, 400, 100));
        sut.UpdateLayout();
        PumpUntilIdle();

        var border = (Border)sut.Items[0].Template.FindName("PART_Border", sut.Items[0]);
        Assert.Same(Brushes.Navy, border.Background);
        Assert.Same(Brushes.Red, sut.Items[0].Foreground);
        Assert.NotSame(Brushes.Navy, ((Border)sut.Items[1].Template.FindName("PART_Border", sut.Items[1])).Background);
        Assert.DoesNotContain(capture.Events, x => x.Message.Contains(nameof(Segmented), StringComparison.Ordinal));
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void A_chosen_segment_taken_out_of_the_row_is_no_longer_chosen_or_owned(
        AtcLook look)
    {
        var sut = CreateStyled(look);
        sut.SelectedIndex = 1;
        var removed = sut.Items[1];
        Assert.Same(sut, removed.Owner);

        sut.Items.RemoveAt(1);

        Assert.False(removed.IsSelected);
        Assert.Null(removed.Owner);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void A_chosen_segment_in_no_row_gives_no_binding_error(AtcLook look)
    {
        var sut = CreateStyled(look);
        var lone = new SegmentedItem { Content = "Lone", Style = sut.Items[0].Style };
        using var capture = BindingTraceCapture.Start();

        lone.IsSelected = true;
        lone.Measure(new Size(100, 40));
        lone.Arrange(new Rect(0, 0, 100, 40));
        PumpUntilIdle();

        Assert.Null(lone.Owner);
        Assert.True(capture.Events.Count == 0, string.Join(" | ", capture.Events.Select(x => x.Message)));
    }

    private static Segmented CreateStyled(AtcLook look)
    {
        var dictionary = new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/Atc.Wpf.Controls;component/" + ThemedHost.InLook("DataDisplay/Segmented.xaml", look), UriKind.Absolute),
        };
        var itemStyle = (Style)dictionary["AtcApps.Styles.SegmentedItem"];

        // Styled as with the theme in the application's resources, but never measured: no template applied yet.
        var sut = new Segmented
        {
            Style = (Style)dictionary["AtcApps.Styles.Segmented"],
            SelectedBackground = Brushes.Navy,
            SelectedForeground = Brushes.Red,
        };

        foreach (var (key, text) in new[] { ("a", "Alpha"), ("b", "Beta"), ("c", "Gamma") })
        {
            sut.Items.Add(new SegmentedItem { Key = key, Content = text, Style = itemStyle });
        }

        return sut;
    }

    private static void PumpUntilIdle()
        => Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
}