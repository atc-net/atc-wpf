namespace Atc.Wpf.Controls.Tests.Inputs;

public sealed class ThicknessBoxTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Value_WithFractions_IsKeptAndShownInTheSideBoxes(AtcLook look)
    {
        var sut = new ThicknessBox();
        var window = ShowThemed(sut, look);

        try
        {
            sut.Value = new Thickness(0.5, 1.25, 1.5, 2);
            ThemedHost.Pump();

            Assert.Equal(new Thickness(0.5, 1.25, 1.5, 2), sut.Value);
            Assert.Equal([0.5, 1.25, 1.5, 2d], InnerBoxes(sut).Select(b => b.Value.GetValueOrDefault()));
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void SideBox_FractionEntered_ReachesTheValue(AtcLook look)
    {
        var sut = new ThicknessBox();
        var window = ShowThemed(sut, look);

        try
        {
            InnerBoxes(sut)[2].Value = 0.5;
            ThemedHost.Pump();

            Assert.Equal(0.5, sut.Right);
            Assert.Equal(new Thickness(0, 0, 0.5, 0), sut.Value);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ValueChanged_ReportsTheSideThatChanged()
    {
        var sut = new ThicknessBox { Value = new Thickness(1, 2, 3, 4) };
        var raised = new List<(double? OldValue, double? NewValue)>();
        sut.AddHandler(
            ThicknessBox.ValueChangedEvent,
            new RoutedPropertyChangedEventHandler<double?>((_, e) => raised.Add((e.OldValue, e.NewValue))));

        sut.Bottom = 9;

        Assert.Equal([(4d, 9d)], raised);
    }

    [StaFact]
    public void ValueChanged_IsRaisedWhenTheValueIsSetFromCode()
    {
        var sut = new ThicknessBox { Value = new Thickness(1, 2, 3, 4) };
        var raised = new List<(double? OldValue, double? NewValue)>();
        sut.AddHandler(
            ThicknessBox.ValueChangedEvent,
            new RoutedPropertyChangedEventHandler<double?>((_, e) => raised.Add((e.OldValue, e.NewValue))));

        sut.Value = new Thickness(1, 5, 3, 6);

        Assert.Equal([(2d, 5d), (4d, 6d)], raised);
        Assert.Equal(5d, sut.Top);
        Assert.Equal(6d, sut.Bottom);
    }

    [StaFact]
    public void ValueChanged_SameValueSetAgain_RaisesNothing()
    {
        var sut = new ThicknessBox { Value = new Thickness(1, 2, 3, 4) };
        var raised = 0;
        sut.AddHandler(
            ThicknessBox.ValueChangedEvent,
            new RoutedPropertyChangedEventHandler<double?>((_, _) => raised++));

        sut.Left = 1;
        sut.Value = new Thickness(1, 2, 3, 4);

        Assert.Equal(0, raised);
    }

    /// <summary>
    /// The side boxes get their input modes from the styles (an IntegerBox takes whole numbers only).
    /// </summary>
    private static Window ShowThemed(
        ThicknessBox control,
        AtcLook look)
        => ThemedHost.Show(
            control,
            ThemedHost.InLook("Inputs/NumericBox.xaml", look),
            (typeof(NumericBox), "AtcApps.Styles.NumericBox"),
            (typeof(IntegerBox), "AtcApps.Styles.IntegerBox"),
            (typeof(DecimalBox), "AtcApps.Styles.DecimalBox"));

    private static NumericBox[] InnerBoxes(UserControl control)
        => LogicalTreeHelper
            .GetChildren((DependencyObject)control.Content)
            .OfType<NumericBox>()
            .ToArray();
}