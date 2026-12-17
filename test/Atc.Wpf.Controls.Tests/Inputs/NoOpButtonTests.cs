namespace Atc.Wpf.Controls.Tests.Inputs;

/// <summary>
/// Buttons that would do nothing don't invite a click: the + and - of a number box are disabled and dimmed at the
/// maximum and minimum, a two-number box shows the clear button only on a box that isn't 0 (clearing gives 0), and
/// a check list shows "Clear" only when an item is checked.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class NoOpButtonTests : WpfTestBase
{
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void TheSpinButtons_AreDisabledAndDimmed_AtTheEndsOfTheRange(
        AtcLook look)
    {
        var sut = new DecimalBox { Minimum = 0, Maximum = 10, Value = 10 };
        var window = ThemedHost.Show(sut, ThemedHost.InLook("Inputs/NumericBox.xaml", look), (typeof(DecimalBox), "AtcApps.Styles.NumericBox"));

        try
        {
            var up = (RepeatButton)sut.Template.FindName("PART_NumericUpButton", sut);
            var down = (RepeatButton)sut.Template.FindName("PART_NumericDownButton", sut);
            var upIcon = (UIElement)sut.Template.FindName("PART_NumericUpButtonIcon", sut);

            Assert.False(up.IsEnabled);
            Assert.True(down.IsEnabled);
            Assert.Equal(0.3, upIcon.Opacity, precision: 2);

            sut.Value = 5;
            ThemedHost.Pump();

            Assert.True(up.IsEnabled);
            Assert.Equal(1, upIcon.Opacity, precision: 2);

            sut.Value = 0;
            ThemedHost.Pump();

            Assert.False(down.IsEnabled);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ATwoNumberBox_ShowsTheClearButton_OnlyOnABoxThatIsNotZero()
    {
        var sut = new DecimalXyBox { ValueX = 0, ValueY = 5 };
        Atc.Wpf.Helpers.TextBoxHelper.SetClearTextButton(sut, true);
        var window = new Window
        {
            Content = sut,
            Width = 400,
            Height = 200,
            Left = -10000,
            Top = -10000,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
        };

        try
        {
            window.Show();
            window.UpdateLayout();
            var boxes = sut.FindChildren<DecimalBox>().ToList();

            Assert.False(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(boxes[0]));
            Assert.True(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(boxes[1]));

            sut.ValueX = 2;

            Assert.True(Atc.Wpf.Helpers.TextBoxHelper.GetClearTextButton(boxes[0]));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ACheckList_ShowsClear_OnlyWhenAnItemIsChecked()
    {
        var sut = new CheckListBox
        {
            ShowClearButton = true,
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "A", ["b"] = "B" },
        };
        var window = new Window
        {
            Content = sut,
            Width = 400,
            Height = 300,
            Left = -10000,
            Top = -10000,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
        };

        try
        {
            window.Show();
            window.UpdateLayout();

            Assert.Equal(Visibility.Hidden, sut.PartClear.Visibility);

            sut.SelectedKeys = ["a"];
            window.UpdateLayout();

            Assert.Equal(Visibility.Visible, sut.PartClear.Visibility);

            sut.ShowClearButton = false;

            Assert.Equal(Visibility.Collapsed, sut.PartClear.Visibility);
        }
        finally
        {
            window.Close();
        }
    }
}