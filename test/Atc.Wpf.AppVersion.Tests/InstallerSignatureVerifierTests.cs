namespace Atc.Wpf.AppVersion.Tests;

public sealed class InstallerSignatureVerifierTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "Atc.Wpf.AppVersion.Tests", Guid.NewGuid().ToString("N"));

    public InstallerSignatureVerifierTests()
        => Directory.CreateDirectory(folder);

    /// <summary>
    /// The runtime's own library has an embedded Authenticode signature by Microsoft.
    /// </summary>
    private static string SignedFile => typeof(object).Assembly.Location;

    public void Dispose()
    {
        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch (IOException)
        {
            // A file still closing stays in the temporary folder.
        }
    }

    [Fact]
    public void NoTrustedSigners_IsNotRequired()
        => InstallerSignatureVerifier.IsRequired([]).Should().BeFalse();

    [Fact]
    public void AnUnsignedInstaller_IsRefused()
    {
        // Arrange
        var path = Path.Combine(folder, "App.exe");
        File.WriteAllBytes(path, FakeDownloadProvider.CreateContent(4096));

        // Act
        var reason = InstallerSignatureVerifier.Verify(path, [GetSignerThumbprint(SignedFile)]);

        // Assert
        reason.Should().NotBeNull();
    }

    [Fact]
    public void ASignedInstaller_WithItsSignersThumbprint_IsAccepted()
    {
        // Arrange
        var thumbprint = GetSignerThumbprint(SignedFile);

        // Act
        var reason = InstallerSignatureVerifier.Verify(SignedFile, ["0000000000000000000000000000000000000000", thumbprint]);

        // Assert
        reason.Should().BeNull();
    }

    [Fact]
    public void ASignedInstaller_WithItsThumbprintWrittenAsWindowsShowsIt_IsAccepted()
    {
        // Arrange: lower case with spaces, and the invisible mark a copy from the certificate dialog brings along.
        var thumbprint = GetSignerThumbprint(SignedFile).ToLowerInvariant();
        var written = "\u200e" + string.Join(' ', thumbprint.Chunk(2).Select(pair => new string(pair)));

        // Act
        var reason = InstallerSignatureVerifier.Verify(SignedFile, [written]);

        // Assert
        reason.Should().BeNull();
    }

    [Fact]
    public void ASignedInstaller_WithItsSignersSha256Thumbprint_IsAccepted()
    {
        // Arrange
        using var certificate = ReadSigner(SignedFile);
        var thumbprint = certificate.GetCertHashString(HashAlgorithmName.SHA256);

        // Act
        var reason = InstallerSignatureVerifier.Verify(SignedFile, [thumbprint]);

        // Assert
        reason.Should().BeNull();
    }

    /// <summary>
    /// Tools and settings files often name the algorithm in front of the digits; its letters and digits are not part
    /// of the thumbprint ("sha256" has the hex digits a, 2, 5 and 6).
    /// </summary>
    [Theory]
    [InlineData("sha256:")]
    [InlineData("SHA256: ")]
    [InlineData("sha-256=")]
    public void ASignedInstaller_WithItsSha256ThumbprintAfterTheAlgorithmsName_IsAccepted(
        string prefix)
    {
        // Arrange
        using var certificate = ReadSigner(SignedFile);
        var thumbprint = prefix + certificate.GetCertHashString(HashAlgorithmName.SHA256);

        // Act
        var reason = InstallerSignatureVerifier.Verify(SignedFile, [thumbprint]);

        // Assert
        reason.Should().BeNull();
    }

    [Theory]
    [InlineData("sha1:")]
    [InlineData("SHA-1 ")]
    public void ASignedInstaller_WithItsSha1ThumbprintAfterTheAlgorithmsName_IsAccepted(
        string prefix)
    {
        // Arrange
        var thumbprint = prefix + GetSignerThumbprint(SignedFile);

        // Act
        var reason = InstallerSignatureVerifier.Verify(SignedFile, [thumbprint]);

        // Assert
        reason.Should().BeNull();
    }

    [Theory]
    [InlineData("sha256:AB:CD:EF", "ABCDEF")]
    [InlineData("AB:CD:EF", "ABCDEF")]
    [InlineData("  sha1 = ab cd ef", "ABCDEF")]
    public void Normalize_DropsTheAlgorithmsNameAndTheSeparators(
        string written,
        string expected)
        => InstallerSignatureVerifier.Normalize(written).Should().Be(expected);

    [Fact]
    public void ASignedInstaller_ByAnotherSigner_IsRefused()
    {
        // Act
        var reason = InstallerSignatureVerifier.Verify(SignedFile, ["0123456789ABCDEF0123456789ABCDEF01234567"]);

        // Assert
        reason.Should().NotBeNull();
    }

    [Fact]
    public void ASignedInstallerThatWasChanged_IsRefused()
    {
        // Arrange: the same signature over other bytes.
        var path = Path.Combine(folder, "Changed.dll");
        var bytes = File.ReadAllBytes(SignedFile);
        bytes[bytes.Length / 3] ^= 0xFF;
        File.WriteAllBytes(path, bytes);

        // Act
        var reason = InstallerSignatureVerifier.Verify(path, [GetSignerThumbprint(SignedFile)]);

        // Assert
        reason.Should().NotBeNull();
    }

    [Fact]
    public void InstallOnExit_AnInstallerNotSignedByATrustedSigner_IsNotStarted()
    {
        // Arrange
        var path = Path.Combine(folder, "App.exe");
        var content = FakeDownloadProvider.CreateContent(4096);
        File.WriteAllBytes(path, content);
        var started = new List<string>();
        var options = new AppVersionOptions { StartInstaller = started.Add };
        options.TrustedSignerThumbprints.Add(GetSignerThumbprint(SignedFile));
        var installOnExit = new InstallOnExit(options, NullLogger.Instance);
        installOnExit.Schedule(path, SHA256.HashData(content));

        // Act
        var run = installOnExit.Run();

        // Assert
        run.Should().BeFalse();
        started.Should().BeEmpty();
    }

    [Fact]
    public void InstallOnExit_AnInstallerSignedByATrustedSigner_IsStarted()
    {
        // Arrange
        var path = Path.Combine(folder, "App.dll");
        File.Copy(SignedFile, path);
        var started = new List<string>();
        var options = new AppVersionOptions { StartInstaller = started.Add };
        options.TrustedSignerThumbprints.Add(GetSignerThumbprint(SignedFile));
        var installOnExit = new InstallOnExit(options, NullLogger.Instance);
        installOnExit.Schedule(path, InstallerDownloader.ComputeSha256(path));

        // Act
        var run = installOnExit.Run();

        // Assert
        run.Should().BeTrue();
        started.Should().Equal(path);
    }

    private static string GetSignerThumbprint(string path)
    {
        using var certificate = ReadSigner(path);
        return certificate.Thumbprint;
    }

    /// <summary>
    /// Read the other way Windows offers, apart from the verifier, to check it.
    /// </summary>
    private static System.Security.Cryptography.X509Certificates.X509Certificate2 ReadSigner(
        string path)
    {
#pragma warning disable SYSLIB0057 // There is no loader for the signer of a signed file.
        using var signed = System.Security.Cryptography.X509Certificates.X509Certificate.CreateFromSignedFile(path);
#pragma warning restore SYSLIB0057
        return new System.Security.Cryptography.X509Certificates.X509Certificate2(signed);
    }
}