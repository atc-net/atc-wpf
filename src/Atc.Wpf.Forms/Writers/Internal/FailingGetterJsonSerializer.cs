namespace Atc.Wpf.Forms.Writers.Internal;

/// <summary>
/// Serializes a model for the writer, leaving out each property whose getter throws (a model that is not ready, a
/// computed value that fails), with a trace warning, as <see cref="Extractors.ModelToLabelControlExtractor"/> leaves it
/// out of the form. The other properties keep their own settings, such as an ignore condition.
/// </summary>
internal static class FailingGetterJsonSerializer
{
    /// <summary>
    /// Serializes the instance with a copy of the options; the options given are not changed, and stay open for changes.
    /// </summary>
    /// <param name="instance">The model.</param>
    /// <param name="options">The options to copy.</param>
    /// <typeparam name="T">The model type.</typeparam>
    /// <returns>The JSON, and the copy of the options it was written with, to read it back with.</returns>
    public static (string Json, JsonSerializerOptions Options) Serialize<T>(
        T instance,
        JsonSerializerOptions options)
    {
        var leftOut = new HashSet<(Type Type, string Member)>();

        while (true)
        {
            var copy = new JsonSerializerOptions(options);
            var resolver = copy.TypeInfoResolver ?? new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver();
            copy.TypeInfoResolver = System.Text.Json.Serialization.Metadata.JsonTypeInfoResolver.WithAddedModifier(
                resolver,
                typeInfo => Modify(typeInfo, leftOut));

            try
            {
                return (JsonSerializer.Serialize(instance, copy), copy);
            }
            catch (GetterFailedException ex) when (leftOut.Add(ex.Property))
            {
                Trace.TraceWarning($"LabelControlsFormToModelWriter is leaving out a property whose getter threw: {ex.Property.Type.Name}.{ex.Property.Member}: {ex.InnerException?.Message}");
            }
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Any failure of an app's getter leaves its property out, as the form does.")]
    private static void Modify(
        System.Text.Json.Serialization.Metadata.JsonTypeInfo typeInfo,
        HashSet<(Type Type, string Member)> leftOut)
    {
        if (typeInfo.Kind != System.Text.Json.Serialization.Metadata.JsonTypeInfoKind.Object)
        {
            return;
        }

        foreach (var property in typeInfo.Properties)
        {
            var get = property.Get;
            if (get is null)
            {
                continue;
            }

            var key = (typeInfo.Type, (property.AttributeProvider as MemberInfo)?.Name ?? property.Name);

            if (leftOut.Contains(key))
            {
                // Only this property's ignore setting changes; its getter is not called again.
                var fallback = property.PropertyType.IsValueType
                    ? Activator.CreateInstance(property.PropertyType)
                    : null;
                property.Get = _ => fallback;
                property.ShouldSerialize = static (_, _) => false;
                continue;
            }

            property.Get = owner =>
            {
                try
                {
                    return get(owner);
                }
                catch (Exception ex)
                {
                    throw new GetterFailedException(
                        key,
                        ex is TargetInvocationException { InnerException: { } inner } ? inner : ex);
                }
            };
        }
    }

    [SuppressMessage("Design", "CA1032:Implement standard exception constructors", Justification = "Private; made only here.")]
    [SuppressMessage("Major Code Smell", "S3871:Exception types should be public", Justification = "Private; caught only here.")]
    [SuppressMessage("Design", "CA1064:Exceptions should be public", Justification = "Private; caught only here.")]
    private sealed class GetterFailedException(
        (Type Type, string Member) property,
        Exception innerException)
        : Exception(innerException.Message, innerException)
    {
        public (Type Type, string Member) Property { get; } = property;
    }
}