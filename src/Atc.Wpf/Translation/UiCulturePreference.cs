namespace Atc.Wpf.Translation;

/// <summary>
/// Keeps the language the user picked in a small JSON file, and chooses the language the app starts in: the one picked
/// last, else the configured one, else Windows' language when the app offers it, else a fallback.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="Start"/> sets <see cref="CultureManager.UiCulture"/> once at start-up and then saves every change of it,
/// so a pick in a <c>LanguageSelector</c> with <c>SwitchesUiCulture</c>, or a language a settings dialog sets on Save, is
/// the language of the next start. The language the app starts in is not saved: until the user picks, a change of the
/// configured language still counts.
/// </para>
/// <para>
/// The languages offered are <see cref="CultureManager.SupportedCultures"/>; a language counts as offered when one of
/// them has its name or its language (<c>da</c> for <c>da-DK</c>). Without them, every language counts as offered.
/// A file that is missing, damaged or holds no culture name counts as no pick (a saved language the app no longer
/// offers is passed over by the start rule); a failure to read or write it is
/// written to the trace, never thrown.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// CultureManager.SupportedCultures = [new("en-US"), new("da-DK"), new("de-DE")];
/// UiCulturePreference.Start(
///     Path.Combine(appDataFolder, "language.json"),
///     configured: options.Language is { Length: > 0 } language ? new CultureInfo(language) : null,
///     fallback: new CultureInfo("en-US"));
/// </code>
/// </example>
public static class UiCulturePreference
{
    private static readonly Lock SyncLock = new();
    private static string? filePath;
    private static bool isSubscribed;

    /// <summary>
    /// Gets the file each change of the language is saved to, or <see langword="null"/> when changes are not saved.
    /// </summary>
    public static string? FilePath
    {
        get
        {
            lock (SyncLock)
            {
                return filePath;
            }
        }
    }

    /// <summary>
    /// Gets the language Windows shows its own texts in for the user (Settings, Time &amp; language, Windows display
    /// language), which need not be the language Windows was installed in (<see cref="CultureInfo.InstalledUICulture"/>).
    /// </summary>
    /// <remarks>
    /// It is what a new thread's <see cref="CultureInfo.CurrentUICulture"/> starts as, read from Windows each time, so
    /// it stays the user's language after the app has set its own.
    /// </remarks>
    public static CultureInfo WindowsLanguage
    {
        get
        {
            try
            {
                return CultureInfo.GetCultureInfo(WindowsNative.Kernel32.NativeMethods.GetUserDefaultUILanguage());
            }
            catch (Exception ex) when (ex is CultureNotFoundException or EntryPointNotFoundException or DllNotFoundException)
            {
                // A language of a language interface pack has no LANGID of its own.
                return CultureInfo.InstalledUICulture;
            }
        }
    }

    /// <summary>
    /// Sets <see cref="CultureManager.UiCulture"/> to the language to start in, and saves each later change of it to the
    /// file.
    /// </summary>
    /// <param name="preferenceFilePath">The JSON file the pick is kept in, such as in the app's folder under local app data.</param>
    /// <param name="configured">The language the app's settings name, or <see langword="null"/>.</param>
    /// <param name="fallback">The language when no other is offered; <c>en-US</c> when <see langword="null"/>.</param>
    /// <returns>The language the app starts in.</returns>
    /// <exception cref="ArgumentException"><paramref name="preferenceFilePath"/> is empty.</exception>
    public static CultureInfo Start(
        string preferenceFilePath,
        CultureInfo? configured = null,
        CultureInfo? fallback = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(preferenceFilePath);

        var start = Choose(
            ReadSaved(preferenceFilePath),
            configured,
            WindowsLanguage,
            CultureManager.SupportedCultures,
            fallback ?? GlobalizationConstants.EnglishCultureInfo);

        // The language the app starts in is not the user's pick: not saved, also when a start before saves changes.
        lock (SyncLock)
        {
            filePath = null;
        }

        CultureManager.UiCulture = start;

        lock (SyncLock)
        {
            filePath = preferenceFilePath;

            if (!isSubscribed)
            {
                // A static handler: the event keeps it, so the saving goes on for the process.
                CultureManager.UiCultureChanged += OnUiCultureChanged;
                isSubscribed = true;
            }
        }

        return start;
    }

    /// <summary>
    /// Stops saving the changes of the language.
    /// </summary>
    public static void Stop()
    {
        lock (SyncLock)
        {
            filePath = null;
        }
    }

    /// <summary>
    /// Reads the language the user picked last.
    /// </summary>
    /// <param name="preferenceFilePath">The JSON file the pick is kept in.</param>
    /// <returns>The language, or <see langword="null"/> when there is none.</returns>
    /// <exception cref="ArgumentException"><paramref name="preferenceFilePath"/> is empty.</exception>
    public static CultureInfo? ReadSaved(string preferenceFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(preferenceFilePath);

        try
        {
            if (!File.Exists(preferenceFilePath))
            {
                return null;
            }

            var saved = JsonSerializer.Deserialize<SavedPreference>(File.ReadAllText(preferenceFilePath));
            return saved?.UiCulture is { Length: > 0 } name
                ? CultureInfo.GetCultureInfo(name)
                : null;
        }
        catch (Exception ex) when (ex is JsonException or CultureNotFoundException)
        {
            Trace.TraceWarning($"{nameof(UiCulturePreference)}: '{preferenceFilePath}' names no language and counts as no pick. {ex.Message}");
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            Trace.TraceWarning($"{nameof(UiCulturePreference)}: '{preferenceFilePath}' could not be read and counts as no pick. {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Saves a language as the user's pick.
    /// </summary>
    /// <param name="preferenceFilePath">The JSON file the pick is kept in; its folder is made when missing.</param>
    /// <param name="culture">The language.</param>
    /// <returns><see langword="true"/> when it was saved.</returns>
    /// <exception cref="ArgumentException"><paramref name="preferenceFilePath"/> is empty.</exception>
    public static bool Save(
        string preferenceFilePath,
        CultureInfo culture)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(preferenceFilePath);
        ArgumentNullException.ThrowIfNull(culture);

        var tempPath = $"{preferenceFilePath}.{Guid.NewGuid():N}.tmp";

        try
        {
            if (Path.GetDirectoryName(preferenceFilePath) is { Length: > 0 } folder)
            {
                Directory.CreateDirectory(folder);
            }

            File.WriteAllText(tempPath, JsonSerializer.Serialize(new SavedPreference { UiCulture = culture.Name }));
            File.Move(tempPath, preferenceFilePath, overwrite: true);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException)
        {
            Trace.TraceWarning($"{nameof(UiCulturePreference)}: '{preferenceFilePath}' could not be saved. {ex.Message}");
            return false;
        }
        finally
        {
            try
            {
                File.Delete(tempPath);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // A temporary file left behind does no harm.
            }
        }
    }

    /// <summary>
    /// Chooses the language to start in: the saved one when it is offered, else the configured one, else Windows'
    /// language when it is offered, else the fallback.
    /// </summary>
    /// <param name="saved">The language the user picked last, or <see langword="null"/>.</param>
    /// <param name="configured">The language the app's settings name, or <see langword="null"/>.</param>
    /// <param name="windows">Windows' language for the user (<see cref="WindowsLanguage"/>).</param>
    /// <param name="offered">The languages the app is translated into; <see langword="null"/> or empty offers every language.</param>
    /// <param name="fallback">The language when no other is offered.</param>
    /// <returns>The language; one of <paramref name="offered"/> when it matched one by its language only.</returns>
    public static CultureInfo Choose(
        CultureInfo? saved,
        CultureInfo? configured,
        CultureInfo? windows,
        IReadOnlyList<CultureInfo>? offered,
        CultureInfo fallback)
    {
        ArgumentNullException.ThrowIfNull(fallback);

        return AsOffered(saved, offered)
               ?? AsOffered(configured, offered)
               ?? (configured is { Name.Length: > 0 } ? configured : null)
               ?? AsOffered(windows, offered)
               ?? fallback;
    }

    private static CultureInfo? AsOffered(
        CultureInfo? culture,
        IReadOnlyList<CultureInfo>? offered)
    {
        if (culture is null ||
            culture.Name.Length == 0)
        {
            return null;
        }

        if (offered is null ||
            offered.Count == 0)
        {
            return culture;
        }

        return offered.FirstOrDefault(x => string.Equals(x.Name, culture.Name, StringComparison.OrdinalIgnoreCase))
               ?? offered.FirstOrDefault(x => string.Equals(x.TwoLetterISOLanguageName, culture.TwoLetterISOLanguageName, StringComparison.OrdinalIgnoreCase));
    }

    private static void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
    {
        var path = FilePath;
        if (path is not null)
        {
            Save(path, e.NewCulture);
        }
    }

    private sealed class SavedPreference
    {
        public string? UiCulture { get; set; }
    }
}