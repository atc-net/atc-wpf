namespace Atc.Wpf.Controls.Inputs.Internal;

internal static class ControlHelper
{
    /// <summary>
    /// The made-up part of the identifier of a control without a name, tag or label text: one per control, for as long
    /// as the control lives, so every event of that control carries the same identifier.
    /// </summary>
    private static readonly ConditionalWeakTable<FrameworkElement, string> MadeUpParts = new();

    public static string GetIdentifier(
        FrameworkElement frameworkElement,
        string? labelText = "")
    {
        if (!string.IsNullOrEmpty(frameworkElement.Name))
        {
            return frameworkElement.Name;
        }

        if (frameworkElement.Tag is not null)
        {
            return frameworkElement.Tag.ToString()!;
        }

        if (string.IsNullOrEmpty(labelText))
        {
            return $"-Control-{frameworkElement.GetType().Name}_{GetMadeUpPart(frameworkElement)}";
        }

        return Constants.DefaultLabelControlLabel.Equals(labelText, StringComparison.Ordinal)
            ? $"{labelText}_{GetMadeUpPart(frameworkElement)}"
            : labelText;
    }

    private static string GetMadeUpPart(FrameworkElement frameworkElement)
        => MadeUpParts.GetValue(
            frameworkElement,
            static _ => Guid.NewGuid().ToString());
}