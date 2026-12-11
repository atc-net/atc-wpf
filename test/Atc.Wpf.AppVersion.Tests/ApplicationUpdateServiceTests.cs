namespace Atc.Wpf.AppVersion.Tests;

[Collection(nameof(UrlLauncherTestGroup))]
public sealed class ApplicationUpdateServiceTests
{
    private readonly FakeUpdateProvider provider = new();

    [Fact]
    public async Task CheckAsync_NewerRelease_ReportsUpdateAvailable()
    {
        // Arrange
        provider.Returns(FakeUpdateProvider.CreateRelease("1.4.0", "App.msi"));
        using var service = CreateService("1.3.2");

        // Act
        var result = await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        result.State.Should().Be(ApplicationUpdateState.UpdateAvailable);
        result.IsUpdateAvailable.Should().BeTrue();
        service.IsUpdateAvailable.Should().BeTrue();
        service.LatestRelease!.Version.Should().Be(ApplicationVersion.Parse("1.4.0"));
        service.LatestInstaller!.Name.Should().Be("App.msi");
        service.LastCheckedAt.Should().NotBeNull();
    }

    [Theory]
    [InlineData("1.4.0")]
    [InlineData("1.5.0")]
    public async Task CheckAsync_SameOrOlderRelease_ReportsUpToDate(
        string currentVersion)
    {
        // Arrange
        provider.Returns(FakeUpdateProvider.CreateRelease("1.4.0"));
        using var service = CreateService(currentVersion);

        // Act
        var result = await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        result.State.Should().Be(ApplicationUpdateState.UpToDate);
        service.IsUpdateAvailable.Should().BeFalse();
    }

    [Fact]
    public async Task CheckAsync_NoRelease_ReportsUpToDate()
    {
        // Arrange
        provider.Returns(null);
        using var service = CreateService("1.0.0");

        // Act
        var result = await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        result.State.Should().Be(ApplicationUpdateState.UpToDate);
        result.LatestRelease.Should().BeNull();
    }

    [Fact]
    public async Task CheckAsync_NoRelease_LogsAWarningThatNamesTheLikelyCauses()
    {
        // Arrange
        provider.Returns(null);
        var logger = new RecordingLogger();
        using var service = new ApplicationUpdateService(
            new AppVersionOptions { Provider = provider, CurrentVersion = ApplicationVersion.Parse("1.0.0") },
            logger,
            _ => null,
            entryAssembly: null);

        // Act
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        logger.Entries.Should().ContainSingle(entry => entry.Level == Microsoft.Extensions.Logging.LogLevel.Warning)
            .Which.Message.Should().Contain("no release");
    }

    [Fact]
    public async Task Dispose_DuringACheck_EndsItWithoutThrowing_AndNotAsATimeout()
    {
        // Arrange
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        provider.Handler = async cancellationToken =>
        {
            started.TrySetResult();
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            return null;
        };
        var service = CreateService("1.0.0", options => options.RequestTimeout = TimeSpan.FromMinutes(5));
        var check = service.CheckAsync(TestContext.Current.CancellationToken);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        // Act
        service.Dispose();
        var result = await check.WaitAsync(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);

        // Assert
        result.ErrorMessage.Should().NotBe(Atc.Wpf.AppVersion.Resources.Miscellaneous.CheckTimedOut);
        result.State.Should().NotBe(ApplicationUpdateState.Checking);
    }

    [Fact]
    public async Task CheckAsync_ProviderThrows_ReportsFailedWithoutThrowing()
    {
        // Arrange
        provider.Throws(new HttpRequestException("No such host is known."));
        using var service = CreateService("1.0.0");

        // Act
        var result = await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        result.State.Should().Be(ApplicationUpdateState.Failed);
        result.ErrorMessage.Should().Be("No such host is known.");
        service.LastErrorMessage.Should().Be("No such host is known.");
    }

    [Fact]
    public async Task CheckAsync_ProviderHangs_FailsAfterTheTimeout()
    {
        // Arrange
        provider.Handler = async cancellationToken =>
        {
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            return null;
        };
        using var service = CreateService("1.0.0", options => options.RequestTimeout = TimeSpan.FromMilliseconds(100));

        // Act
        var result = await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        result.State.Should().Be(ApplicationUpdateState.Failed);
        result.ErrorMessage.Should().Be(Atc.Wpf.AppVersion.Resources.Miscellaneous.CheckTimedOut);
    }

    [Fact]
    public async Task CheckAsync_FailedRecheck_KeepsTheFoundUpdate()
    {
        // Arrange
        provider.Returns(FakeUpdateProvider.CreateRelease("1.4.0"));
        using var service = CreateService("1.3.0");
        await service.CheckAsync(TestContext.Current.CancellationToken);
        provider.Throws(new HttpRequestException("offline"));

        // Act
        var result = await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        result.State.Should().Be(ApplicationUpdateState.Failed);
        service.IsUpdateAvailable.Should().BeTrue();
        service.LatestRelease!.Version.Should().Be(ApplicationVersion.Parse("1.4.0"));
    }

    [Fact]
    public async Task UpdateAvailable_IsRaisedOncePerVersion()
    {
        // Arrange
        var raised = new List<ApplicationVersion>();
        provider.Returns(FakeUpdateProvider.CreateRelease("1.4.0"));
        using var service = CreateService("1.3.0");
        service.UpdateAvailable += (_, e) => raised.Add(e.Release.Version);

        // Act
        await service.CheckAsync(TestContext.Current.CancellationToken);
        await service.CheckAsync(TestContext.Current.CancellationToken);
        provider.Returns(FakeUpdateProvider.CreateRelease("1.5.0"));
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        raised.Should().Equal(ApplicationVersion.Parse("1.4.0"), ApplicationVersion.Parse("1.5.0"));
    }

    [Fact]
    public async Task CheckAsync_ConcurrentCalls_ShareOneCheck()
    {
        // Arrange
        var gate = new TaskCompletionSource<ApplicationRelease?>(TaskCreationOptions.RunContinuationsAsynchronously);
        provider.Handler = _ => gate.Task;
        using var service = CreateService("1.0.0");

        // Act
        var first = service.CheckAsync(TestContext.Current.CancellationToken);
        var second = service.CheckAsync(TestContext.Current.CancellationToken);
        gate.SetResult(FakeUpdateProvider.CreateRelease("1.1.0"));
        await Task.WhenAll(first, second);

        // Assert
        provider.CallCount.Should().Be(1);
        (await second).State.Should().Be(ApplicationUpdateState.UpdateAvailable);
    }

    [Fact]
    public async Task CheckAsync_PassesIncludePrereleases()
    {
        // Arrange
        using var service = CreateService("1.0.0", options => options.IncludePrereleases = true);

        // Act
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        provider.LastIncludePrereleases.Should().BeTrue();
    }

    [Fact]
    public async Task CheckAsync_RaisesPropertyChanged()
    {
        // Arrange
        provider.Returns(FakeUpdateProvider.CreateRelease("2.0.0"));
        using var service = CreateService("1.0.0");
        var changed = new List<string?>();
        service.PropertyChanged += (_, e) =>
        {
            lock (changed)
            {
                changed.Add(e.PropertyName);
            }
        };

        // Act
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        changed.Should().Contain(
        [
            nameof(IApplicationUpdateService.State),
            nameof(IApplicationUpdateService.LatestRelease),
            nameof(IApplicationUpdateService.IsUpdateAvailable),
        ]);
    }

    [Fact]
    public async Task CheckAsync_TheSameReleaseAgain_KeepsTheReleaseItHas_AndRaisesNoChangeForIt()
    {
        // Arrange: each check reads the release anew, as a provider does.
        provider.Handler = _ => Task.FromResult<ApplicationRelease?>(FakeUpdateProvider.CreateRelease("2.0.0", "App.msi"));
        using var service = CreateService("1.0.0");
        await service.CheckAsync(TestContext.Current.CancellationToken);
        var first = service.LatestRelease;
        var firstInstaller = service.LatestInstaller;
        var changed = new List<string?>();
        service.PropertyChanged += (_, e) =>
        {
            lock (changed)
            {
                changed.Add(e.PropertyName);
            }
        };

        // Act
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert: an open Check for updates dialog doesn't render the same release notes again.
        service.LatestRelease.Should().BeSameAs(first);
        service.LatestInstaller.Should().BeSameAs(firstInstaller);
        changed.Should().NotContain(nameof(IApplicationUpdateService.LatestRelease));
    }

    [Fact]
    public async Task CheckAsync_AChangedRelease_IsTaken()
    {
        // Arrange
        provider.Returns(FakeUpdateProvider.CreateRelease("2.0.0", "App.msi"));
        using var service = CreateService("1.0.0");
        await service.CheckAsync(TestContext.Current.CancellationToken);
        var first = service.LatestRelease!;
        provider.Returns(first with { ReleaseNotes = "## Fixed\n\n* the notes" });

        // Act
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        service.LatestRelease.Should().NotBeSameAs(first);
        service.LatestRelease!.ReleaseNotes.Should().Be("## Fixed\n\n* the notes");
    }

    [Fact]
    public async Task NoProvider_IsDisabled()
    {
        // Arrange
        using var service = new ApplicationUpdateService(
            new AppVersionOptions { CurrentVersion = ApplicationVersion.Parse("1.0.0") },
            NullLogger.Instance,
            _ => null,
            entryAssembly: null);

        // Act
        var result = await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        service.State.Should().Be(ApplicationUpdateState.Disabled);
        result.State.Should().Be(ApplicationUpdateState.Disabled);
    }

    [Fact]
    public async Task StartBackgroundChecks_ChecksAfterTheStartupDelay()
    {
        // Arrange
        var checkedSignal = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        provider.Handler = _ =>
        {
            checkedSignal.TrySetResult();
            return Task.FromResult<ApplicationRelease?>(null);
        };
        using var service = CreateService("1.0.0", options => options.StartupDelay = TimeSpan.FromMilliseconds(10));

        // Act
        service.StartBackgroundChecks();
        service.StartBackgroundChecks();
        await checkedSignal.Task.WaitAsync(TimeSpan.FromSeconds(5), TestContext.Current.CancellationToken);

        // Assert
        provider.CallCount.Should().Be(1);
    }

    [Fact]
    public async Task StartBackgroundChecks_DoesNothingWhenStartupCheckIsOff()
    {
        // Arrange
        using var service = CreateService("1.0.0", options =>
        {
            options.CheckOnStartup = false;
            options.StartupDelay = TimeSpan.Zero;
        });

        // Act
        service.StartBackgroundChecks();
        await Task.Delay(100, TestContext.Current.CancellationToken);

        // Assert
        provider.CallCount.Should().Be(0);
    }

    [Theory]
    [InlineData(UpdateAction.DownloadInstaller, "App.Client.Installer.msi", "https://github.com/owner/repo/releases/download/v1.4.0/App.Client.Installer.msi")]
    [InlineData(UpdateAction.DownloadInstaller, "Missing.msi", "https://github.com/owner/repo/releases/tag/v1.4.0")]
    [InlineData(UpdateAction.OpenReleasePage, "App.Client.Installer.msi", "https://github.com/owner/repo/releases/tag/v1.4.0")]
    public async Task ApplyUpdate_OpensTheExpectedLink(
        UpdateAction action,
        string pattern,
        string expectedAddress)
    {
        // Arrange
        var opened = new List<Uri>();
        var previous = UrlLauncher.Open;
        UrlLauncher.Open = opened.Add;

        try
        {
            provider.Returns(FakeUpdateProvider.CreateRelease("1.4.0", "App.Client.Installer.msi", "App.Server.Installer.msi"));
            using var service = CreateService("1.3.0", options =>
            {
                options.UpdateAction = action;
                options.InstallerAssetPattern = pattern;
            });
            await service.CheckAsync(TestContext.Current.CancellationToken);

            // Act
            service.ApplyUpdate();

            // Assert
            opened.Should().ContainSingle().Which.AbsoluteUri.Should().Be(expectedAddress);
        }
        finally
        {
            UrlLauncher.Open = previous;
        }
    }

    [Fact]
    public async Task ApplyUpdate_HandledRequest_OpensNothing()
    {
        // Arrange
        var opened = new List<Uri>();
        var previous = UrlLauncher.Open;
        UrlLauncher.Open = opened.Add;

        try
        {
            provider.Returns(FakeUpdateProvider.CreateRelease("1.4.0", "App.msi"));
            using var service = CreateService("1.3.0");
            ApplicationUpdateRequestedEventArgs? request = null;
            service.UpdateRequested += (_, e) =>
            {
                request = e;
                e.Handled = true;
            };
            await service.CheckAsync(TestContext.Current.CancellationToken);

            // Act
            service.ApplyUpdate();

            // Assert
            request!.Installer!.Name.Should().Be("App.msi");
            request.Action.Should().Be(UpdateAction.DownloadInstaller);
            opened.Should().BeEmpty();
        }
        finally
        {
            UrlLauncher.Open = previous;
        }
    }

    [Fact]
    public async Task ApplyUpdate_ActionNone_OnlyRaisesTheEvent()
    {
        // Arrange
        var opened = new List<Uri>();
        var previous = UrlLauncher.Open;
        UrlLauncher.Open = opened.Add;

        try
        {
            provider.Returns(FakeUpdateProvider.CreateRelease("1.4.0", "App.msi"));
            using var service = CreateService("1.3.0", options => options.UpdateAction = UpdateAction.None);
            var raised = 0;
            service.UpdateRequested += (_, _) => raised++;
            await service.CheckAsync(TestContext.Current.CancellationToken);

            // Act
            service.ApplyUpdate();

            // Assert
            raised.Should().Be(1);
            opened.Should().BeEmpty();
        }
        finally
        {
            UrlLauncher.Open = previous;
        }
    }

    [Fact]
    public void ApplyUpdate_WithoutUpdate_DoesNothing()
    {
        // Arrange
        using var service = CreateService("1.0.0");
        var raised = 0;
        service.UpdateRequested += (_, _) => raised++;

        // Act
        service.ApplyUpdate();

        // Assert
        raised.Should().Be(0);
    }

    [Fact]
    public void CurrentVersion_ComesFromTheOptionsFirst()
    {
        // Arrange & Act
        using var service = CreateService("3.2.1");

        // Assert
        service.CurrentVersion.Should().Be(ApplicationVersion.Parse("3.2.1"));
    }

    [Fact]
    public void CurrentVersion_UsesTheInformationalVersionWithoutCommitMetadata()
    {
        // Arrange
        var assembly = typeof(IAssemblyMarkerAtcWpfAppVersion).Assembly;
        var informational = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;
        var expected = ApplicationVersion.Parse(informational.Split('+')[0]);

        // Act
        using var service = new ApplicationUpdateService(new AppVersionOptions(), NullLogger.Instance, _ => null, assembly);

        // Assert
        service.CurrentVersion.Should().Be(expected);
    }

    [Fact]
    public Task CheckAsync_AfterDispose_Throws()
    {
        // Arrange
        var service = CreateService("1.0.0");
        service.Dispose();

        // Act
        var act = () => service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        return act.Should().ThrowAsync<ObjectDisposedException>();
    }

    [Fact]
    public async Task Messenger_SendsUpdateAvailableOncePerVersion()
    {
        // Arrange
        var messenger = new Messenger();
        var recipient = new object();
        var received = new List<ApplicationUpdateAvailableMessage>();
        messenger.Register<ApplicationUpdateAvailableMessage>(recipient, received.Add);
        provider.Returns(FakeUpdateProvider.CreateRelease("1.4.0"));
        using var service = CreateService("1.3.0", options => options.Messenger = messenger);

        // Act
        await service.CheckAsync(TestContext.Current.CancellationToken);
        await service.CheckAsync(TestContext.Current.CancellationToken);
        provider.Returns(FakeUpdateProvider.CreateRelease("1.5.0"));
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        received.Select(m => m.Release.Version).Should().Equal(ApplicationVersion.Parse("1.4.0"), ApplicationVersion.Parse("1.5.0"));
        received[0].CurrentVersion.Should().Be(ApplicationVersion.Parse("1.3.0"));
    }

    [Fact]
    public async Task Messenger_SendsEveryStateChange()
    {
        // Arrange
        var messenger = new Messenger();
        var recipient = new object();
        var received = new List<ApplicationUpdateStateChangedMessage>();
        messenger.Register<ApplicationUpdateStateChangedMessage>(recipient, received.Add);
        provider.Returns(FakeUpdateProvider.CreateRelease("1.4.0"));
        using var service = CreateService("1.3.0", options => options.Messenger = messenger);

        // Act
        await service.CheckAsync(TestContext.Current.CancellationToken);
        provider.Throws(new HttpRequestException("offline"));
        await service.CheckAsync(TestContext.Current.CancellationToken);

        // Assert
        received.Select(m => (m.PreviousState, m.State)).Should().Equal(
            (ApplicationUpdateState.Unknown, ApplicationUpdateState.Checking),
            (ApplicationUpdateState.Checking, ApplicationUpdateState.UpdateAvailable),
            (ApplicationUpdateState.UpdateAvailable, ApplicationUpdateState.Checking),
            (ApplicationUpdateState.Checking, ApplicationUpdateState.Failed));
        received[1].IsUpdateAvailable.Should().BeTrue();
        received[3].ErrorMessage.Should().Be("offline");
        received[3].IsUpdateAvailable.Should().BeTrue();
    }

    [Fact]
    public async Task Messenger_NotSet_SendsNothing()
    {
        // Arrange
        var received = 0;
        var recipient = new object();
        Messenger.Default.Register<ApplicationUpdateStateChangedMessage>(recipient, _ => received++);
        provider.Returns(FakeUpdateProvider.CreateRelease("1.4.0"));
        using var service = CreateService("1.3.0");

        try
        {
            // Act
            await service.CheckAsync(TestContext.Current.CancellationToken);

            // Assert
            received.Should().Be(0);
        }
        finally
        {
            Messenger.Default.UnRegister<ApplicationUpdateStateChangedMessage>(recipient);
        }
    }

    private ApplicationUpdateService CreateService(
        string currentVersion,
        Action<AppVersionOptions>? configure = null)
    {
        var options = new AppVersionOptions
        {
            Provider = provider,
            CurrentVersion = ApplicationVersion.Parse(currentVersion),
        };

        configure?.Invoke(options);

        return new ApplicationUpdateService(options, NullLogger.Instance, _ => null, entryAssembly: null);
    }
}