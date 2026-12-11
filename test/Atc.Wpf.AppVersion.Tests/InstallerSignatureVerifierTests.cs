namespace Atc.Wpf.AppVersion.Tests;

public sealed class InstallerSignatureVerifierTests : IDisposable
{
    private readonly string folder = Path.Combine(Path.GetTempPath(), "Atc.Wpf.AppVersion.Tests", Guid.NewGuid().ToString("N"));

    public InstallerSignatureVerifierTests()
        => Directory.CreateDirectory(folder);

    // The runtime's own library has an embedded Authenticode signature by Microsoft.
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

    // Read the other way Windows offers, apart from the verifier, to check it.
    private static System.Security.Cryptography.X509Certificates.X509Certificate2 ReadSigner(
        string path)
    {
#pragma warning disable SYSLIB0057 // There is no loader for the signer of a signed file.
        using var signed = System.Security.Cryptography.X509Certificates.X509Certificate.CreateFromSignedFile(path);
#pragma warning restore SYSLIB0057
        return new System.Security.Cryptography.X509Certificates.X509Certificate2(signed);
    }
}