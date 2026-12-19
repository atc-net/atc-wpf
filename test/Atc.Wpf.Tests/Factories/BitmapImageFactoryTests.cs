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

    [StaTheory]
    [InlineData(200, 100, 50, 50, 25)]
    [InlineData(100, 200, 50, 25, 50)]
    [InlineData(120, 120, 60, 60, 60)]
    public void TryCreateThumbnail_FitsTheLongestSideInTheBox_AndKeepsTheAspectRatio(
        int width,
        int height,
        int maxPixelSize,
        int expectedWidth,
        int expectedHeight)
    {
        using var stream = new MemoryStream(File.ReadAllBytes(WritePng(width, height)));

        var image = BitmapImageFactory.TryCreateThumbnail(stream, maxPixelSize);

        Assert.NotNull(image);
        Assert.True(image.IsFrozen);
        Assert.True(stream.CanRead);
        Assert.Equal(expectedWidth, image.PixelWidth);
        Assert.Equal(expectedHeight, image.PixelHeight);
    }

    [StaFact]
    public void TryCreateThumbnail_APictureThatFitsAlready_KeepsItsOwnSize()
    {
        using var stream = new MemoryStream(File.ReadAllBytes(WritePng(40, 30)));

        var image = BitmapImageFactory.TryCreateThumbnail(stream, maxPixelSize: 256);

        Assert.NotNull(image);
        Assert.Equal(40, image.PixelWidth);
        Assert.Equal(30, image.PixelHeight);
    }

    [StaFact]
    public void TryCreateThumbnail_FromAStreamThatCannotSeek_FitsTheBox()
    {
        using var stream = new ForwardOnlyStream(File.ReadAllBytes(WritePng(300, 150)));

        var image = BitmapImageFactory.TryCreateThumbnail(stream, maxPixelSize: 100);

        Assert.NotNull(image);
        Assert.Equal(100, image.PixelWidth);
        Assert.Equal(50, image.PixelHeight);
    }

    [StaFact]
    public void TryCreateThumbnail_ReadsFromTheStreamsPosition_AndLeavesItOpen()
    {
        var picture = File.ReadAllBytes(WritePng(90, 180));
        using var stream = new MemoryStream();
        stream.Write([1, 2, 3]);
        stream.Write(picture);
        stream.Position = 3;

        var image = BitmapImageFactory.TryCreateThumbnail(stream, maxPixelSize: 60);

        Assert.NotNull(image);
        Assert.Equal(30, image.PixelWidth);
        Assert.Equal(60, image.PixelHeight);
        Assert.True(stream.CanRead);
    }

    [StaFact]
    public void TryCreate_AStreamNotAtItsStart_IsReadFromItsPosition()
    {
        var picture = File.ReadAllBytes(WritePng(90, 180));
        using var stream = new MemoryStream();
        stream.Write([1, 2, 3]);
        stream.Write(picture);
        stream.Position = 3;

        var image = BitmapImageFactory.TryCreate(stream, decodePixelWidth: 45);

        Assert.NotNull(image);
        Assert.Equal(45, image.PixelWidth);
        Assert.Equal(90, image.PixelHeight);
        Assert.True(stream.CanRead);
    }

    [StaFact]
    public void TryCreateThumbnail_NoStream_OrNotAPicture_ReturnsNull()
    {
        Assert.Null(BitmapImageFactory.TryCreateThumbnail(null, maxPixelSize: 64));

        using var stream = new MemoryStream([1, 2, 3, 4]);
        Assert.Null(BitmapImageFactory.TryCreateThumbnail(stream, maxPixelSize: 64));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void TryCreateThumbnail_NoBox_Throws(int maxPixelSize)
    {
        using var stream = new MemoryStream([1, 2, 3, 4]);

        Assert.Throws<ArgumentOutOfRangeException>(() => BitmapImageFactory.TryCreateThumbnail(stream, maxPixelSize));
    }

    [StaFact]
    public void TryCreateThumbnailFromFile_FitsTheBox_WithoutKeepingTheFileOpen()
    {
        var path = WritePng(64, 256);

        var image = BitmapImageFactory.TryCreateThumbnailFromFile(path, maxPixelSize: 128);
        File.Delete(path);

        Assert.NotNull(image);
        Assert.False(File.Exists(path));
        Assert.Equal(32, image.PixelWidth);
        Assert.Equal(128, image.PixelHeight);
    }

    [StaFact]
    public void TryCreateThumbnailFromFile_MissingOrBrokenFile_ReturnsNull()
    {
        var broken = Path.Combine(folder, "broken.png");
        File.WriteAllText(broken, "this is not a picture");

        Assert.Null(BitmapImageFactory.TryCreateThumbnailFromFile(null, maxPixelSize: 64));
        Assert.Null(BitmapImageFactory.TryCreateThumbnailFromFile(Path.Combine(folder, "missing.png"), maxPixelSize: 64));
        Assert.Null(BitmapImageFactory.TryCreateThumbnailFromFile(broken, maxPixelSize: 64));
    }

    [StaFact]
    public void Create_FromAStream_DecodesAtTheAskedSize_AndIsFrozen()
    {
        using var stream = new MemoryStream(File.ReadAllBytes(WritePng(80, 40)));

        var image = BitmapImageFactory.Create(stream, decodePixelWidth: 20);

        Assert.True(image.IsFrozen);
        Assert.Equal(20, image.PixelWidth);
        Assert.Equal(10, image.PixelHeight);
    }

    [StaFact]
    public void Create_NotAPicture_ThrowsTheDecodersReason()
    {
        using var stream = new MemoryStream([1, 2, 3, 4]);

        var exception = Assert.ThrowsAny<Exception>(() => BitmapImageFactory.Create(stream));

        Assert.IsAssignableFrom<NotSupportedException>(exception);
        Assert.False(string.IsNullOrWhiteSpace(exception.Message));
    }

    /// <summary>
    /// WPF's decoder throws other types for a picture that is cut short or damaged: FileFormatException mostly, and an
    /// IOException for a bitmap cut inside its header. Which one can depend on the Windows build: for a TIFF cut short,
    /// Windows 11 throws a FileFormatException and the build server's Windows Server a COMException. Create throws
    /// NotSupportedException for each of them.
    /// </summary>
    [StaTheory]
    [InlineData("png", 8, typeof(FileFormatException))]
    [InlineData("png", 33, typeof(FileFormatException))]
    [InlineData("jpeg", 20, typeof(FileFormatException))]
    [InlineData("tiff", 8, typeof(FileFormatException), typeof(System.Runtime.InteropServices.COMException))]
    [InlineData("bmp", 14, typeof(IOException))]
    public void Create_ABrokenPicture_ThrowsNotSupported_WithTheDecodersException(
        string format,
        int length,
        params Type[] decoderExceptions)
    {
        using var stream = new MemoryStream(Encode(format)[..length]);

        var exception = Assert.Throws<NotSupportedException>(() => BitmapImageFactory.Create(stream));

        Assert.NotNull(exception.InnerException);
        Assert.Contains(exception.InnerException.GetType(), decoderExceptions);
        Assert.Equal(exception.InnerException.Message, exception.Message);
    }

    [Fact]
    public void Create_NoStream_Throws()
        => Assert.Throws<ArgumentNullException>(() => BitmapImageFactory.Create((Stream)null!));

    [StaFact]
    public void CreateFromFile_DecodesAtTheAskedWidth_WithoutKeepingTheFileOpen()
    {
        var path = WritePng(200, 100);

        var image = BitmapImageFactory.CreateFromFile(path, decodePixelWidth: 50);
        File.Delete(path);

        Assert.False(File.Exists(path));
        Assert.Equal(50, image.PixelWidth);
        Assert.Equal(25, image.PixelHeight);
    }

    [StaFact]
    public void CreateFromFile_MissingFile_ThrowsFileNotFound()
        => Assert.Throws<FileNotFoundException>(() => BitmapImageFactory.CreateFromFile(Path.Combine(folder, "missing.png")));

    [StaFact]
    public void CreateFromFile_BrokenFile_ThrowsTheDecodersReason()
    {
        var path = Path.Combine(folder, "broken.png");
        File.WriteAllText(path, "this is not a picture");

        var exception = Assert.ThrowsAny<Exception>(() => BitmapImageFactory.CreateFromFile(path));

        Assert.IsAssignableFrom<NotSupportedException>(exception);
    }

    [StaTheory]
    [InlineData("png", 33)]
    [InlineData("bmp", 14)]
    public void CreateFromFile_APictureCutShort_ThrowsNotSupported_NotAFileError(
        string format,
        int length)
    {
        var path = Path.Combine(folder, $"cut.{format}");
        File.WriteAllBytes(path, Encode(format)[..length]);

        var exception = Assert.Throws<NotSupportedException>(() => BitmapImageFactory.CreateFromFile(path));

        Assert.NotNull(exception.InnerException);
    }

    private static byte[] Encode(string format)
    {
        BitmapEncoder encoder = format switch
        {
            "png" => new PngBitmapEncoder(),
            "jpeg" => new JpegBitmapEncoder(),
            "tiff" => new TiffBitmapEncoder(),
            "bmp" => new BmpBitmapEncoder(),
            _ => throw new ArgumentOutOfRangeException(nameof(format), format, message: null),
        };

        const int width = 64;
        const int height = 48;
        var pixels = new byte[width * height * 4];
        Array.Fill(pixels, (byte)0x80);
        encoder.Frames.Add(BitmapFrame.Create(BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32, palette: null, pixels, width * 4)));

        using var memory = new MemoryStream();
        encoder.Save(memory);
        return memory.ToArray();
    }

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

    private sealed class ForwardOnlyStream(byte[] bytes) : Stream
    {
        private readonly MemoryStream inner = new(bytes, writable: false);

        public override bool CanRead => true;

        public override bool CanSeek => false;

        public override bool CanWrite => false;

        public override long Length => throw new NotSupportedException();

        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override int Read(
            byte[] buffer,
            int offset,
            int count)
            => inner.Read(buffer, offset, count);

        public override void Flush()
        {
        }

        public override long Seek(
            long offset,
            SeekOrigin origin)
            => throw new NotSupportedException();

        public override void SetLength(long value)
            => throw new NotSupportedException();

        public override void Write(
            byte[] buffer,
            int offset,
            int count)
            => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                inner.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}