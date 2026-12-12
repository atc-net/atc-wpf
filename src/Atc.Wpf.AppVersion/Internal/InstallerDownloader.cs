namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// Downloads an installer to a folder of its own, checking its size and SHA-256 checksum while it streams.
/// </summary>
internal static class InstallerDownloader
{
    private const int BufferSize = 81920;
    private const string PartialExtension = ".partial";
    private static readonly Lazy<HttpClient> SharedHttpClient = new(() => AppVersionHttp.CreateClient(Timeout.InfiniteTimeSpan));

    /// <summary>
    /// Gets the HTTP client downloads use when none is given; the timeouts are the downloader's own.
    /// </summary>
    public static HttpClient DefaultHttpClient => SharedHttpClient.Value;

    /// <summary>
    /// Tells whether a file can be run as an installer: an <c>.msi</c> or an <c>.exe</c>.
    /// </summary>
    /// <param name="asset">The file.</param>
    /// <returns><see langword="true"/> for an installer.</returns>
    public static bool IsInstallable(ApplicationReleaseAsset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);

        var extension = Path.GetExtension(asset.Name);
        return extension.Equals(".msi", StringComparison.OrdinalIgnoreCase) ||
               extension.Equals(".exe", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Tells whether a file can be downloaded in the app: the provider fetches it, or it has an <c>https</c> link (plain
    /// <c>http</c> only from this computer).
    /// </summary>
    /// <param name="provider">The provider of the release.</param>
    /// <param name="asset">The file.</param>
    /// <returns><see langword="true"/> when it can be downloaded.</returns>
    public static bool CanFetch(
        IApplicationUpdateProvider? provider,
        ApplicationReleaseAsset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);

        return GetAssetSource(provider, asset) is not null ||
               AppVersionHttp.IsTrustedSource(asset.DownloadUrl);
    }

    /// <summary>
    /// Gets the provider as the source that fetches a file itself; <see langword="null"/> when the file is downloaded
    /// through its link: the provider is no <see cref="IApplicationReleaseAssetSource"/>, or it fetches only other
    /// files (<see cref="ISelectiveReleaseAssetSource"/>).
    /// </summary>
    /// <param name="provider">The provider of the release.</param>
    /// <param name="asset">The file.</param>
    /// <returns>The source; <see langword="null"/> for a download through the link.</returns>
    public static IApplicationReleaseAssetSource? GetAssetSource(
        IApplicationUpdateProvider? provider,
        ApplicationReleaseAsset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);

        if (provider is not IApplicationReleaseAssetSource source)
        {
            return null;
        }

        return provider is not ISelectiveReleaseAssetSource selective || selective.FetchesItself(asset)
            ? source
            : null;
    }

    /// <summary>
    /// Gets the folder a version's installer is downloaded to: a folder per application and version.
    /// </summary>
    /// <param name="downloadFolder">The download folder of the options; <see langword="null"/> for the temporary folder.</param>
    /// <param name="applicationName">The application's name.</param>
    /// <param name="version">The version.</param>
    /// <returns>The full path of the folder.</returns>
    public static string GetVersionFolder(
        string? downloadFolder,
        string applicationName,
        ApplicationVersion version)
    {
        var root = string.IsNullOrWhiteSpace(downloadFolder)
            ? Path.Combine(Path.GetTempPath(), "Atc.Wpf.AppVersion")
            : downloadFolder.Trim();

        return Path.GetFullPath(Path.Combine(root, ToFolderName(applicationName), ToFolderName(version.ToString())));
    }

    /// <summary>
    /// Downloads the file of a release to a folder, checking it against the size and checksum the release publishes.
    /// </summary>
    /// <param name="request">What to download and how.</param>
    /// <param name="progress">Called after every read with the bytes received and the total, when known.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The downloaded file and its checksum.</returns>
    /// <exception cref="InvalidDataException">
    /// The file does not match the release, its name is not valid, or it is not signed by a trusted signer.
    /// </exception>
    /// <exception cref="TimeoutException">The server did not answer, or stopped sending, in time.</exception>
    public static async Task<InstallerDownloadResult> DownloadAsync(
        InstallerDownloadRequest request,
        Action<long, long?> progress,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(progress);

        var asset = request.Asset;
        var path = GetFilePath(request.Folder, asset.Name);
        var expected = ParseSha256(asset.Sha256);

        if (expected is null && request.RequireChecksum)
        {
            throw new InvalidDataException(Translations.NoChecksumPublished);
        }

        Directory.CreateDirectory(request.Folder);

        if (expected is not null &&
            TryReuse(path, asset.Size, expected) is { } reused)
        {
            ThrowIfNotTrusted(request, path);
            progress(reused, reused);
            return new InstallerDownloadResult(path, expected, reused);
        }

        var partialPath = path + PartialExtension;

        try
        {
            var (checksum, received) = await CopyToFileAsync(request, partialPath, progress, cancellationToken).ConfigureAwait(false);

            if (expected is not null &&
                !CryptographicOperations.FixedTimeEquals(checksum, expected))
            {
                throw new InvalidDataException(Translations.DownloadDoesNotMatch);
            }

            File.Move(partialPath, path, overwrite: true);
            ThrowIfNotTrusted(request, path);
            return new InstallerDownloadResult(path, checksum, received);
        }
        catch
        {
            TryDeleteFile(partialPath);
            throw;
        }
    }

    /// <summary>
    /// Deletes the folders of other versions of the application, next to a version's folder. Only folders whose
    /// names are versions are deleted.
    /// </summary>
    /// <param name="versionFolder">The folder of the version to keep.</param>
    /// <returns>The folders that could not be deleted.</returns>
    public static IReadOnlyList<string> DeleteOtherVersions(
        string versionFolder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(versionFolder);

        var applicationFolder = Path.GetDirectoryName(Path.GetFullPath(versionFolder));
        var notDeleted = new List<string>();

        if (applicationFolder is null ||
            !Directory.Exists(applicationFolder))
        {
            return notDeleted;
        }

        foreach (var folder in Directory.EnumerateDirectories(applicationFolder))
        {
            if (string.Equals(Path.GetFullPath(folder), Path.GetFullPath(versionFolder), StringComparison.OrdinalIgnoreCase) ||
                !ApplicationVersion.TryParse(Path.GetFileName(folder), out _))
            {
                continue;
            }

            try
            {
                Directory.Delete(folder, recursive: true);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                notDeleted.Add(folder);
            }
        }

        return notDeleted;
    }

    /// <summary>
    /// Reads the SHA-256 checksum of a file.
    /// </summary>
    /// <param name="path">The file.</param>
    /// <returns>The checksum.</returns>
    public static byte[] ComputeSha256(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize);
        return SHA256.HashData(stream);
    }

    /// <summary>
    /// Reads a checksum written as 64 hexadecimal digits, optionally with a <c>sha256:</c> prefix.
    /// </summary>
    /// <param name="text">The checksum text.</param>
    /// <returns>The checksum; <see langword="null"/> when there is none.</returns>
    /// <exception cref="InvalidDataException">The text is not a SHA-256 checksum.</exception>
    public static byte[]? ParseSha256(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var hex = text.Trim();
        if (hex.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase))
        {
            hex = hex["sha256:".Length..];
        }

        try
        {
            var bytes = Convert.FromHexString(hex);
            if (bytes.Length == SHA256.HashSizeInBytes)
            {
                return bytes;
            }
        }
        catch (FormatException)
        {
            // Not hexadecimal: reported below.
        }

        throw new InvalidDataException(Translations.DownloadDoesNotMatch);
    }

    /// <summary>
    /// Gets the path of an installer in a folder; only a plain file name is taken.
    /// </summary>
    /// <param name="folder">The folder.</param>
    /// <param name="name">The installer's name.</param>
    /// <returns>The installer's full path in the folder.</returns>
    /// <exception cref="InvalidDataException">The name is not a plain file name.</exception>
    internal static string GetFilePath(
        string folder,
        string name)
    {
        var fileName = Path.GetFileName(name.Trim());

        if (fileName.Length == 0 ||
            fileName is "." or ".." ||
            fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 ||
            !string.Equals(fileName, name.Trim(), StringComparison.Ordinal))
        {
            throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, Translations.InvalidInstallerName1, name));
        }

        var fullFolder = Path.GetFullPath(folder);
        var path = Path.GetFullPath(Path.Combine(fullFolder, fileName));

        // TrimEndingDirectorySeparator keeps a root's separator ("D:\"), as GetDirectoryName gives it.
        if (!string.Equals(Path.GetDirectoryName(path), Path.TrimEndingDirectorySeparator(fullFolder), StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, Translations.InvalidInstallerName1, name));
        }

        return path;
    }

    /// <summary>
    /// Refuses, and deletes, an installer that is not signed by a trusted signer, when the application names any.
    /// </summary>
    /// <param name="request">The download with the trusted signers.</param>
    /// <param name="path">The downloaded installer.</param>
    /// <exception cref="InvalidDataException">The installer is not signed by a trusted signer.</exception>
    private static void ThrowIfNotTrusted(
        InstallerDownloadRequest request,
        string path)
    {
        if (!InstallerSignatureVerifier.IsRequired(request.TrustedSignerThumbprints) ||
            InstallerSignatureVerifier.Verify(path, request.TrustedSignerThumbprints) is not { } reason)
        {
            return;
        }

        TryDeleteFile(path);
        throw new InvalidDataException($"{Translations.InstallerNotTrusted} ({reason})");
    }

    private static long? TryReuse(
        string path,
        long? size,
        byte[] expected)
    {
        try
        {
            var file = new FileInfo(path);
            if (!file.Exists ||
                (size is { } bytes && file.Length != bytes))
            {
                return null;
            }

            return CryptographicOperations.FixedTimeEquals(ComputeSha256(path), expected)
                ? file.Length
                : null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static async Task<(byte[] Checksum, long Received)> CopyToFileAsync(
        InstallerDownloadRequest request,
        string partialPath,
        Action<long, long?> progress,
        CancellationToken cancellationToken)
    {
        var content = await OpenAsync(request, cancellationToken).ConfigureAwait(false);
        await using var contentDisposal = content.ConfigureAwait(false);

        var total = content.Length ?? request.Asset.Size;
        progress(0, total);

        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        using var idle = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var buffer = new byte[BufferSize];
        long received = 0;

        var file = new FileStream(partialPath, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, useAsync: true);
        await using (file.ConfigureAwait(false))
        {
            while (true)
            {
                idle.CancelAfter(request.IdleTimeout);

                int read;

                try
                {
                    read = await content.Content.ReadAsync(buffer, idle.Token).ConfigureAwait(false);
                }
                catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
                {
                    throw new TimeoutException(Translations.DownloadStalled, ex);
                }

                if (read == 0)
                {
                    break;
                }

                hash.AppendData(buffer, 0, read);
                await file.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                received += read;
                progress(received, total);
            }
        }

        if ((request.Asset.Size is { } size && size != received) ||
            (content.Length is { } length && length != received))
        {
            throw new InvalidDataException(Translations.DownloadDoesNotMatch);
        }

        return (hash.GetHashAndReset(), received);
    }

    private static async Task<ApplicationReleaseAssetContent> OpenAsync(
        InstallerDownloadRequest request,
        CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(request.ResponseTimeout);

        try
        {
            if (GetAssetSource(request.Provider, request.Asset) is { } source)
            {
                return await source.OpenReadAsync(request.Asset, timeout.Token).ConfigureAwait(false);
            }

            if (!AppVersionHttp.IsTrustedSource(request.Asset.DownloadUrl))
            {
                throw new InvalidDataException(string.Format(CultureInfo.CurrentCulture, Translations.InvalidInstallerName1, request.Asset.Name));
            }

            return await OpenUrlAsync(request.HttpClient, request.Asset.DownloadUrl!, timeout.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException(Translations.DownloadTimedOut, ex);
        }
    }

    [SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "The response is handed to the stream, which disposes it.")]
    private static async Task<ApplicationReleaseAssetContent> OpenUrlAsync(
        HttpClient httpClient,
        Uri url,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/octet-stream"));
        request.Headers.UserAgent.Add(new ProductInfoHeaderValue(EntryAssemblyInfo.GetUserAgentProduct(), productVersion: null));

        var response = await httpClient
            .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
            .ConfigureAwait(false);

        try
        {
            response.EnsureSuccessStatusCode();

            var stream = await response.Content
                .ReadAsStreamAsync(cancellationToken)
                .ConfigureAwait(false);

            return new ApplicationReleaseAssetContent(stream, response.Content.Headers.ContentLength, response);
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }

    private static string ToFolderName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safe = new string(name.Trim().Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim('.', ' ');

        return safe.Length == 0
            ? "Application"
            : safe;
    }

    private static void TryDeleteFile(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A partial file left behind is overwritten by the next download.
        }
    }
}