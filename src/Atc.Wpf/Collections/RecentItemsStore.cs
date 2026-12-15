namespace Atc.Wpf.Collections;

/// <summary>
/// A short list of recently used items (folders, files), newest first, kept in a JSON file the app names: for "open a
/// folder you opened before".
/// </summary>
/// <remarks>
/// <para>The file is a plain JSON array of strings, newest first. It is read when <see cref="Items"/> is first used
/// and again by <see cref="Reload"/>, and every change reads it again before it writes, so two stores (two windows) on
/// one file don't undo each other's changes. A write goes to a temporary file that then replaces the old one.</para>
/// <para>A missing or damaged file is an empty list, and a failed write is ignored (the list still changes in
/// memory): the app's choice must work even when it can't be remembered. An item that no longer exists (a network
/// folder that is offline now) is kept; only <see cref="Remove"/> and <see cref="Clear"/> drop items.</para>
/// <para><see cref="PropertyChanged"/> is raised for <see cref="Items"/> on the thread that made the change.</para>
/// </remarks>
/// <example>
/// <code>
/// var recentFolders = new RecentItemsStore(Path.Combine(dataFolder, "recent-folders.json"), capacity: 5);
/// recentFolders.Add(folder);
/// IReadOnlyList&lt;string&gt; folders = recentFolders.Items;
/// </code>
/// </example>
public sealed class RecentItemsStore : INotifyPropertyChanged
{
    /// <summary>
    /// A virus scanner or a backup tool can hold the file for a moment: try again a few times before giving up.
    /// </summary>
    private const int FileAttempts = 5;

    private static readonly ConcurrentDictionary<string, object> FileLocks = new(StringComparer.OrdinalIgnoreCase);

    private readonly object fileLock;
    private readonly Lock itemsLock = new();
    private IReadOnlyList<string>? items;

    /// <summary>
    /// The last save failed: the file is older than the items in memory (guarded by fileLock).
    /// </summary>
    private bool isFileBehind;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecentItemsStore"/> class.
    /// </summary>
    /// <param name="filePath">The JSON file to keep the items in; its folder is made when the first item is saved.</param>
    /// <param name="capacity">The most items to keep; the oldest go first. The default is 10.</param>
    /// <param name="comparer">How two items are compared; the default ignores case, as Windows paths do.</param>
    public RecentItemsStore(
        string filePath,
        int capacity = 10,
        IEqualityComparer<string>? comparer = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);

        FilePath = System.IO.Path.GetFullPath(filePath);
        Capacity = capacity;
        Comparer = comparer ?? StringComparer.OrdinalIgnoreCase;
        fileLock = FileLocks.GetOrAdd(FilePath, _ => new object());
    }

    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Gets the full path of the JSON file the items are kept in.
    /// </summary>
    public string FilePath { get; }

    /// <summary>
    /// Gets the most items kept.
    /// </summary>
    public int Capacity { get; }

    /// <summary>
    /// Gets how two items are compared.
    /// </summary>
    public IEqualityComparer<string> Comparer { get; }

    /// <summary>
    /// Gets the items, newest first. Read from the file the first time.
    /// </summary>
    public IReadOnlyList<string> Items
    {
        get
        {
            lock (itemsLock)
            {
                if (items is not null)
                {
                    return items;
                }
            }

            var read = ReadFile() ?? [];

            lock (itemsLock)
            {
                items ??= read;
                return items;
            }
        }
    }

    /// <summary>
    /// Puts an item at the top: an item already in the list moves there, and the oldest item goes when the list is
    /// full. The list is saved.
    /// </summary>
    /// <param name="item">The item, such as a folder path. Surrounding white space and a trailing directory separator
    /// (but not the one of a root such as <c>C:\</c>) are dropped.</param>
    public void Add(string item)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(item);

        var normalized = Normalize(item);
        Update(current => current
            .Where(x => !Comparer.Equals(x, normalized))
            .Prepend(normalized));
    }

    /// <summary>
    /// Removes an item from the list and saves it.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns><see langword="true"/> when the item was in the list.</returns>
    public bool Remove(string item)
    {
        ArgumentNullException.ThrowIfNull(item);

        var normalized = Normalize(item);
        var removed = false;

        Update(current =>
        {
            var kept = current
                .Where(x => !Comparer.Equals(x, normalized))
                .ToList();
            removed = kept.Count != current.Count;
            return kept;
        });

        return removed;
    }

    /// <summary>
    /// Removes every item and saves the empty list.
    /// </summary>
    public void Clear()
        => Update(_ => []);

    /// <summary>
    /// Reads the file again, for changes another store or another app made.
    /// </summary>
    public void Reload()
    {
        IReadOnlyList<string>? read;

        lock (fileLock)
        {
            // Items that could not be saved, or a file that can't be read now, keep the items as they are.
            read = isFileBehind ? null : ReadFileUnlocked();
        }

        if (read is not null)
        {
            SetItems(read);
        }
    }

    private static string Normalize(string item)
    {
        var trimmed = item.Trim();
        return System.IO.Path.TrimEndingDirectorySeparator(trimmed);
    }

    private void Update(Func<IReadOnlyList<string>, IEnumerable<string>> change)
    {
        IReadOnlyList<string> changed;

        lock (fileLock)
        {
            // A file that is behind, or can't be read, is changed from the items in memory, so they are not lost.
            var current = isFileBehind ? null : ReadFileUnlocked();
            changed = Distinct(change(current ?? GetItemsInMemory()));
            isFileBehind = !TryWriteFileUnlocked(changed);
        }

        SetItems(changed);
    }

    private void SetItems(IReadOnlyList<string> newItems)
    {
        lock (itemsLock)
        {
            if (items is not null &&
                items.SequenceEqual(newItems, StringComparer.Ordinal))
            {
                return;
            }

            items = newItems;
        }

        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Items)));
    }

    private string[] Distinct(IEnumerable<string> source)
    {
        var result = new List<string>(Capacity);

        foreach (var item in source)
        {
            if (string.IsNullOrWhiteSpace(item))
            {
                continue;
            }

            var normalized = Normalize(item);
            if (result.Exists(x => Comparer.Equals(x, normalized)))
            {
                continue;
            }

            result.Add(normalized);

            if (result.Count == Capacity)
            {
                break;
            }
        }

        return [.. result];
    }

    private static T TryAgainWhileHeld<T>(Func<T> action)
    {
        var attempt = 0;

        while (true)
        {
            attempt++;

            try
            {
                return action();
            }
            catch (IOException ex) when (attempt < FileAttempts && ex is not FileNotFoundException and not DirectoryNotFoundException)
            {
                Thread.Sleep(10 * attempt);
            }
        }
    }

    private IReadOnlyList<string> GetItemsInMemory()
    {
        lock (itemsLock)
        {
            return items ?? [];
        }
    }

    /// <summary>
    /// Reads the file: empty when there is none; <see langword="null"/> when it is there but can't be read.
    /// </summary>
    private IReadOnlyList<string>? ReadFile()
    {
        lock (fileLock)
        {
            return ReadFileUnlocked();
        }
    }

    private IReadOnlyList<string>? ReadFileUnlocked()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                return [];
            }

            var read = JsonSerializer.Deserialize<List<string?>>(TryAgainWhileHeld(() => File.ReadAllText(FilePath)));
            return read is null
                ? []
                : Distinct(read.OfType<string>());
        }
        catch (JsonException ex)
        {
            Trace.TraceWarning($"{nameof(RecentItemsStore)}: '{FilePath}' is not a JSON array of strings and is read as empty. {ex.Message}");
            return [];
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException or NotSupportedException)
        {
            return [];
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Trace.TraceWarning($"{nameof(RecentItemsStore)}: '{FilePath}' could not be read; the items in memory are kept. {ex.Message}");
            return null;
        }
    }

    private bool TryWriteFileUnlocked(IReadOnlyList<string> newItems)
    {
        var tempPath = $"{FilePath}.{Guid.NewGuid():N}.tmp";

        try
        {
            if (System.IO.Path.GetDirectoryName(FilePath) is { Length: > 0 } folder)
            {
                Directory.CreateDirectory(folder);
            }

            File.WriteAllText(tempPath, JsonSerializer.Serialize(newItems));
            return TryAgainWhileHeld(() =>
            {
                File.Move(tempPath, FilePath, overwrite: true);
                return true;
            });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            // Not saved: the items stay in memory and are saved with the next change.
            Trace.TraceWarning($"{nameof(RecentItemsStore)}: '{FilePath}' could not be saved. {ex.Message}");
            return false;
        }
        finally
        {
            TryDelete(tempPath);
        }
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A temporary file left behind does no harm.
        }
    }
}