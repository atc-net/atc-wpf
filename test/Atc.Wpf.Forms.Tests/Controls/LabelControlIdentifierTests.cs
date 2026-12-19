namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// The identifier of a Label control without a label text, a name or a tag is made up once per control, so every event
/// of that control carries the same one; a name, tag or label text set later wins over it.
/// </summary>
public sealed class LabelControlIdentifierTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void Identifier_WithoutLabelTextNameOrTag_IsTheSameEveryTime_AndOwnToTheControl()
    {
        // Arrange
        var sut = new LabelTextBox();

        // Act
        var first = sut.Identifier;
        var second = sut.Identifier;

        // Assert
        Assert.StartsWith("-Control-LabelTextBox_", first, StringComparison.Ordinal);
        Assert.Equal(first, second);
        Assert.Equal(first, sut.GetFullIdentifier());
        Assert.NotEqual(first, new LabelTextBox().Identifier, StringComparer.Ordinal);
    }

    [StaFact]
    public void Identifier_LabelTextTagOrNameSetLater_WinsOverTheMadeUpOne()
    {
        // Arrange
        var sut = new LabelTextBox();
        var madeUp = sut.Identifier;

        // Act & Assert
        sut.LabelText = "Street name";
        Assert.Equal("StreetName", sut.Identifier);

        sut.Tag = "street";
        Assert.Equal("street", sut.Identifier);

        sut.Name = "StreetBox";
        Assert.Equal("StreetBox", sut.Identifier);

        // Taken away again: the control's own made-up identifier comes back.
        sut.Name = string.Empty;
        sut.Tag = null;
        sut.LabelText = string.Empty;
        Assert.Equal(madeUp, sut.Identifier);
    }

    [StaFact]
    public void Events_OfAControlWithoutLabelTextNameOrTag_CarryOneIdentifier()
    {
        // Arrange
        var sut = new LabelComboBox
        {
            Items = new Dictionary<string, string>(StringComparer.Ordinal) { ["DK"] = "Denmark", ["SE"] = "Sweden" },
            SelectedKey = "DK",
        };
        var identifiers = new List<string>();
        sut.SelectorChanged += (_, e) => identifiers.Add(e.Identifier);

        // Act
        sut.SelectedKey = "SE";
        sut.SelectedKey = "DK";

        // Assert
        Assert.Equal(2, identifiers.Count);
        Assert.Equal(identifiers[0], identifiers[1]);
        Assert.Equal(sut.Identifier, identifiers[0]);
    }
}