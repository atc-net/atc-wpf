// ReSharper disable IdentifierTypo
// ReSharper disable InconsistentNaming
namespace Atc.Wpf.AppVersion.Internal;

/// <summary>
/// Checks that an installer has a valid Authenticode signature (<c>WinVerifyTrust</c>) by one of the signers the
/// application trusts (<see cref="AppVersionOptions.TrustedSignerThumbprints"/>).
/// </summary>
/// <remarks>
/// The signature proves who published the installer, which the checksum of the release can't: the checksum comes
/// from the same server as the file. Revocation is not checked online, so a check never waits for the network (it
/// also runs while the application exits); the pinned signer is the trust.
/// </remarks>
internal static class InstallerSignatureVerifier
{
    private const uint WtdUiNone = 2;
    private const uint WtdRevokeNone = 0;
    private const uint WtdChoiceFile = 1;
    private const uint WtdStateActionVerify = 1;
    private const uint WtdStateActionClose = 2;
    private const uint WtdCacheOnlyUrlRetrieval = 0x00001000;
    private const uint WtdRevocationCheckNone = 0x00000010;

    private static readonly Guid GenericVerifyV2 = new("00AAC56B-CD44-11d0-8CC2-00C04FC295EE");

    /// <summary>
    /// The names of the hash algorithms a thumbprint may be written after.
    /// </summary>
    private static readonly string[] AlgorithmNames = ["sha-256", "sha256", "sha-1", "sha1"];

    /// <summary>
    /// Tells whether installers must be signed: when the application names at least one trusted signer.
    /// </summary>
    /// <param name="trustedThumbprints">The thumbprints of the trusted signers.</param>
    /// <returns><see langword="true"/> when a signature is checked.</returns>
    public static bool IsRequired(IEnumerable<string> trustedThumbprints)
    {
        ArgumentNullException.ThrowIfNull(trustedThumbprints);

        return trustedThumbprints.Any(thumbprint => Normalize(thumbprint).Length > 0);
    }

    /// <summary>
    /// Checks that a file has a valid Authenticode signature by one of the trusted signers.
    /// </summary>
    /// <param name="path">The installer.</param>
    /// <param name="trustedThumbprints">
    /// The SHA-1 or SHA-256 thumbprints of the signing certificates, in hexadecimal; case, spaces and colons don't matter.
    /// </param>
    /// <returns><see langword="null"/> when the file passes; else why it doesn't, for the log.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Any failure to read the signature means the installer is not trusted; the reason is given back.")]
    public static string? Verify(
        string path,
        IEnumerable<string> trustedThumbprints)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(trustedThumbprints);

        var trusted = trustedThumbprints
            .Select(Normalize)
            .Where(thumbprint => thumbprint.Length > 0)
            .ToHashSet(StringComparer.Ordinal);

        if (trusted.Count == 0)
        {
            return "no trusted signer is configured";
        }

        try
        {
            var (result, signer) = VerifyTrust(path);
            using (signer)
            {
                if (result != 0)
                {
                    return string.Format(
                        CultureInfo.InvariantCulture,
                        "the file has no valid Authenticode signature (WinVerifyTrust 0x{0:X8})",
                        result);
                }

                if (signer is null)
                {
                    return "its signer could not be read";
                }

                var sha1 = signer.Thumbprint;
                var sha256 = signer.GetCertHashString(HashAlgorithmName.SHA256);

                return trusted.Contains(sha1) || trusted.Contains(sha256)
                    ? null
                    : $"it is signed by '{signer.Subject}' ({sha1}), who is not a trusted signer";
            }
        }
        catch (Exception ex)
        {
            return $"its signature could not be checked: {ex.Message}";
        }
    }

    /// <summary>
    /// Writes a thumbprint the way it is compared: upper-case hexadecimal digits only, without the spaces, colons and
    /// invisible marks a copy from Windows' certificate dialog brings along, and without the algorithm's name a tool or
    /// settings file may put in front (<c>sha256:</c>, <c>SHA-1 </c>): its letters and digits are not part of the
    /// thumbprint, and a thumbprint never starts with an <c>s</c>.
    /// </summary>
    /// <param name="thumbprint">The thumbprint as written.</param>
    /// <returns>The hexadecimal digits in upper case.</returns>
    internal static string Normalize(string? thumbprint)
    {
        if (thumbprint is null)
        {
            return string.Empty;
        }

        var start = 0;
        while (start < thumbprint.Length &&
               (char.IsWhiteSpace(thumbprint[start]) ||
                char.GetUnicodeCategory(thumbprint[start]) == UnicodeCategory.Format))
        {
            start++;
        }

        foreach (var algorithmName in AlgorithmNames)
        {
            if (thumbprint.AsSpan(start).StartsWith(algorithmName, StringComparison.OrdinalIgnoreCase))
            {
                start += algorithmName.Length;
                break;
            }
        }

        return new string(thumbprint[start..].Where(char.IsAsciiHexDigit).Select(char.ToUpperInvariant).ToArray());
    }

    /// <summary>
    /// Runs <c>WinVerifyTrust</c> on a file and takes the certificate of the signer it checked.
    /// </summary>
    /// <param name="path">The file.</param>
    /// <returns>Zero when the signature is valid, else the error; and the signer's certificate, when there is one.</returns>
    private static (int Result, X509Certificate2? Signer) VerifyTrust(
        string path)
    {
        var fileInfo = new WinTrustFileInfo
        {
            CbStruct = (uint)Marshal.SizeOf<WinTrustFileInfo>(),
            PcwszFilePath = path,
        };

        var fileInfoPointer = Marshal.AllocHGlobal(Marshal.SizeOf<WinTrustFileInfo>());

        try
        {
            Marshal.StructureToPtr(fileInfo, fileInfoPointer, fDeleteOld: false);

            var data = new WinTrustData
            {
                CbStruct = (uint)Marshal.SizeOf<WinTrustData>(),
                DwUIChoice = WtdUiNone,
                FdwRevocationChecks = WtdRevokeNone,
                DwUnionChoice = WtdChoiceFile,
                PFile = fileInfoPointer,
                DwStateAction = WtdStateActionVerify,
                DwProvFlags = WtdCacheOnlyUrlRetrieval | WtdRevocationCheckNone,
            };

            var action = GenericVerifyV2;
            var result = NativeMethods.WinVerifyTrust(nint.Zero, ref action, ref data);

            try
            {
                return (result, result == 0 ? GetSigner(data.HWVTStateData) : null);
            }
            finally
            {
                data.DwStateAction = WtdStateActionClose;
                _ = NativeMethods.WinVerifyTrust(nint.Zero, ref action, ref data);
            }
        }
        finally
        {
            Marshal.DestroyStructure<WinTrustFileInfo>(fileInfoPointer);
            Marshal.FreeHGlobal(fileInfoPointer);
        }
    }

    /// <summary>
    /// Copies the certificate of the first signer out of the state <c>WinVerifyTrust</c> kept, before it is closed.
    /// </summary>
    /// <param name="stateData">The state data of the verification.</param>
    /// <returns>The signer's certificate; <see langword="null"/> when there is none.</returns>
    private static X509Certificate2? GetSigner(nint stateData)
    {
        var providerData = NativeMethods.WTHelperProvDataFromStateData(stateData);
        if (providerData == nint.Zero)
        {
            return null;
        }

        var signer = NativeMethods.WTHelperGetProvSignerFromChain(providerData, 0, fCounterSigner: false, 0);
        if (signer == nint.Zero)
        {
            return null;
        }

        var providerCertificate = NativeMethods.WTHelperGetProvCertFromChain(signer, 0);
        if (providerCertificate == nint.Zero)
        {
            return null;
        }

        // CRYPT_PROVIDER_CERT: a DWORD cbStruct, then the PCCERT_CONTEXT, aligned to a pointer.
        var certificateContext = Marshal.ReadIntPtr(providerCertificate, nint.Size);
        return certificateContext == nint.Zero
            ? null
            : new X509Certificate2(certificateContext);
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct WinTrustFileInfo
    {
        public uint CbStruct;

        [MarshalAs(UnmanagedType.LPWStr)]
        public string PcwszFilePath;

        public nint HFile;

        public nint PgKnownSubject;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct WinTrustData
    {
        public uint CbStruct;
        public nint PPolicyCallbackData;
        public nint PSIPClientData;
        public uint DwUIChoice;
        public uint FdwRevocationChecks;
        public uint DwUnionChoice;
        public nint PFile;
        public uint DwStateAction;
        public nint HWVTStateData;
        public nint PwszURLReference;
        public uint DwProvFlags;
        public uint DwUIContext;
        public nint PSignatureSettings;
    }

    private static class NativeMethods
    {
        [DllImport("wintrust.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        public static extern int WinVerifyTrust(
            nint hwnd,
            ref Guid pgActionID,
            ref WinTrustData pWVTData);

        [DllImport("wintrust.dll", ExactSpelling = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        public static extern nint WTHelperProvDataFromStateData(
            nint hStateData);

        [DllImport("wintrust.dll", ExactSpelling = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        public static extern nint WTHelperGetProvSignerFromChain(
            nint pProvData,
            uint idxSigner,
            [MarshalAs(UnmanagedType.Bool)] bool fCounterSigner,
            uint idxCounterSigner);

        [DllImport("wintrust.dll", ExactSpelling = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        public static extern nint WTHelperGetProvCertFromChain(
            nint pSgnr,
            uint idxCert);
    }
}