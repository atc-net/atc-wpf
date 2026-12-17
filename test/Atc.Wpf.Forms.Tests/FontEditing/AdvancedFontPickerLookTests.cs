namespace Atc.Wpf.Forms.Tests.FontEditing;

/// <summary>
/// The font picker merges the Classic icon toggle file of Atc.Wpf.Controls into its own resources, so its quick toggles
/// are styled without app resources. It follows the look: in the Fluent look the toggles are Fluent's, in the Classic
/// look they stay as they were.
/// </summary>
public sealed class AdvancedFontPickerLookTests
{
    [StaTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void The_quick_toggles_follow_the_look(bool isFluent)
    {
        var look = isFluent ? Atc.Wpf.Theming.AtcLook.Fluent : Atc.Wpf.Theming.AtcLook.Classic;
        var sut = new AdvancedFontPicker();
        using var host = OffScreenHost.Show(sut, new OffScreenHostOptions { Look = look, Width = 900, Height = 640 });
        host.Settle();

        Assert.True(Atc.Wpf.Theming.Theming.AtcLooks.GetFollowLook(sut));
        var merged = Assert.Single(sut.Resources.MergedDictionaries);
        sut.BoldToggle.ApplyTemplate();
        var root = Assert.IsType<Border>(sut.BoldToggle.Template.FindName("Root", sut.BoldToggle));

        if (isFluent)
        {
            Assert.Equal(new Uri("pack://application:,,,/Atc.Wpf.Controls;component/Styles/Fluent/IconToggleButton.xaml", UriKind.Absolute), merged.Source);
            Assert.Equal(new CornerRadius(4), root.CornerRadius);
        }
        else
        {
            Assert.Equal(new Uri("pack://application:,,,/Atc.Wpf.Controls;component/Buttons/IconToggleButton.xaml", UriKind.Absolute), merged.Source);
            Assert.Equal(new CornerRadius(3), root.CornerRadius);
        }

        // The toggles keep what the picker gives them in either look.
        Assert.True(sut.BoldToggle.HighlightWhenOn);
        Assert.Same(Atc.Wpf.Controls.Icons.TextIcons.Bold, sut.BoldToggle.ActualIcon);
    }
}