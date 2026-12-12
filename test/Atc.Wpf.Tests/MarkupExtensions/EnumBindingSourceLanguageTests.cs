namespace Atc.Wpf.Tests.MarkupExtensions;

/// <summary>
/// The enum binding sources show their texts ([LocalizedDescription] and the "please select" item) in the app's
/// language, and make their lists again when <see cref="CultureManager.UiCulture"/> changes.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class EnumBindingSourceLanguageTests : IDisposable
{
    private static readonly CultureInfo English = new("en-US");
    private static readonly CultureInfo Danish = new("da-DK");

    private readonly CultureInfo originalUiCulture = CultureManager.UiCulture;

    public void Dispose()
        => CultureManager.UiCulture = originalUiCulture;

    [StaFact]
    public void KeyValue_AsTheSourceOfABinding_FollowsALanguageSwitch()
    {
        CultureManager.UiCulture = English;
        var comboBox = ParseComboBox(
            """ItemsSource="{Binding Source={atc:EnumToKeyValueBindingSource {x:Type atcClr:LeftRightType}, PleaseSelect}}" """);
        var english = Texts(comboBox.ItemsSource);

        CultureManager.UiCulture = Danish;
        Settle();

        var danish = Texts(comboBox.ItemsSource);
        Assert.Equal(KeyValueTexts(English), english);
        Assert.Equal(KeyValueTexts(Danish), danish);
        Assert.NotEqual(english, danish);
    }

    [StaFact]
    public void KeyValue_WithKeyAsString_AsTheSourceOfABinding_FollowsALanguageSwitch()
    {
        CultureManager.UiCulture = English;
        var comboBox = ParseComboBox(
            """ItemsSource="{Binding Source={atc:EnumToKeyValueBindingSource {x:Type atcClr:LeftRightType}, KeyAsString=True}}" """);
        var english = (Dictionary<string, string>)comboBox.ItemsSource;

        CultureManager.UiCulture = Danish;
        Settle();

        var danish = (Dictionary<string, string>)comboBox.ItemsSource;
        Assert.Equal(english.Keys, danish.Keys, StringComparer.Ordinal);
        Assert.NotEqual(english.Values, danish.Values, StringComparer.Ordinal);
        Assert.Equal(KeyAsStringTexts(Danish), danish.Values, StringComparer.Ordinal);
    }

    [StaFact]
    public void Array_AsTheSourceOfABinding_FollowsALanguageSwitch()
    {
        CultureManager.UiCulture = English;
        var comboBox = ParseComboBox(
            """ItemsSource="{Binding Source={atc:EnumToArrayBindingSource {x:Type atcClr:LeftRightType}, PleaseSelect}}" """);
        var english = Texts(comboBox.ItemsSource);

        CultureManager.UiCulture = Danish;
        Settle();

        var danish = Texts(comboBox.ItemsSource);
        Assert.Equal(ArrayTexts(English), english);
        Assert.Equal(ArrayTexts(Danish), danish);
        Assert.NotEqual(english, danish);
    }

    [StaFact]
    public void Array_SetOnTheProperty_FollowsALanguageSwitch()
    {
        CultureManager.UiCulture = English;
        var comboBox = ParseComboBox(
            """ItemsSource="{atc:EnumToArrayBindingSource {x:Type atcClr:LeftRightType}, PleaseSelect}" """);
        var english = Texts(comboBox.ItemsSource);

        CultureManager.UiCulture = Danish;
        Settle();

        Assert.Equal(ArrayTexts(English), english);
        Assert.Equal(ArrayTexts(Danish), Texts(comboBox.ItemsSource));
    }

    [StaFact]
    public void KeyValue_InAStyleSetter_FollowsALanguageSwitch()
    {
        CultureManager.UiCulture = English;
        var comboBox = (ComboBox)XamlReader.Parse(
            """
            <ComboBox
                xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
                xmlns:atcClr="clr-namespace:Atc;assembly=Atc">
                <ComboBox.Style>
                    <Style TargetType="ComboBox">
                        <Setter Property="ItemsSource" Value="{atc:EnumToKeyValueBindingSource {x:Type atcClr:LeftRightType}, PleaseSelect}" />
                    </Style>
                </ComboBox.Style>
            </ComboBox>
            """);
        var english = Texts(comboBox.ItemsSource);

        CultureManager.UiCulture = Danish;
        Settle();

        Assert.Equal(KeyValueTexts(English), english);
        Assert.Equal(KeyValueTexts(Danish), Texts(comboBox.ItemsSource));
    }

    [StaFact]
    public void ProvideValue_InCode_GivesTheListInTheCurrentLanguage()
    {
        CultureManager.UiCulture = Danish;

        var actual = new EnumToKeyValueBindingSourceExtension(typeof(LeftRightType), DropDownFirstItemType.PleaseSelect)
            .ProvideValue(serviceProvider: null!);

        Assert.IsType<Dictionary<int, string>>(actual);
        Assert.Equal(KeyValueTexts(Danish), Texts(actual));
    }

    private static ComboBox ParseComboBox(string itemsSourceAttribute)
        => (ComboBox)XamlReader.Parse(
            $"""
             <ComboBox
                 xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                 xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                 xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
                 xmlns:atcClr="clr-namespace:Atc;assembly=Atc"
                 {itemsSourceAttribute}/>
             """);

    private static void Settle()
        => Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);

    private static string[] Texts(object? list)
        => list switch
        {
            System.Collections.IDictionary dictionary => dictionary.Values.Cast<object?>().Select(x => x?.ToString() ?? string.Empty).ToArray(),
            System.Collections.IEnumerable items => items.Cast<object?>().Select(x => x?.ToString() ?? string.Empty).ToArray(),
            _ => [],
        };

    private static string[] KeyValueTexts(CultureInfo culture)
        => InCulture(culture, () => Atc.Helpers.EnumHelper.ConvertEnumToDictionary(
                typeof(LeftRightType),
                DropDownFirstItemType.PleaseSelect,
                useDescriptionAttribute: true,
                includeDefault: false)
            .Values
            .ToArray());

    private static string[] KeyAsStringTexts(CultureInfo culture)
        => InCulture(culture, () => Atc.Helpers.EnumHelper.ConvertEnumToDictionaryWithStringKey(
                typeof(LeftRightType),
                DropDownFirstItemType.None,
                useDescriptionAttribute: true,
                includeDefault: false)
            .Values
            .ToArray());

    private static string[] ArrayTexts(CultureInfo culture)
        => InCulture(culture, () => Atc.Helpers.EnumHelper.ConvertEnumToArray(
                typeof(LeftRightType),
                DropDownFirstItemType.PleaseSelect,
                useDescriptionAttribute: true,
                includeDefault: false)
            .Cast<string>()
            .ToArray());

    private static string[] InCulture(
        CultureInfo culture,
        Func<string[]> create)
    {
        var previous = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = culture;

        try
        {
            return create();
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }
}