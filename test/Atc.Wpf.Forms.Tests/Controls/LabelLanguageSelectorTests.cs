namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// LabelLanguageSelector forwards the app's languages, the name style and the culture name to its selector, and reads the
/// chosen language as a culture.
/// </summary>
public sealed class LabelLanguageSelectorTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void Cultures_NameStyle_and_SelectedCultureName_are_bound_to_the_inner_selector()
    {
        var sut = new LabelLanguageSelector();
        var inner = FindLogicalChild<LanguageSelector>(sut);

        Assert.Equal(nameof(LabelLanguageSelector.Cultures), BindingOperations.GetBinding(inner, LanguageSelector.CulturesProperty)?.Path.Path);
        Assert.Equal(nameof(LabelLanguageSelector.NameStyle), BindingOperations.GetBinding(inner, LanguageSelector.NameStyleProperty)?.Path.Path);

        var name = BindingOperations.GetBinding(inner, LanguageSelector.SelectedCultureNameProperty);
        Assert.Equal(nameof(LabelLanguageSelector.SelectedCultureName), name?.Path.Path);
        Assert.Equal(BindingMode.TwoWay, name?.Mode);
    }

    [StaFact]
    public void A_picked_language_reaches_the_label_by_its_culture_name()
    {
        var sut = (LabelLanguageSelector)System.Windows.Markup.XamlReader.Parse(
            """
            <atc:LabelLanguageSelector
                xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
                Cultures="en-US;da-DK"
                NameStyle="Native"
                SelectedCultureName="en-US"
                UpdateUiCultureOnChangeEvent="False" />
            """);

        RunInWindow(sut, () =>
        {
            var inner = FindLogicalChild<LanguageSelector>(sut);
            Assert.Equal("English | Dansk", string.Join(" | ", inner.Items.Select(x => x.Culture.LanguageDisplayName)));

            // As a click in the drop-down.
            FindLogicalChild<ComboBox>(inner).SelectedIndex = 1;

            Assert.Equal("da-DK", sut.SelectedCultureName);
            Assert.Equal("da-DK", sut.GetCulture()?.Name);
        });
    }

    [StaFact]
    public void GetCulture_is_null_while_the_first_item_is_selected()
    {
        var sut = new LabelLanguageSelector
        {
            DropDownFirstItemType = DropDownFirstItemType.PleaseSelect,
            UpdateUiCultureOnChangeEvent = false,
        };

        RunInWindow(sut, () =>
        {
            Assert.StartsWith("-", sut.GetKey(), StringComparison.Ordinal);
            Assert.Null(sut.GetCulture());
        });
    }

    private static void RunInWindow(
        FrameworkElement content,
        Action action)
    {
        var window = new Window
        {
            Content = content,
            Width = 400,
            Height = 200,
            Left = -10000,
            Top = -10000,
            ShowActivated = false,
            ShowInTaskbar = false,
            WindowStyle = WindowStyle.None,
        };
        window.Show();

        try
        {
            window.UpdateLayout();
            action();
        }
        finally
        {
            window.Close();
        }
    }

    private static T FindLogicalChild<T>(DependencyObject parent)
        where T : DependencyObject
        => TryFindLogicalChild<T>(parent)
           ?? throw new InvalidOperationException($"No {typeof(T).Name} found.");

    private static T? TryFindLogicalChild<T>(DependencyObject parent)
        where T : DependencyObject
    {
        foreach (var child in LogicalTreeHelper.GetChildren(parent).OfType<DependencyObject>())
        {
            if (child is T match)
            {
                return match;
            }

            var found = TryFindLogicalChild<T>(child);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }
}