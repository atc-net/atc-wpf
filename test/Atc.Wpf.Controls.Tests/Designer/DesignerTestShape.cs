namespace Atc.Wpf.Controls.Tests.Designer;

/// <summary>
/// A view model's object a test puts in a designer canvas's items source.
/// </summary>
public sealed class DesignerTestShape
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DesignerTestShape"/> class.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="x">The left.</param>
    /// <param name="y">The top.</param>
    public DesignerTestShape(
        string name,
        double x,
        double y)
    {
        Name = name;
        X = x;
        Y = y;
    }

    /// <summary>Gets the name.</summary>
    public string Name { get; }

    /// <summary>Gets or sets the left.</summary>
    public double X { get; set; }

    /// <summary>Gets or sets the top.</summary>
    public double Y { get; set; }

    /// <summary>Gets or sets a value indicating whether the shape is selected.</summary>
    public bool IsSelected { get; set; }

    /// <inheritdoc />
    public override string ToString()
        => Name;
}