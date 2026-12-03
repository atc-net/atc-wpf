namespace Atc.Wpf.Controls.Tests.TestSupport;

/// <summary>Every built-in icon, read from the category classes in <c>Atc.Wpf.Controls.Icons</c>.</summary>
public static class BuiltInIcons
{
    /// <summary>Gets the category classes (<see cref="ActionIcons"/>, <see cref="NavigationIcons"/>, …).</summary>
    /// <returns>The static classes whose names end with <c>Icons</c>.</returns>
    public static IReadOnlyList<Type> CategoryTypes()
        => typeof(IconGeometries).Assembly
            .GetExportedTypes()
            .Where(t => string.Equals(t.Namespace, typeof(IconGeometries).Namespace, StringComparison.Ordinal) &&
                        t.IsAbstract && t.IsSealed &&
                        t.Name.EndsWith("Icons", StringComparison.Ordinal))
            .ToList();

    /// <summary>Gets every built-in icon.</summary>
    /// <returns>Each icon's category class, name and drawing.</returns>
    public static IReadOnlyList<(string Category, string Name, Geometry Icon)> All()
        => CategoryTypes()
            .SelectMany(t => t
                .GetProperties(BindingFlags.Public | BindingFlags.Static)
                .Where(p => p.PropertyType == typeof(Geometry))
                .Select(p => (t.Name, p.Name, (Geometry)p.GetValue(obj: null)!)))
            .ToList();
}