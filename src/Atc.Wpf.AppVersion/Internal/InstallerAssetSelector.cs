namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// Picks the installer among a release's assets.
/// </summary>
internal static class InstallerAssetSelector
{
    private static readonly TimeSpan MatchTimeout = TimeSpan.FromSeconds(1);

    /// <summary>
    /// Returns the asset whose name matches <paramref name="pattern"/> (<c>*</c> and <c>?</c> wildcards,
    /// case-insensitive); without a pattern the only <c>.msi</c>, else the only <c>.exe</c>; else <see langword="null"/>.
    /// </summary>
    public static ApplicationReleaseAsset? Select(
        IReadOnlyList<ApplicationReleaseAsset> assets,
        string? pattern)
    {
        ArgumentNullException.ThrowIfNull(assets);

        if (!string.IsNullOrWhiteSpace(pattern))
        {
            var regex = CreateRegex(pattern.Trim());
            return assets.FirstOrDefault(asset => regex.IsMatch(asset.Name));
        }

        return SingleWithExtension(assets, ".msi")
               ?? SingleWithExtension(assets, ".exe");
    }

    private static ApplicationReleaseAsset? SingleWithExtension(
        IReadOnlyList<ApplicationReleaseAsset> assets,
        string extension)
    {
        var matches = assets
            .Where(asset => asset.Name.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
            .Take(2)
            .ToList();

        return matches.Count == 1
            ? matches[0]
            : null;
    }

    private static Regex CreateRegex(string pattern)
    {
        var builder = new StringBuilder("^");

        foreach (var c in pattern)
        {
            builder.Append(c switch
            {
                '*' => ".*",
                '?' => ".",
                _ => Regex.Escape(c.ToString()),
            });
        }

        builder.Append('$');

        return new Regex(
            builder.ToString(),
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
            MatchTimeout);
    }
}