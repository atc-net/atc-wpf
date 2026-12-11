# Atc.Wpf.AppVersion.Azure

An Azure Storage provider for [Atc.Wpf.AppVersion](https://www.nuget.org/packages/Atc.Wpf.AppVersion): the update check reads a `latest.json` from a blob container, and the installer is downloaded in the app from the container (it can stay private), with progress and its size and SHA-256 checksum checked. The installer runs when the application exits. Connect with a `BlobContainerClient`, a public or SAS container URL, a `TokenCredential` or a connection string.

Never ship a storage account key in a client: a connection string with an `AccountKey` can write the whole account, so anyone with the app could replace the installer every client runs. In a shipped app use a read-only container SAS (`sp=rl`), a public container or a Microsoft Entra ID credential with the Storage Blob Data Reader role; keep connection strings for release tools and tests.

Part of [ATC.Net WPF](https://github.com/atc-net/atc-wpf), a set of WPF libraries for building MVVM desktop applications on .NET 10 (Windows).

## Installation

```shell
dotnet add package Atc.Wpf.AppVersion.Azure
```

## Usage

```csharp
services.AddAtcAppVersion(options =>
{
    options.UseAzureStorage(
        new Uri("https://myaccount.blob.core.windows.net/app-releases"),
        new DefaultAzureCredential(),
        productFolder: "my-app");
    options.InstallerArguments.Add("/passive");
});
```

`my-app/latest.json` in the container:

```json
{
  "version": "1.4.0",
  "publishedAt": "2026-12-01T10:00:00Z",
  "releaseNotes": "## New\n* Something",
  "msiFileName": "my-app/1.4.0-abcd1234/my-app.msi",
  "msiSha256": "4f6c0e...e1"
}
```

## Documentation

- [Atc.Wpf.AppVersion.Azure overview](https://github.com/atc-net/atc-wpf/blob/main/src/Atc.Wpf.AppVersion.Azure/Readme.md)
- [Atc.Wpf.AppVersion overview](https://github.com/atc-net/atc-wpf/blob/main/src/Atc.Wpf.AppVersion/Readme.md)
- [Documentation site](https://atc-net.github.io/atc-wpf/)
- [Repository README](https://github.com/atc-net/atc-wpf#readme)