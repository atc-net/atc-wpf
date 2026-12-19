namespace Atc.Wpf.Controls.Tests.DataDisplay;

/// <summary>
/// A view model's event a test puts in a timeline's items source.
/// </summary>
public sealed class TimelineTestEvent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TimelineTestEvent"/> class.
    /// </summary>
    /// <param name="title">The title.</param>
    /// <param name="color">The colour of its dot.</param>
    public TimelineTestEvent(
        string title,
        Brush? color = null)
    {
        Title = title;
        Color = color;
    }

    /// <summary>Gets the title.</summary>
    public string Title { get; }

    /// <summary>Gets the colour of its dot.</summary>
    public Brush? Color { get; }

    /// <inheritdoc />
    public override string ToString()
        => Title;
}