namespace Atc.Wpf.Documents.TextFormatters.SourceCode.Format;

/// <summary>
/// CSharp.
/// </summary>
[SuppressMessage("Usage", "CA1724", Justification = "OK.")]
public sealed class CSharp : CLike
{
    /// <summary>
    /// The list of C# keywords.
    /// </summary>
    protected override string Keywords => "abstract as async await "
                                          + "base bool break byte "
                                          + "case catch char checked class const continue "
                                          + "decimal default delegate do double dynamic "
                                          + "else enum event explicit extern "
                                          + "false finally fixed float for foreach "
                                          + "get global goto "
                                          + "if implicit in init int interface internal is "
                                          + "lock long "
                                          + "nameof namespace new null "
                                          + "object operator out override "
                                          + "partial params private protected public "
                                          + "record readonly ref required return "
                                          + "set sbyte sealed short sizeof stackalloc static string struct switch "
                                          + "this throw true try typeof "
                                          + "uint ulong unchecked unsafe ushort using value var "
                                          + "virtual void volatile "
                                          + "when where while with yield";

    /// <summary>
    /// The list of C# preprocessors.
    /// </summary>
    protected override string Preprocessors
        => "#if #else #elif #endif #define #undef #warning "
           + "#error #line #region #endregion #pragma";
}