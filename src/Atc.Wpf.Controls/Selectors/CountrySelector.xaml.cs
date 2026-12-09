// ReSharper disable ConvertToAutoProperty
// ReSharper disable ConvertToAutoPropertyWhenPossible
// ReSharper disable IdentifierTypo
// ReSharper disable InvertIf
// ReSharper disable ForeachCanBeConvertedToQueryUsingAnotherGetEnumerator
// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Controls.Selectors;

public partial class CountrySelector
{
    private readonly ObservableCollectionEx<CountryItem> items = new();

    /// <summary>Gets or sets the kind of first item shown in the drop-down (none, blank or "please select").</summary>
    [DependencyProperty(DefaultValue = DropDownFirstItemType.None)]
    private DropDownFirstItemType dropDownFirstItemType;

    /// <summary>Gets or sets the style of the flag icons.</summary>
    [DependencyProperty(DefaultValue = RenderFlagIndicatorType.Flat16)]
    private RenderFlagIndicatorType renderFlagIndicatorType;

    /// <summary>Gets or sets a value indicating whether only the countries supported by the application are listed.</summary>
    [DependencyProperty(DefaultValue = true)]
    private bool useOnlySupportedCountries;

    /// <summary>Gets or sets the culture (LCID or culture name) selected by default.</summary>
    [DependencyProperty(DefaultValueExpression = "default(string)")]
    private string defaultCultureIdentifier;

    /// <summary>Gets or sets the key (the culture LCID) of the selected country.</summary>
    [DependencyProperty(DefaultValue = "", PropertyChangedCallback = nameof(OnSelectedKeyChanged))]
    private string selectedKey;

    /// <summary>Gets or sets a value indicating whether selecting a country changes the application UI culture to that country's culture. Off by default.</summary>
    [DependencyProperty(DefaultValue = false)]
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
        typeof(CountrySelector),
        new PropertyMetadata(
            false,
            (d, e) => ((CountrySelector)d).SwitchesUiCulture = (bool)e.NewValue));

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

    // The selection is moved away and back to show the translated names: the binding then writes other keys for a moment.
    private bool isRefreshingSelection;

    /// <summary>Occurs when the selected country changes.</summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorChanged;

    /// <summary>Initializes a new instance of the <see cref="CountrySelector"/> class.</summary>
    public CountrySelector()
    {
        InitializeComponent();

        Loaded += OnLoaded;
        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    /// <summary>Gets the countries listed in the selector.</summary>
    public ObservableCollectionEx<CountryItem> Items => items;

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

        var cultures = GetCultures();
        var flags = ResourceHelper.GetFlags(RenderFlagIndicatorType);

        switch (DropDownFirstItemType)
        {
            case DropDownFirstItemType.None:
                break;
            case DropDownFirstItemType.Blank:
                Items.Add(CreateBlankCountryItem());
                break;
            case DropDownFirstItemType.PleaseSelect:
                Items.Add(CreateCountryItem(DropDownFirstItemType));
                break;
            case DropDownFirstItemType.IncludeAll:
                Items.Add(CreateCountryItem(DropDownFirstItemType));
                break;
            default:
                throw new SwitchCaseDefaultException(DropDownFirstItemType);
        }

        foreach (var culture in cultures)
        {
            var (_, bitmapImage) = flags.FirstOrDefault(x => x.Key.Contains(culture.CountryCodeA2 + ".png", StringComparison.Ordinal));
            Items.Add(new CountryItem(culture.Clone(), bitmapImage));
        }

        SortItems();

        if (string.IsNullOrEmpty(SelectedKey))
        {
            if (DropDownFirstItemType != DropDownFirstItemType.None)
            {
                SelectedKey = ((int)DropDownFirstItemType).ToString(GlobalizationConstants.EnglishCultureInfo);
            }
            else
            {
                SelectedKey = GetDefaultCountryItem()?.Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo) ??
                              Items[0].Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo);
            }
        }
        else
        {
            SetSelectedIndexBySelectedKey();
        }

        Items.SuppressOnChangedNotification = false;
    }

    private void UpdateDataOnUiCultureChanged()
    {
        processingUiCultureChanged = true;
        Items.SuppressOnChangedNotification = true;

        var cultures = GetCultures();

        foreach (var item in Items)
        {
            if (item.Culture.Lcid > 0)
            {
                var culture = cultures.SingleOrDefault(x => x.Lcid == item.Culture.Lcid);
                if (culture is not null)
                {
                    item.Culture.CountryEnglishName = culture.CountryEnglishName;
                    item.Culture.CountryDisplayName = culture.CountryDisplayName;
                }
            }
            else
            {
                var ddfItemType = (DropDownFirstItemType)item.Culture.Lcid;
                switch (ddfItemType)
                {
                    case DropDownFirstItemType.None:
                    case DropDownFirstItemType.Blank:
                        break;
                    case DropDownFirstItemType.PleaseSelect:
                    case DropDownFirstItemType.IncludeAll:
                        item.Culture.CountryEnglishName = ddfItemType.GetDescription(useLocalizedIfPossible: false);
                        item.Culture.CountryDisplayName = ddfItemType.GetDescription();
                        break;
                    default:
                        throw new SwitchCaseDefaultException(ddfItemType);
                }
            }
        }

        SortItems();

        if (string.IsNullOrEmpty(SelectedKey))
        {
            var key = GetDefaultCountryItem()?.Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo);
            if (key is null &&
                Items.Count > 0)
            {
                key = Items[0].Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo);
            }

            if (key is not null)
            {
                SelectedKey = key;
            }
        }
        else
        {
            SetSelectedIndexBySelectedKey();
        }

        Items.SuppressOnChangedNotification = false;
        processingUiCultureChanged = false;
    }

    // Localized names are sorted with the UI culture's rules (e.g. "Ägypten" before "Albanien" in German).
    private void SortItems()
    {
        var firstItem = Items.FirstOrDefault(x => x.Culture.Lcid <= 0);
        var sortedList = Items
            .Where(x => x.Culture.Lcid > 0)
            .OrderBy(x => x.Culture.CountryDisplayName, StringComparer.Create(CultureInfo.CurrentUICulture, ignoreCase: true))
            .ToList();

        items.Clear();

        if (firstItem is not null)
        {
            items.Add(firstItem);
        }

        items.AddRange(sortedList);
    }

    private void SetSelectedIndexBySelectedKey()
    {
        var key = SelectedKey;
        UpdateTranslationForSelectedItem(key);

        for (var i = 0; i < CbCountries.Items.Count; i++)
        {
            var item = (CountryItem)CbCountries.Items[i]!;
            if (key == item.Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo))
            {
                CbCountries.SelectedIndex = i;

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
        if (CbCountries.SelectedIndex == -1)
        {
            return;
        }

        isRefreshingSelection = true;

        try
        {
            var backupIndex = CbCountries.SelectedIndex;
            if (CbCountries.Items.Count > backupIndex + 1)
            {
                CbCountries.SelectedIndex = backupIndex + 1;
            }
            else
            {
                CbCountries.SelectedIndex = backupIndex - 1;
            }

            CbCountries.SelectedIndex = backupIndex;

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

    private IList<Culture> GetCultures()
        => UseOnlySupportedCountries
            ? CultureHelper.GetSupportedCultures(Thread.CurrentThread.CurrentUICulture.LCID)
            : CultureHelper.GetCulturesForCountries();

    private static CountryItem CreateBlankCountryItem()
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

    private static CountryItem CreateCountryItem(
        DropDownFirstItemType dropDownFirstItemType)
        => new(
            new Culture(
                (int)dropDownFirstItemType,
                string.Empty,
                dropDownFirstItemType.GetDescription(useLocalizedIfPossible: false),
                dropDownFirstItemType.GetDescription(),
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

    private CountryItem? GetDefaultCountryItem()
    {
        CountryItem? defaultCountryItem = null;

        if (!string.IsNullOrEmpty(DefaultCultureIdentifier))
        {
            var countryItem = NumberHelper.IsInt(DefaultCultureIdentifier)
                ? Items.FirstOrDefault(x => x.Culture.Lcid == NumberHelper.ParseToInt(DefaultCultureIdentifier))
                : Items.FirstOrDefault(x => x.Culture.Name == DefaultCultureIdentifier);

            if (countryItem is not null)
            {
                defaultCountryItem = countryItem;
            }
        }

        return defaultCountryItem;
    }

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
        => UpdateDataOnUiCultureChanged();

    private static void OnSelectedKeyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        var countrySelector = (CountrySelector)d;

        if (countrySelector.isRefreshingSelection)
        {
            return;
        }

        countrySelector.SetSelectedIndexBySelectedKey();

        if (countrySelector is { processingUiCultureChanged: false, SwitchesUiCulture: true } &&
            int.TryParse(countrySelector.SelectedKey, NumberStyles.None, GlobalizationConstants.EnglishCultureInfo, out var lcid) &&
            lcid > 0 &&
            CultureManager.UiCulture.LCID != lcid)
        {
            CultureManager.UiCulture = new CultureInfo(lcid);
        }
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
            OnSelectionChanged(sender, (CountryItem)e.AddedItems[0]!);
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
        CountryItem countryItem)
    {
        if (processingUiCultureChanged ||
            Items.SuppressOnChangedNotification)
        {
            return;
        }

        if (lastLcid is not null &&
            lastLcid == countryItem.Culture.Lcid)
        {
            return;
        }

        lastLcid = countryItem.Culture.Lcid;

        Debug.WriteLine($"CountrySelector - Change to: {countryItem.Culture.Lcid} ({countryItem.Culture.Name})");

        SelectorChanged?.Invoke(
            this,
            new ValueChangedEventArgs<string?>(
                identifier: Guid.Empty.ToString(),
                oldValue: null,
                newValue: countryItem.Culture.Lcid.ToString(GlobalizationConstants.EnglishCultureInfo)));
    }
}