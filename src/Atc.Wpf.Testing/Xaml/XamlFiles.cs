namespace Atc.Wpf.Testing.Xaml;

/// <summary>
/// The XAML files of some folders, read as XML with line numbers: never as WPF objects.
/// </summary>
internal static class XamlFiles
{
    public static readonly XNamespace Xaml = "http://schemas.microsoft.com/winfx/2006/xaml";

    private static readonly XNamespace MarkupCompatibility = "http://schemas.openxmlformats.org/markup-compatibility/2006";
    private static readonly XNamespace Design = "http://schemas.microsoft.com/expression/blend/2008";
    private static readonly char[] FolderSeparators = [System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar];

    public static IReadOnlyList<string> Find(IEnumerable<string> folders)
    {
        ArgumentNullException.ThrowIfNull(folders);

        var files = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var folder in folders)
        {
            if (string.IsNullOrEmpty(folder))
            {
                throw new ArgumentException("A folder is null or empty.", nameof(folders));
            }

            var fullPath = System.IO.Path.GetFullPath(folder);
            if (File.Exists(fullPath))
            {
                files.Add(fullPath);
                continue;
            }

            if (!Directory.Exists(fullPath))
            {
                throw new DirectoryNotFoundException(
                    $"The folder '{fullPath}' does not exist; a check of no files would find nothing.");
            }

            foreach (var file in Directory.EnumerateFiles(fullPath, "*.xaml", SearchOption.AllDirectories))
            {
                if (!IsInSkippedFolder(System.IO.Path.GetRelativePath(fullPath, file)))
                {
                    files.Add(file);
                }
            }
        }

        return [.. files];
    }

    public static XDocument? Load(
        string file,
        ICollection<XamlFinding> findings)
    {
        try
        {
            return XDocument.Load(file, LoadOptions.SetLineInfo);
        }
        catch (XmlException ex)
        {
            findings.Add(new XamlFinding(DisplayPath(file), ex.LineNumber, $"is not well-formed XML: {ex.Message}"));
            return null;
        }
    }

    public static string DisplayPath(string file)
    {
        var root = RepositoryRoot.TryGetPath();
        if (root is not null)
        {
            var relative = System.IO.Path.GetRelativePath(root, file);
            if (!relative.StartsWith("..", StringComparison.Ordinal) && !System.IO.Path.IsPathRooted(relative))
            {
                return relative.Replace('\\', '/');
            }
        }

        return file.Replace('\\', '/');
    }

    public static int LineOf(XObject node)
    {
        IXmlLineInfo info = node;
        return info.HasLineInfo() ? info.LineNumber : 0;
    }

    /// <summary>
    /// The elements of a document in order, without what only a designer reads: elements and attributes in the
    /// namespaces <c>mc:Ignorable</c> names (<c>d:</c>), and the content of <c>x:Code</c> and <c>x:XData</c>.
    /// </summary>
    public static IEnumerable<XElement> Elements(XDocument document)
    {
        if (document.Root is null)
        {
            yield break;
        }

        var ignorable = IgnorableNamespaces(document.Root);
        var stack = new Stack<XElement>();
        stack.Push(document.Root);

        while (stack.Count > 0)
        {
            var element = stack.Pop();
            if (IsDesignOnly(element, ignorable))
            {
                continue;
            }

            yield return element;

            foreach (var child in element.Elements().Reverse())
            {
                stack.Push(child);
            }
        }
    }

    public static IEnumerable<XAttribute> Attributes(XElement element)
    {
        var ignorable = IgnorableNamespaces(element.Document?.Root ?? element);
        return element
            .Attributes()
            .Where(attribute => !attribute.IsNamespaceDeclaration &&
                                attribute.Name.Namespace != Xaml &&
                                attribute.Name.Namespace != MarkupCompatibility &&
                                !ignorable.Contains(attribute.Name.Namespace));
    }

    private static bool IsCodeOrData(XElement element)
        => element.Name.Namespace == Xaml &&
           element.Name.LocalName is "Code" or "XData";

    public static bool IsDesignOnly(
        XElement element,
        HashSet<XNamespace> ignorable)
        => ignorable.Contains(element.Name.Namespace) || IsCodeOrData(element);

    public static HashSet<XNamespace> IgnorableNamespaces(XElement root)
    {
        var namespaces = new HashSet<XNamespace> { Design };
        var prefixes = root.Attribute(MarkupCompatibility + "Ignorable")?.Value;
        if (prefixes is null)
        {
            return namespaces;
        }

        foreach (var prefix in prefixes.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (root.GetNamespaceOfPrefix(prefix) is { } ignorable)
            {
                namespaces.Add(ignorable);
            }
        }

        return namespaces;
    }

    private static bool IsInSkippedFolder(string relativePath)
    {
        var parts = relativePath.Split(FolderSeparators);
        for (var i = 0; i < parts.Length - 1; i++)
        {
            var part = parts[i];
            if (part.Equals("bin", StringComparison.OrdinalIgnoreCase) ||
                part.Equals("obj", StringComparison.OrdinalIgnoreCase) ||
                part.StartsWith('.'))
            {
                return true;
            }
        }

        return false;
    }
}