namespace Atc.Wpf.Tests.Translation;

/// <summary>
/// A UiCultureBinding runs its converter again when the language switches, with the language as its culture, so a text
/// a converter makes follows a switch without the value changing.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class UiCultureBindingExtensionTests : IDisposable
{
    private readonly CultureInfo originalUiCulture = CultureManager.UiCulture;

    public UiCultureBindingExtensionTests()
        => CultureManager.UiCulture = new CultureInfo("en-US");

    public void Dispose()
        => CultureManager.UiCulture = originalUiCulture;

    [StaFact]
    public void The_converter_runs_again_with_the_new_language_when_it_switches()
    {
        // Arrange
        var textBlock = Bind(new UiCultureBindingExtension(nameof(Row.Status)) { Converter = LanguageAndValue.Instance });
        SetDataContext(textBlock, new Row { Status = "Open" });
        textBlock.Text.Should().Be("en-US:Open");

        // Act
        CultureManager.UiCulture = new CultureInfo("da-DK");

        // Assert
        textBlock.Text.Should().Be("da-DK:Open");
    }

    [StaFact]
    public void A_new_value_is_converted_in_the_language_shown()
    {
        // Arrange
        var row = new Row { Status = "Open" };
        var textBlock = Bind(new UiCultureBindingExtension(nameof(Row.Status)) { Converter = LanguageAndValue.Instance });
        SetDataContext(textBlock, row);
        CultureManager.UiCulture = new CultureInfo("de-DE");

        // Act
        row.Status = "Closed";

        // Assert
        textBlock.Text.Should().Be("de-DE:Closed");
    }

    [StaFact]
    public void The_parameter_goes_to_the_converter_and_the_format_after_it()
    {
        // Arrange
        var textBlock = Bind(new UiCultureBindingExtension(nameof(Row.Status))
        {
            Converter = LanguageAndValue.Instance,
            ConverterParameter = "!",
            StringFormat = "[{0}]",
        });

        // Act
        SetDataContext(textBlock, new Row { Status = "Open" });

        // Assert
        textBlock.Text.Should().Be("[en-US:Open!]");
    }

    [StaFact]
    public void Without_a_converter_the_value_is_shown_and_null_gives_the_null_value()
    {
        // Arrange
        var row = new Row { Status = "Open" };
        var textBlock = Bind(new UiCultureBindingExtension(nameof(Row.Status)) { TargetNullValue = "-" });
        SetDataContext(textBlock, row);
        textBlock.Text.Should().Be("Open");

        // Act
        row.Status = null;

        // Assert
        textBlock.Text.Should().Be("-");
    }

    [StaFact]
    public void A_switch_on_another_thread_is_shown_on_the_elements_thread()
    {
        // Arrange
        var textBlock = Bind(new UiCultureBindingExtension(nameof(Row.Status)) { Converter = LanguageAndValue.Instance });
        SetDataContext(textBlock, new Row { Status = "Open" });

        // Act
        Task.Run(() => CultureManager.UiCulture = new CultureInfo("da-DK")).GetAwaiter().GetResult();
        DispatcherPump.Until(() => textBlock.Text == "da-DK:Open", TimeSpan.FromSeconds(5));

        // Assert
        textBlock.Text.Should().Be("da-DK:Open");
    }

    [StaFact]
    public void It_works_in_xaml()
    {
        // Arrange
        const string xaml = """
            <TextBlock xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                       xmlns:atcTranslation="https://github.com/atc-net/atc-wpf/tree/main/schemas/translations"
                       Text="{atcTranslation:UiCultureBinding Status, StringFormat='({0})'}" />
            """;
        var textBlock = (TextBlock)XamlReader.Parse(xaml);

        // Act
        SetDataContext(textBlock, new Row { Status = "Open" });

        // Assert
        textBlock.Text.Should().Be("(Open)");
    }

    [StaFact]
    [SuppressMessage("Major Code Smell", "S1215:\"GC.Collect\" should not be called", Justification = "Forcing a collection is how the leak is detected.")]
    public void A_bound_element_is_collected_while_the_language_lives_on()
    {
        // Arrange
        var reference = BindAndForget();

        // Act
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        CultureManager.UiCulture = new CultureInfo("da-DK");

        // Assert
        reference.IsAlive.Should().BeFalse();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference BindAndForget()
    {
        var textBlock = Bind(new UiCultureBindingExtension(nameof(Row.Status)) { Converter = LanguageAndValue.Instance });
        SetDataContext(textBlock, new Row { Status = "Open" });
        textBlock.Text.Should().Be("en-US:Open");
        return new WeakReference(textBlock);
    }

    /// <summary>
    /// An element outside a window resolves its bindings on the dispatcher, a moment later.
    /// </summary>
    private static void SetDataContext(
        FrameworkElement element,
        object dataContext)
    {
        element.DataContext = dataContext;
        DispatcherPump.For(TimeSpan.FromMilliseconds(30));
    }

    private static TextBlock Bind(UiCultureBindingExtension extension)
    {
        var textBlock = new TextBlock();
        textBlock.SetBinding(TextBlock.TextProperty, (BindingBase)extension.ProvideValue(serviceProvider: null!));
        return textBlock;
    }

    private sealed class Row : INotifyPropertyChanged
    {
        private string? status;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string? Status
        {
            get => status;
            set
            {
                status = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Status)));
            }
        }
    }

    private sealed class LanguageAndValue : IValueConverter
    {
        public static readonly LanguageAndValue Instance = new();

        public object Convert(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture)
            => $"{culture.Name}:{value}{parameter}";

        public object ConvertBack(
            object? value,
            Type targetType,
            object? parameter,
            CultureInfo culture)
            => throw new NotSupportedException();
    }
}