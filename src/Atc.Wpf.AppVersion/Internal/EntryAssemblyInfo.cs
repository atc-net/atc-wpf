namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// Reads the application's name, version, description and copyright from the entry assembly.
/// </summary>
internal static class EntryAssemblyInfo
{
    public static Assembly? EntryAssembly => Assembly.GetEntryAssembly();

    public static ApplicationVersion GetVersion(Assembly? assembly)
    {
        if (assembly is null)
        {
            return ApplicationVersion.Zero;
        }

        var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (ApplicationVersion.TryParse(informational, out var version))
        {
            return version;
        }

        var assemblyVersion = assembly.GetName().Version;
        return assemblyVersion is null
            ? ApplicationVersion.Zero
            : ApplicationVersion.FromVersion(assemblyVersion);
    }

    public static string GetProductName(Assembly? assembly)
        => FirstNonEmpty(
               assembly?.GetCustomAttribute<AssemblyProductAttribute>()?.Product,
               assembly?.GetCustomAttribute<AssemblyTitleAttribute>()?.Title,
               assembly?.GetName().Name)
           ?? "Application";

    public static string? GetDescription(Assembly? assembly)
        => FirstNonEmpty(assembly?.GetCustomAttribute<AssemblyDescriptionAttribute>()?.Description);

    public static string? GetCopyright(Assembly? assembly)
        => FirstNonEmpty(assembly?.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright);

    private static string? FirstNonEmpty(params string?[] values)
        => values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value))?.Trim();
}