namespace Atc.Wpf.Controls.Tests.DataDisplay;

[Collection(nameof(PackResourceTestGroup))]
public sealed class ChipTemplateTests : IDisposable
{
    public ChipTemplateTests()
    {
        // pack://application URIs need the Application type initialized.
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
    }

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Check_mark_follows_the_Filter_variant_unless_ShowCheckMark_is_set(
        AtcLook look)
    {
        var filter = Realize(new Chip { Variant = ChipVariant.Filter, IsSelected = true }, look);
        var plain = Realize(new Chip { IsSelected = true }, look);
        var forced = Realize(new Chip { IsSelected = true, ShowCheckMark = true }, look);
        var hidden = Realize(new Chip { Variant = ChipVariant.Filter, IsSelected = true, ShowCheckMark = false }, look);
        var unselected = Realize(new Chip { ShowCheckMark = true }, look);

        Assert.Equal(Visibility.Visible, CheckMark(filter).Visibility);
        Assert.Equal(Visibility.Collapsed, CheckMark(plain).Visibility);
        Assert.Equal(Visibility.Visible, CheckMark(forced).Visibility);
        Assert.Equal(Visibility.Collapsed, CheckMark(hidden).Visibility);
        Assert.Equal(Visibility.Collapsed, CheckMark(unselected).Visibility);
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Selected_border_uses_SelectedBorderBrush_when_set(AtcLook look)
    {
        var accent = Brushes.Red;
        var selectedBackground = Brushes.Blue;
        var withBrush = Realize(new Chip { IsSelected = true, SelectedBackground = selectedBackground, SelectedBorderBrush = accent }, look);
        var withoutBrush = Realize(new Chip { IsSelected = true, SelectedBackground = selectedBackground }, look);

        Assert.Same(accent, Border(withBrush).BorderBrush);
        Assert.Same(selectedBackground, Border(withoutBrush).BorderBrush);
    }

    /// <summary>
    /// A screen reader names the remove button, and a mouse user sees what it does.
    /// </summary>
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Remove_button_has_a_name_and_a_tooltip(AtcLook look)
    {
        var chip = Realize(new Chip { Content = "Tag", CanRemove = true }, look);

        var button = (Button)chip.Template.FindName("PART_RemoveButton", chip);

        Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetName(button)));
        Assert.False(string.IsNullOrWhiteSpace(button.ToolTip as string));
    }

    private static Chip Realize(
        Chip chip,
        AtcLook look)
    {
        var dictionary = new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/Atc.Wpf.Controls;component/" + ThemedHost.InLook("DataDisplay/Chip.xaml", look), UriKind.Absolute),
        };
        chip.Style = (Style)dictionary["AtcApps.Styles.Chip"];
        chip.ApplyTemplate();
        chip.Measure(new Size(200, 50));
        chip.Arrange(new Rect(0, 0, 200, 50));
        chip.UpdateLayout();
        return chip;
    }

    private static System.Windows.Shapes.Path CheckMark(Chip chip)
        => (System.Windows.Shapes.Path)chip.Template.FindName("PART_Checkmark", chip);

    private static Border Border(Chip chip)
        => (Border)chip.Template.FindName("PART_Border", chip);
}