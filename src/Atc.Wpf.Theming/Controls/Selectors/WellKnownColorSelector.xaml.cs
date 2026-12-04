// ReSharper disable ConvertToAutoPropertyWhenPossible
// ReSharper disable InvertIf
// ReSharper disable LoopCanBeConvertedToQuery
// ReSharper disable UnusedParameter.Local
namespace Atc.Wpf.Theming.Controls.Selectors;

public partial class WellKnownColorSelector
{
    private string? lastName;
    private bool processingUiCultureChanged;

    [DependencyProperty(DefaultValue = DropDownFirstItemType.None)]
    private DropDownFirstItemType dropDownFirstItemType;

    [DependencyProperty(DefaultValue = RenderColorIndicatorType.Square)]
    private RenderColorIndicatorType renderColorIndicatorType;

    [DependencyProperty(DefaultValue = true)]
    private bool showHexCode;

    [DependencyProperty(DefaultValue = false)]
    private bool useOnlyBasicColors;

    [DependencyProperty(DefaultValue = "")]
    private string defaultColorName;

    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
        GeneratePartialHooks = true,
        IsAnimationProhibited = true,
        DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus)]
    private string selectedKey;

    /// <summary>
    /// Occurs when the user selects a different color; the new value is the color key.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs<string?>>? SelectorChanged;

    /// <summary>
    /// Initializes a new instance of the <see cref="WellKnownColorSelector"/> class.
    /// </summary>
    public WellKnownColorSelector()
    {
        InitializeComponent();

        DataContext = this;

        Loaded += OnLoaded;
        CultureManager.UiCultureChanged += OnUiCultureChanged;
    }

    /// <summary>
    /// Gets the listed colors.
    /// </summary>
    public ObservableCollectionEx<ColorItem> Items { get; } = new();

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
        => PopulateDataOnLoaded();

    private void PopulateDataOnLoaded()
    {
        Items.SuppressOnChangedNotification = true;

        PopulateData(setSelected: true);

        Items.SuppressOnChangedNotification = false;
    }

    private void UpdateDataOnUiCultureChanged()
    {
        processingUiCultureChanged = true;
        Items.SuppressOnChangedNotification = true;

        var backupSelectedKey = SelectedKey;
        Items.Clear();
        PopulateData(setSelected: false);
        SelectedKey = backupSelectedKey;

        Items.SuppressOnChangedNotification = false;
        processingUiCultureChanged = false;
    }

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "OK.")]
    private void PopulateData(bool setSelected)
    {
        switch (DropDownFirstItemType)
        {
            case DropDownFirstItemType.None:
                break;
            case DropDownFirstItemType.Blank:
                Items.Add(CreateBlankColorItem());
                break;
            case DropDownFirstItemType.PleaseSelect:
                Items.Add(CreateColorItem(DropDownFirstItemType));
                break;
            case DropDownFirstItemType.IncludeAll:
                Items.Add(CreateColorItem(DropDownFirstItemType));
                break;
            default:
                throw new SwitchCaseDefaultException(DropDownFirstItemType);
        }

        var colorItems = UseOnlyBasicColors
            ? ColorItemHelper.GetBasicColorItems()
            : ColorItemHelper.GetColorItems();

        Items.AddRange(colorItems);

        UpdateTranslationForSelectedItem();

        if (setSelected)
        {
            if (string.IsNullOrEmpty(SelectedKey))
            {
                SelectedKey = GetDefaultColorItem()?.Key ??
                              Items[0].Key;
            }
            else
            {
                SetSelectedIndexBySelectedKey();
            }
        }
    }

    private void SetSelectedIndexBySelectedKey()
    {
        if (CbColors.SelectedValue is null)
        {
            return;
        }

        var selectedValue = CbColors.SelectedValue.ToString();

        for (var i = 0; i < CbColors.Items.Count; i++)
        {
            if (CbColors.Items[i] is ColorItem item &&
                item.Key == selectedValue)
            {
                if (CbColors.SelectedIndex != i)
                {
                    CbColors.SelectedIndex = i;

                    if (!processingUiCultureChanged)
                    {
                        OnSelectionChanged(
                            this,
                            item);
                    }
                }

                break;
            }
        }
    }

    private void UpdateTranslationForSelectedItem()
    {
        if (CbColors.SelectedIndex != -1)
        {
            processingUiCultureChanged = true;

            var backupIndex = CbColors.SelectedIndex;
            if (CbColors.Items.Count > backupIndex + 1)
            {
                CbColors.SelectedIndex = backupIndex + 1;
            }
            else
            {
                CbColors.SelectedIndex = backupIndex - 1;
            }

            CbColors.SelectedIndex = backupIndex;

            processingUiCultureChanged = false;
        }
    }

    private static ColorItem CreateBlankColorItem()
        => new(
            ((int)DropDownFirstItemType.Blank).ToString(GlobalizationConstants.EnglishCultureInfo),
            string.Empty,
            string.Empty,
            Brushes.Transparent,
            Brushes.Transparent);

    private static ColorItem CreateColorItem(
        DropDownFirstItemType dropDownFirstItemType)
        => new(
            ((int)dropDownFirstItemType).ToString(GlobalizationConstants.EnglishCultureInfo),
            dropDownFirstItemType.GetDescription(),
            string.Empty,
            Brushes.Transparent,
            Brushes.Transparent);

    private ColorItem? GetDefaultColorItem()
    {
        ColorItem? defaultColorItem = null;

        if (!string.IsNullOrEmpty(DefaultColorName))
        {
            var countryItem = Items.FirstOrDefault(x => x.Key == DefaultColorName);
            if (countryItem is not null)
            {
                defaultColorItem = countryItem;
            }
        }

        return defaultColorItem;
    }

    private void OnUiCultureChanged(
        object? sender,
        UiCultureEventArgs e)
        => UpdateDataOnUiCultureChanged();

    partial void OnSelectedKeyChanged(
        string oldValue,
        string newValue)
    {
        if (!processingUiCultureChanged)
        {
            SetSelectedIndexBySelectedKey();
        }
    }

    private void OnSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (!processingUiCultureChanged &&
            e.AddedItems.Count == 1)
        {
            OnSelectionChanged(
                sender,
                (ColorItem)e.AddedItems[0]!);
        }

        // The clear button empties the selection: tell it, and let the next pick of the same item count again.
        if (!processingUiCultureChanged &&
            !Items.SuppressOnChangedNotification &&
            e.AddedItems.Count == 0 &&
            e.RemovedItems.Count > 0 &&
            string.IsNullOrEmpty(SelectedKey))
        {
            lastName = null;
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
        ColorItem colorItem)
    {
        if (processingUiCultureChanged ||
            Items.SuppressOnChangedNotification)
        {
            return;
        }

        if (lastName is null)
        {
            if (colorItem.Key.StartsWith('-'))
            {
                return;
            }

            if (DefaultColorName is not null &&
                DefaultColorName == colorItem.Key)
            {
                return;
            }
        }
        else if (lastName == colorItem.Key)
        {
            return;
        }

        lastName = colorItem.Key;

        Debug.WriteLine($"WellKnownColorSelector - Change to: {colorItem.Key} ({colorItem.DisplayHexCode})");

        SelectorChanged?.Invoke(
            this,
            new ValueChangedEventArgs<string?>(
                identifier: Guid.Empty.ToString(),
                oldValue: null,
                newValue: colorItem.Key));
    }
}