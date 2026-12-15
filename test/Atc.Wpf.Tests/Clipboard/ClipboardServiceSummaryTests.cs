namespace Atc.Wpf.Tests.Clipboard;

/// <summary>
/// The clipboard history's summaries are texts a person reads: in the app's language, also when the entry is read on
/// the monitoring thread. In the UI culture group, which runs alone, so no other test writes to the clipboard meanwhile.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class ClipboardServiceSummaryTests : IDisposable
{
    private readonly CultureInfo originalUiCulture = CultureManager.UiCulture;

    public void Dispose()
        => CultureManager.UiCulture = originalUiCulture;

    [StaTheory]
    [InlineData("en-US", 1, "1 file")]
    [InlineData("en-US", 2, "2 files")]
    [InlineData("da-DK", 1, "1 fil")]
    [InlineData("da-DK", 2, "2 filer")]
    [InlineData("de-DE", 1, "1 Datei")]
    [InlineData("de-DE", 3, "3 Dateien")]
    public void SetFileDropList_Summary_CountsTheFilesInTheAppsLanguage(
        string cultureName,
        int fileCount,
        string expected)
    {
        // Arrange
        CultureManager.UiCulture = new CultureInfo(cultureName);
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);

        // Act
        sut.SetFileDropList(Files(fileCount));

        // Assert
        Assert.Equal(expected, Assert.Single(sut.History).Summary);
    }

    [StaTheory]
    [InlineData("en-US", "Image 16x16")]
    [InlineData("da-DK", "Billede 16x16")]
    [InlineData("de-DE", "Bild 16x16")]
    public void SetImage_Summary_IsInTheAppsLanguage(
        string cultureName,
        string expected)
    {
        // Arrange
        CultureManager.UiCulture = new CultureInfo(cultureName);
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);

        // Act
        sut.SetImage(Image());

        // Assert
        Assert.Equal(expected, Assert.Single(sut.History).Summary);
    }

    [StaTheory]
    [InlineData("en-US", "Format: Atc.Wpf.Tests.Format")]
    [InlineData("da-DK", "Dataformat: Atc.Wpf.Tests.Format")]
    [InlineData("de-DE", "Datenformat: Atc.Wpf.Tests.Format")]
    public void SetData_Summary_NamesTheFormatInTheAppsLanguage(
        string cultureName,
        string expected)
    {
        // Arrange
        CultureManager.UiCulture = new CultureInfo(cultureName);
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);

        // Act
        sut.SetData("Atc.Wpf.Tests.Format", "data");

        // Assert
        Assert.Equal(expected, Assert.Single(sut.History).Summary);
    }

    [WpfFact]
    public async Task WhileMonitoring_FilesCopiedByAnotherApp_AreSummarizedInTheAppsLanguage()
    {
        // Arrange
        CultureManager.UiCulture = new CultureInfo("da-DK");
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        sut.StartMonitoring();

        // Act
        System.Windows.Clipboard.SetFileDropList(Files(2));
        sut.OnClipboardUpdate();
        var entry = await ReadEntryAsync(sut, ClipboardDataType.FileDropList);
        sut.StopMonitoring();

        // Assert
        Assert.Equal("2 filer", entry?.Summary);
    }

    [WpfFact]
    public async Task WhileMonitoring_AnImageCopiedByAnotherApp_IsSummarizedInTheAppsLanguage()
    {
        // Arrange
        CultureManager.UiCulture = new CultureInfo("de-DE");
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        sut.StartMonitoring();

        // Act
        System.Windows.Clipboard.SetImage(Image());
        sut.OnClipboardUpdate();
        var entry = await ReadEntryAsync(sut, ClipboardDataType.Image);
        sut.StopMonitoring();

        // Assert
        Assert.Equal("Bild 16x16", entry?.Summary);
    }

    [WpfFact]
    public async Task WhileMonitoring_DataInAnotherFormat_IsSummarizedInTheAppsLanguage()
    {
        // Arrange
        CultureManager.UiCulture = new CultureInfo("da-DK");
        using var sut = new ClipboardService(Dispatcher.CurrentDispatcher);
        sut.StartMonitoring();

        // Act
        System.Windows.Clipboard.SetData("Atc.Wpf.Tests.Format", "data");
        sut.OnClipboardUpdate();
        var entry = await ReadEntryAsync(sut, ClipboardDataType.Other);
        sut.StopMonitoring();

        // Assert
        Assert.Equal("Andre data", entry?.Summary);
    }

    private static StringCollection Files(int count)
    {
        var files = new StringCollection();

        for (var i = 1; i <= count; i++)
        {
            files.Add(Path.Combine(Path.GetTempPath(), $"ClipboardServiceSummaryTests-{Guid.NewGuid():N}-{i}.txt"));
        }

        return files;
    }

    private static BitmapSource Image()
    {
        const int size = 16;
        var pixels = new byte[size * size * 4];
        System.Security.Cryptography.RandomNumberGenerator.Fill(pixels);

        for (var i = 3; i < pixels.Length; i += 4)
        {
            pixels[i] = 0xFF;
        }

        var image = BitmapSource.Create(size, size, 96, 96, PixelFormats.Bgra32, palette: null, pixels, size * 4);
        image.Freeze();
        return image;
    }

    private static async Task<ClipboardEntry?> ReadEntryAsync(
        ClipboardService service,
        ClipboardDataType dataType)
    {
        var deadline = DateTime.UtcNow.AddSeconds(5);
        while (DateTime.UtcNow < deadline)
        {
            var entry = service.History.FirstOrDefault(e => e.DataType == dataType);
            if (entry is not null)
            {
                return entry;
            }

            await Task.Delay(25);
        }

        return null;
    }
}