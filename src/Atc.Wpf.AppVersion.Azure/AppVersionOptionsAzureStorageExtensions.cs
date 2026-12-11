namespace Atc.Wpf.AppVersion;

/// <summary>
/// Uses an Azure Storage blob container as the provider of <see cref="AppVersionOptions"/>
/// (<see cref="Azure.AzureStorageApplicationUpdateProvider"/>).
/// </summary>
/// <remarks>
/// The installer blobs have no public link, so the update dialog downloads the installer in the app, with
/// progress, under the default <see cref="UpdateAction.DownloadInstaller"/> as under
/// <see cref="UpdateAction.DownloadAndInstall"/>.
/// </remarks>
public static class AppVersionOptionsAzureStorageExtensions
{
    /// <summary>
    /// Uses a blob container, with the credentials of the client, as the provider.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="container">The container with the releases.</param>
    /// <param name="productFolder">The application's folder in the container, e.g. <c>my-app</c>; <see langword="null"/> for the root.</param>
    /// <returns>The options, for chaining.</returns>
    public static AppVersionOptions UseAzureStorage(
        this AppVersionOptions options,
        BlobContainerClient container,
        string? productFolder = null)
    {
        ArgumentNullException.ThrowIfNull(options);

        options.Provider = new Azure.AzureStorageApplicationUpdateProvider(container, productFolder);
        return options;
    }

    /// <summary>
    /// Uses a blob container that anyone can read, or a container URL with a SAS token, as the provider.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="containerUri">
    /// The container's URL, e.g. <c>https://account.blob.core.windows.net/app-releases</c>, with a SAS token in the
    /// query when the container is private.
    /// </param>
    /// <param name="productFolder">The application's folder in the container; <see langword="null"/> for the root.</param>
    /// <returns>The options, for chaining.</returns>
    public static AppVersionOptions UseAzureStorage(
        this AppVersionOptions options,
        Uri containerUri,
        string? productFolder = null)
    {
        ArgumentNullException.ThrowIfNull(containerUri);

        return options.UseAzureStorage(new BlobContainerClient(containerUri), productFolder);
    }

    /// <summary>
    /// Uses a blob container read with a Microsoft Entra ID token as the provider, e.g. with a credential from
    /// <c>Azure.Identity</c>.
    /// </summary>
    /// <param name="options">The options.</param>
    /// <param name="containerUri">The container's URL, e.g. <c>https://account.blob.core.windows.net/app-releases</c>.</param>
    /// <param name="credential">The credential; it needs read access to the blobs (Storage Blob Data Reader).</param>
    /// <param name="productFolder">The application's folder in the container; <see langword="null"/> for the root.</param>
    /// <returns>The options, for chaining.</returns>
    public static AppVersionOptions UseAzureStorage(
        this AppVersionOptions options,
        Uri containerUri,
        TokenCredential credential,
        string? productFolder = null)
    {
        ArgumentNullException.ThrowIfNull(containerUri);
        ArgumentNullException.ThrowIfNull(credential);

        return options.UseAzureStorage(new BlobContainerClient(containerUri, credential), productFolder);
    }

    /// <summary>
    /// Uses a blob container of a storage account given by its connection string as the provider.
    /// </summary>
    /// <remarks>
    /// Meant for release tools, tests and the Azurite emulator, not for an application that ships to users: a
    /// connection string with an <c>AccountKey</c> can read and write the whole storage account, and anyone with the
    /// application can read it and replace the releases every client installs. In a shipped client use a container
    /// URL with a read-only SAS (<c>sp=rl</c>), a public container, or a <see cref="TokenCredential"/> with the Storage
    /// Blob Data Reader role; a connection string that holds a read-only <c>SharedAccessSignature</c> is safe too.
    /// </remarks>
    /// <param name="options">The options.</param>
    /// <param name="connectionString">The storage account's connection string.</param>
    /// <param name="containerName">The container with the releases, e.g. <c>app-releases</c>.</param>
    /// <param name="productFolder">The application's folder in the container; <see langword="null"/> for the root.</param>
    /// <returns>The options, for chaining.</returns>
    public static AppVersionOptions UseAzureStorage(
        this AppVersionOptions options,
        string connectionString,
        string containerName,
        string? productFolder = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        ArgumentException.ThrowIfNullOrWhiteSpace(containerName);

        return options.UseAzureStorage(new BlobContainerClient(connectionString, containerName), productFolder);
    }
}