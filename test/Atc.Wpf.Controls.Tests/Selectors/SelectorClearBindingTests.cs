namespace Atc.Wpf.Controls.Tests.Selectors;

/// <summary>
/// Clearing a selector (its clear button sets no selection) shows an empty box without binding errors: the item
/// template is typed, so it isn't applied to the empty selection.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class SelectorClearBindingTests : WpfTestBase
{
    public static TheoryData<string> Selectors()
        => [nameof(CountrySelector), nameof(LanguageSelector), nameof(FontFamilySelector), nameof(Atc.Wpf.Theming.Controls.Selectors.WellKnownColorSelector)];

    [StaTheory]
    [MemberData(nameof(Selectors))]
    public void ClearingASelector_GivesNoBindingErrors(string selector)
    {
        FrameworkElement sut = selector switch
        {
            nameof(CountrySelector) => new CountrySelector { Width = 250 },
            nameof(LanguageSelector) => new LanguageSelector { Width = 250 },
            nameof(FontFamilySelector) => new FontFamilySelector { Width = 250 },
            _ => new Atc.Wpf.Theming.Controls.Selectors.WellKnownColorSelector { Width = 250 },
        };
        TextBoxHelper.SetClearTextButton(sut, true);
        var window = ThemedHost.Show(sut, "Styles/Controls.xaml");

        try
        {
            var comboBox = sut.FindChildren<ComboBox>().Single();
            comboBox.SelectedIndex = 1;
            ThemedHost.Pump();

            using var trace = BindingTraceCapture.Start();
            comboBox.SetCurrentValue(Selector.SelectedItemProperty, value: null);
            ThemedHost.Pump();

            var where = sut.FindChildren<TextBlock>(forceUsingTheVisualTreeHelper: true)
                .Where(x => x.DataContext is string)
                .Select(Describe)
                .ToList();

            Assert.True(trace.Events.Count == 0, string.Join(Environment.NewLine, trace.Events.Select(x => x.Message).Concat(where)));
        }
        finally
        {
            window.Close();
        }
    }

    private static string Describe(DependencyObject element)
    {
        var chain = new List<string>();

        for (var current = element; current is not null; current = VisualTreeHelper.GetParent(current))
        {
            chain.Add(current.GetType().Name + (current is FrameworkElement { Name.Length: > 0 } fe ? "#" + fe.Name : string.Empty));
        }

        return string.Join(" < ", chain);
    }
}