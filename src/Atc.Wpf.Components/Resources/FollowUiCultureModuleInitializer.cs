namespace Atc.Wpf.Components.Resources;

/// <summary>
/// Makes the package's resource classes follow <see cref="Atc.Wpf.Translation.CultureManager.UiCulture"/> from the
/// moment the package is loaded, so a text read in code (such as a dialog's button text) is in the language the app
/// shows, in every async flow.
/// </summary>
internal static class FollowUiCultureModuleInitializer
{
    [System.Runtime.CompilerServices.ModuleInitializer]
    [SuppressMessage("Usage", "CA2255:The 'ModuleInitializer' attribute should not be used in libraries", Justification = "The resource classes must follow the UI culture before any of their texts is read; it only stores their Culture setters.")]
    internal static void Initialize()
        => Atc.Wpf.Translation.CultureManager.FollowResources(
            typeof(DualListSelector),
            typeof(JsonViewer),
            typeof(Miscellaneous),
            typeof(TerminalViewer));
}