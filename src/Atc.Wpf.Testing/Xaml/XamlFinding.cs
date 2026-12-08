namespace Atc.Wpf.Testing.Xaml;

/// <summary>
/// A place in a XAML file that breaks one of the <see cref="XamlRules"/>.
/// </summary>
/// <param name="File">
/// The file: relative to the repository root with forward slashes when it is inside it
/// (<see cref="RepositoryRoot"/>), otherwise its full path.
/// </param>
/// <param name="Line">The line, counted from 1; 0 when it is not known.</param>
/// <param name="Message">What is wrong, and what to do about it.</param>
public sealed record XamlFinding(
    string File,
    int Line,
    string Message)
{
    /// <summary>
    /// Returns the finding as one line: <c>file:line: message</c>.
    /// </summary>
    /// <returns>The finding as one line.</returns>
    public override string ToString()
        => $"{File}:{Line.ToString(CultureInfo.InvariantCulture)}: {Message}";
}