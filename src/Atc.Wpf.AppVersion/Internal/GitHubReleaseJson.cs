namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// Reads releases from the JSON the GitHub REST API returns for <c>/releases/latest</c> (one release) and
/// <c>/releases</c> (an array of releases).
/// </summary>
internal static class GitHubReleaseJson
{
    /// <summary>
    /// Returns the newest release in <paramref name="json"/> (one release or an array). Drafts, tags that are not
    /// versions and, unless <paramref name="includePrereleases"/> is set, prereleases are skipped.
    /// </summary>
    public static ApplicationRelease? ParseLatest(
        string json,
        bool includePrereleases)
    {
        ArgumentNullException.ThrowIfNull(json);

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        IEnumerable<JsonElement> elements = root.ValueKind == JsonValueKind.Array
            ? root.EnumerateArray()
            : [root];

        ApplicationRelease? latest = null;

        foreach (var element in elements)
        {
            var release = TryRead(element, includePrereleases);
            if (release is not null &&
                (latest is null || release.Version > latest.Version))
            {
                latest = release;
            }
        }

        return latest;
    }

    private static ApplicationRelease? TryRead(
        JsonElement element,
        bool includePrereleases)
    {
        if (element.ValueKind != JsonValueKind.Object ||
            GetBoolean(element, "draft") ||
            !ApplicationVersion.TryParse(GetString(element, "tag_name"), out var version))
        {
            return null;
        }

        var isPrerelease = GetBoolean(element, "prerelease") || version.IsPrerelease;
        if (isPrerelease && !includePrereleases)
        {
            return null;
        }

        return new ApplicationRelease(
            version,
            GetDate(element, "published_at"),
            GetString(element, "body"),
            GetUri(element, "html_url"),
            ReadAssets(element));
    }

    private static List<ApplicationReleaseAsset> ReadAssets(JsonElement element)
    {
        var assets = new List<ApplicationReleaseAsset>();

        if (!element.TryGetProperty("assets", out var array) ||
            array.ValueKind != JsonValueKind.Array)
        {
            return assets;
        }

        foreach (var asset in array.EnumerateArray())
        {
            var name = GetString(asset, "name");
            if (string.IsNullOrWhiteSpace(name))
            {
                continue;
            }

            long? size = asset.TryGetProperty("size", out var sizeElement) && sizeElement.ValueKind == JsonValueKind.Number && sizeElement.TryGetInt64(out var bytes) ? bytes : null;

            // "url" is the asset in the REST API, where the provider fetches it with a token (a private repository).
            assets.Add(new ApplicationReleaseAsset(name, GetUri(asset, "browser_download_url"), size)
            {
                Sha256 = GetSha256(asset),
                Location = GetUri(asset, "url")?.AbsoluteUri,
            });
        }

        return assets;
    }

    /// <summary>
    /// Reads an asset's <c>digest</c> (<c>sha256:</c> followed by 64 hexadecimal digits), which GitHub publishes for
    /// every release asset; other algorithms are left out.
    /// </summary>
    private static string? GetSha256(JsonElement asset)
    {
        const string prefix = "sha256:";
        var digest = GetString(asset, "digest");

        if (digest is null ||
            !digest.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
            digest.Length != prefix.Length + 64)
        {
            return null;
        }

        return digest[prefix.Length..];
    }

    private static string? GetString(
        JsonElement element,
        string name)
        => element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static bool GetBoolean(
        JsonElement element,
        string name)
        => element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.True;

    private static DateTimeOffset? GetDate(
        JsonElement element,
        string name)
        => DateTimeOffset.TryParse(GetString(element, name), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var date)
            ? date
            : null;

    private static Uri? GetUri(
        JsonElement element,
        string name)
        => Uri.TryCreate(GetString(element, name), UriKind.Absolute, out var uri) && AppVersionHttp.IsWebLink(uri)
            ? uri
            : null;
}