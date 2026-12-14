namespace Atc.Wpf.Forms.Internal.Helpers;

/// <summary>
/// Reads what a model's attributes say about showing a property (<see cref="DisplayAttribute"/>,
/// <see cref="DisplayNameAttribute"/>, <see cref="DescriptionAttribute"/>): its label, watermark, description, group and
/// order, with texts that have a resource type read in the app's language (<see cref="CultureManager.UiCulture"/>).
/// Generated forms and the PropertyGrid both read a model through it.
/// </summary>
internal static class ModelDisplay
{
    /// <summary>
    /// The order of a property without <see cref="DisplayAttribute.Order"/>, as ASP.NET counts it: a smaller order comes
    /// before the properties without one, a larger order after them.
    /// </summary>
    internal const int UnsetOrder = 10000;

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, byte> ReportedMissingTexts =
        new(StringComparer.Ordinal);

    /// <summary>
    /// Gets the label: <see cref="DisplayAttribute.Name"/>, else <see cref="DisplayNameAttribute.DisplayName"/>, else the
    /// property name made readable.
    /// </summary>
    internal static string GetLabel(PropertyInfo property)
    {
        ArgumentNullException.ThrowIfNull(property);

        var display = GetAttribute<DisplayAttribute>(property);
        if (!string.IsNullOrEmpty(display?.Name))
        {
            return Resolve(display.Name, display.ResourceType);
        }

        var displayName = GetAttribute<DisplayNameAttribute>(property)?.DisplayName;
        return string.IsNullOrEmpty(displayName)
            ? property.Name.NormalizePascalCase()
            : displayName;
    }

    /// <summary>
    /// Tells whether the property names itself with <see cref="DisplayAttribute.Name"/> or
    /// <see cref="DisplayNameAttribute"/>.
    /// </summary>
    internal static bool HasDisplayName(PropertyInfo property)
    {
        ArgumentNullException.ThrowIfNull(property);

        return !string.IsNullOrEmpty(GetAttribute<DisplayAttribute>(property)?.Name) ||
               !string.IsNullOrEmpty(GetAttribute<DisplayNameAttribute>(property)?.DisplayName);
    }

    /// <summary>
    /// Gets the watermark: <see cref="DisplayAttribute.Prompt"/>, else a description (a localized
    /// <see cref="DescriptionAttribute"/> first), else <see cref="DisplayNameAttribute"/>, else
    /// <see cref="DisplayAttribute.Description"/>, else the label.
    /// </summary>
    internal static string GetWatermark(PropertyInfo property)
    {
        ArgumentNullException.ThrowIfNull(property);

        var display = GetAttribute<DisplayAttribute>(property);
        if (!string.IsNullOrEmpty(display?.Prompt))
        {
            return Resolve(display.Prompt, display.ResourceType);
        }

        var description = GetDescriptionAttributeText(property);
        if (!string.IsNullOrEmpty(description))
        {
            return description;
        }

        var displayName = GetAttribute<DisplayNameAttribute>(property)?.DisplayName;
        if (!string.IsNullOrEmpty(displayName))
        {
            return displayName;
        }

        return !string.IsNullOrEmpty(display?.Description)
            ? Resolve(display.Description, display.ResourceType)
            : GetLabel(property);
    }

    /// <summary>
    /// Gets the description: <see cref="DisplayAttribute.Description"/>, else a description attribute, else empty.
    /// </summary>
    internal static string GetDescription(PropertyInfo property)
    {
        ArgumentNullException.ThrowIfNull(property);

        var display = GetAttribute<DisplayAttribute>(property);
        if (!string.IsNullOrEmpty(display?.Description))
        {
            return Resolve(display.Description, display.ResourceType);
        }

        return GetDescriptionAttributeText(property) ?? string.Empty;
    }

    /// <summary>
    /// Gets <see cref="DisplayAttribute.GroupName"/> as written (the key that groups properties) and as shown; null when
    /// the property has none.
    /// </summary>
    internal static (string Key, string Text)? GetGroupName(
        PropertyInfo property)
    {
        ArgumentNullException.ThrowIfNull(property);

        var display = GetAttribute<DisplayAttribute>(property);
        return string.IsNullOrEmpty(display?.GroupName)
            ? null
            : (display.GroupName, Resolve(display.GroupName, display.ResourceType));
    }

    /// <summary>
    /// Gets <see cref="DisplayAttribute.Order"/>, or <see cref="UnsetOrder"/> when it is not set.
    /// </summary>
    internal static int GetOrder(PropertyInfo property)
    {
        ArgumentNullException.ThrowIfNull(property);

        return GetAttribute<DisplayAttribute>(property)?.GetOrder() ?? UnsetOrder;
    }

    /// <summary>
    /// Tells whether <see cref="DisplayAttribute.AutoGenerateField"/> leaves the property out.
    /// </summary>
    internal static bool IsHidden(PropertyInfo property)
    {
        ArgumentNullException.ThrowIfNull(property);

        return GetAttribute<DisplayAttribute>(property)?.GetAutoGenerateField() == false;
    }

    /// <summary>
    /// Gets the class-level <see cref="DisplayNameAttribute.DisplayName"/> of a type, or empty.
    /// </summary>
    internal static string GetTypeLabel(Type type)
    {
        ArgumentNullException.ThrowIfNull(type);

        var attribute = Attribute.GetCustomAttribute(type, typeof(DisplayNameAttribute), inherit: true) as DisplayNameAttribute;
        return attribute?.DisplayName ?? string.Empty;
    }

    /// <summary>
    /// Resolves an attribute text. Without a resource type it is used as written. With one, it is read in the app's
    /// language through the type's static <c>ResourceManager</c> (also an internal one, as the resx designer makes it),
    /// else from a static string property named after the text; a text found in neither is shown as written, with one
    /// trace warning.
    /// </summary>
    internal static string Resolve(
        string text,
        Type? resourceType)
    {
        ArgumentNullException.ThrowIfNull(text);

        if (resourceType is null)
        {
            return text;
        }

        const BindingFlags staticMember = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        if (resourceType.GetProperty("ResourceManager", staticMember)?.GetValue(obj: null) is System.Resources.ResourceManager resourceManager &&
            TryGetString(resourceManager, text) is { } fromManager)
        {
            return fromManager;
        }

        var property = resourceType.GetProperty(text, staticMember);
        if (property?.PropertyType == typeof(string) &&
            property.GetIndexParameters().Length == 0 &&
            property.GetValue(obj: null) is string fromProperty)
        {
            return fromProperty;
        }

        if (ReportedMissingTexts.TryAdd($"{resourceType.FullName}|{text}", 0))
        {
            Trace.TraceWarning($"{nameof(ModelDisplay)}: the text '{text}' is not in {resourceType.FullName}; it is shown as written.");
        }

        return text;
    }

    private static string? TryGetString(
        System.Resources.ResourceManager resourceManager,
        string name)
    {
        try
        {
            return resourceManager.GetString(name, CultureManager.UiCulture);
        }
        catch (System.Resources.MissingManifestResourceException)
        {
            return null;
        }
        catch (System.Resources.MissingSatelliteAssemblyException)
        {
            return null;
        }
    }

    private static string? GetDescriptionAttributeText(PropertyInfo property)
    {
        // A derived description attribute (Atc's LocalizedDescription) reads its own resources, so it wins.
        var descriptions = Attribute.GetCustomAttributes(property, typeof(DescriptionAttribute), inherit: true)
            .OfType<DescriptionAttribute>()
            .ToList();
        var description = descriptions.Find(x => x.GetType() != typeof(DescriptionAttribute)) ?? descriptions.FirstOrDefault();
        return string.IsNullOrEmpty(description?.Description)
            ? null
            : description.Description;
    }

    private static T? GetAttribute<T>(PropertyInfo property)
        where T : Attribute
        => Attribute.GetCustomAttributes(property, typeof(T), inherit: true)
            .OfType<T>()
            .FirstOrDefault();
}