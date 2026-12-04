namespace Atc.Wpf.AppVersion;

/// <summary>
/// A link shown in the About box.
/// </summary>
/// <param name="Text">The link text.</param>
/// <param name="Url">The address the link opens.</param>
public sealed record AboutLink(
    string Text,
    Uri Url);