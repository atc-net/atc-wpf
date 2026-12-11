# ☁️ Atc.Wpf.AppVersion.Azure

An Azure Storage provider for [Atc.Wpf.AppVersion](../Atc.Wpf.AppVersion/Readme.md): the update check reads a
`latest.json` from a blob container, and the installer is downloaded in the app from the container, which can stay
private.

## 🔍 Overview

| Type | What it is |
|---|---|
| `AzureStorageApplicationUpdateProvider` | Reads `latest.json` in the product's folder of a blob container and fetches the release's files from the container (`IApplicationReleaseAssetSource`). |
| `UseAzureStorage` | Extensions of `AppVersionOptions` that set the provider from a `BlobContainerClient`, a container URL (public or with a SAS token), a URL with a `TokenCredential`, or a connection string. |

The package depends on `Azure.Storage.Blobs` only. Add `Azure.Identity` to the application for a
`DefaultAzureCredential` or another `TokenCredential`.

## 📍 Namespace

```csharp
using Atc.Wpf.AppVersion;        // UseAzureStorage
using Atc.Wpf.AppVersion.Azure;  // AzureStorageApplicationUpdateProvider
```

## 🚀 Usage

### With a Microsoft Entra ID credential

```csharp
services.AddAtcAppVersion(options =>
{
    options.UseAzureStorage(
        new Uri("https://myaccount.blob.core.windows.net/app-releases"),
        new DefaultAzureCredential(),
        productFolder: "my-app");
    options.InstallerArguments.Add("/passive");
    options.About.ApplicationName = "My App";
});
```

The credential needs read access to the blobs (the Storage Blob Data Reader role on the container).

### With a SAS URL, a public container or a connection string

```csharp
options.UseAzureStorage(new Uri("https://myaccount.blob.core.windows.net/app-releases?sv=...&sp=rl&sig=..."), "my-app");
options.UseAzureStorage(new Uri("https://myaccount.blob.core.windows.net/app-releases"), "my-app");   // public read access
options.UseAzureStorage(blobContainerClient, "my-app");   // a client with your own options
options.UseAzureStorage(connectionString, "app-releases", "my-app");   // tools and tests only, see below
```

> **Never ship an account key.** Everything in an application that ships to users can be read by them. A storage
> account connection string with an `AccountKey` can read and write the whole account: anyone with the app could
> replace `latest.json`, the installer and its checksum, and every client would run that installer. In a client that
> ships, use a container SAS that can only read and list (`sp=rl`, on the container, with an expiry you renew with
> releases), a public container, or a Microsoft Entra ID credential with the Storage Blob Data Reader role. Keep the
> connection string overload for release tools, tests and Azurite; a connection string with a read-only
> `SharedAccessSignature` instead of an `AccountKey` is safe too.

### What the release pipeline uploads

```text
app-releases/                                 the container
└── my-app/                                   the product's folder
    ├── latest.json                           the latest release
    └── 1.4.0-abcd1234/
        ├── my-app.msi
        └── my-app.zip
```

`my-app/latest.json`:

```json
{
  "version": "1.4.0",
  "publishedAt": "2026-12-01T10:00:00Z",
  "releaseNotes": "## New\n* Something",
  "msiFileName": "my-app/1.4.0-abcd1234/my-app.msi",
  "msiSha256": "4f6c0e...e1",
  "msiSize": 41234567,
  "zipFileName": "my-app/1.4.0-abcd1234/my-app.zip"
}
```

| Property | Required | Description |
|---|---|---|
| `version` | yes | The release's version, e.g. `1.4.0` or `1.5.0-beta.1` (a prerelease is offered only with `IncludePrereleases`) |
| `publishedAt` | no | When the release was published |
| `releaseNotes` | no | Markdown shown in the Check for updates dialog |
| `releasePageUrl` | no | A web page for the release (http or https) |
| `msiFileName` / `exeFileName` / `zipFileName` | no | The release's files; a name with a folder is the blob's path in the container, a name without one is the blob next to `latest.json` |
| `msiSha256` / `exeSha256` / `zipSha256` | no | The file's SHA-256 checksum in hex (`sha256:` in front is allowed); the download is checked against it |
| `msiSize` / `exeSize` / `zipSize` | no | The file's size in bytes |
| `assets` | no | More files: `[ { "name": "...", "path": "...", "size": 1234, "sha256": "..." } ]` |

Property names are read without case. With a PowerShell step in the pipeline:

```powershell
$sha256 = (Get-FileHash -Algorithm SHA256 $msiPath).Hash
@{
    version     = $version
    publishedAt = (Get-Date).ToUniversalTime().ToString("o")
    msiFileName = "$product/$version-$shortSha/$product.msi"
    msiSha256   = $sha256
} | ConvertTo-Json | Set-Content latest.json
```

## ⚙️ Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `Container` | `BlobContainerClient` | (constructor) | The container with the releases |
| `ProductFolder` | `string` | empty | The application's folder in the container; empty for the root |
| `LatestBlobPath` | `string` | `latest.json` | The blob that describes the latest release, e.g. `my-app/latest.json` |

Another name than `latest.json` (`DefaultLatestBlobName`), e.g. a channel of its own, goes to the constructor:
`options.Provider = new AzureStorageApplicationUpdateProvider(container, "my-app", latestBlobName: "beta.json");`.

## 📝 Notes

- No `latest.json` yet: the check reports "No release has been published yet", not an error. A container that does not
  exist, or a credential without access, makes the check fail (logged, shown in the dialog only).
- The files have no public link, so the update button downloads the installer in the app, with progress, under the
  default `UpdateAction.DownloadInstaller` as under `DownloadAndInstall`. It is installed when the application exits;
  see "Download in the app" in the [Atc.Wpf.AppVersion overview](../Atc.Wpf.AppVersion/Readme.md).
- Without `msiSha256` the download is still checked against the size the server sends; set
  `AppVersionOptions.RequireChecksum` to refuse a release without a checksum.
- The Azure SDK retries failed requests three times by default; `RequestTimeout` (10 seconds) limits a check as a
  whole. Pass a `BlobContainerClient` with your own `BlobClientOptions` to change the retries.

## 🔗 Related Controls

- [Atc.Wpf.AppVersion](../Atc.Wpf.AppVersion/Readme.md)
- [AppVersionOptions](../Atc.Wpf.AppVersion/AppVersionOptions_Readme.md)
- [ApplicationUpdateService](../Atc.Wpf.AppVersion/ApplicationUpdateService_Readme.md)

## 🎮 Sample Application

**Wpf.AppVersion > Update scenarios (simulated)**: choose `DownloadAndInstall` to see the download in the app with a
made-up installer; the Azure provider itself needs a storage account.