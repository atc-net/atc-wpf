namespace Atc.Wpf.AppVersion.Tests;

public sealed class ApplicationUpdateDownloadTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "Atc.Wpf.AppVersion.Tests", Guid.NewGuid().ToString("N"));
    private readonly List<string> started = [];

    public void Dispose()
    {
        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch (DirectoryNotFoundException)
        {
            // Nothing was downloaded.
        }
        catch (IOException)
        {
            // A file still closing stays in the temporary folder.
        }
    }

    [Fact]
    public async Task DownloadAndInstall_DownloadsAndChecksTheInstaller_ThenRunsItOnceWhenTheAppExits()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(300_000);
        var provider = new FakeDownloadProvider("2.0.0", "App.Installer.msi", content);
        using var service = await CreateCheckedServiceAsync(provider);

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall);
        service.DownloadVersion.Should().Be(ApplicationVersion.Parse("2.0.0"));
        service.DownloadedBytes.Should().Be(content.Length);
        service.DownloadTotalBytes.Should().Be(content.Length);
        service.DownloadErrorMessage.Should().BeNull();
        service.DownloadedInstallerPath.Should().NotBeNull();
        service.DownloadedInstallerPath!.Should().StartWith(folder).And.EndWith("App.Installer.msi");
        (await File.ReadAllBytesAsync(service.DownloadedInstallerPath!, TestContext.Current.CancellationToken)).Should().Equal(content);
        Directory.GetFiles(Path.GetDirectoryName(service.DownloadedInstallerPath!)!, "*.partial").Should().BeEmpty();
        provider.LastOpened!.Location.Should().Be("product/2.0.0/App.Installer.msi");
        service.IsInstallerScheduled.Should().BeTrue();
        started.Should().BeEmpty("the installer waits for the application to exit");

        service.RunScheduledInstaller().Should().BeTrue();
        service.RunScheduledInstaller().Should().BeFalse("it runs once");
        started.Should().Equal(service.DownloadedInstallerPath);
    }

    [Fact]
    public async Task DownloadAndInstall_ChecksumDiffers_FailsAndKeepsNoFile()
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(1000));
        provider.Content = new byte[1000];
        using var service = await CreateCheckedServiceAsync(provider);

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.Failed);
        service.DownloadErrorMessage.Should().Be(Atc.Wpf.AppVersion.Resources.Miscellaneous.DownloadDoesNotMatch);
        service.DownloadedInstallerPath.Should().BeNull();
        service.IsInstallerScheduled.Should().BeFalse();
        Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Should().BeEmpty();
    }

    [Fact]
    public async Task DownloadAndInstall_SizeDiffers_Fails()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(1000);
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", content, publishChecksum: false, publishedSize: 2000);
        using var service = await CreateCheckedServiceAsync(provider);

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.Failed);
        service.DownloadErrorMessage.Should().Be(Atc.Wpf.AppVersion.Resources.Miscellaneous.DownloadDoesNotMatch);
    }

    [Fact]
    public async Task DownloadAndInstall_NoChecksumPublished_InstallsAfterTheSizeIsChecked()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(5000);
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", content, publishChecksum: false);
        using var service = await CreateCheckedServiceAsync(provider);

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall);
        service.IsInstallerScheduled.Should().BeTrue();
    }

    [Fact]
    public async Task DownloadAndInstall_ChecksumRequiredButNotPublished_FailsWithoutDownloading()
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(5000), publishChecksum: false);
        using var service = await CreateCheckedServiceAsync(provider, options => options.RequireChecksum = true);

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.Failed);
        service.DownloadErrorMessage.Should().Be(Atc.Wpf.AppVersion.Resources.Miscellaneous.NoChecksumPublished);
        provider.OpenCount.Should().Be(0);
    }

    [Fact]
    public async Task DownloadAndInstall_TrustedSignersSet_AnUnsignedInstaller_FailsAndKeepsNoFile()
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(1000));
        using var service = await CreateCheckedServiceAsync(
            provider,
            options => options.TrustedSignerThumbprints.Add("0123456789ABCDEF0123456789ABCDEF01234567"));

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.Failed);
        service.DownloadErrorMessage.Should().NotBeNullOrEmpty();
        service.IsInstallerScheduled.Should().BeFalse();
        Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Should().BeEmpty();
    }

    [Fact]
    public async Task CancelDownload_StopsTheDownload_DeletesThePartialFile_AndAllowsANewOne()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(400_000);
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", content);
        using var stream = new GatedStream(content, bytesBeforeGate: 100_000);
        provider.Open = (_, _) => Task.FromResult(new ApplicationReleaseAssetContent(stream, content.Length));
        using var service = await CreateCheckedServiceAsync(provider);

        service.ApplyUpdate();
        await stream.ReachedGate.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        // Act
        service.CancelDownload();
        await WaitUntilAsync(() => stream.IsDisposed);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.Cancelled);
        service.IsInstallerScheduled.Should().BeFalse();
        await WaitUntilAsync(() => Directory.GetFiles(folder, "*.partial", SearchOption.AllDirectories).Length == 0);

        provider.Open = null;
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall);
    }

    /// <summary>
    /// Cancel and Download again at once: the cancelled attempt may still hold its partial file for a moment. The new one
    /// waits for it to end, instead of failing on the file or having it deleted under it.
    /// </summary>
    [Fact]
    public async Task ApplyUpdate_RightAfterCancel_WaitsForTheCancelledDownloadToEnd()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(400_000);
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", content);
        using var stubborn = new GatedStream(content, bytesBeforeGate: 100_000, ignoresCancellation: true);
        provider.Open = (_, _) => Task.FromResult(new ApplicationReleaseAssetContent(stubborn, content.Length));
        using var service = await CreateCheckedServiceAsync(provider);

        service.ApplyUpdate();
        await stubborn.ReachedGate.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        service.CancelDownload();

        // Act
        provider.Open = null;
        service.ApplyUpdate();
        await Task.WhenAny(
            WaitUntilAsync(() => service.DownloadState == ApplicationUpdateDownloadState.Failed),
            Task.Delay(500, TestContext.Current.CancellationToken));
        stubborn.Release();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadErrorMessage.Should().BeNull();
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall);
        (await File.ReadAllBytesAsync(service.DownloadedInstallerPath!, TestContext.Current.CancellationToken)).Should().Equal(content);
        Directory.GetFiles(folder, "*.partial", SearchOption.AllDirectories).Should().BeEmpty();
    }

    [Fact]
    public async Task ApplyUpdate_WhileDownloadingOrReady_DoesNotDownloadAgain()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(200_000);
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", content);
        using var stream = new GatedStream(content, bytesBeforeGate: 50_000);
        provider.Open = (_, _) => Task.FromResult(new ApplicationReleaseAssetContent(stream, content.Length));
        using var service = await CreateCheckedServiceAsync(provider);

        service.ApplyUpdate();
        await stream.ReachedGate.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        // Act
        service.ApplyUpdate();
        stream.Release();
        await WaitForDownloadAsync(service);
        service.ApplyUpdate();

        // Assert
        provider.OpenCount.Should().Be(1);
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall);
    }

    [Fact]
    public async Task ApplyUpdate_TheInstallerIsAlreadyDownloaded_UsesItWithoutDownloading()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(10_000);
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", content);
        using (var first = await CreateCheckedServiceAsync(provider))
        {
            first.ApplyUpdate();
            await WaitForDownloadAsync(first);
            first.CancelDownload();
        }

        using var service = await CreateCheckedServiceAsync(provider);

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall);
        provider.OpenCount.Should().Be(1);
    }

    [Fact]
    public async Task ACheckFindsANewerRelease_DropsTheReadyInstaller()
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(10_000));
        using var service = await CreateCheckedServiceAsync(provider);
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Act
        provider.Release = new FakeDownloadProvider("2.1.0", "App.msi", provider.Content).Release;
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.None);
        service.DownloadVersion.Should().BeNull();
        service.IsInstallerScheduled.Should().BeFalse();
        service.RunScheduledInstaller().Should().BeFalse();
        started.Should().BeEmpty();
    }

    [Theory]
    [InlineData("1.5.0")]
    [InlineData(null)]
    public async Task ACheckFindsTheDownloadedReleasePulled_DropsTheReadyInstaller(
        string? latestVersion)
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(10_000));
        using var service = await CreateCheckedServiceAsync(provider);
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);
        service.IsInstallerScheduled.Should().BeTrue();

        // Act: 2.0.0 was taken down, so the latest release is an older one, or there is none.
        provider.Release = latestVersion is null
            ? null
            : new FakeDownloadProvider(latestVersion, "App.msi", provider.Content).Release;
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.None);
        service.DownloadVersion.Should().BeNull();
        service.IsInstallerScheduled.Should().BeFalse();
        service.RunScheduledInstaller().Should().BeFalse();
        started.Should().BeEmpty();
    }

    [Fact]
    public async Task ACheckFindsTheSameRelease_KeepsTheReadyInstaller()
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(10_000));
        using var service = await CreateCheckedServiceAsync(provider);
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Act
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall);
        service.IsInstallerScheduled.Should().BeTrue();
    }

    [Fact]
    public async Task ACheckThatFails_KeepsTheReadyInstaller()
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(10_000));
        using var service = await CreateCheckedServiceAsync(provider);
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Act
        provider.Failure = new HttpRequestException("offline");
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        service.State.Should().Be(ApplicationUpdateState.Failed);
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall);
        service.IsInstallerScheduled.Should().BeTrue();
    }

    [Fact]
    public async Task TheInstallerChangedAfterItWasDownloaded_IsNotStarted()
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(10_000));
        using var service = await CreateCheckedServiceAsync(provider);
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Act
        await File.WriteAllBytesAsync(service.DownloadedInstallerPath!, FakeDownloadProvider.CreateContent(10), TestContext.Current.CancellationToken);
        var run = service.RunScheduledInstaller();

        // Assert
        run.Should().BeFalse();
        started.Should().BeEmpty();
    }

    [Fact]
    public async Task ADownloadThatStalls_FailsAfterTheIdleTimeout()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(100_000);
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", content);
        using var stream = new GatedStream(content, bytesBeforeGate: 10_000);
        provider.Open = (_, _) => Task.FromResult(new ApplicationReleaseAssetContent(stream, content.Length));
        using var service = await CreateCheckedServiceAsync(provider, options => options.DownloadIdleTimeout = TimeSpan.FromMilliseconds(200));

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.Failed);
        service.DownloadErrorMessage.Should().Be(Atc.Wpf.AppVersion.Resources.Miscellaneous.DownloadStalled);
    }

    [Fact]
    public async Task AServerThatDoesNotAnswer_FailsAfterTheRequestTimeout()
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(1000))
        {
            Open = async (_, cancellationToken) =>
            {
                await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
                throw new InvalidOperationException("never");
            },
        };
        using var service = await CreateCheckedServiceAsync(provider, options => options.RequestTimeout = TimeSpan.FromMilliseconds(200));

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.Failed);
        service.DownloadErrorMessage.Should().Be(Atc.Wpf.AppVersion.Resources.Miscellaneous.DownloadTimedOut);
    }

    [Theory]
    [InlineData(@"..\evil.msi")]
    [InlineData("folder/App.msi")]
    [InlineData(@"C:\Windows\App.msi")]
    public async Task AnInstallerNameWithAPath_IsRefused(string name)
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", name, FakeDownloadProvider.CreateContent(1000));
        using var service = await CreateCheckedServiceAsync(provider);

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.Failed);
        service.DownloadErrorMessage.Should().Contain(name);
        provider.OpenCount.Should().Be(0);
    }

    [Fact]
    public async Task ADownloadByLink_UsesTheHttpClient_AndReportsTheContentLength()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(250_000);
        var asset = new ApplicationReleaseAsset("App.msi", new Uri("https://example.com/download/App.msi"), content.Length)
        {
            Sha256 = "sha256:" + Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant(),
        };
        var provider = new FakeUpdateProvider();
        provider.Returns(new ApplicationRelease(ApplicationVersion.Parse("2.0.0"), PublishedAt: null, ReleaseNotes: null, ReleasePageUrl: null, [asset]));
        using var handler = new FakeHttpHandler(content);
        using var httpClient = new HttpClient(handler);
        using var service = new ApplicationUpdateService(CreateOptions(provider), logger: null, _ => null, entryAssembly: null, httpClient);
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall);
        handler.RequestedUrl.Should().Be(asset.DownloadUrl);
        handler.UserAgent.Should().NotBeNullOrWhiteSpace();
        (await File.ReadAllBytesAsync(service.DownloadedInstallerPath!, TestContext.Current.CancellationToken)).Should().Equal(content);
    }

    [Fact]
    public async Task DownloadInstaller_AnInstallerWithoutALinkThatTheProviderFetches_IsDownloadedInTheApp()
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(1000));
        using var service = await CreateCheckedServiceAsync(provider, options => options.UpdateAction = UpdateAction.DownloadInstaller);

        // Act
        var downloadsInApp = service.DownloadsInApp;
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        downloadsInApp.Should().BeTrue();
        service.DownloadState.Should().Be(ApplicationUpdateDownloadState.ReadyToInstall);
    }

    [Theory]
    [InlineData("App.zip", UpdateAction.DownloadAndInstall, false)]
    [InlineData("App.msi", UpdateAction.OpenReleasePage, false)]
    [InlineData("App.msi", UpdateAction.None, false)]
    [InlineData("App.exe", UpdateAction.DownloadAndInstall, true)]
    public async Task DownloadsInApp_OnlyForAnInstallerTheActionDownloads(
        string name,
        UpdateAction action,
        bool expected)
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", name, FakeDownloadProvider.CreateContent(1000));
        using var service = await CreateCheckedServiceAsync(provider, options =>
        {
            options.UpdateAction = action;
            options.InstallerAssetPattern = name;
        });

        // Act & Assert
        service.DownloadsInApp.Should().Be(expected);
    }

    [Theory]
    [InlineData("https://example.com/download/App.msi", true)]
    [InlineData("http://localhost:5000/App.msi", true)]
    [InlineData("http://127.0.0.1/App.msi", true)]
    [InlineData("http://example.com/download/App.msi", false)]
    public async Task DownloadsInApp_AnInstallerLinkOverPlainHttp_OnlyFromThisComputer(
        string address,
        bool expected)
    {
        // Arrange
        var asset = new ApplicationReleaseAsset("App.msi", new Uri(address), 1000);
        var provider = new FakeUpdateProvider();
        provider.Returns(new ApplicationRelease(ApplicationVersion.Parse("2.0.0"), PublishedAt: null, ReleaseNotes: null, ReleasePageUrl: null, [asset]));
        using var service = new ApplicationUpdateService(CreateOptions(provider), logger: null, _ => null, entryAssembly: null);
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Act & Assert
        service.DownloadsInApp.Should().Be(expected);
    }

    [Fact]
    public void TheSharedHttpClients_RefreshTheirConnections()
        => AppVersionHttp.Handler.PooledConnectionLifetime.Should().BeLessThan(TimeSpan.FromHours(1));

    [Fact]
    public async Task ANewDownload_DeletesTheFoldersOfOtherVersions_ButNoOtherFolders()
    {
        // Arrange
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(1000));
        using var service = await CreateCheckedServiceAsync(provider);
        var applicationFolder = Path.Combine(folder, "Application");
        Directory.CreateDirectory(Path.Combine(applicationFolder, "1.9.0"));
        Directory.CreateDirectory(Path.Combine(applicationFolder, "Notes"));

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // The other versions' folders are deleted right after the download is reported ready.
        await WaitUntilAsync(() => !Directory.Exists(Path.Combine(applicationFolder, "1.9.0")));

        // Assert
        Directory.Exists(Path.Combine(applicationFolder, "2.0.0")).Should().BeTrue();
        Directory.Exists(Path.Combine(applicationFolder, "1.9.0")).Should().BeFalse();
        Directory.Exists(Path.Combine(applicationFolder, "Notes")).Should().BeTrue();
    }

    [Fact]
    public async Task InstallNow_EndsTheApplication_OnlyWhenTheInstallerIsReady()
    {
        // Arrange
        var exits = 0;
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(1000));
        using var service = await CreateCheckedServiceAsync(provider, options => options.ExitApplication = () => exits++);

        // Act
        service.InstallNow();
        var exitsBefore = exits;
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);
        service.InstallNow();

        // Assert
        exitsBefore.Should().Be(0);
        exits.Should().Be(1);
    }

    [Fact]
    public async Task ProgressChanges_AreRaised_AndEndAtTheTotal()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(2_000_000);
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", content);
        using var service = await CreateCheckedServiceAsync(provider);
        var states = new List<ApplicationUpdateDownloadState>();
        var progressEvents = 0;
        service.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(IApplicationUpdateService.DownloadState))
            {
                states.Add(service.DownloadState);
            }
            else if (e.PropertyName == nameof(IApplicationUpdateService.DownloadedBytes))
            {
                Interlocked.Increment(ref progressEvents);
            }
        };

        // Act
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);

        // Assert
        states.Should().Equal(ApplicationUpdateDownloadState.Downloading, ApplicationUpdateDownloadState.ReadyToInstall);
        progressEvents.Should().BeGreaterThan(0).And.BeLessThan(content.Length / 81920, "progress is reported at most ten times a second");
        service.DownloadedBytes.Should().Be(content.Length);
    }

    [StaFact]
    public async Task TheDialog_ShowsTheProgress_AndOffersToCancelWhileDownloading()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(2 * 1024 * 1024);
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", content);
        using var stream = new GatedStream(content, bytesBeforeGate: 1024 * 1024);
        provider.Open = (_, _) => Task.FromResult(new ApplicationReleaseAssetContent(stream, content.Length));
        using var service = await CreateCheckedServiceAsync(provider);
        var before = new ApplicationUpdateDialogViewModel(service, aboutSettings: null, iconWindow: null);
        var buttonBefore = before.UpdateButtonText;
        before.Detach();

        service.ApplyUpdate();
        await stream.ReachedGate.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        await WaitUntilAsync(() => service.DownloadedBytes == 1024 * 1024);

        // Act
        var model = new ApplicationUpdateDialogViewModel(service, aboutSettings: null, iconWindow: null);
        model.Detach();
        var culture = CultureInfo.CurrentUICulture;

        // Assert
        buttonBefore.Should().Be(Atc.Wpf.AppVersion.Resources.Miscellaneous.DownloadAndInstall);
        model.IsDownloading.Should().BeTrue();
        model.ShowUpdateButton.Should().BeFalse();
        model.CanCheckAgain.Should().BeFalse();
        model.DownloadPercent.Should().Be(50);
        model.IsDownloadSizeUnknown.Should().BeFalse();
        model.DownloadProgressText.Should().Be(string.Format(
            culture,
            Atc.Wpf.AppVersion.Resources.Miscellaneous.DownloadProgress2,
            ApplicationUpdateDialogViewModel.FormatSize(1024 * 1024, culture),
            ApplicationUpdateDialogViewModel.FormatSize(2 * 1024 * 1024, culture)));
        model.StatusText.Should().Be(string.Format(CultureInfo.CurrentCulture, Atc.Wpf.AppVersion.Resources.Miscellaneous.DownloadingVersion1, "2.0.0"));
        model.CancelDownloadCommand.CanExecute(parameter: null).Should().BeTrue();
        model.ApplyUpdateCommand.CanExecute(parameter: null).Should().BeFalse();

        service.CancelDownload();
        await WaitUntilAsync(() => stream.IsDisposed && Directory.GetFiles(folder, "*.partial", SearchOption.AllDirectories).Length == 0);
    }

    [WpfFact]
    public async Task TheDialog_HasNoBindingErrors_BeforeOrWhileItDownloads()
    {
        // Arrange
        var content = FakeDownloadProvider.CreateContent(2 * 1024 * 1024);
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", content);
        using var stream = new GatedStream(content, bytesBeforeGate: 1024 * 1024);
        provider.Open = (_, _) => Task.FromResult(new ApplicationReleaseAssetContent(stream, content.Length));
        using var service = await CreateCheckedServiceAsync(provider);
        using var capture = BindingTraceCapture.Start();

        // Act: shown before a download, so there is no progress text yet...
        var dialog = new ApplicationUpdateDialogBox(owningWindow: null, service)
        {
            CheckOnOpen = false,
            WindowStartupLocation = WindowStartupLocation.Manual,
            Left = -10000,
            ShowActivated = false,
        };
        dialog.Show();
        await Dispatcher.Yield(DispatcherPriority.ContextIdle);

        // ...then while it downloads.
        service.ApplyUpdate();
        await stream.ReachedGate.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
        await WaitUntilAsync(() => dialog.Model.DownloadProgressText.Length > 0);
        await Dispatcher.Yield(DispatcherPriority.ContextIdle);
        dialog.Close();

        // Assert
        capture.Events.Should().BeEmpty();

        service.CancelDownload();
        await WaitUntilAsync(() => stream.IsDisposed);
    }

    [StaFact]
    public async Task TheDialog_OffersInstallNow_OnceTheInstallerIsReady()
    {
        // Arrange
        var exits = 0;
        var provider = new FakeDownloadProvider("2.0.0", "App.msi", FakeDownloadProvider.CreateContent(1000));
        using var service = await CreateCheckedServiceAsync(provider, options => options.ExitApplication = () => exits++);
        service.ApplyUpdate();
        await WaitForDownloadAsync(service);
        var settings = new AboutDialogBoxSettings { ApplicationName = "My App" };

        // Act
        var model = new ApplicationUpdateDialogViewModel(service, settings, iconWindow: null);
        model.Detach();
        model.ApplyUpdateCommand.Execute(parameter: null);

        // Assert
        model.IsReadyToInstall.Should().BeTrue();
        model.ShowUpdateButton.Should().BeTrue();
        model.UpdateButtonText.Should().Be(Atc.Wpf.AppVersion.Resources.Miscellaneous.InstallNow);
        model.StatusText.Should().Be(string.Format(CultureInfo.CurrentCulture, Atc.Wpf.AppVersion.Resources.Miscellaneous.ReadyToInstall2, "2.0.0", "My App"));
        exits.Should().Be(1);
    }

    /// <summary>
    /// A folder with or without a separator at its end, also a drive's root, takes a plain installer name.
    /// </summary>
    [Theory]
    [InlineData(@"D:\", @"D:\App.msi")]
    [InlineData(@"C:\Temp\Updates", @"C:\Temp\Updates\App.msi")]
    [InlineData(@"C:\Temp\Updates\", @"C:\Temp\Updates\App.msi")]
    public void GetFilePath_PutsAPlainNameInTheFolder(
        string downloadFolder,
        string expected)
        => InstallerDownloader.GetFilePath(downloadFolder, "App.msi").Should().Be(expected);

    [Fact]
    public void CreateStartInfo_RunsAnMsiWithMsiexec_AndAnExeAsItIs()
    {
        // Act
        var msi = InstallOnExit.CreateStartInfo(@"C:\Temp\My App\App.msi", ["/passive", " ", "/norestart"]);
        var exe = InstallOnExit.CreateStartInfo(@"C:\Temp\My App\Setup.exe", ["/S"]);

        // Assert
        msi.FileName.Should().Be("msiexec.exe");
        msi.ArgumentList.Should().Equal("/i", @"C:\Temp\My App\App.msi", "/passive", "/norestart");
        msi.UseShellExecute.Should().BeTrue();
        exe.FileName.Should().Be(@"C:\Temp\My App\Setup.exe");
        exe.ArgumentList.Should().Equal("/S");
        exe.WorkingDirectory.Should().Be(@"C:\Temp\My App");
    }

    [Theory]
    [InlineData(500, "1 KB")]
    [InlineData(1_572_864, "1.5 MB")]
    [InlineData(3_221_225_472, "3.0 GB")]
    public void FormatSize_UsesKilobytesMegabytesAndGigabytes(
        long bytes,
        string expected)
        => ApplicationUpdateDialogViewModel.FormatSize(bytes, CultureInfo.InvariantCulture).Should().Be(expected);

    private static Task WaitForDownloadAsync(ApplicationUpdateService service)
        => WaitUntilAsync(() => service.DownloadState != ApplicationUpdateDownloadState.Downloading);

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);

        while (!condition())
        {
            if (DateTime.UtcNow > deadline)
            {
                throw new TimeoutException("The condition was not met in time.");
            }

            // On the test's own thread: some conditions read a dialog's view model.
            await Task.Delay(10, TestContext.Current.CancellationToken).ConfigureAwait(true);
        }
    }

    private AppVersionOptions CreateOptions(IApplicationUpdateProvider provider)
        => new()
        {
            Provider = provider,
            CurrentVersion = ApplicationVersion.Parse("1.0.0"),
            UpdateAction = UpdateAction.DownloadAndInstall,
            DownloadFolder = folder,
            StartInstaller = started.Add,
        };

    private async Task<ApplicationUpdateService> CreateCheckedServiceAsync(
        IApplicationUpdateProvider provider,
        Action<AppVersionOptions>? configure = null)
    {
        var options = CreateOptions(provider);
        configure?.Invoke(options);

        var service = new ApplicationUpdateService(options, logger: null, _ => null, entryAssembly: null);
        await service.CheckAsync(TestContext.Current.CancellationToken).ConfigureAwait(true);
        service.IsUpdateAvailable.Should().BeTrue();
        return service;
    }

    private sealed class FakeHttpHandler(byte[] content) : HttpMessageHandler
    {
        public Uri? RequestedUrl { get; private set; }

        public string? UserAgent { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestedUrl = request.RequestUri;
            UserAgent = request.Headers.UserAgent.ToString();

            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new ByteArrayContent(content),
            };

            return Task.FromResult(response);
        }
    }
}