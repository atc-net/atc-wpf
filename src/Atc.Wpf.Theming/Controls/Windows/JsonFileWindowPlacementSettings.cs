namespace Atc.Wpf.Theming.Controls.Windows;

/// <summary>
/// Stores the placement of a window in a JSON file the app chooses (for example in its own data folder), instead of
/// the per-version <c>user.config</c> that <see cref="NiceWindow"/> uses by default. Several windows can share one
/// file, each under its own key.
/// </summary>
/// <remarks>
/// <para>Set it as <see cref="NiceWindow.WindowPlacementSettings"/> together with
/// <see cref="NiceWindow.SaveWindowPosition"/>; the window is then restored at its saved place, size and state
/// (maximized on the right monitor, with its normal size kept), and saved when it closes.</para>
/// <para>The file holds, per key, the show state and the normal (restored) bounds as Windows gives them in a
/// <c>WINDOWPLACEMENT</c>: physical pixels relative to the monitor's work area. A missing or damaged file means
/// "no saved placement", so the window opens at its default place; the next save writes a good file.</para>
/// <para>A save keeps the other keys in the file and replaces the file in one step (a temporary file that is moved
/// over it), so a failed save leaves the old file. Saves from one process are serialized per file; the file is not
/// meant to be shared by two processes at the same time.</para>
/// </remarks>
/// <example>
/// <code>
/// public static IWindowPlacementSettings MainWindowPlacement { get; } =
///     new JsonFileWindowPlacementSettings(Path.Combine(dataFolder, "window-placement.json"), key: "Main");
/// </code>
/// <code>
/// &lt;atc:NiceWindow
///     SaveWindowPosition="True"
///     WindowPlacementSettings="{x:Static local:AppPaths.MainWindowPlacement}" /&gt;
/// </code>
/// </example>
public sealed class JsonFileWindowPlacementSettings : IWindowPlacementSettings
{
    private const string ShowCmdName = "showCmd";
    private const string NormalPositionName = "normalPosition";

    private static readonly ConcurrentDictionary<string, object> FileLocks = new(StringComparer.OrdinalIgnoreCase);
    private static readonly ConcurrentDictionary<string, byte> ReportedDamagedFiles = new(StringComparer.OrdinalIgnoreCase);
    private static readonly JsonSerializerOptions WriteOptions = new() { WriteIndented = true };

    /// <summary>
    /// Initializes a new instance of the <see cref="JsonFileWindowPlacementSettings"/> class.
    /// </summary>
    /// <param name="filePath">The JSON file; its folder is created when the placement is saved.</param>
    /// <param name="key">The window's key in the file, so several windows can share it.</param>
    public JsonFileWindowPlacementSettings(
        string filePath,
        string key = "Main")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        FilePath = System.IO.Path.GetFullPath(filePath);
        Key = key;
    }

    /// <summary>
    /// Gets the full path of the JSON file.
    /// </summary>
    public string FilePath { get; }

    /// <summary>
    /// Gets the window's key in the file.
    /// </summary>
    public string Key { get; }

    /// <inheritdoc />
    public WindowPlacementSetting? Placement { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the settings must be upgraded. Always <see langword="false"/>: the
    /// file does not depend on the app's version, so there is nothing to upgrade.
    /// </summary>
    public bool UpgradeSettings
    {
        get => false;
        set
        {
            // Nothing to upgrade.
        }
    }

    /// <summary>
    /// Does nothing: the file does not depend on the app's version.
    /// </summary>
    public void Upgrade()
    {
        // Nothing to upgrade.
    }

    /// <summary>
    /// Reads the window's placement from the file. A missing file, a damaged file or a missing key gives
    /// <see cref="Placement"/> <see langword="null"/>.
    /// </summary>
    public void Reload()
    {
        lock (GetFileLock())
        {
            Placement = ReadFile() is { } root
                ? FromJson(root[Key])
                : null;
        }
    }

    /// <summary>
    /// Writes the window's placement to the file, keeping the other keys. A <see cref="Placement"/> of
    /// <see langword="null"/> (or with empty bounds) removes the window's key.
    /// </summary>
    /// <exception cref="System.IO.IOException">The file could not be written; the old file is left as it was.</exception>
    /// <exception cref="UnauthorizedAccessException">The file or its folder may not be written.</exception>
    public void Save()
    {
        lock (GetFileLock())
        {
            var root = ReadFile() ?? new JsonObject();

            if (ToJson(Placement) is { } entry)
            {
                root[Key] = entry;
            }
            else
            {
                root.Remove(Key);
            }

            WriteFile(root.ToJsonString(WriteOptions));
        }
    }

    private static JsonObject? ToJson(WindowPlacementSetting? placement)
    {
        if (placement is null)
        {
            return null;
        }

        var bounds = placement.normalPosition;
        if (bounds.IsEmpty ||
            !double.IsFinite(bounds.X) ||
            !double.IsFinite(bounds.Y) ||
            !double.IsFinite(bounds.Width) ||
            !double.IsFinite(bounds.Height))
        {
            return null;
        }

        return new JsonObject
        {
            [ShowCmdName] = placement.showCmd,
            [NormalPositionName] = new JsonObject
            {
                ["x"] = bounds.X,
                ["y"] = bounds.Y,
                ["width"] = bounds.Width,
                ["height"] = bounds.Height,
            },
        };
    }

    private static WindowPlacementSetting? FromJson(JsonNode? node)
    {
        if (node is not JsonObject entry ||
            !TryGetValue(entry[ShowCmdName], out uint showCmd) ||
            entry[NormalPositionName] is not JsonObject bounds ||
            !TryGetValue(bounds["x"], out double x) ||
            !TryGetValue(bounds["y"], out double y) ||
            !TryGetValue(bounds["width"], out double width) ||
            !TryGetValue(bounds["height"], out double height) ||
            width <= 0 ||
            height <= 0)
        {
            return null;
        }

        return new WindowPlacementSetting
        {
            showCmd = showCmd,
            normalPosition = new Rect(x, y, width, height),
        };
    }

    private static bool TryGetValue<T>(
        JsonNode? node,
        out T value)
    {
        if (node is JsonValue jsonValue &&
            jsonValue.TryGetValue(out T? result) &&
            result is not null)
        {
            value = result;
            return true;
        }

        value = default!;
        return false;
    }

    private object GetFileLock()
        => FileLocks.GetOrAdd(FilePath, static _ => new object());

    private JsonObject? ReadFile()
    {
        string text;

        try
        {
            if (!System.IO.File.Exists(FilePath))
            {
                return null;
            }

            text = System.IO.File.ReadAllText(FilePath);
        }
        catch (Exception ex) when (ex is System.IO.IOException or UnauthorizedAccessException)
        {
            ReportDamagedFile(ex.Message);
            return null;
        }

        try
        {
            if (JsonNode.Parse(text) is JsonObject root)
            {
                return root;
            }
        }
        catch (JsonException ex)
        {
            ReportDamagedFile(ex.Message);
            return null;
        }

        ReportDamagedFile("The file does not hold a JSON object.");
        return null;
    }

    private void WriteFile(string json)
    {
        var folder = System.IO.Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(folder))
        {
            System.IO.Directory.CreateDirectory(folder);
        }

        var temporaryFile = $"{FilePath}.{Guid.NewGuid():N}.tmp";

        try
        {
            System.IO.File.WriteAllText(temporaryFile, json);
            System.IO.File.Move(temporaryFile, FilePath, overwrite: true);
        }
        finally
        {
            if (System.IO.File.Exists(temporaryFile))
            {
                System.IO.File.Delete(temporaryFile);
            }
        }
    }

    private void ReportDamagedFile(string reason)
    {
        if (ReportedDamagedFiles.TryAdd(FilePath, 0))
        {
            Trace.TraceWarning($"The window placement file '{FilePath}' could not be read and is treated as empty: {reason}");
        }
    }
}