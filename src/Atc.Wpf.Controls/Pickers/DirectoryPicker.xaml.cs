// ReSharper disable UnusedParameter.Local
// ReSharper disable InconsistentNaming
using SharedMisc = Atc.Wpf.Resources.Miscellaneous;

namespace Atc.Wpf.Controls.Pickers;

[SuppressMessage("Naming", "CA1721:Property names should not match get methods", Justification = "OK.")]
[SuppressMessage("Major Code Smell", "S1172:Unused method parameters should be removed", Justification = "OK.")]
public partial class DirectoryPicker
{
    /// <summary>Occurs when the selected directory changes.</summary>
    [RoutedEvent(
        RoutingStrategy.Bubble,
        HandlerType = typeof(RoutedPropertyChangedEventHandler<DirectoryInfo?>))]
    private static readonly RoutedEvent valueChanged;

    private readonly RecentPathsDropDown recentDropDown;

    /// <summary>Gets or sets the selected directory.</summary>
    [DependencyProperty(
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnValuePropertyChanged),
        CoerceValueCallback = nameof(CoerceValueProperty))]
    private DirectoryInfo? value;

    /// <summary>Identifies the <see cref="DisplayValue"/> dependency property.</summary>
    public static readonly DependencyProperty DisplayValueProperty = DependencyProperty.Register(
        nameof(DisplayValue),
        typeof(string),
        typeof(DirectoryPicker),
        new FrameworkPropertyMetadata(
            defaultValue: null,
            FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
            OnDisplayValuePropertyChanged,
            (o, value) => CoerceDisplayValue(o, value).Item1));

    /// <summary>Gets or sets the full path of the selected directory, as shown in the text box.</summary>
    public string? DisplayValue
    {
        get => (string?)GetValue(DisplayValueProperty);
        set => SetValue(DisplayValueProperty, value);
    }

    [DependencyProperty]
    private string title;

    /// <summary>
    /// The recently used folders to offer in a drop-down next to the browse button. A directory chosen by browsing or from
    /// the drop-down is added to it; a value set by code or typed in is not. <see langword="null"/> (the default) shows
    /// no drop-down. One store can be shared by several pickers.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnRecentStoreChanged))]
    private RecentItemsStore? recentStore;

    /// <summary>
    /// Whether the recent drop-down is shown when <see cref="RecentStore"/> is set. The default is <see langword="true"/>.
    /// </summary>
    [DependencyProperty(DefaultValue = true, PropertyChangedCallback = nameof(OnShowRecentChanged))]
    private bool showRecent;

    [DependencyProperty]
    private bool showClearTextButton;

    [DependencyProperty(DefaultValue = "")]
    private string watermarkText;

    [DependencyProperty(DefaultValue = TextAlignment.Left)]
    private TextAlignment watermarkAlignment;

    [DependencyProperty(DefaultValue = TextTrimming.None)]
    private TextTrimming watermarkTrimming;

    [DependencyProperty(DefaultValue = "")]
    private string defaultDirectory;

    [DependencyProperty(DefaultValue = "")]
    private string initialDirectory;

    [DependencyProperty(DefaultValue = "")]
    private string rootDirectory;

    /// <summary>Initializes a new instance of the <see cref="DirectoryPicker"/> class.</summary>
    public DirectoryPicker()
    {
        InitializeComponent();

        recentDropDown = new RecentPathsDropDown(RecentButton, Directory.Exists, OnDirectoryChosen);

        // Only the inner layout binds to the picker, so the picker itself keeps the DataContext it inherits.
        LayoutRoot.DataContext = this;
    }

    /// <summary>Gets the recent drop-down, for tests.</summary>
    internal RecentPathsDropDown RecentDropDown => recentDropDown;

    /// <summary>A directory was chosen by browsing or from the recent drop-down: it becomes the value and the newest recent one.</summary>
    /// <param name="path">The full path of the directory.</param>
    internal void OnDirectoryChosen(string path)
    {
        SetCurrentValue(ValueProperty, new DirectoryInfo(path));
        RecentStore?.Add(path);
    }

    /// <inheritdoc />
    protected override AutomationPeer OnCreateAutomationPeer()
        => new DirectoryPickerAutomationPeer(this);

    private static void OnRecentStoreChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((DirectoryPicker)d).recentDropDown.SetStore((RecentItemsStore?)e.NewValue);

    private static void OnShowRecentChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
        => ((DirectoryPicker)d).recentDropDown.SetShown((bool)e.NewValue);

    private static object? CoerceValueProperty(
        DependencyObject d,
        object? baseValue)
        => CoerceValue(d, baseValue).Item1;

    private static Tuple<DirectoryInfo?, bool> CoerceValue(
        DependencyObject d,
        object? baseValue)
    {
        var directory = (DirectoryInfo?)baseValue;

        return new Tuple<DirectoryInfo?, bool>(directory, item2: false);
    }

    private static void OnValuePropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue)
        {
            return;
        }

        (d as DirectoryPicker)?.OnValueChanged((DirectoryInfo?)e.OldValue, (DirectoryInfo?)e.NewValue);
    }

    /// <summary>Called when the selected directory changes; updates <see cref="DisplayValue"/> and raises the value changed event.</summary>
    protected virtual void OnValueChanged(
        DirectoryInfo? oldValue,
        DirectoryInfo? newValue)
    {
        if (Equals(oldValue, newValue))
        {
            return;
        }

        DisplayValue = newValue?.FullName;

        RaiseEvent(new RoutedPropertyChangedEventArgs<DirectoryInfo?>(oldValue, newValue, ValueChangedEvent));
    }

    private static Tuple<string?, bool> CoerceDisplayValue(
        DependencyObject d,
        object? baseValue)
    {
        var text = (string?)baseValue;

        return new Tuple<string?, bool>(text, item2: false);
    }

    private static void OnDisplayValuePropertyChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (e.OldValue == e.NewValue)
        {
            return;
        }

        if (d is not DirectoryPicker directoryPicker)
        {
            return;
        }

        var text = e.NewValue?.ToString();
        if (directoryPicker.Value?.ToString() != text)
        {
            directoryPicker.Value = string.IsNullOrEmpty(text)
                ? null
                : new DirectoryInfo(text);
        }
    }

    private void OnClick(
        object sender,
        RoutedEventArgs e)
    {
        var resolvedInitialDirectory = InitialDirectory;
        if (string.IsNullOrEmpty(resolvedInitialDirectory) &&
            Value is { Exists: true })
        {
            resolvedInitialDirectory = Value.FullName;
        }

        var folderDialog = new OpenFolderDialog
        {
            Multiselect = false,
            Title = string.IsNullOrEmpty(Title)
                ? SharedMisc.SelectDirectory
                : Title,
            DefaultDirectory = DefaultDirectory,
            InitialDirectory = resolvedInitialDirectory,
            RootDirectory = RootDirectory,
        };

        var dialogResult = folderDialog.ShowDialog();
        if (dialogResult.HasValue && dialogResult.Value)
        {
            OnDirectoryChosen(folderDialog.FolderName);
        }
    }
}