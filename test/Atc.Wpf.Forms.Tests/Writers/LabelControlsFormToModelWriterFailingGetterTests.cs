namespace Atc.Wpf.Forms.Tests.Writers;

/// <summary>
/// A getter that throws (an app's model that is not ready, a computed value that fails) leaves its property out of the
/// writer's JSON round trip, with a trace warning, as the form leaves it out; the form's values are written.
/// </summary>
public sealed class LabelControlsFormToModelWriterFailingGetterTests
{
    [Fact]
    public void Update_GetterThatThrows_LeavesThePropertyOut_AndWritesTheFormsValues()
    {
        // Arrange
        using var trace = TraceCapture.Start();
        var keyValues = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["FailingGetters.Name"] = "Grace",
            ["FailingGetters.Ready"] = true,
            ["FailingGetters.Count"] = 5,
        };
        FailingGetters? actual = null;

        // Act
        var failure = Record.Exception(() => actual = LabelControlsFormToModelWriter.Update(new FailingGetters(), keyValues));

        // Assert
        Assert.Null(failure);
        Assert.NotNull(actual);
        Assert.Equal("Grace", actual.Name);
        Assert.True(actual.Ready);
        Assert.Equal(5, actual.Count);

        foreach (var name in new[] { "Broken", "Count", "Nested" })
        {
            Assert.Contains(
                trace.Messages,
                x => x.Contains($"{nameof(FailingGetters)}.{name}", StringComparison.Ordinal) &&
                     x.Contains("getter threw", StringComparison.Ordinal));
        }
    }

    [Fact]
    public void Update_GetterThatThrows_WithOwnOptions_LeavesThePropertyOut_AndTheOptionsCanStillBeChanged()
    {
        // Arrange
        var options = new System.Text.Json.JsonSerializerOptions();
        var keyValues = new Dictionary<string, object>(StringComparer.Ordinal) { ["Name"] = "Grace" };

        // Act
        var actual = LabelControlsFormToModelWriter.Update(new FailingGetters(), keyValues, options);

        // Assert
        Assert.Equal("Grace", actual.Name);
        Assert.False(options.IsReadOnly);
    }

    [SuppressMessage("Major Code Smell", "S2372:Exceptions should not be thrown from property getters", Justification = "The test is about such getters.")]
    [SuppressMessage("Design", "CA1065:Do not raise exceptions in unexpected locations", Justification = "The test is about such getters.")]
    private sealed class FailingGetters
    {
        private int count;

        public string Name { get; set; } = "Ada";

        public bool Ready { get; set; }

        public string Broken
            => throw new InvalidOperationException("Not ready");

        public int Count
        {
            get => Ready ? count : throw new InvalidOperationException("Not counted yet");
            set => count = value;
        }

        public NestedModel Nested
            => throw new InvalidOperationException("No nested model");
    }

    private sealed class NestedModel
    {
        public int Port { get; set; } = 80;
    }
}