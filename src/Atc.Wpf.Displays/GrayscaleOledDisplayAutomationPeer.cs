namespace Atc.Wpf.Displays;

/// <summary>
/// Exposes a <see cref="GrayscaleOledDisplay"/> to UI Automation: its name is the resolution, for example <c>Grayscale OLED 256x64</c>.
/// An <see cref="AutomationProperties.NameProperty"/> set on the control wins.
/// </summary>
public sealed class GrayscaleOledDisplayAutomationPeer : FrameworkElementAutomationPeer
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GrayscaleOledDisplayAutomationPeer"/> class.
    /// </summary>
    /// <param name="owner">The display.</param>
    public GrayscaleOledDisplayAutomationPeer(GrayscaleOledDisplay owner)
        : base(owner)
    {
    }

    /// <inheritdoc />
    protected override string GetClassNameCore()
        => nameof(GrayscaleOledDisplay);

    /// <inheritdoc />
    protected override AutomationControlType GetAutomationControlTypeCore()
        => AutomationControlType.Image;

    /// <inheritdoc />
    protected override string GetNameCore()
    {
        var name = base.GetNameCore();
        if (!string.IsNullOrEmpty(name))
        {
            return name;
        }

        var display = (GrayscaleOledDisplay)Owner;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"Grayscale OLED {display.PixelColumns}x{display.PixelRows}");
    }
}