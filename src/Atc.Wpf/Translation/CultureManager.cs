// ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
namespace Atc.Wpf.Translation;

/// <summary>
/// Provides the ability to change the UICulture for WPF Windows and controls
/// dynamically.
/// </summary>
/// <remarks>
/// XAML elements that use the <see cref="ResxExtension" /> are automatically
/// updated when the <see cref="UiCulture" /> property is changed, and so are
/// Atc's own resource classes and the ones given to <see cref="FollowResources" />.
/// Numbers and dates follow the <see cref="FormatCulturePolicy"/>, and every window's
/// <see cref="FrameworkElement.Language"/> the <see cref="FormatCulture"/>
/// (<see cref="UpdateWindowLanguage"/>).
/// </remarks>
public static partial class CultureManager
{
    private static readonly WeakEventList UiCultureChangedHandlers = new();
    private static readonly WeakEventList FormatCultureChangedHandlers = new();

    private static readonly Lazy<CultureInfo> Regional = new(ReadRegionalCulture);

    /// <summary>
    /// Current UICulture of the application: the reading thread's UI culture until it is set.
    /// </summary>
    /// <remarks>
    /// Read at the first use of <see cref="UiCulture"/>, not when the class is first touched: Atc's packages register
    /// their resource classes when they load, before an app has set its thread's culture.
    /// </remarks>
    private static CultureInfo? uiCulture;

    /// <summary>
    /// What numbers and dates are formatted in when the <see cref="UiCulture" /> changes.
    /// </summary>
    private static FormatCulturePolicy formatCulturePolicy = FormatCulturePolicy.FollowLanguage;

    /// <summary>
    /// The culture numbers and dates are formatted in, once it has been set.
    /// </summary>
    private static CultureInfo? formatCulture;

    /// <summary>
    /// Raised when the UI culture changes.
    /// </summary>
    /// <remarks>
    /// The event never keeps a subscriber alive, so there is no need to call <c>-=</c> in a control's
    /// <c>Unloaded</c> handler:
    /// <list type="bullet">
    /// <item><description>An instance-method handler, or a lambda that uses <c>this</c>, lives as long as that object and ends when it is collected.</description></item>
    /// <item><description>A lambda that captures only locals has no owner to follow, so it lives until it is removed with <c>-=</c>; keep the delegate in a field to remove it.</description></item>
    /// <item><description>A subscriber that belongs to another UI thread is called on that thread.</description></item>
    /// </list>
    /// </remarks>
    public static event EventHandler<UiCultureEventArgs>? UiCultureChanged
    {
        add => UiCultureChangedHandlers.Add(value);
        remove => UiCultureChangedHandlers.Remove(value);
    }

    private static void RaiseUiCultureChanged(UiCultureEventArgs args)
        => UiCultureChangedHandlers.Raise(sender: null, args);

    /// <summary>
    /// Raised when the <see cref="FormatCulture"/> changes: with the language under
    /// <see cref="Translation.FormatCulturePolicy.FollowLanguage"/>, when a <see cref="FormatCulturePolicy"/> is chosen, or
    /// by <see cref="SetBackendCulture"/> and <see cref="SetCultures(CultureInfo, CultureInfo, bool)"/>. Read the new
    /// culture from <see cref="FormatCulture"/>.
    /// </summary>
    /// <remarks>
    /// Controls that show or read numbers and dates (a ruler's labels, a number box) follow this event rather than
    /// <see cref="UiCultureChanged"/>: with <see cref="Translation.FormatCulturePolicy.Regional"/> or
    /// <see cref="Translation.FormatCulturePolicy.Fixed"/> the language changes without the format, and the format can
    /// change without the language. Like <see cref="UiCultureChanged"/>, the event never keeps a subscriber alive, and
    /// a subscriber that belongs to another UI thread is called on that thread.
    /// </remarks>
    public static event EventHandler? FormatCultureChanged
    {
        add => FormatCultureChangedHandlers.Add(value);
        remove => FormatCultureChangedHandlers.Remove(value);
    }

    /// <summary>
    /// Gets or sets the UI culture.
    /// </summary>
    /// <value>
    /// The UI culture.
    /// </value>
    public static CultureInfo UiCulture
    {
        get => uiCulture ??= Thread.CurrentThread.CurrentUICulture;
        set
        {
            if (value is null)
            {
                return;
            }

            // Custom and supplemental locales share LCID 4096 and cannot be re-created from it, so copy the instance.
            var oldUiCulture = (CultureInfo)UiCulture.Clone();
            uiCulture = value;

            CultureInfo.DefaultThreadCurrentUICulture = value;
            Thread.CurrentThread.CurrentUICulture = CultureInfo.DefaultThreadCurrentUICulture;

            ApplyFormatCultureForLanguage(value);
            ApplyUiCultureToFollowedResources(value);

            UiCultureExtension.UpdateAllTargets();
            ResxExtension.UpdateAllTargets();
            StartUpdatingWindowLanguage();

            RaiseUiCultureChanged(
                new UiCultureEventArgs(
                    oldUiCulture,
                    value));
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether numbers and dates follow the language of the words: whether the
    /// <see cref="FormatCulturePolicy"/> is <see cref="Translation.FormatCulturePolicy.FollowLanguage"/>.
    /// </summary>
    /// <value>
    ///   <see langword="true" /> if [synchronize thread culture]; otherwise, <see langword="false" />.
    /// </value>
    /// <remarks>
    /// Setting it to <see langword="true"/> sets <see cref="Translation.FormatCulturePolicy.FollowLanguage"/>. Setting it to
    /// <see langword="false"/> turns <see cref="Translation.FormatCulturePolicy.FollowLanguage"/> into
    /// <see cref="Translation.FormatCulturePolicy.Fixed"/> (the format stays as it is) and leaves
    /// <see cref="Translation.FormatCulturePolicy.Regional"/> as it is, so <see cref="SetCultures(string, bool)"/> does not
    /// undo a regional format chosen before it.
    /// </remarks>
    public static bool SynchronizeThreadCulture
    {
        get => formatCulturePolicy == FormatCulturePolicy.FollowLanguage;
        set
        {
            if (value)
            {
                FormatCulturePolicy = FormatCulturePolicy.FollowLanguage;
            }
            else if (formatCulturePolicy == FormatCulturePolicy.FollowLanguage)
            {
                formatCulturePolicy = FormatCulturePolicy.Fixed;
            }
        }
    }

    /// <summary>
    /// Gets or sets what numbers and dates are formatted in when the <see cref="UiCulture"/> changes. The default is
    /// <see cref="Translation.FormatCulturePolicy.FollowLanguage"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The language of the words and the format of numbers and dates are two settings in Windows. With
    /// <see cref="Translation.FormatCulturePolicy.Regional"/> a Danish user with an English UI keeps "1.234,50" and
    /// 24-hour time.
    /// </para>
    /// <para>
    /// <see cref="Translation.FormatCulturePolicy.FollowLanguage"/> and <see cref="Translation.FormatCulturePolicy.Regional"/>
    /// apply at once, and again on every change of the <see cref="UiCulture"/>, replacing a culture given to
    /// <see cref="SetBackendCulture"/> or <see cref="SetCultures(CultureInfo, CultureInfo, bool)"/> before it.
    /// <see cref="Translation.FormatCulturePolicy.Fixed"/> keeps the format as it is.
    /// </para>
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is not a <see cref="Translation.FormatCulturePolicy"/>.</exception>
    public static FormatCulturePolicy FormatCulturePolicy
    {
        get => formatCulturePolicy;
        set
        {
            if (!Enum.IsDefined(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value), value, "Not a FormatCulturePolicy.");
            }

            formatCulturePolicy = value;

            if (value != FormatCulturePolicy.Fixed)
            {
                ApplyFormatCultureForLanguage(UiCulture);
                UpdateOpenWindowsLanguage();
            }
        }
    }

    /// <summary>
    /// Gets the culture numbers and dates are formatted in: the last one <see cref="CultureManager"/> set, or the
    /// threads' default (<see cref="CultureInfo.DefaultThreadCurrentCulture"/>, else <see cref="RegionalCulture"/>) before
    /// that.
    /// </summary>
    public static CultureInfo FormatCulture
        => formatCulture ?? CultureInfo.DefaultThreadCurrentCulture ?? RegionalCulture;

    /// <summary>
    /// Gets Windows' regional format for numbers and dates (the user's region and their own changes to it), whatever
    /// the app or its threads have set.
    /// </summary>
    /// <remarks>
    /// Read once. The invariant culture when Windows does not tell.
    /// </remarks>
    public static CultureInfo RegionalCulture => Regional.Value;

    /// <summary>
    /// Gets or sets the languages the application is translated into, or <see langword="null"/> (the default) when it
    /// doesn't say.
    /// </summary>
    /// <remarks>
    /// A <c>LanguageSelector</c> without languages of its own (<c>Cultures</c>) lists these, in this order, when it lists
    /// the supported languages (<c>UseOnlySupportedLanguages</c>, on by default), instead of the languages Atc itself is
    /// translated into. So every language selector in the app, also the one in the settings dialog, offers the same
    /// languages. Set it at start-up, before a selector is shown.
    /// </remarks>
    public static IReadOnlyList<CultureInfo>? SupportedCultures { get; set; }

    /// <summary>
    /// Set the UI culture to the given culture and the backend culture to 'en-US'.
    /// </summary>
    /// <remarks>
    /// The backend culture is en-US whatever the UI culture is, unless <paramref name="synchronizeThreadCultures"/> is
    /// <see langword="true"/> (numbers and dates then follow the language) or the <see cref="FormatCulturePolicy"/> is
    /// <see cref="Translation.FormatCulturePolicy.Regional"/>.
    /// </remarks>
    /// <param name="uiCultureInfo">The UI culture to set.</param>
    /// <param name="synchronizeThreadCultures">The synchronizeThreadCultures to set.</param>
    public static void SetCultures(
        CultureInfo uiCultureInfo,
        bool synchronizeThreadCultures)
        => SetCultures(
            GlobalizationConstants.EnglishCultureInfo,
            uiCultureInfo,
            synchronizeThreadCultures);

    /// <summary>
    /// Set the cultures to the given cultures.
    /// </summary>
    /// <remarks>
    /// With <paramref name="synchronizeThreadCultures"/>, or a <see cref="FormatCulturePolicy"/> of
    /// <see cref="Translation.FormatCulturePolicy.Regional"/>, the backend culture is replaced when the UI culture is set.
    /// </remarks>
    /// <param name="backendCultureInfo">The backend culture to set.</param>
    /// <param name="uiCultureInfo">The UI culture to set.</param>
    /// <param name="synchronizeThreadCultures">The synchronizeThreadCultures to set.</param>
    public static void SetCultures(
        CultureInfo backendCultureInfo,
        CultureInfo uiCultureInfo,
        bool synchronizeThreadCultures = false)
    {
        ArgumentNullException.ThrowIfNull(backendCultureInfo);

        SynchronizeThreadCulture = synchronizeThreadCultures;
        SetBackendCulture(backendCultureInfo);
        UiCulture = uiCultureInfo;
    }

    /// <summary>
    /// Set the UI culture to the culture with the given name and the backend culture to 'en-US'.
    /// </summary>
    /// <remarks>
    /// The backend culture is en-US whatever the UI culture is, unless <paramref name="synchronizeThreadCultures"/> is
    /// <see langword="true"/> (numbers and dates then follow the language) or the <see cref="FormatCulturePolicy"/> is
    /// <see cref="Translation.FormatCulturePolicy.Regional"/>.
    /// </remarks>
    /// <param name="cultureName">The cultureName to set.</param>
    /// <param name="synchronizeThreadCultures">The synchronizeThreadCultures to set.</param>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "OK")]
    public static void SetCultures(
        string cultureName,
        bool synchronizeThreadCultures = false)
    {
        ArgumentNullException.ThrowIfNull(cultureName);

        CultureInfo uiCultureInfo;

        try
        {
            uiCultureInfo = new CultureInfo(cultureName);
        }
        catch
        {
            TraceOnce.Warn(
                $"culture:{cultureName}",
                $"CultureManager: '{cultureName}' is not a valid culture name; using English instead.");
            uiCultureInfo = GlobalizationConstants.EnglishCultureInfo;
        }

        SetCultures(
            GlobalizationConstants.EnglishCultureInfo,
            uiCultureInfo,
            synchronizeThreadCultures);
    }

    /// <summary>
    /// Set the UI culture to the given culture.
    /// </summary>
    /// <param name="uiCultureInfo">The UI culture to set.</param>
    public static void SetUiCulture(CultureInfo uiCultureInfo)
    {
        ArgumentNullException.ThrowIfNull(uiCultureInfo);

        UiCulture = uiCultureInfo;
    }

    /// <summary>
    /// Set the backend culture to the given culture: the culture numbers and dates are formatted in.
    /// </summary>
    /// <param name="backendCultureInfo">The backend culture to set.</param>
    /// <remarks>
    /// If the culture is neutral then creates a specific culture. It stays until the <see cref="UiCulture"/> changes,
    /// unless the <see cref="FormatCulturePolicy"/> is <see cref="Translation.FormatCulturePolicy.Fixed"/>.
    /// </remarks>
    public static void SetBackendCulture(CultureInfo backendCultureInfo)
    {
        ArgumentNullException.ThrowIfNull(backendCultureInfo);

        ApplyFormatCulture(backendCultureInfo);
        UpdateOpenWindowsLanguage();
    }

    private static void ApplyFormatCultureForLanguage(CultureInfo language)
    {
        switch (formatCulturePolicy)
        {
            case FormatCulturePolicy.FollowLanguage:
                ApplyFormatCulture(language);
                break;
            case FormatCulturePolicy.Regional:
                ApplyFormatCulture(RegionalCulture.Name.Length > 0 ? RegionalCulture : language);
                break;
        }
    }

    private static void ApplyFormatCulture(CultureInfo culture)
    {
        var specific = culture.IsNeutralCulture
            ? CultureInfo.CreateSpecificCulture(culture.Name)
            : culture;

        var previous = FormatCulture;
        formatCulture = specific;
        CultureInfo.DefaultThreadCurrentCulture = specific;
        Thread.CurrentThread.CurrentCulture = specific;

        if (!ReferenceEquals(previous, specific))
        {
            FormatCultureChangedHandlers.Raise(sender: null, EventArgs.Empty);
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Windows' regional format is a nicety; the invariant culture is used when it can't be read.")]
    private static CultureInfo ReadRegionalCulture()
    {
        try
        {
            var buffer = new char[WindowsNative.Kernel32.NativeMethods.LocaleNameMaxLength];
            var length = WindowsNative.Kernel32.NativeMethods.GetUserDefaultLocaleName(buffer, buffer.Length);
            if (length > 1)
            {
                // With the user's own changes to the format (useUserOverride), as a thread's culture has.
                return CultureInfo.ReadOnly(new CultureInfo(new string(buffer, 0, length - 1), useUserOverride: true));
            }
        }
        catch (Exception ex)
        {
            TraceOnce.Warn(
                "culture:regional",
                $"CultureManager: Windows' regional format could not be read ({ex.Message}); using the invariant culture.");
        }

        return CultureInfo.InvariantCulture;
    }
}