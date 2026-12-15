namespace Atc.Wpf.Forms.Tests.Extractors;

public sealed class ModelToLabelControlExtractorFrameworkTypeTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    /// <summary>
    /// A framework type without a control of its own (TimeSpan, Version, CultureInfo) is not taken apart into its
    /// properties as if it were a nested model of the app.
    /// </summary>
    [StaFact]
    public void Extract_FrameworkTypesWithoutAControl_AreNotExpanded()
    {
        // Act
        var actual = ModelToLabelControlExtractor.Extract(new Settings(), includeReadOnly: true);

        // Assert
        var control = Assert.Single(actual);
        Assert.Equal(nameof(Settings.Name), control.LabelText);
    }

    /// <summary>
    /// A nested model of the app is still expanded.
    /// </summary>
    [StaFact]
    public void Extract_NestedAppModel_IsExpanded()
    {
        // Act
        var actual = ModelToLabelControlExtractor.Extract(new Outer(), includeReadOnly: true);

        // Assert
        Assert.Contains(actual, x => string.Equals(x.LabelText, nameof(Inner.Port), StringComparison.Ordinal));
    }

    /// <summary>
    /// A WPF struct with settable parts (Point, Thickness) is still taken apart into a field per part.
    /// </summary>
    [StaFact]
    public void Extract_FrameworkStructsWithSettableParts_AreExpanded()
    {
        // Act
        var actual = ModelToLabelControlExtractor.Extract(new Placement(), includeReadOnly: true);

        // Assert
        var labels = actual.Select(x => x.LabelText).ToList();
        Assert.Contains(nameof(Point.X), labels, StringComparer.Ordinal);
        Assert.Contains(nameof(Point.Y), labels, StringComparer.Ordinal);
        Assert.Contains(nameof(Thickness.Left), labels, StringComparer.Ordinal);
        Assert.Contains(nameof(Thickness.Bottom), labels, StringComparer.Ordinal);
    }

    private sealed class Placement
    {
        public Point Location { get; set; } = new(10, 20);

        public Thickness Margin { get; set; } = new(1, 2, 3, 4);
    }

    private sealed class Settings
    {
        public string Name { get; set; } = "Default";

        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(5);

        public Version Version { get; set; } = new(1, 2, 3);

        public CultureInfo Format { get; set; } = CultureInfo.InvariantCulture;
    }

    private sealed class Outer
    {
        public Inner Connection { get; set; } = new();
    }

    private sealed class Inner
    {
        public int Port { get; set; } = 80;
    }
}