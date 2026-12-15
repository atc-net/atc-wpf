namespace Atc.Wpf.Forms.Tests.Extractors;

/// <summary>
/// How the extractor reads a model's properties: each value through the property in hand, once, and a getter that
/// throws leaves its property out instead of ending the extraction.
/// </summary>
public sealed class ModelToLabelControlExtractorPropertyReadTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    /// <summary>
    /// byte?, sbyte? and char? have no control: they are left out, with a trace warning that names the type. The date
    /// and time types have their pickers.
    /// </summary>
    [StaFact]
    public void Extract_SmallNumbersAndCharacters_AreLeftOut_AndDatesAndTimesGetTheirPickers()
    {
        // Arrange
        using var trace = TraceCapture.Start();

        // Act
        var actual = ModelToLabelControlExtractor.Extract(new DatesAndSmallNumbers(), includeReadOnly: true);

        // Assert
        Assert.Equal(
            ["Day", "Maybe", "Moment", "Name", "Time", "When"],
            actual.Select(x => x.LabelText).Order(StringComparer.Ordinal),
            StringComparer.Ordinal);
        Assert.IsType<LabelTextBox>(Control(actual, "Name"));
        Assert.IsType<LabelDateTimePicker>(Control(actual, "When"));
        Assert.IsType<LabelDateTimePicker>(Control(actual, "Maybe"));
        Assert.IsType<LabelDateTimePicker>(Control(actual, "Moment"));
        Assert.IsType<LabelDatePicker>(Control(actual, "Day"));
        Assert.IsType<LabelTimePicker>(Control(actual, "Time"));

        foreach (var type in new[] { typeof(byte?), typeof(sbyte?), typeof(char?) })
        {
            Assert.Contains(
                trace.Messages,
                x => x.Contains($"not supporting dataType yet: {type}", StringComparison.Ordinal));
        }
    }

    /// <summary>
    /// A property hidden by a derived one with the same name ('new') is read through the derived property, once: the
    /// value is read through the property in hand instead of being looked up again by its name.
    /// </summary>
    [StaFact]
    public void Extract_HiddenProperty_UsesTheDerivedProperty()
    {
        // Act
        var actual = ModelToLabelControlExtractor.Extract(new HidingModel(), includeReadOnly: true);

        // Assert
        var control = Assert.Single(actual);
        var textBox = Assert.IsType<LabelTextBox>(control);
        Assert.Equal("Value", textBox.LabelText);
        Assert.Equal("Derived", textBox.Text);
    }

    /// <summary>
    /// A getter that throws (an app's model that is not ready, a computed value that fails) leaves its property out,
    /// with a trace warning, instead of ending the extraction; the other properties are extracted.
    /// </summary>
    [StaFact]
    public void Extract_GetterThatThrows_LeavesThePropertyOut()
    {
        // Arrange
        using var trace = TraceCapture.Start();
        IList<ILabelControlBase> actual = [];

        // Act
        var failure = Record.Exception(() => actual = ModelToLabelControlExtractor.Extract(new FailingGetters(), includeReadOnly: true));

        // Assert
        Assert.Null(failure);
        Assert.Equal(["Name", "Ready"], actual.Select(x => x.LabelText).Order(StringComparer.Ordinal), StringComparer.Ordinal);
        Assert.Equal("Ada", Assert.IsType<LabelTextBox>(Control(actual, "Name")).Text);

        foreach (var name in new[] { "Broken", "Count", "Nested" })
        {
            Assert.Contains(
                trace.Messages,
                x => x.Contains($"{nameof(FailingGetters)}.{name}", StringComparison.Ordinal) &&
                     x.Contains("getter threw", StringComparison.Ordinal));
        }
    }

    private static ILabelControlBase Control(
        IEnumerable<ILabelControlBase> controls,
        string labelText)
        => controls.Single(x => string.Equals(x.LabelText, labelText, StringComparison.Ordinal));

    private sealed class DatesAndSmallNumbers
    {
        public string Name { get; set; } = "Ada";

        public DateTime When { get; set; } = new(2024, 5, 1, 12, 0, 0, DateTimeKind.Unspecified);

        public DateTime? Maybe { get; set; }

        public DateTimeOffset Moment { get; set; } = new(2024, 5, 1, 12, 0, 0, TimeSpan.Zero);

        public DateOnly Day { get; set; } = new(2024, 5, 1);

        public TimeOnly Time { get; set; } = new(12, 30);

        public byte? Level { get; set; } = 3;

        public sbyte? Signed { get; set; } = -3;

        public char? Letter { get; set; } = 'a';
    }

    private class BaseModel
    {
        public int Value { get; set; } = 1;
    }

    private sealed class HidingModel : BaseModel
    {
        public new string Value { get; set; } = "Derived";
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