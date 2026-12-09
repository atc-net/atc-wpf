namespace Atc.Wpf.Translation;

/// <summary>
/// Makes a library's resource classes follow the app's language, as <see cref="CultureManager.FollowResources"/> does,
/// without a call of the library's own: <c>[assembly: FollowResources(typeof(Translations))]</c>.
/// </summary>
/// <remarks>
/// <see cref="CultureManager"/> reads the attribute of every loaded assembly when the <see cref="CultureManager.UiCulture"/>
/// is first set, and of each assembly that loads after that. A type that is not a resource class (no static, settable
/// <c>Culture</c> of type <see cref="CultureInfo"/>) is left out with a trace warning.
/// </remarks>
[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
public sealed class FollowResourcesAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FollowResourcesAttribute"/> class.
    /// </summary>
    /// <param name="resourceTypes">
    /// The library's resource classes made from resx files, such as <c>typeof(Translations)</c>.
    /// </param>
    public FollowResourcesAttribute(params Type[] resourceTypes)
        => ResourceTypes = resourceTypes ?? [];

    /// <summary>
    /// Gets the resource classes that follow the app's language.
    /// </summary>
    public IReadOnlyList<Type> ResourceTypes { get; }
}