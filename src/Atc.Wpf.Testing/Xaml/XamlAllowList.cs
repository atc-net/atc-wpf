namespace Atc.Wpf.Testing.Xaml;

/// <summary>
/// The literal texts a view may keep, each with the reason, for <see cref="XamlRules.FindLiteralTexts"/>.
/// </summary>
/// <remarks>
/// <para>
/// One entry per line: <c>path|text|why</c>, such as
/// <c>src/MyApp/MainWindow.xaml|.:: My App ::.|the product name</c>. The path is the file's path relative to the
/// repository root (any ending of the file's path at a folder boundary matches), or <c>*</c> for every file. The text
/// is the value as XAML gives it (entities such as <c>&amp;amp;</c> decoded). Lines that start with <c>#</c> and empty
/// lines are skipped.
/// </para>
/// <para>
/// A line without a reason is a finding of its own, and so is an entry for a checked file whose text is no longer
/// there.
/// </para>
/// </remarks>
public sealed class XamlAllowList
{
    private readonly List<Entry> entries = [];
    private readonly List<XamlFinding> problems = [];

    private XamlAllowList(
        string source,
        IEnumerable<string> lines)
    {
        Source = source;
        var lineNumber = 0;

        foreach (var line in lines)
        {
            lineNumber++;
            Add(line, lineNumber);
        }
    }

    /// <summary>
    /// Gets where the entries came from: the file, or the name given to <see cref="Parse"/>.
    /// </summary>
    public string Source { get; }

    /// <summary>
    /// Gets the number of entries.
    /// </summary>
    public int Count => entries.Count;

    /// <summary>
    /// Reads an allow list from a file.
    /// </summary>
    /// <param name="path">The file; a relative path is taken from the test binaries' folder, where a file copied to the output lands.</param>
    /// <returns>The allow list.</returns>
    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    public static XamlAllowList Load(string path)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);

        var fullPath = System.IO.Path.GetFullPath(path, AppContext.BaseDirectory);
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"The allow list '{fullPath}' does not exist.", fullPath);
        }

        return new XamlAllowList(XamlFiles.DisplayPath(fullPath), File.ReadAllLines(fullPath));
    }

    /// <summary>
    /// Reads an allow list from lines of text.
    /// </summary>
    /// <param name="lines">The lines, each <c>path|text|why</c>.</param>
    /// <param name="source">The name the findings about the lines give as their file.</param>
    /// <returns>The allow list.</returns>
    public static XamlAllowList Parse(
        IEnumerable<string> lines,
        string source = "allow list")
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(source);

        return new XamlAllowList(source, lines);
    }

    internal IReadOnlyList<XamlFinding> Problems => problems;

    internal Usage StartUsage()
        => new(this);

    private void Add(
        string line,
        int lineNumber)
    {
        if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('#'))
        {
            return;
        }

        var parts = line.Split('|');
        if (parts.Length < 3 || parts[0].Trim().Length == 0 || string.IsNullOrWhiteSpace(string.Join('|', parts[2..])))
        {
            problems.Add(new XamlFinding(
                Source,
                lineNumber,
                $"'{line}' has no reason; write path|text|why"));
            return;
        }

        entries.Add(new Entry(parts[0].Trim().Replace('\\', '/'), parts[1], lineNumber));
    }

    /// <summary>
    /// Which entries one check used, so one allow list can serve checks that run at the same time.
    /// </summary>
    internal sealed class Usage
    {
        private readonly XamlAllowList owner;
        private readonly bool[] fileChecked;
        private readonly bool[] used;

        public Usage(XamlAllowList owner)
        {
            this.owner = owner;
            fileChecked = new bool[owner.entries.Count];
            used = new bool[owner.entries.Count];
        }

        public bool Allows(
            string file,
            string text)
        {
            var allowed = false;

            for (var i = 0; i < owner.entries.Count; i++)
            {
                var entry = owner.entries[i];
                if (!entry.Matches(file))
                {
                    continue;
                }

                fileChecked[i] = true;

                if (string.Equals(entry.Text, text, StringComparison.Ordinal))
                {
                    used[i] = true;
                    allowed = true;
                }
            }

            return allowed;
        }

        public void MarkChecked(string file)
        {
            for (var i = 0; i < owner.entries.Count; i++)
            {
                if (owner.entries[i].Matches(file))
                {
                    fileChecked[i] = true;
                }
            }
        }

        public IEnumerable<XamlFinding> StaleEntries()
        {
            for (var i = 0; i < owner.entries.Count; i++)
            {
                var entry = owner.entries[i];
                if (fileChecked[i] && !used[i] && !entry.IsAnyFile)
                {
                    yield return new XamlFinding(
                        owner.Source,
                        entry.Line,
                        $"'{entry.Path}|{entry.Text}' is allowed, but the text is no longer in the file; remove the line");
                }
            }
        }
    }

    private sealed class Entry(
        string path,
        string text,
        int line)
    {
        public string Path { get; } = path;

        public string Text { get; } = text;

        public int Line { get; } = line;

        public bool IsAnyFile
            => string.Equals(Path, "*", StringComparison.Ordinal);

        public bool Matches(string file)
        {
            if (IsAnyFile)
            {
                return true;
            }

            if (!file.EndsWith(Path, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return file.Length == Path.Length ||
                   Path.StartsWith('/') ||
                   file[file.Length - Path.Length - 1] == '/';
        }
    }
}