namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// Items from an enum binding source get their texts again in the new language; the chosen key stays.
/// </summary>
[Collection(nameof(FormatCultureTestGroup))]
public sealed class LabelComboBoxLanguageTests : IDisposable
{
    private readonly CultureInfo originalUiCulture = CultureManager.UiCulture;

    public void Dispose()
    {
        CultureManager.UiCulture = originalUiCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void Items_FromAnEnumBindingSource_FollowALanguageSwitch_AndKeepTheBoundKey()
    {
        CultureManager.UiCulture = CultureInfo.GetCultureInfo("en-US");
        var source = new KeySource { Key = "Left" };
        var sut = (LabelComboBox)System.Windows.Markup.XamlReader.Parse(
            """
            <atc:LabelComboBox
                xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
                xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
                xmlns:atcClr="clr-namespace:Atc;assembly=Atc"
                Items="{Binding Source={atc:EnumToKeyValueBindingSource {x:Type atcClr:LeftRightType}, KeyAsString=True}}" />
            """);
        BindingOperations.SetBinding(
            sut,
            LabelComboBox.SelectedKeyProperty,
            new Binding(nameof(KeySource.Key)) { Source = source, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });
        var window = CreateWindow(sut);

        try
        {
            window.Show();
            window.UpdateLayout();
            var comboBox = sut.FindChildren<ComboBox>().Single();
            var englishText = sut.Items["Left"];

            CultureManager.UiCulture = CultureInfo.GetCultureInfo("da-DK");
            Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);
            window.UpdateLayout();

            var danishText = sut.Items["Left"];
            Assert.NotEqual(englishText, danishText, StringComparer.Ordinal);
            Assert.Equal("Left", source.Key);
            Assert.Equal("Left", sut.SelectedKey);
            Assert.Equal(new KeyValuePair<string, string>("Left", danishText), comboBox.SelectedItem);
        }
        finally
        {
            window.Close();
        }
    }

    private static Window CreateWindow(UIElement content)
        => new()
        {
            Width = 600,
            Height = 600,
            Left = -10000,
            Top = -10000,
            WindowStartupLocation = WindowStartupLocation.Manual,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
            Content = content,
        };

    private sealed class KeySource : INotifyPropertyChanged
    {
        private string? key;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string? Key
        {
            get => key;
            set
            {
                key = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Key)));
            }
        }
    }
}