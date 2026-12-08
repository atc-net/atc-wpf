namespace Atc.Wpf.AppVersion.Azure.Internal;

/// <summary>
/// Reads a <c>latest.json</c>: the latest release of a product in a blob container.
/// </summary>
/// <remarks>
/// <code>
/// {
///   "version": "1.4.0",
///   "publishedAt": "2026-12-01T10:00:00Z",
///   "releaseNotes": "...",
///   "releasePageUrl": "https://...",
///   "msiFileName": "my-app/1.4.0-abcd1234/my-app.msi", "msiSha256": "...", "msiSize": 1234,
///   "exeFileName": "...", "zipFileName": "...",
///   "assets": [ { "name": "...", "path": "my-app/1.4.0/setup.exe", "size": 1234, "sha256": "..." } ]
/// }
/// </code>
/// Property names are read without case. A file name with a folder is the blob's path in the container; a file name
/// without one is the blob next to <c>latest.json</c>.
/// </remarks>
internal static class LatestReleaseJson
{
    private static readonly string[] FileKinds = ["msi", "exe", "zip"];

    /// <summary>
    /// Reads the release.
    /// </summary>
    /// <param name="json">The content of <c>latest.json</c>.</param>
    /// <param name="folder">The folder of <c>latest.json</c> in the container; empty at its root.</param>
    /// <param name="includePrereleases">Whether a prerelease is returned.</param>
    /// <returns>The release; <see langword="null"/> for a prerelease when prereleases are not included.</returns>
    /// <exception cref="InvalidDataException">The JSON has no version, or is not an object.</exception>
    public static ApplicationRelease? Parse(
        string json,
        string folder,
        bool includePrereleases)
    {
        ArgumentNullException.ThrowIfNull(json);
        ArgumentNullException.ThrowIfNull(folder);

        JsonDocument document;

        try
        {
            document = JsonDocument.Parse(json);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"latest.json is not valid JSON: {ex.Message}", ex);
        }

        using (document)
        {
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !ApplicationVersion.TryParse(GetString(root, "version"), out var version))
            {
                throw new InvalidDataException("latest.json has no version, e.g. \"version\": \"1.4.0\".");
            }

            if (version.IsPrerelease && !includePrereleases)
            {
                return null;
            }

            return new ApplicationRelease(
                version,
                GetDate(root, "publishedAt"),
                GetString(root, "releaseNotes"),
                GetWebUri(root, "releasePageUrl"),
                ReadAssets(root, folder));
        }
    }

    /// <summary>
    /// Gets the path of a blob: a name with a folder as it is, a name without one next to <c>latest.json</c>.
    /// </summary>
    /// <param name="fileName">The file name from <c>latest.json</c>.</param>
    /// <param name="folder">The folder of <c>latest.json</c>.</param>
    /// <returns>The blob's path in the container.</returns>
    public static string ToBlobPath(
        string fileName,
        string folder)
    {
        var name = fileName.Trim().Replace('\\', '/').TrimStart('/');

        return name.Contains('/', StringComparison.Ordinal) || folder.Length == 0
            ? name
            : folder + "/" + name;
    }

    private static List<ApplicationReleaseAsset> ReadAssets(
        JsonElement root,
        string folder)
    {
        var assets = new List<ApplicationReleaseAsset>();

        foreach (var kind in FileKinds)
        {
            var fileName = GetString(root, kind + "FileName");
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                assets.Add(CreateAsset(name: null, fileName, GetLong(root, kind + "Size"), GetString(root, kind + "Sha256"), folder));
            }
        }

        if (TryGetProperty(root, "assets", out var array) &&
            array.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in array.EnumerateArray())
            {
                var path = item.ValueKind == JsonValueKind.Object
                    ? GetString(item, "path") ?? GetString(item, "fileName")
                    : null;

                if (!string.IsNullOrWhiteSpace(path))
                {
                    assets.Add(CreateAsset(GetString(item, "name"), path, GetLong(item, "size"), GetString(item, "sha256"), folder));
                }
            }
        }

        return assets;
    }

    private static ApplicationReleaseAsset CreateAsset(
        string? name,
        string fileName,
        long? size,
        string? sha256,
        string folder)
    {
        var path = ToBlobPath(fileName, folder);
        var assetName = string.IsNullOrWhiteSpace(name)
            ? path[(path.LastIndexOf('/') + 1)..]
            : name.Trim();

        return new ApplicationReleaseAsset(assetName, DownloadUrl: null, size)
        {
            Sha256 = string.IsNullOrWhiteSpace(sha256) ? null : sha256.Trim(),
            Location = path,
        };
    }

    private static bool TryGetProperty(
        JsonElement element,
        string name,
        out JsonElement value)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (property.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }

        value = default;
        return false;
    }

    private static string? GetString(
        JsonElement element,
        string name)
        => TryGetProperty(element, name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static long? GetLong(
        JsonElement element,
        string name)
    {
        if (!TryGetProperty(element, name, out var value))
        {
            return null;
        }

        if (value.ValueKind == JsonValueKind.Number &&
            value.TryGetInt64(out var number))
        {
            return number;
        }

        if (value.ValueKind == JsonValueKind.String &&
            long.TryParse(value.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out number))
        {
            return number;
        }

        return null;
    }

    private static DateTimeOffset? GetDate(
        JsonElement element,
        string name)
        => DateTimeOffset.TryParse(GetString(element, name), CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var date)
            ? date
            : null;

    private static Uri? GetWebUri(
        JsonElement element,
        string name)
        => Uri.TryCreate(GetString(element, name), UriKind.Absolute, out var uri) &&
           (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            ? uri
            : null;
}