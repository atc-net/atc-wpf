namespace Atc.Wpf.Tests.Translation;

/// <summary>
/// UiCulturePreference keeps the language the user picked in a file and chooses the language to start in: the saved
/// one, the configured one, Windows' language when offered, then a fallback.
/// </summary>
public sealed class UiCulturePreferenceTests : IDisposable
{
    private static readonly CultureInfo English = new("en-US");
    private static readonly CultureInfo Danish = new("da-DK");
    private static readonly CultureInfo German = new("de-DE");
    private static readonly CultureInfo[] Offered = [English, Danish, German];

    private readonly string folder = Path.Combine(Path.GetTempPath(), "Atc.Wpf.Tests", "UiCulturePreference", Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(folder))
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    [Theory]
    [InlineData("da-DK", "de-DE", "fr-FR", "da-DK")]
    [InlineData("fr-FR", "de-DE", "da-DK", "de-DE")]
    [InlineData(null, null, "da", "da-DK")]
    [InlineData(null, null, "fr-FR", "en-US")]
    [InlineData("fr-FR", null, "ja-JP", "en-US")]
    [InlineData("da", null, "fr-FR", "da-DK")]
    public void The_saved_language_wins_then_the_configured_then_Windows_when_offered_then_the_fallback(
        string? saved,
        string? configured,
        string windows,
        string expected)
    {
        // Act
        var chosen = UiCulturePreference.Choose(
            saved is null ? null : new CultureInfo(saved),
            configured is null ? null : new CultureInfo(configured),
            new CultureInfo(windows),
            Offered,
            English);

        // Assert
        chosen.Name.Should().Be(expected);
    }

    [Fact]
    public void Without_offered_languages_every_language_counts()
    {
        // Act
        var saved = UiCulturePreference.Choose(new CultureInfo("fr-FR"), German, Danish, offered: null, English);
        var windows = UiCulturePreference.Choose(saved: null, configured: null, new CultureInfo("ja-JP"), [], English);

        // Assert
        saved.Name.Should().Be("fr-FR");
        windows.Name.Should().Be("ja-JP");
    }

    [Fact]
    public void A_configured_language_that_is_not_offered_is_still_used()
        => UiCulturePreference.Choose(saved: null, new CultureInfo("fr-FR"), Danish, Offered, English).Name.Should().Be("fr-FR");

    [Fact]
    public void A_saved_language_is_read_back_and_its_folder_made()
    {
        // Arrange
        var file = Path.Combine(folder, "Settings", "language.json");

        // Act
        var saved = UiCulturePreference.Save(file, Danish);

        // Assert
        saved.Should().BeTrue();
        UiCulturePreference.ReadSaved(file)?.Name.Should().Be("da-DK");
        File.ReadAllText(file).Should().Be("{\"UiCulture\":\"da-DK\"}");
        Directory.GetFiles(Path.GetDirectoryName(file)!).Should().ContainSingle();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not json")]
    [InlineData("{\"UiCulture\":\"not a culture name!\"}")]
    [InlineData("{\"UiCulture\":\"\"}")]
    [InlineData("{}")]
    public void A_missing_or_damaged_file_is_no_pick(string? content)
    {
        // Arrange
        Directory.CreateDirectory(folder);
        var file = Path.Combine(folder, "language.json");

        if (content is not null)
        {
            File.WriteAllText(file, content);
        }

        // Act
        var saved = UiCulturePreference.ReadSaved(file);

        // Assert
        saved.Should().BeNull();
    }

    /// <summary>
    /// .NET starts a thread's UI culture as Windows' display language for the user; the language Windows was installed
    /// in (CultureInfo.InstalledUICulture) can be another.
    /// </summary>
    [Fact]
    public Task Windows_language_is_the_users_display_language()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_windows_language_is_the_users_display_language));

    [Fact]
    public void Inside_windows_language_is_the_users_display_language()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        // Arrange
        string? startOfANewThread = null;
        var thread = new Thread(() => startOfANewThread = CultureInfo.CurrentUICulture.Name);
        thread.Start();
        thread.Join();

        // Act
        var windows = UiCulturePreference.WindowsLanguage;

        // Assert
        windows.Name.Should().Be(startOfANewThread);
    }

    /// <summary>
    /// A second start, such as after a settings file was reloaded, switches to its start language while the first
    /// start's saving is on: that is not the user's pick either.
    /// </summary>
    [Fact]
    public Task In_an_app_a_second_start_is_not_saved()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_in_an_app_a_second_start_is_not_saved));

    [Fact]
    public void Inside_in_an_app_a_second_start_is_not_saved()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        // Arrange
        var first = Path.Combine(folder, "first.json");
        var second = Path.Combine(folder, "second.json");
        CultureManager.SupportedCultures = Offered;
        UiCulturePreference.Start(first, configured: German, fallback: English);
        CultureManager.UiCulture = English;

        // Act
        var started = UiCulturePreference.Start(second, configured: Danish, fallback: English);

        // Assert
        started.Name.Should().Be("da-DK");
        UiCulturePreference.ReadSaved(first)?.Name.Should().Be("en-US");
        File.Exists(second).Should().BeFalse();
    }

    [Fact]
    public Task In_an_app_the_start_is_not_saved_and_every_later_pick_is()
        => ProcessOfItsOwn.RunAsync(nameof(Inside_in_an_app_the_start_is_not_saved_and_every_later_pick_is));

    [Fact]
    public void Inside_in_an_app_the_start_is_not_saved_and_every_later_pick_is()
    {
        ProcessOfItsOwn.SkipUnlessInside();

        // Arrange
        var file = Path.Combine(folder, "language.json");
        CultureManager.SupportedCultures = Offered;
        CultureManager.UiCulture = English;

        // Act & Assert
        var first = UiCulturePreference.Start(file, configured: German, fallback: English);
        first.Name.Should().Be("de-DE");
        CultureManager.UiCulture.Name.Should().Be("de-DE");
        File.Exists(file).Should().BeFalse("the language the app starts in is not the user's pick");

        CultureManager.UiCulture = Danish;
        UiCulturePreference.ReadSaved(file)?.Name.Should().Be("da-DK");

        var next = UiCulturePreference.Start(file, configured: German, fallback: English);
        next.Name.Should().Be("da-DK");

        UiCulturePreference.Stop();
        CultureManager.UiCulture = English;
        UiCulturePreference.ReadSaved(file)?.Name.Should().Be("da-DK");
        UiCulturePreference.FilePath.Should().BeNull();
    }
}