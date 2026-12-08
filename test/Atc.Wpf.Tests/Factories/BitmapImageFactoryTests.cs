namespace Atc.Wpf.Tests.Factories;

public sealed class BitmapImageFactoryTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "atc-wpf-tests", Guid.NewGuid().ToString("N"));

    public BitmapImageFactoryTests()
        => Directory.CreateDirectory(folder);

    public void Dispose()
    {
        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch (IOException)
        {
            // A temp folder left behind is harmless.
        }
    }

    [StaFact]
    public void TryCreateFromFile_DecodesAtTheAskedWidth_AndKeepsTheAspectRatio()
    {
        var path = WritePng(200, 100);

        var image = BitmapImageFactory.TryCreateFromFile(path, decodePixelWidth: 50);

        Assert.NotNull(image);
        Assert.Equal(50, image.PixelWidth);
        Assert.Equal(25, image.PixelHeight);
    }

    [StaFact]
    public void TryCreateFromFile_WithoutADecodeSize_KeepsTheSizeOfThePicture()
    {
        var image = BitmapImageFactory.TryCreateFromFile(WritePng(40, 30));

        Assert.NotNull(image);
        Assert.Equal(40, image.PixelWidth);
        Assert.Equal(30, image.PixelHeight);
    }

    [StaFact]
    public void TryCreateFromFile_DoesNotKeepTheFileOpen()
    {
        var path = WritePng(20, 20);

        var image = BitmapImageFactory.TryCreateFromFile(path, decodePixelWidth: 10);
        File.Delete(path);

        Assert.NotNull(image);
        Assert.False(File.Exists(path));
        Assert.Equal(10, image.PixelWidth);
    }

    [StaFact]
    public void TryCreateFromFile_IsFrozen_AndCanBeMadeOnAnotherThread()
    {
        var path = WritePng(64, 32);

        var image = Task.Run(() => BitmapImageFactory.TryCreateFromFile(path, decodePixelWidth: 32)).GetAwaiter().GetResult();

        Assert.NotNull(image);
        Assert.True(image.IsFrozen);
        Assert.Equal(32, image.PixelWidth);
        Assert.Equal(16, new Image { Source = image }.Source.Height, precision: 0);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("does-not-exist.png")]
    public void TryCreateFromFile_MissingFile_ReturnsNull(string? fileName)
        => Assert.Null(BitmapImageFactory.TryCreateFromFile(fileName is { Length: > 0 } ? Path.Combine(folder, fileName) : fileName));

    [StaFact]
    public void TryCreateFromFile_BrokenFile_ReturnsNull()
    {
        var path = Path.Combine(folder, "broken.png");
        File.WriteAllText(path, "this is not a picture");

        Assert.Null(BitmapImageFactory.TryCreateFromFile(path));
    }

    [StaFact]
    public void TryCreateFromFile_OnlyThePngSignature_ReturnsNull()
    {
        var path = WritePng(100, 100);
        var bytes = File.ReadAllBytes(path);
        File.WriteAllBytes(path, bytes[..8]);

        Assert.Null(BitmapImageFactory.TryCreateFromFile(path));
    }

    [StaFact]
    public void TryCreate_FromAStream_LeavesTheStreamOpen()
    {
        using var stream = new MemoryStream(File.ReadAllBytes(WritePng(80, 40)));

        var image = BitmapImageFactory.TryCreate(stream, decodePixelHeight: 20);

        Assert.NotNull(image);
        Assert.Equal(40, image.PixelWidth);
        Assert.Equal(20, image.PixelHeight);
        Assert.True(stream.CanRead);
    }

    [StaFact]
    public void TryCreate_NoStream_OrNotAPicture_ReturnsNull()
    {
        Assert.Null(BitmapImageFactory.TryCreate(null));

        using var stream = new MemoryStream([1, 2, 3, 4]);
        Assert.Null(BitmapImageFactory.TryCreate(stream));
    }

    [StaFact]
    public void TryCreateFromBase64_DecodesAtTheAskedWidth_AndIsFrozen()
    {
        var base64 = Convert.ToBase64String(File.ReadAllBytes(WritePng(120, 60)));

        var image = BitmapImageFactory.TryCreateFromBase64(base64, decodePixelWidth: 40);

        Assert.NotNull(image);
        Assert.True(image.IsFrozen);
        Assert.Equal(40, image.PixelWidth);
        Assert.Equal(20, image.PixelHeight);
    }

    [StaFact]
    public void TryCreateFromBase64_AcceptsADataUri()
    {
        var base64 = Convert.ToBase64String(File.ReadAllBytes(WritePng(16, 8)));

        var image = BitmapImageFactory.TryCreateFromBase64("data:image/png;base64," + base64);

        Assert.NotNull(image);
        Assert.Equal(16, image.PixelWidth);
    }

    [StaTheory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not base64 at all!")]
    [InlineData("AQIDBA==")]
    public void TryCreateFromBase64_EmptyText_NotBase64_OrNotAPicture_ReturnsNull(
        string? base64)
        => Assert.Null(BitmapImageFactory.TryCreateFromBase64(base64));

    [StaTheory]
    [InlineData("not base64 at all!")]
    [InlineData("AQIDBA==")]
    public void BitmapImageHelper_ConvertFromBase64_ReturnsNull_InsteadOfThrowing(
        string base64)
        => Assert.Null(BitmapImageHelper.ConvertFromBase64(base64));

    private string WritePng(
        int width,
        int height)
    {
        var pixels = new byte[width * height * 4];
        Array.Fill(pixels, (byte)0x80);
        var bitmap = BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32, palette: null, pixels, width * 4);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));

        var path = Path.Combine(folder, $"{Guid.NewGuid():N}.png");
        using var file = File.Create(path);
        encoder.Save(file);
        return path;
    }
}