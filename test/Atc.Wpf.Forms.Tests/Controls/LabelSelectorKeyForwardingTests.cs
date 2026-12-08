namespace Atc.Wpf.Forms.Tests.Controls;

/// <summary>
/// A Label* selector and its inner selector share SelectedKey both ways: a key given to the label is shown, a pick in the
/// drop-down reaches the label (and so a view model bound to it), and the link survives the pick.
/// </summary>
public sealed class LabelSelectorKeyForwardingTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void LabelLanguageSelector_shares_SelectedKey_both_ways()
        => AssertKeyGoesBothWays<LanguageSelector>(
            new LabelLanguageSelector { UpdateUiCultureOnChangeEvent = false },
            LabelLanguageSelector.SelectedKeyProperty,
            LanguageSelector.SelectedKeyProperty,
            givenKey: "1031");

    [StaFact]
    public void LabelCountrySelector_shares_SelectedKey_both_ways()
        => AssertKeyGoesBothWays<CountrySelector>(
            new LabelCountrySelector { UpdateUiCultureOnChangeEvent = false },
            LabelCountrySelector.SelectedKeyProperty,
            CountrySelector.SelectedKeyProperty,
            givenKey: "1031");

    [StaFact]
    public void LabelFontFamilySelector_shares_SelectedKey_both_ways()
        => AssertKeyGoesBothWays<FontFamilySelector>(
            new LabelFontFamilySelector(),
            LabelFontFamilySelector.SelectedKeyProperty,
            FontFamilySelector.SelectedKeyProperty,
            givenKey: "Consolas");

    private static void AssertKeyGoesBothWays<TInner>(
        FrameworkElement label,
        DependencyProperty labelKeyProperty,
        DependencyProperty innerKeyProperty,
        string givenKey)
        where TInner : FrameworkElement
        => RunInWindow(label, () =>
        {
            var inner = FindLogicalChild<TInner>(label);

            label.SetValue(labelKeyProperty, givenKey);
            Assert.Equal(givenKey, (string)inner.GetValue(innerKeyProperty));

            // As a click in the drop-down.
            var comboBox = FindLogicalChild<ComboBox>(inner);
            comboBox.SelectedIndex = comboBox.SelectedIndex == 0 ? 1 : 0;
            var picked = (string)inner.GetValue(innerKeyProperty);
            Assert.False(string.Equals(givenKey, picked, StringComparison.Ordinal));
            Assert.Equal(picked, (string)label.GetValue(labelKeyProperty));

            label.SetValue(labelKeyProperty, givenKey);
            Assert.Equal(givenKey, (string)inner.GetValue(innerKeyProperty));
        });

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