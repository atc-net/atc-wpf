namespace Atc.Wpf.Sample.SamplesWpfForms.LabelControls;

/// <summary>
/// A class's display name read from <see cref="GeneratedFormTexts"/> each time it is asked for, so the group box of a
/// generated model is headed in the app's language and follows a switch of the language.
/// </summary>
/// <param name="key">The text's key in <see cref="GeneratedFormTexts"/>.</param>
[AttributeUsage(AttributeTargets.Class)]
public sealed class GeneratedFormDisplayNameAttribute(string key) : DisplayNameAttribute
{
    public string Key { get; } = key;

    public override string DisplayName
        => GeneratedFormTexts.ResourceManager.GetString(Key, CultureManager.UiCulture) ?? Key;
}