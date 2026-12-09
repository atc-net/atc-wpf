// ReSharper disable ConvertToAutoProperty
// ReSharper disable ConvertToAutoPropertyWhenPossible
// ReSharper disable IdentifierTypo
// ReSharper disable InvertIf
// ReSharper disable ForeachCanBeConvertedToQueryUsingAnotherGetEnumerator
// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Controls.Selectors;

public partial class LanguageSelector
{
    // LOCALE_CUSTOM_UNSPECIFIED: custom and supplemental cultures share it, so it tells none of them apart.
    private const int CustomCultureLcid = 4096;

    /// <summary>Identifies the <see cref="Cultures"/> dependency property.</summary>
    public static readonly DependencyProperty CulturesProperty = DependencyProperty.Register(
        nameof(Cultures),
        typeof(IList<CultureInfo>),
        typeof(LanguageSelector),
        new PropertyMetadata(defaultValue: null, OnListSettingChanged));

    private readonly ObservableCollectionEx<LanguageItem> items = new();

    /// <summary>Gets or sets the kind of first item shown in the drop-down (none, blank or "please select").</summary>
    [DependencyProperty(DefaultValue = DropDownFirstItemType.None)]
    private DropDownFirstItemType dropDownFirstItemType;

    /// <summary>Gets or sets the style of the flag icons.</summary>
    [DependencyProperty(DefaultValue = RenderFlagIndicatorType.Flat16)]
    private RenderFlagIndicatorType renderFlagIndicatorType;

    /// <summary>
    /// Gets or sets a value indicating whether only the supported languages are listed: the app's own
    /// (<see cref="CultureManager.SupportedCultures"/>) when it gives them, otherwise the languages Atc is translated into.
    /// With <see langword="false"/> every language is listed. Not used when <see cref="Cultures"/> is set.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnListSettingChanged))]
    private bool useOnlySupportedLanguages;

    /// <summary>
    /// Gets or sets how each language is named: in the UI language (the default), in the language itself ("Dansk",
    /// "English"), or both ("Dansk (Danish)").
    /// </summary>
    [DependencyProperty(DefaultValue = LanguageNameStyle.UiLanguage, PropertyChangedCallback = nameof(OnListSettingChanged))]
    private LanguageNameStyle nameStyle;

    /// <summary>Gets or sets the culture (LCID or culture name) selected by default.</summary>
    [DependencyProperty(DefaultValue = "")]
    private string defaultCultureIdentifier;

    /// <summary>Gets or sets the key (the culture LCID) of the selected language.</summary>
    [DependencyProperty(DefaultValue = "", PropertyChangedCallback = nameof(OnSelectedKeyChanged))]
    private string selectedKey;

    /// <summary>
    /// Gets or sets the culture name ("da-DK") of the selected language, kept in step with <see cref="SelectedKey"/>; empty
    /// when nothing (or the first item) is selected. Binds two-way by default. A name the list doesn't hold is kept, and
    /// nothing is shown selected.
    /// </summary>
    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnSelectedCultureNameChanged))]
    private string selectedCultureName;

    /// <summary>Gets or sets a value indicating whether the UI culture is switched to the selected language when the selection changes.</summary>
    [DependencyProperty(DefaultValue = true)]
    private bool switchesUiCulture;

    /// <summary>
    /// Identifies the <see cref="UpdateUiCultureOnChangeEvent"/> dependency property: the old name of
    /// <see cref="SwitchesUiCultureProperty"/>, which it sets.
    /// </summary>
    [SuppressMessage("Major Code Smell", "S1133:Deprecated code should be removed", Justification = "Kept for the apps that use the name released in 5.2.0.")]
    [Obsolete("Use SwitchesUiCulture: the same setting under a clearer name.")]
    public static readonly DependencyProperty UpdateUiCultureOnChangeEventProperty = DependencyProperty.Register(
        nameof(UpdateUiCultureOnChangeEvent),
        typeof(bool),
        typeof(LanguageSelector),
        new PropertyMetadata(
            true,
            (d, e) => ((LanguageSelector)d).SwitchesUiCulture = (bool)e.NewValue));

    /// <summary>
    /// Gets or sets the same as <see cref="SwitchesUiCulture"/>: its old name.
    /// </summary>
    [SuppressMessage("Major Code Smell", "S1133:Deprecated code should be removed", Justification = "Kept for the apps that use the name released in 5.2.0.")]
    [Obsolete("Use SwitchesUiCulture: the same setting under a clearer name.")]
    public bool UpdateUiCultureOnChangeEvent
    {
        get => SwitchesUiCulture;
        set
        {
            SetValue(UpdateUiCultureOnChangeEventProperty, value);
            SwitchesUiCulture = value;
        }
    }

    private int? lastLcid;
    private bool processingUiCultureChanged;

    // The selector picked the language shown itself (no SelectedKey was given): it follows the app's UI culture then,
    // and the pick never changes the app's language.
    private bool isShowingDefault;
    private bool isSettingDefault;

    // The selection is moved away and back to show the translated names: the binding then writes other keys for a moment.
    private bool isRefreshingSelection;

    // SelectedKey and SelectedCultureName are being brought in step: the change of one must not set the other back.
    private bool isSyncingCultureName;

    // The list is the app's own (Cultures or CultureManager.SupportedCultures): kept in its order.
    private bool isAppList;

    /// <summary>Occurs when the selected language changes.</summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorChanged;

    /// <summary>Initializes a new instance of the <see cref="LanguageSelector"/> class.</summary>
    public LanguageSelector()
    {
        InitializeComponent();

        Loaded += OnLoaded;
        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    /// <summary>
    /// Gets or sets the languages to list, in this order, or <see langword="null"/> (the default) to list the supported
    /// languages (see <see cref="UseOnlySupportedLanguages"/>). In XAML: <c>Cultures="en-US;da-DK"</c>. A language is
    /// named with its country only when it is listed more than once ("English - United States", "English - United
    /// Kingdom"). A culture with the same LCID as one listed before it is left out (custom cultures share LCID 4096).
    /// </summary>
    [TypeConverter(typeof(Internal.CultureInfoListTypeConverter))]
    public IList<CultureInfo>? Cultures
    {
        get => (IList<CultureInfo>?)GetValue(CulturesProperty);
        set => SetValue(CulturesProperty, value);
    }

    /// <summary>Gets the languages listed in the selector.</summary>
    public ObservableCollectionEx<LanguageItem> Items => items;

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
        => PopulateDataOnLoaded();

    private void PopulateDataOnLoaded()
    {
        if (Items.Count > 0)
        {
            return;
        }

        Items.SuppressOnChangedNotification = true;

        AddItems();

        if (string.IsNullOrEmpty(SelectedKey) &&
            !string.IsNullOrEmpty(SelectedCultureName))
        {
            // A name given before the list existed that no LCID could stand for (a custom culture).
            SelectByCultureName(SelectedCultureName);
        }

        if (string.IsNullOrEmpty(SelectedKey))
        {
            if (DropDownFirstItemType != DropDownFirstItemType.None)
            {
                SelectedKey = ((int)DropDownFirstItemType).ToString(GlobalizationConstants.EnglishCultureInfo);
            }
            else
            {
                SetDefaultKey(
                    GetDefaultLanguageItem()?.Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo) ??
                    Items[0].Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo));
            }
        }
        else
        {
            SetSelectedIndexBySelectedKey();
            SyncSelectedCultureName();
        }

        Items.SuppressOnChangedNotification = false;
    }

    private void AddItems()
    {
        AddFirstItem();

        var flags = ResourceHelper.GetFlags(RenderFlagIndicatorType);
        var appCultures = GetAppCultures();
        isAppList = appCultures is not null;

        if (appCultures is null)
        {
            // Atc's lists as before: the supported languages by name only, every language with its country.
            foreach (var culture in GetAtcCultures())
            {
                Items.Add(
                    new LanguageItem(culture.Clone(), FindFlag(flags, culture.CountryCodeA2))
                    {
                        ShowsCountry = !UseOnlySupportedLanguages,
                    });
            }
        }
        else
        {
            AddAppCultures(appCultures, flags);
        }

        ApplyNames();
        SortItems();
    }

    private void AddFirstItem()
    {
        switch (DropDownFirstItemType)
        {
            case DropDownFirstItemType.None:
                break;
            case DropDownFirstItemType.Blank:
                Items.Add(CreateBlankLanguageItem());
                break;
            case DropDownFirstItemType.PleaseSelect:
                Items.Add(CreateLanguageItem(DropDownFirstItemType));
                break;
            case DropDownFirstItemType.IncludeAll:
                Items.Add(CreateLanguageItem(DropDownFirstItemType));
                break;
            default:
                throw new SwitchCaseDefaultException(DropDownFirstItemType);
        }
    }

    private void AddAppCultures(
        IEnumerable<CultureInfo> cultureInfos,
        Dictionary<string, BitmapImage> flags)
    {
        var cultures = new List<Culture>();

        foreach (var cultureInfo in cultureInfos)
        {
            if (cultureInfo is null ||
                string.IsNullOrEmpty(cultureInfo.Name))
            {
                continue;
            }

            if (cultures.Exists(x => x.Lcid == cultureInfo.LCID))
            {
                TraceOnce.Warn(
                    $"languageSelector:lcid:{cultureInfo.Name}",
                    $"LanguageSelector: '{cultureInfo.Name}' is left out: a culture listed before it has the same LCID ({cultureInfo.LCID}), and the selector tells languages apart by LCID.");
                continue;
            }

            cultures.Add(CreateCulture(cultureInfo));
        }

        foreach (var culture in cultures)
        {
            var isLanguageRepeated = cultures.Count(x => string.Equals(x.LanguageCodeA2, culture.LanguageCodeA2, StringComparison.Ordinal)) > 1;
            Items.Add(
                new LanguageItem(culture, FindFlag(flags, culture.CountryCodeA2))
                {
                    ShowsCountry = isLanguageRepeated && culture.CountryCodeA2.Length > 0,
                });
        }
    }

    private IEnumerable<CultureInfo>? GetAppCultures()
    {
        if (Cultures is { Count: > 0 } cultures)
        {
            return cultures;
        }

        return UseOnlySupportedLanguages && CultureManager.SupportedCultures is { Count: > 0 } supportedCultures
            ? supportedCultures
            : null;
    }

    private void SetDefaultKey(string key)
    {
        isSettingDefault = true;

        try
        {
            SelectedKey = key;
            isShowingDefault = true;
        }
        finally
        {
            isSettingDefault = false;
        }
    }

    private void UpdateDataOnUiCultureChanged()
    {
        processingUiCultureChanged = true;
        Items.SuppressOnChangedNotification = true;

        ApplyNames();
        SortItems();
        SelectAfterUiCultureChanged();

        Items.SuppressOnChangedNotification = false;
        processingUiCultureChanged = false;
    }

    // Cultures, NameStyle or UseOnlySupportedLanguages changed after the list was made: make it again. A shown default
    // is chosen again from the new list; a given key stays (and shows nothing if the new list doesn't hold it).
    private void RebuildItems()
    {
        var key = SelectedKey;
        isRefreshingSelection = true;
        Items.SuppressOnChangedNotification = true;

        try
        {
            Items.Clear();
            AddItems();
        }
        finally
        {
            Items.SuppressOnChangedNotification = false;

            if (SelectedKey != key)
            {
                SelectedKey = key;
            }

            isRefreshingSelection = false;
        }

        SelectAfterUiCultureChanged();
        SyncSelectedCultureName();
    }

    // A language the selector picked itself follows the app's language; a given SelectedKey stays.
    private void SelectAfterUiCultureChanged()
    {
        if (!string.IsNullOrEmpty(SelectedKey) &&
            !(isShowingDefault && DropDownFirstItemType == DropDownFirstItemType.None))
        {
            SetSelectedIndexBySelectedKey();
            return;
        }

        var key = GetDefaultLanguageItem()?.Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo);
        if (key is null &&
            Items.Count > 0)
        {
            key = Items[0].Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo);
        }

        if (key is not null &&
            key != SelectedKey)
        {
            SetDefaultKey(key);
        }
        else
        {
            SetSelectedIndexBySelectedKey();
        }
    }

    // Localized names are sorted with the UI culture's rules (e.g. "Ägypten" before "Albanien" in German). The app's own
    // list keeps its order.
    private void SortItems()
    {
        if (isAppList)
        {
            return;
        }

        var firstItem = Items.FirstOrDefault(x => x.Culture.Lcid <= 0);
        var sortedList = Items
            .Where(x => x.Culture.Lcid > 0)
            .OrderBy(x => x.Culture.LanguageDisplayName, StringComparer.Create(CultureManager.UiCulture, ignoreCase: true))
            .ToList();

        Items.Clear();

        if (firstItem is not null)
        {
            Items.Add(firstItem);
        }

        Items.AddRange(sortedList);
    }

    private void SetSelectedIndexBySelectedKey()
    {
        var key = SelectedKey;
        UpdateTranslationForSelectedItem(key);

        for (var i = 0; i < CbLanguages.Items.Count; i++)
        {
            var item = (LanguageItem)CbLanguages.Items[i]!;
            if (key == item.Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo))
            {
                CbLanguages.SelectedIndex = i;

                if (!processingUiCultureChanged)
                {
                    OnSelectionChanged(this, item);
                }

                break;
            }
        }
    }

    // Moves the selection to a neighbour and back, so the drop-down shows the item's name in the new language. The
    // two-way binding writes the neighbour's key into SelectedKey meanwhile: those changes are ignored, and the key is
    // put back afterwards.
    private void UpdateTranslationForSelectedItem(string key)
    {
        if (CbLanguages.SelectedIndex == -1)
        {
            return;
        }

        isRefreshingSelection = true;

        try
        {
            var backupIndex = CbLanguages.SelectedIndex;
            if (CbLanguages.Items.Count > backupIndex + 1)
            {
                CbLanguages.SelectedIndex = backupIndex + 1;
            }
            else
            {
                CbLanguages.SelectedIndex = backupIndex - 1;
            }

            CbLanguages.SelectedIndex = backupIndex;

            if (SelectedKey != key)
            {
                SelectedKey = key;
            }
        }
        finally
        {
            isRefreshingSelection = false;
        }
    }

    private IList<Culture> GetAtcCultures()
        => UseOnlySupportedLanguages
            ? CultureHelper.GetSupportedCultures(GetDisplayLanguageLcid())
            : CultureHelper.GetCulturesForLanguages();

    // Names each language in the chosen style. The UI language's names come from Atc's translations; a culture Atc
    // doesn't list keeps its English name there.
    private void ApplyNames()
    {
        var uiLanguageCultures = NameStyle == LanguageNameStyle.Native
            ? null
            : GetUiLanguageCultures();

        foreach (var item in Items)
        {
            if (item.Culture.Lcid > 0)
            {
                ApplyNames(item.Culture, uiLanguageCultures);
            }
            else
            {
                ApplyFirstItemName(item.Culture);
            }
        }
    }

    private void ApplyNames(
        Culture culture,
        Dictionary<string, Culture>? uiLanguageCultures)
    {
        var uiCulture = uiLanguageCultures?.GetValueOrDefault(culture.Name);
        var uiLanguageName = uiCulture?.LanguageDisplayName ?? culture.LanguageEnglishName;
        var uiCountryName = uiCulture?.CountryDisplayName ?? culture.CountryEnglishName;

        switch (NameStyle)
        {
            case LanguageNameStyle.UiLanguage:
                culture.LanguageDisplayName = uiLanguageName;
                culture.CountryDisplayName = uiCountryName;
                break;
            case LanguageNameStyle.Native:
            {
                var (languageName, countryName) = GetNativeNames(culture);
                culture.LanguageDisplayName = languageName;
                culture.CountryDisplayName = countryName;
                break;
            }

            case LanguageNameStyle.NativeAndUiLanguage:
            {
                var (languageName, countryName) = GetNativeNames(culture);
                culture.LanguageDisplayName = string.Equals(languageName, uiLanguageName, StringComparison.OrdinalIgnoreCase)
                    ? languageName
                    : $"{languageName} ({uiLanguageName})";
                culture.CountryDisplayName = countryName;
                break;
            }

            default:
                throw new SwitchCaseDefaultException(NameStyle);
        }
    }

    private static void ApplyFirstItemName(Culture culture)
    {
        var ddfItemType = (DropDownFirstItemType)culture.Lcid;
        switch (ddfItemType)
        {
            case DropDownFirstItemType.None:
            case DropDownFirstItemType.Blank:
                break;
            case DropDownFirstItemType.PleaseSelect:
            case DropDownFirstItemType.IncludeAll:
                culture.LanguageEnglishName = ddfItemType.GetDescription(useLocalizedIfPossible: false);
                culture.LanguageDisplayName = ddfItemType.GetDescription();
                break;
            default:
                throw new SwitchCaseDefaultException(ddfItemType);
        }
    }

    private static Dictionary<string, Culture> GetUiLanguageCultures()
    {
        var result = new Dictionary<string, Culture>(StringComparer.OrdinalIgnoreCase);

        foreach (var culture in CultureHelper.GetCultures(GetDisplayLanguageLcid()))
        {
            result.TryAdd(culture.Name, culture);
        }

        return result;
    }

    // Atc's translations are keyed by LCID: a custom UI culture (LCID 4096) is named by its language, or in English.
    private static int GetDisplayLanguageLcid()
    {
        var culture = CultureManager.UiCulture;
        while (culture.LCID == CustomCultureLcid &&
               !string.IsNullOrEmpty(culture.Parent.Name))
        {
            culture = culture.Parent;
        }

        return culture.LCID == CustomCultureLcid
            ? GlobalizationConstants.EnglishCultureInfo.LCID
            : culture.LCID;
    }

    private static (string LanguageName, string CountryName) GetNativeNames(
        Culture culture)
    {
        CultureInfo cultureInfo;

        try
        {
            cultureInfo = CultureInfo.GetCultureInfo(culture.Name);
        }
        catch (CultureNotFoundException)
        {
            return (culture.LanguageEnglishName, culture.CountryEnglishName);
        }

        var languageName = GetLanguageCulture(cultureInfo).NativeName;
        if (languageName.Length > 0)
        {
            // Only the first letter: "Norsk bokmål", not "Norsk Bokmål".
            languageName = cultureInfo.TextInfo.ToUpper(languageName[0]) + languageName[1..];
        }

        return (languageName, TryGetRegion(cultureInfo)?.NativeName ?? string.Empty);
    }

    // The language part of a culture: its first neutral ancestor ("da" for "da-DK", "sr-Latn" for "sr-Latn-RS").
    private static CultureInfo GetLanguageCulture(CultureInfo cultureInfo)
    {
        var language = cultureInfo;
        while (!language.IsNeutralCulture &&
               !string.IsNullOrEmpty(language.Parent.Name))
        {
            language = language.Parent;
        }

        return language;
    }

    private static RegionInfo? TryGetRegion(CultureInfo cultureInfo)
    {
        if (cultureInfo.IsNeutralCulture)
        {
            return null;
        }

        try
        {
            return new RegionInfo(cultureInfo.Name);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    // A culture of the app's list, made from the CultureInfo itself: Atc's own list leaves out custom cultures and has no
    // neutral ones ("da"). A neutral culture has no country and no flag.
    private static Culture CreateCulture(CultureInfo cultureInfo)
    {
        var region = TryGetRegion(cultureInfo);
        var languageName = GetLanguageCulture(cultureInfo).EnglishName;
        var countryName = region?.EnglishName ?? string.Empty;

        return new Culture
        {
            Lcid = cultureInfo.LCID,
            Name = cultureInfo.Name,
            CountryEnglishName = countryName,
            CountryDisplayName = countryName,
            CountryCodeA2 = region?.TwoLetterISORegionName.ToUpperInvariant() ?? string.Empty,
            CountryCodeA3 = region?.ThreeLetterISORegionName.ToUpperInvariant() ?? string.Empty,
            LanguageEnglishName = languageName,
            LanguageDisplayName = languageName,
            LanguageCodeA2 = cultureInfo.TwoLetterISOLanguageName.ToUpperInvariant(),
            LanguageCodeA3 = cultureInfo.ThreeLetterISOLanguageName.ToUpperInvariant(),
            CurrencySymbol = region?.CurrencySymbol ?? string.Empty,
            IsoCurrencySymbol = region?.ISOCurrencySymbol ?? string.Empty,
            NumberDecimalSeparator = cultureInfo.NumberFormat.NumberDecimalSeparator,
            ShortDatePattern = cultureInfo.DateTimeFormat.ShortDatePattern,
            LongTimePattern = cultureInfo.DateTimeFormat.LongTimePattern,
        };
    }

    private static BitmapImage? FindFlag(
        Dictionary<string, BitmapImage> flags,
        string countryCodeA2)
        => string.IsNullOrEmpty(countryCodeA2)
            ? null
            : flags.FirstOrDefault(x => x.Key.Contains(countryCodeA2 + ".png", StringComparison.Ordinal)).Value;

    private static LanguageItem CreateBlankLanguageItem()
        => new(
            new Culture(
                (int)DropDownFirstItemType.Blank,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty),
            Image: null);

    private static LanguageItem CreateLanguageItem(
        DropDownFirstItemType dropDownFirstItemType)
        => new(
            new Culture(
                (int)dropDownFirstItemType,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                dropDownFirstItemType.GetDescription(useLocalizedIfPossible: false),
                dropDownFirstItemType.GetDescription(),
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty),
            Image: null);

    private LanguageItem? GetDefaultLanguageItem()
    {
        LanguageItem? defaultLanguageItem = null;

        if (!string.IsNullOrEmpty(DefaultCultureIdentifier))
        {
            var languageItem = NumberHelper.IsInt(DefaultCultureIdentifier)
                ? Items.FirstOrDefault(x => x.Culture.Lcid == NumberHelper.ParseToInt(DefaultCultureIdentifier))
                : FindItemByName(DefaultCultureIdentifier);

            if (languageItem is not null)
            {
                defaultLanguageItem = languageItem;
            }
        }

        // The app's language: CultureManager.UiCulture, not the calling thread's culture, which an async flow can keep old.
        var uiCulture = CultureManager.UiCulture;
        return defaultLanguageItem ??
               FindItemByName(uiCulture.Name) ??
               Items.FirstOrDefault(x => x.Culture.Lcid == uiCulture.LCID && uiCulture.LCID != CustomCultureLcid);
    }

    private LanguageItem? FindItemByName(string name)
        => Items.FirstOrDefault(x => x.Culture.Lcid > 0 && string.Equals(x.Culture.Name, name, StringComparison.OrdinalIgnoreCase));

    private LanguageItem? FindItemByKey(string key)
        => Items.FirstOrDefault(x => x.Culture.Lcid > 0 && key == x.Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo));

    // SelectedCultureName follows SelectedKey: the item's name, empty for no selection or the first item, and left as it
    // is for a key the list doesn't hold.
    private void SyncSelectedCultureName()
    {
        if (Items.Count == 0)
        {
            return;
        }

        var key = SelectedKey;
        var name = string.IsNullOrEmpty(key) || key.StartsWith('-')
            ? string.Empty
            : FindItemByKey(key)?.Culture.Name;

        if (name is null ||
            string.Equals(name, SelectedCultureName, StringComparison.Ordinal))
        {
            return;
        }

        var wasSyncing = isSyncingCultureName;
        isSyncingCultureName = true;

        try
        {
            SetCurrentValue(SelectedCultureNameProperty, name);
        }
        finally
        {
            isSyncingCultureName = wasSyncing;
        }
    }

    // SelectedKey follows SelectedCultureName: the listed item's LCID, or the culture's own LCID while there is no list.
    private void SelectByCultureName(string? name)
    {
        string key;

        if (string.IsNullOrEmpty(name))
        {
            key = string.Empty;
        }
        else if (FindItemByName(name) is { } item)
        {
            key = item.Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo);
        }
        else if (TryCreateCulture(name) is { LCID: > 0 and not CustomCultureLcid } culture)
        {
            key = culture.LCID.ToString(GlobalizationConstants.EnglishCultureInfo);
        }
        else
        {
            // A custom culture is found by its name once the list is made.
            if (Items.Count > 0)
            {
                TraceOnce.Warn(
                    $"languageSelector:name:{name}",
                    $"LanguageSelector: '{name}' is not a language the selector lists.");
            }

            return;
        }

        isSyncingCultureName = true;

        try
        {
            if (key == SelectedKey)
            {
                // Given now, not picked by the selector: it no longer follows the app's language.
                isShowingDefault = false;
                SetSelectedIndexBySelectedKey();
                SyncSelectedCultureName();
            }
            else
            {
                SelectedKey = key;
            }
        }
        finally
        {
            isSyncingCultureName = false;
        }
    }

    // Switches the app's language to the chosen one, by culture name: custom cultures share an LCID.
    private void SwitchUiCultureToTheChoice()
    {
        var key = SelectedKey;
        if (processingUiCultureChanged ||
            isSettingDefault ||
            !SwitchesUiCulture ||
            string.IsNullOrEmpty(key) ||
            key.StartsWith('-'))
        {
            return;
        }

        var culture = GetChosenCulture(key);
        if (culture is not null &&
            !string.Equals(CultureManager.UiCulture.Name, culture.Name, StringComparison.OrdinalIgnoreCase))
        {
            CultureManager.UiCulture = culture;
        }
    }

    private CultureInfo? GetChosenCulture(string key)
    {
        if (FindItemByKey(key) is { } item)
        {
            return TryCreateCulture(item.Culture.Name);
        }

        // Before the list is made: the given name, if it is the key's culture.
        if (!string.IsNullOrEmpty(SelectedCultureName) &&
            TryCreateCulture(SelectedCultureName) is { } named &&
            key == named.LCID.ToString(GlobalizationConstants.EnglishCultureInfo))
        {
            return named;
        }

        if (int.TryParse(key, NumberStyles.Integer, GlobalizationConstants.EnglishCultureInfo, out var lcid) &&
            lcid is > 0 and not CustomCultureLcid)
        {
            return TryCreateCulture(lcid);
        }

        return null;
    }

    private static CultureInfo? TryCreateCulture(string name)
    {
        try
        {
            return new CultureInfo(name);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private static CultureInfo? TryCreateCulture(int lcid)
    {
        try
        {
            return new CultureInfo(lcid);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
        => UpdateDataOnUiCultureChanged();

    private static void OnListSettingChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var languageSelector = (LanguageSelector)d;
        if (languageSelector.Items.Count > 0)
        {
            languageSelector.RebuildItems();
        }
    }

    private static void OnSelectedCultureNameChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var languageSelector = (LanguageSelector)d;
        if (languageSelector.isSyncingCultureName ||
            languageSelector.isRefreshingSelection)
        {
            return;
        }

        languageSelector.SelectByCultureName(languageSelector.SelectedCultureName);
    }

    private static void OnSelectedKeyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var languageSelector = (LanguageSelector)d;

        if (languageSelector.isRefreshingSelection)
        {
            return;
        }

        if (!languageSelector.isSettingDefault &&
            !languageSelector.processingUiCultureChanged)
        {
            languageSelector.isShowingDefault = false;
        }

        // The app's language first, so whoever reads the new name or handles SelectorChanged finds the app in it; then
        // the name, so a SelectorChanged handler reads the new one.
        languageSelector.SwitchUiCultureToTheChoice();
        languageSelector.SyncSelectedCultureName();
        languageSelector.SetSelectedIndexBySelectedKey();
    }

    private void OnSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (isRefreshingSelection)
        {
            return;
        }

        if (e.AddedItems.Count == 1)
        {
            OnSelectionChanged(sender, (LanguageItem)e.AddedItems[0]!);
        }

        // The clear button empties the selection: tell it, and let the next pick of the same item count again.
        if (!processingUiCultureChanged &&
            !Items.SuppressOnChangedNotification &&
            e.AddedItems.Count == 0 &&
            e.RemovedItems.Count > 0 &&
            string.IsNullOrEmpty(SelectedKey))
        {
            lastLcid = null;
            SelectorChanged?.Invoke(
                this,
                new ValueChangedEventArgs<string?>(
                    identifier: Guid.Empty.ToString(),
                    oldValue: null,
                    newValue: null));
        }
    }

    [SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "OK.")]
    private void OnSelectionChanged(
        object sender,
        LanguageItem languageItem)
    {
        if (processingUiCultureChanged ||
            Items.SuppressOnChangedNotification)
        {
            return;
        }

        if (lastLcid is not null &&
            lastLcid == languageItem.Culture.Lcid)
        {
            return;
        }

        lastLcid = languageItem.Culture.Lcid;

        Debug.WriteLine($"LanguageSelector - Change to: {languageItem.Culture.Lcid} ({languageItem.Culture.Name})");

        SelectorChanged?.Invoke(
            this,
            new ValueChangedEventArgs<string?>(
            identifier: Guid.Empty.ToString(),
            oldValue: null,
            newValue: languageItem.Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo)));
    }
}