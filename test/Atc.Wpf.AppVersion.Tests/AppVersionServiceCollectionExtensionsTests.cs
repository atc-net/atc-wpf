namespace Atc.Wpf.AppVersion.Tests;

public sealed class AppVersionServiceCollectionExtensionsTests
{
    [Fact]
    public void AddAtcAppVersion_RegistersTheServicesAsSingletons()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddAtcAppVersion(options =>
        {
            options.UseGitHub("atc-net-apps", "atc-soft-storage-organizer");
            options.InstallerAssetPattern = "AtcSoft.Storage.Organizer.Client.Installer.msi";
        });
        using var serviceProvider = services.BuildServiceProvider();

        // Assert
        var options = serviceProvider.GetRequiredService<AppVersionOptions>();
        options.InstallerAssetPattern.Should().Be("AtcSoft.Storage.Organizer.Client.Installer.msi");
        var updateService = serviceProvider.GetRequiredService<IApplicationUpdateService>();
        updateService.Should().BeSameAs(serviceProvider.GetRequiredService<IApplicationUpdateService>());
        updateService.Should().BeSameAs(serviceProvider.GetRequiredService<ApplicationUpdateService>());
        serviceProvider.GetRequiredService<IAppVersionDialogService>().Should().BeOfType<AppVersionDialogService>();
    }

    [Fact]
    public void AddAtcAppVersion_BindsTheOptionsFromAppSettings()
    {
        // Arrange
        const string json = """
            {
              "AppVersion": {
                "GitHub": { "Owner": "atc-net-apps", "Repository": "atc-soft-log-viewer" },
                "InstallerAssetPattern": "AtcSoft.Log.Viewer.Installer.msi",
                "UpdateAction": "OpenReleasePage",
                "CheckOnStartup": false,
                "StartupDelay": "00:00:10",
                "CheckInterval": "06:00:00",
                "IncludePrereleases": true,
                "CurrentVersion": "v1.0.0-beta.2",
                "RequestTimeout": "00:00:20",
                "DisableEnvironmentVariable": "ATCSOFT_LOGVIEWER_SKIP_UPDATE_CHECK",
                "ReleaseSourceEnvironmentVariable": "ATCSOFT_LOGVIEWER_RELEASE_URL",
                "About": {
                  "ApplicationName": "Log Viewer",
                  "Description": "Reads logs.",
                  "LicenseUrl": "https://example.com/license",
                  "Width": 500,
                  "Links": [ { "Text": "Docs", "Url": "https://example.com/docs" } ]
                }
              }
            }
            """;
        var configuration = BuildConfiguration(json);
        var services = new ServiceCollection();

        // Act
        services.AddAtcAppVersion(configuration.GetSection("AppVersion"));
        using var serviceProvider = services.BuildServiceProvider();
        var updateService = serviceProvider.GetRequiredService<ApplicationUpdateService>();
        var options = serviceProvider.GetRequiredService<AppVersionOptions>();

        // Assert
        var gitHub = updateService.Provider.Should().BeOfType<GitHubApplicationUpdateProvider>().Subject;
        gitHub.Owner.Should().Be("atc-net-apps");
        gitHub.Repository.Should().Be("atc-soft-log-viewer");
        options.InstallerAssetPattern.Should().Be("AtcSoft.Log.Viewer.Installer.msi");
        options.UpdateAction.Should().Be(UpdateAction.OpenReleasePage);
        options.CheckOnStartup.Should().BeFalse();
        options.StartupDelay.Should().Be(TimeSpan.FromSeconds(10));
        options.CheckInterval.Should().Be(TimeSpan.FromHours(6));
        options.IncludePrereleases.Should().BeTrue();
        updateService.CurrentVersion.Should().Be(ApplicationVersion.Parse("1.0.0-beta.2"));
        options.RequestTimeout.Should().Be(TimeSpan.FromSeconds(20));
        options.DisableEnvironmentVariable.Should().Be("ATCSOFT_LOGVIEWER_SKIP_UPDATE_CHECK");
        options.ReleaseSourceEnvironmentVariable.Should().Be("ATCSOFT_LOGVIEWER_RELEASE_URL");
        options.About.ApplicationName.Should().Be("Log Viewer");
        options.About.Description.Should().Be("Reads logs.");
        options.About.LicenseUrl.Should().Be(new Uri("https://example.com/license"));
        options.About.RepositoryUrl.Should().Be(new Uri("https://github.com/atc-net-apps/atc-soft-log-viewer"));
        options.About.Width.Should().Be(500);
        options.About.Links.Should().ContainSingle().Which.Should().Be(new AboutLink("Docs", new Uri("https://example.com/docs")));
    }

    [Fact]
    public void AddAtcAppVersion_BindsTheDownloadSettingsFromAppSettings()
    {
        // Arrange
        const string json = """
            {
              "AppVersion": {
                "UpdateAction": "DownloadAndInstall",
                "DownloadIdleTimeout": "00:01:00",
                "DownloadFolder": "C:\\Updates",
                "RequireChecksum": true,
                "InstallerArguments": [ "/passive", "/norestart" ],
                "TrustedSignerThumbprints": [ "0123456789ABCDEF0123456789ABCDEF01234567" ]
              }
            }
            """;
        var configuration = BuildConfiguration(json);
        var services = new ServiceCollection();

        // Act
        services.AddAtcAppVersion(configuration.GetSection("AppVersion"));
        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<AppVersionOptions>();

        // Assert
        options.UpdateAction.Should().Be(UpdateAction.DownloadAndInstall);
        options.DownloadIdleTimeout.Should().Be(TimeSpan.FromMinutes(1));
        options.DownloadFolder.Should().Be(@"C:\Updates");
        options.RequireChecksum.Should().BeTrue();
        options.InstallerArguments.Should().Equal("/passive", "/norestart");
        options.TrustedSignerThumbprints.Should().Equal("0123456789ABCDEF0123456789ABCDEF01234567");
    }

    [Fact]
    public void AddAtcAppVersion_FromConfiguration_FillsTheRepositoryLinkBeforeTheServiceIsCreated()
    {
        // Arrange
        var configuration = BuildConfiguration("""
            { "GitHub": { "Owner": "atc-net-apps", "Repository": "atc-soft-storage-organizer" } }
            """);
        var services = new ServiceCollection();

        // Act
        services.AddAtcAppVersion(configuration);
        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<AppVersionOptions>();

        // Assert
        options.About.RepositoryUrl.Should().Be(new Uri("https://github.com/atc-net-apps/atc-soft-storage-organizer"));
        options.Provider.Should().BeOfType<GitHubApplicationUpdateProvider>();
    }

    [Fact]
    public void AddAtcAppVersion_FromConfiguration_KeepsAnOwnRepositoryLink()
    {
        // Arrange
        var configuration = BuildConfiguration("""
            {
              "GitHub": { "Owner": "atc-net-apps", "Repository": "atc-soft-storage-organizer" },
              "About": { "RepositoryUrl": "https://example.com/source" }
            }
            """);
        var services = new ServiceCollection();

        // Act
        services.AddAtcAppVersion(configuration);
        using var serviceProvider = services.BuildServiceProvider();

        // Assert
        serviceProvider.GetRequiredService<AppVersionOptions>().About.RepositoryUrl.Should().Be(new Uri("https://example.com/source"));
    }

    [Fact]
    public void AddAtcAppVersion_CodeWinsOverTheConfiguration()
    {
        // Arrange
        var configuration = BuildConfiguration("""
            { "GitHub": { "Owner": "atc-net-apps", "Repository": "atc-soft-log-viewer" }, "CheckInterval": "06:00:00" }
            """);
        var provider = new FakeUpdateProvider();
        var services = new ServiceCollection();

        // Act
        services.AddAtcAppVersion(configuration, options =>
        {
            options.Provider = provider;
            options.CheckInterval = TimeSpan.FromHours(1);
        });
        using var serviceProvider = services.BuildServiceProvider();

        // Assert
        serviceProvider.GetRequiredService<ApplicationUpdateService>().Provider.Should().BeSameAs(provider);
        serviceProvider.GetRequiredService<AppVersionOptions>().CheckInterval.Should().Be(TimeSpan.FromHours(1));
    }

    [Fact]
    public void AddAtcAppVersion_EmptySection_DisablesChecks()
    {
        // Arrange
        var configuration = BuildConfiguration("{}");
        var services = new ServiceCollection();

        // Act
        services.AddAtcAppVersion(configuration.GetSection("AppVersion"));
        using var serviceProvider = services.BuildServiceProvider();

        // Assert
        serviceProvider.GetRequiredService<IApplicationUpdateService>().State.Should().Be(ApplicationUpdateState.Disabled);
    }

    [StaFact]
    public void AddAtcAppVersion_BindsTheAboutLogoAndTextFromAppSettings()
    {
        // Arrange
        var logoPath = Path.Combine(Path.GetTempPath(), $"atc-appversion-logo-{Guid.NewGuid():N}.png");
        WritePng(logoPath);

        try
        {
            var json = $$"""
                {
                  "About": {
                    "ShowIcon": false,
                    "Logo": "{{logoPath.Replace("\\", "/", StringComparison.Ordinal)}}",
                    "LogoHeight": 72,
                    "AdditionalText": "Licensed to the model railway club."
                  }
                }
                """;
            var services = new ServiceCollection();

            // Act
            services.AddAtcAppVersion(BuildConfiguration(json));
            using var serviceProvider = services.BuildServiceProvider();
            var about = serviceProvider.GetRequiredService<AppVersionOptions>().About;

            // Assert
            about.ShowIcon.Should().BeFalse();
            about.Logo.Should().NotBeNull();
            about.Logo!.Width.Should().BeApproximately(4, 0.01);
            about.LogoHeight.Should().Be(72);
            about.AdditionalText.Should().Be("Licensed to the model railway club.");
        }
        finally
        {
            TryDelete(logoPath);
        }
    }

    [Theory]
    [InlineData("1.4.0")]
    [InlineData("v1.4.0-beta.2")]
    public void ApplicationVersion_ConvertsFromAndToText(string text)
    {
        // Arrange
        var converter = System.ComponentModel.TypeDescriptor.GetConverter(typeof(ApplicationVersion?));

        // Act
        var version = (ApplicationVersion?)converter.ConvertFromInvariantString(text);

        // Assert
        version.Should().Be(ApplicationVersion.Parse(text));
        converter.ConvertToInvariantString(version).Should().Be(ApplicationVersion.Parse(text).ToString());
    }

    private static IConfiguration BuildConfiguration(string json)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));
        return new ConfigurationBuilder()
            .AddJsonStream(stream)
            .Build();
    }

    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (IOException)
        {
            // WPF keeps the image file open; the temp folder cleans it up later.
        }
    }

    private static void WritePng(string path)
    {
        var bitmap = System.Windows.Media.Imaging.BitmapSource.Create(
            4,
            4,
            96,
            96,
            System.Windows.Media.PixelFormats.Bgra32,
            palette: null,
            new byte[64],
            16);
        var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
        encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));
        using var stream = File.Create(path);
        encoder.Save(stream);
    }
}