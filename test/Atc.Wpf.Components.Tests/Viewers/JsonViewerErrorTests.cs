namespace Atc.Wpf.Components.Tests.Viewers;

/// <summary>
/// <see cref="JsonViewer"/> shows a text that is not JSON as an error inside the viewer, never in a modal message box,
/// so a <see cref="JsonViewer.Data"/> bound to an editor that updates on each key press doesn't open a box per key.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class JsonViewerErrorTests
{
    [StaFact]
    public void InvalidData_ShowsTheErrorInsideTheViewer()
    {
        var sut = new JsonViewer();

        sut.Data = "{ \"a\": ";

        Assert.Equal(Atc.Wpf.Components.Resources.JsonViewer.InvalidJsonFormat, sut.ErrorMessage);
        Assert.Equal(Visibility.Visible, sut.ErrorText.Visibility);
        Assert.Equal(sut.ErrorMessage, sut.ErrorText.Text);
        Assert.Empty(sut.JsonTreeView.Items);
    }

    [StaFact]
    public void InvalidData_TypedKeyByKey_KeepsOneErrorAndThenShowsTheDocument()
    {
        var sut = new JsonViewer();

        foreach (var text in new[] { "{", "{\"", "{\"a", "{\"a\"", "{\"a\":", "{\"a\":1" })
        {
            sut.Data = text;
            Assert.NotNull(sut.ErrorMessage);
        }

        sut.Data = "{\"a\":1}";

        Assert.Null(sut.ErrorMessage);
        Assert.Equal(Visibility.Collapsed, sut.ErrorText.Visibility);
        Assert.Single(sut.JsonTreeView.Items);
    }

    [StaFact]
    public void SuppressErrorMessages_KeepsTheErrorButDoesNotShowIt()
    {
        var sut = new JsonViewer { SuppressErrorMessages = true };

        sut.Data = "not json";

        Assert.Equal(Atc.Wpf.Components.Resources.JsonViewer.InvalidJsonFormat, sut.ErrorMessage);
        Assert.Equal(Visibility.Collapsed, sut.ErrorText.Visibility);
    }

    [StaFact]
    public void EmptyData_ClearsTheError()
    {
        var sut = new JsonViewer { Data = "not json" };

        sut.Data = string.Empty;

        Assert.Null(sut.ErrorMessage);
        Assert.Equal(Visibility.Collapsed, sut.ErrorText.Visibility);
    }

    [StaFact]
    public void Load_InvalidText_ShowsTheErrorInsideTheViewer()
    {
        var sut = new JsonViewer();

        sut.Load("[1, 2");

        Assert.Equal(Atc.Wpf.Components.Resources.JsonViewer.InvalidJsonFormat, sut.ErrorMessage);

        sut.Clear();

        Assert.Null(sut.ErrorMessage);
    }

    /// <summary>
    /// Load with no text does what Data with no text does: nothing is shown, so no error from the text before either.
    /// </summary>
    [StaFact]
    public void Load_EmptyTextAfterAnInvalidText_ClearsTheError()
    {
        var sut = new JsonViewer();
        sut.Load("[1, 2");

        sut.Load(string.Empty);

        Assert.Null(sut.ErrorMessage);
        Assert.Equal(Visibility.Collapsed, sut.ErrorText.Visibility);
    }

    [StaFact]
    public void Load_EmptyTextAfterADocument_EmptiesTheTree()
    {
        var sut = new JsonViewer();
        sut.Load("{ \"a\": 1 }");
        Assert.NotEmpty(sut.JsonTreeView.Items);

        sut.Load(string.Empty);

        Assert.Empty(sut.JsonTreeView.Items);
    }
}