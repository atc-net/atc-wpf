namespace Atc.Wpf.AppVersion.Tests;

public sealed class AboutViewTests
{
    [StaFact]
    public void AboutView_ShowsTheSettings()
    {
        // Arrange
        var settings = new AboutDialogBoxSettings
        {
            ApplicationName = "Storage Organizer",
            Description = "Keeps the storage tidy.",
            Copyright = "© 2026 ATC",
            WebsiteUrl = new Uri("https://example.com"),
            RepositoryUrl = new Uri("https://github.com/atc-net-apps/atc-soft-storage-organizer"),
        };
        settings.Links.Add(new AboutLink("Wiki", new Uri("https://example.com/wiki")));

        // Act
        var view = new AboutView
        {
            Settings = settings,
            Version = ApplicationVersion.Parse("1.3.2"),
        };

        // Assert
        view.Model.ApplicationName.Should().Be("Storage Organizer");
        view.Model.VersionText.Should().Be("1.3.2");
        view.Model.Description.Should().Be("Keeps the storage tidy.");
        view.Model.HasCopyright.Should().BeTrue();
        view.Model.Links.Select(link => link.Url.Host).Should().Equal("example.com", "github.com", "example.com");
        view.Model.Links[^1].Text.Should().Be("Wiki");
    }

    /// <summary>
    /// An app in more languages gives the texts in the user's language: read each time the box opens, not set again
    /// after each language switch.
    /// </summary>
    [StaFact]
    public void AboutView_ReadsTheTextsFromTheProvidersEachTimeItOpens()
    {
        // Arrange
        var language = "en";
        var settings = new AboutDialogBoxSettings
        {
            ApplicationName = "Not shown",
            ApplicationNameProvider = () => language == "en" ? "Storage Organizer" : "Lageroprydning",
            DescriptionProvider = () => language == "en" ? "Keeps the storage tidy." : "Holder lageret ryddeligt.",
            AdditionalTextProvider = () => language == "en" ? "Licensed to ATC" : "Licenseret til ATC",
        };

        // Act
        var first = new AboutView { Settings = settings };
        language = "da";
        var second = new AboutView { Settings = settings };

        // Assert
        first.Model.ApplicationName.Should().Be("Storage Organizer");
        first.Model.Description.Should().Be("Keeps the storage tidy.");
        first.Model.AdditionalText.Should().Be("Licensed to ATC");
        second.Model.ApplicationName.Should().Be("Lageroprydning");
        second.Model.Description.Should().Be("Holder lageret ryddeligt.");
        second.Model.AdditionalText.Should().Be("Licenseret til ATC");
    }

    [StaFact]
    public void AboutView_UsesTheTextsWhenAProviderGivesNone()
    {
        // Arrange
        var settings = new AboutDialogBoxSettings
        {
            ApplicationName = "Storage Organizer",
            ApplicationNameProvider = () => " ",
            Description = "Keeps the storage tidy.",
            DescriptionProvider = () => null,
        };

        // Act
        var view = new AboutView { Settings = settings };

        // Assert
        view.Model.ApplicationName.Should().Be("Storage Organizer");
        view.Model.Description.Should().Be("Keeps the storage tidy.");
    }

    [StaFact]
    public void AboutView_DefaultsComeFromTheEntryAssembly()
    {
        // Act
        var view = new AboutView();

        // Assert
        view.Model.ApplicationName.Should().NotBeNullOrWhiteSpace();
        ApplicationVersion.TryParse(view.Model.VersionText, out _).Should().BeTrue();
        view.Model.Links.Should().BeEmpty();
    }

    [StaFact]
    public void AboutView_ShowsTheLogoAndTheAdditionalText()
    {
        // Arrange
        var logo = CreateImage();
        var icon = CreateImage();
        var settings = new AboutDialogBoxSettings
        {
            Icon = icon,
            ShowIcon = false,
            Logo = logo,
            LogoHeight = 80,
            AdditionalText = "Licensed to the model railway club." + Environment.NewLine + "Support: support@example.com",
        };

        // Act
        var view = new AboutView { Settings = settings };

        // Assert
        view.Model.HasLogo.Should().BeTrue();
        view.Model.Logo.Should().BeSameAs(logo);
        view.Model.LogoHeight.Should().Be(80);
        view.Model.HasIcon.Should().BeFalse();
        view.Model.HasAdditionalText.Should().BeTrue();
        view.Model.AdditionalText.Should().Contain("Support:");
    }

    [StaFact]
    public void AboutView_WithoutLogoOrAdditionalText_HidesThem()
    {
        // Act
        var view = new AboutView { Settings = new AboutDialogBoxSettings { Icon = CreateImage() } };

        // Assert
        view.Model.HasLogo.Should().BeFalse();
        view.Model.HasAdditionalText.Should().BeFalse();
        view.Model.HasIcon.Should().BeTrue();
    }

    [StaFact]
    public void AboutView_ExtraContentKeepsTheViewsDataContext()
    {
        // Arrange
        var extra = new TextBlock();
        var dataContext = new object();

        // Act
        var view = new AboutView
        {
            DataContext = dataContext,
            ExtraContent = extra,
        };
        view.Measure(new Size(400, 400));

        // Assert
        extra.DataContext.Should().BeSameAs(dataContext);
    }

    [StaFact]
    public void UpdateDialogViewModel_ShowsTheFoundUpdate()
    {
        // Arrange
        using var service = ApplicationUpdateNoticeTests.CreateServiceWithUpdate();

        // Act
        var model = new ApplicationUpdateDialogViewModel(service, new AboutDialogBoxSettings { ApplicationName = "Log Viewer" }, iconWindow: null);

        // Assert
        model.ApplicationName.Should().Be("Log Viewer");
        model.State.Should().Be(ApplicationUpdateState.UpdateAvailable);
        model.CurrentVersionText.Should().Be("1.3.0");
        model.LatestVersionText.Should().Be("1.4.0");
        model.IsUpdateAvailable.Should().BeTrue();
        model.HasReleaseNotes.Should().BeTrue();
        model.ReleaseNotesDocument.Should().NotBeNull();
        model.UpdateButtonText.Should().Be(Atc.Wpf.AppVersion.Resources.Miscellaneous.DownloadInstaller);
        model.Detach();
    }

    private static System.Windows.Media.Imaging.BitmapSource CreateImage()
        => System.Windows.Media.Imaging.BitmapSource.Create(
            2,
            2,
            96,
            96,
            System.Windows.Media.PixelFormats.Bgra32,
            palette: null,
            new byte[16],
            8);
}