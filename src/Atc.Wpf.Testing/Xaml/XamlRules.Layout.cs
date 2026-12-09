namespace Atc.Wpf.Testing.Xaml;

/// <content>
/// The checks that dialogs keep an overview.
/// </content>
public static partial class XamlRules
{
    private const string PresentationNamespace = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";

    private static readonly string[] DefaultGroupTypeNames = ["GroupBox", "GroupBoxExpander"];
    private static readonly string[] DefaultWindowTypeNames = ["Window", "NiceWindow", "NiceDialogBox", "RibbonWindow"];
    private static readonly char[] HeaderKeyEnd = [',', '}'];

    /// <summary>
    /// Finds the group boxes inside a group box, also through a view shown inside one: an element whose type is the
    /// <c>x:Class</c> of another file in the folders is followed into that file. Several groups go in tabs instead.
    /// </summary>
    /// <param name="folders">The folders (or single <c>.xaml</c> files) to check; the views shown inside group boxes are followed only into these.</param>
    /// <param name="groupTypeNames">The element names that are group boxes; <c>GroupBox</c> and <c>GroupBoxExpander</c> when <see langword="null"/>.</param>
    /// <returns>The findings, each at the inner group box, once.</returns>
    public static IReadOnlyList<XamlFinding> FindNestedGroupBoxes(
        IEnumerable<string> folders,
        IEnumerable<string>? groupTypeNames = null)
    {
        var files = XamlFiles.Find(folders);
        var groupTypes = new HashSet<string>(groupTypeNames ?? DefaultGroupTypeNames, StringComparer.Ordinal);
        var findings = new List<XamlFinding>();
        var views = new List<XamlView>();

        foreach (var file in files)
        {
            if (XamlFiles.Load(file, findings) is { Root: not null } document)
            {
                views.Add(new XamlView(file, XamlFiles.DisplayPath(file), document.Root, XamlFiles.IgnorableNamespaces(document.Root)));
            }
        }

        var walk = new GroupBoxWalk(groupTypes, new XamlViewIndex(views), findings);

        foreach (var view in views)
        {
            walk.Visit(view.Root, [], view, new HashSet<string>(StringComparer.OrdinalIgnoreCase) { view.File });
        }

        return findings;
    }

    /// <summary>
    /// Finds the dialogs larger than the app's main window: a window whose <c>Width</c>, <c>MinWidth</c> or
    /// <c>MaxWidth</c> (or height) is larger than the limit, or that sizes itself to its content without a
    /// <c>MaxWidth</c> (or <c>MaxHeight</c>), which has no limit.
    /// </summary>
    /// <param name="folders">The folders (or single <c>.xaml</c> files) to check.</param>
    /// <param name="maxWidth">The largest width a dialog may have, such as the main window's width (see <see cref="ReadWindowSize"/>).</param>
    /// <param name="maxHeight">The largest height a dialog may have.</param>
    /// <param name="windowTypeNames">The root element names that are windows; <c>Window</c>, <c>NiceWindow</c>, <c>NiceDialogBox</c> and <c>RibbonWindow</c> when <see langword="null"/>.</param>
    /// <returns>The findings, in file order.</returns>
    /// <remarks>
    /// The main window itself (a file named <c>MainWindow.xaml</c>) and windows that open maximized
    /// (<c>WindowState="Maximized"</c>) or full screen (a <c>NiceWindow</c> with <c>IsFullScreen="True"</c>) are left
    /// out; a bound <c>IsFullScreen</c> is checked at the window's own size. A maximum that is not a number, such as
    /// <c>MaxWidth="{x:Static SystemParameters.MaximizedPrimaryScreenWidth}"</c>, counts as a maximum; only numbers
    /// are compared with the limit.
    /// </remarks>
    public static IReadOnlyList<XamlFinding> FindOversizedDialogs(
        IEnumerable<string> folders,
        double maxWidth,
        double maxHeight,
        IEnumerable<string>? windowTypeNames = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxWidth);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxHeight);

        var files = XamlFiles.Find(folders);
        var windowTypes = new HashSet<string>(windowTypeNames ?? DefaultWindowTypeNames, StringComparer.Ordinal);
        var findings = new List<XamlFinding>();

        foreach (var file in files)
        {
            if (string.Equals(System.IO.Path.GetFileName(file), "MainWindow.xaml", StringComparison.OrdinalIgnoreCase) ||
                XamlFiles.Load(file, findings) is not { Root: { } root } ||
                !windowTypes.Contains(root.Name.LocalName) ||
                string.Equals(root.Attribute("WindowState")?.Value, "Maximized", StringComparison.Ordinal) ||
                string.Equals(root.Attribute("IsFullScreen")?.Value, "True", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var display = XamlFiles.DisplayPath(file);
            findings.AddRange(SizeProblems(root, "Width", maxWidth).Select(problem => new XamlFinding(display, problem.Line, problem.Message)));
            findings.AddRange(SizeProblems(root, "Height", maxHeight).Select(problem => new XamlFinding(display, problem.Line, problem.Message)));
        }

        return findings;
    }

    /// <summary>
    /// Reads the size a window's XAML gives it, such as the main window's for <see cref="FindOversizedDialogs"/>.
    /// </summary>
    /// <param name="file">The window's <c>.xaml</c> file.</param>
    /// <returns>The <c>Width</c> and <c>Height</c> of the root element; <see langword="null"/> when it does not set both as numbers.</returns>
    public static Size? ReadWindowSize(string file)
    {
        ArgumentException.ThrowIfNullOrEmpty(file);

        var root = XDocument.Load(System.IO.Path.GetFullPath(file)).Root;
        return root is not null && Number(root, "Width") is { } width && Number(root, "Height") is { } height
            ? new Size(width, height)
            : null;
    }

    private static IEnumerable<(int Line, string Message)> SizeProblems(
        XElement window,
        string axis,
        double max)
    {
        foreach (var name in new[] { axis, "Min" + axis, "Max" + axis })
        {
            if (Number(window, name) is { } value && value > max)
            {
                yield return (
                    XamlFiles.LineOf(window.Attribute(name)!),
                    $"{name}={value.ToString(CultureInfo.InvariantCulture)} is more than the main window's " +
                    $"{max.ToString(CultureInfo.InvariantCulture)}");
            }
        }

        var sizeToContent = window.Attribute("SizeToContent")?.Value ?? "Manual";
        if (sizeToContent.Contains(axis, StringComparison.Ordinal) && window.Attribute("Max" + axis) is null)
        {
            yield return (
                XamlFiles.LineOf(window),
                $"sizes its {axis.ToLowerInvariant()} to its content without a Max{axis}; " +
                $"set one of at most {max.ToString(CultureInfo.InvariantCulture)}");
        }
    }

    private sealed record XamlView(
        string File,
        string Display,
        XElement Root,
        HashSet<XNamespace> Ignorable);

    /// <summary>
    /// The views of the folders by their <c>x:Class</c>: by full name, and by short name when it is unique.
    /// </summary>
    private sealed class XamlViewIndex
    {
        private readonly Dictionary<string, XamlView> byFullName = new(StringComparer.Ordinal);
        private readonly Dictionary<string, XamlView?> byShortName = new(StringComparer.Ordinal);

        public XamlViewIndex(IEnumerable<XamlView> views)
        {
            foreach (var view in views)
            {
                if (view.Root.Attribute(XamlFiles.Xaml + "Class")?.Value is not { Length: > 0 } className)
                {
                    continue;
                }

                byFullName.TryAdd(className, view);
                var shortName = className[(className.LastIndexOf('.') + 1)..];
                byShortName[shortName] = byShortName.ContainsKey(shortName) ? null : view;
            }
        }

        public XamlView? Resolve(XElement element)
        {
            var localName = element.Name.LocalName;
            var ns = element.Name.NamespaceName;
            if (localName.Contains('.', StringComparison.Ordinal) ||
                string.Equals(ns, PresentationNamespace, StringComparison.Ordinal))
            {
                return null;
            }

            const string clrNamespace = "clr-namespace:";
            if (ns.StartsWith(clrNamespace, StringComparison.Ordinal))
            {
                var name = ns[clrNamespace.Length..];
                var semicolon = name.IndexOf(';', StringComparison.Ordinal);
                if (semicolon >= 0)
                {
                    name = name[..semicolon];
                }

                return byFullName.GetValueOrDefault($"{name}.{localName}");
            }

            return byShortName.GetValueOrDefault(localName);
        }
    }

    /// <summary>
    /// Walks the views, keeping the group boxes the walk is inside.
    /// </summary>
    private sealed class GroupBoxWalk(
        HashSet<string> groupTypes,
        XamlViewIndex index,
        List<XamlFinding> findings)
    {
        private readonly HashSet<string> reported = new(StringComparer.Ordinal);

        public void Visit(
            XElement element,
            IReadOnlyList<string> boxes,
            XamlView view,
            IReadOnlySet<string> followed)
        {
            if (XamlFiles.IsDesignOnly(element, view.Ignorable))
            {
                return;
            }

            if (groupTypes.Contains(element.Name.LocalName))
            {
                var label = Describe(element);
                var line = XamlFiles.LineOf(element);
                if (boxes.Count > 0 && reported.Add($"{view.Display}:{line.ToString(CultureInfo.InvariantCulture)}"))
                {
                    findings.Add(new XamlFinding(
                        view.Display,
                        line,
                        $"{label} is inside {string.Join(" > ", boxes)}; a group box holds no group box: put the groups in tabs"));
                }

                boxes = [.. boxes, label];
            }

            if (boxes.Count > 0 &&
                index.Resolve(element) is { } part &&
                !followed.Contains(part.File))
            {
                var through = $"{element.Name.LocalName} ({view.Display}:{XamlFiles.LineOf(element).ToString(CultureInfo.InvariantCulture)})";
                Visit(part.Root, [.. boxes, through], part, new HashSet<string>(followed, StringComparer.OrdinalIgnoreCase) { part.File });
            }

            foreach (var child in element.Elements())
            {
                Visit(child, boxes, view, followed);
            }
        }

        private static string Describe(XElement element)
        {
            var header = element.Attribute("Header")?.Value;
            if (string.IsNullOrWhiteSpace(header))
            {
                return element.Name.LocalName;
            }

            var key = header.IndexOf("Key=", StringComparison.Ordinal);
            if (key >= 0)
            {
                header = header[(key + 4)..].Split(HeaderKeyEnd)[0].Trim();
            }

            return $"{element.Name.LocalName} \"{header}\"";
        }
    }
}