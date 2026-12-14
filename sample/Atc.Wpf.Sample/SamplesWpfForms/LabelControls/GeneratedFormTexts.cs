namespace Atc.Wpf.Sample.SamplesWpfForms.LabelControls;

/// <summary>
/// The texts of the generated form sample, in GeneratedFormTexts.resx with da-DK and de-DE beside it. This is what the
/// resx designer writes, cut down to the part a <see cref="DisplayAttribute.ResourceType"/> needs: a static
/// <c>ResourceManager</c>. It may be <see langword="internal"/>, as the designer makes it by default.
/// </summary>
internal static class GeneratedFormTexts
{
    private static System.Resources.ResourceManager? resourceManager;

    /// <summary>
    /// Gets the resource manager the generated form reads the texts through, in the app's language.
    /// </summary>
    internal static System.Resources.ResourceManager ResourceManager
        => resourceManager ??= new System.Resources.ResourceManager(
            "Atc.Wpf.Sample.SamplesWpfForms.LabelControls.GeneratedFormTexts",
            typeof(GeneratedFormTexts).Assembly);
}