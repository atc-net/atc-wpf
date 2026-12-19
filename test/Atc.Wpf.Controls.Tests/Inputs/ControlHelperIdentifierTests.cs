namespace Atc.Wpf.Controls.Tests.Inputs;

/// <summary>
/// The identifier the input controls put in their events: the name, the tag or the label text when there is one,
/// otherwise one made up once per control, so every event of that control carries the same one.
/// </summary>
public sealed class ControlHelperIdentifierTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void GetIdentifier_WithoutNameTagOrLabelText_IsTheSameEveryTime_AndOwnToTheControl()
    {
        // Arrange
        var sut = new ThicknessBox();

        // Act
        var first = Atc.Wpf.Controls.Inputs.Internal.ControlHelper.GetIdentifier(sut);
        var second = Atc.Wpf.Controls.Inputs.Internal.ControlHelper.GetIdentifier(sut);

        // Assert
        Assert.StartsWith("-Control-ThicknessBox_", first, StringComparison.Ordinal);
        Assert.Equal(first, second);
        Assert.NotEqual(first, Atc.Wpf.Controls.Inputs.Internal.ControlHelper.GetIdentifier(new ThicknessBox()), StringComparer.Ordinal);
    }

    [StaFact]
    public void GetIdentifier_DefaultLabelText_KeepsOneMadeUpPartPerControl()
    {
        // Arrange
        var sut = new ThicknessBox();

        // Act
        var first = Atc.Wpf.Controls.Inputs.Internal.ControlHelper.GetIdentifier(sut, Constants.DefaultLabelControlLabel);
        var second = Atc.Wpf.Controls.Inputs.Internal.ControlHelper.GetIdentifier(sut, Constants.DefaultLabelControlLabel);

        // Assert
        Assert.StartsWith(Constants.DefaultLabelControlLabel + "_", first, StringComparison.Ordinal);
        Assert.Equal(first, second);
    }

    [StaFact]
    public void GetIdentifier_NameTagOrLabelTextSetLater_WinsOverTheMadeUpOne()
    {
        // Arrange
        var sut = new ThicknessBox();
        var madeUp = Atc.Wpf.Controls.Inputs.Internal.ControlHelper.GetIdentifier(sut);

        // Act & Assert
        Assert.Equal("Margin", Atc.Wpf.Controls.Inputs.Internal.ControlHelper.GetIdentifier(sut, "Margin"));

        sut.Tag = 42;
        Assert.Equal("42", Atc.Wpf.Controls.Inputs.Internal.ControlHelper.GetIdentifier(sut, "Margin"));

        sut.Name = "MarginBox";
        Assert.Equal("MarginBox", Atc.Wpf.Controls.Inputs.Internal.ControlHelper.GetIdentifier(sut, "Margin"));

        sut.Name = string.Empty;
        sut.Tag = null;
        Assert.Equal(madeUp, Atc.Wpf.Controls.Inputs.Internal.ControlHelper.GetIdentifier(sut));
    }
}