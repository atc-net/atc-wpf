namespace Atc.Wpf.Controls.Tests.Selectors;

/// <summary>
/// The LanguageSelector lists the app's own languages (Cultures, or Atc.Wpf.Translation.CultureManager.SupportedCultures), names
/// each in itself when asked, and selects and reports by culture name.
/// </summary>
[Collection(nameof(UiCultureTestGroup))]
public sealed class LanguageSelectorCulturesTests : IDisposable
{
    private readonly CultureInfo originalUiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;
    private readonly IReadOnlyList<CultureInfo>? originalSupportedCultures = Atc.Wpf.Translation.CultureManager.SupportedCultures;
    private readonly CultureInfo threadCulture = CultureInfo.CurrentCulture;
    private readonly CultureInfo threadUiCulture = CultureInfo.CurrentUICulture;
    private readonly CultureInfo? defaultCulture = CultureInfo.DefaultThreadCurrentCulture;
    private readonly CultureInfo? defaultUiCulture = CultureInfo.DefaultThreadCurrentUICulture;

    public LanguageSelectorCulturesTests()
        => Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("en-US");

    public void Dispose()
    {
        Atc.Wpf.Translation.CultureManager.SupportedCultures = originalSupportedCultures;
        Atc.Wpf.Translation.CultureManager.UiCulture = originalUiCulture;
        CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
        CultureInfo.DefaultThreadCurrentUICulture = defaultUiCulture;
        CultureInfo.CurrentCulture = threadCulture;
        CultureInfo.CurrentUICulture = threadUiCulture;
        Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();
    }

    [StaFact]
    public void Cultures_written_in_XAML_lists_exactly_those_languages_in_that_order()
    {
        var sut = (LanguageSelector)XamlReader.Parse(
            """
            <atc:LanguageSelector
                xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas"
                Cultures="en-US; da-DK"
                UpdateUiCultureOnChangeEvent="False" />
            """);

        Assert.Equal(Join(["en-US", "da-DK"]), Join(sut.Cultures!.Select(x => x.Name)));

        RunInWindow(sut, () =>
        {
            Assert.Equal(Join(["en-US", "da-DK"]), Join(Names(sut)));
            Assert.Equal(Join(["English", "Danish"]), Join(Texts(sut)));
            Assert.All(sut.Items, x => Assert.False(x.ShowsCountry));
        });
    }

    [StaFact]
    public void Native_names_are_the_same_whatever_the_UI_language()
    {
        var sut = new LanguageSelector
        {
            Cultures = Parse("en-US;da-DK;de-DE;nb-NO"),
            NameStyle = LanguageNameStyle.Native,
            UpdateUiCultureOnChangeEvent = false,
        };

        RunInWindow(sut, () =>
        {
            Assert.Equal(Join(["English", "Dansk", "Deutsch", "Norsk bokmål"]), Join(Texts(sut)));

            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");

            Assert.Equal(Join(["English", "Dansk", "Deutsch", "Norsk bokmål"]), Join(Texts(sut)));
        });
    }

    [StaFact]
    public void Native_and_UI_language_names_add_the_UI_name_when_it_differs()
    {
        var sut = new LanguageSelector
        {
            Cultures = Parse("en-US;da-DK;de-DE"),
            NameStyle = LanguageNameStyle.NativeAndUiLanguage,
            UpdateUiCultureOnChangeEvent = false,
        };

        RunInWindow(sut, () =>
        {
            Assert.Equal(Join(["English", "Dansk (Danish)", "Deutsch (German)"]), Join(Texts(sut)));

            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");

            Assert.Equal(Join(["English (Engelsk)", "Dansk", "Deutsch (Tysk)"]), Join(Texts(sut)));
            Assert.Equal(Join(["en-US", "da-DK", "de-DE"]), Join(Names(sut)));
        });
    }

    [StaFact]
    public void A_language_listed_twice_is_named_with_its_country()
    {
        var sut = new LanguageSelector
        {
            Cultures = Parse("en-US;en-GB;da-DK"),
            NameStyle = LanguageNameStyle.Native,
            UpdateUiCultureOnChangeEvent = false,
        };

        RunInWindow(sut, () =>
        {
            Assert.Equal([true, true, false], sut.Items.Select(x => x.ShowsCountry));
            Assert.Equal(Join(["United States", "United Kingdom", "Danmark"]), Join(sut.Items.Select(x => x.Culture.CountryDisplayName)));
        });
    }

    [StaFact]
    public void Without_Cultures_or_NameStyle_the_supported_languages_look_as_before()
    {
        var sut = new LanguageSelector { UpdateUiCultureOnChangeEvent = false };

        RunInWindow(sut, () =>
        {
            Assert.Equal(Join(["Danish", "English", "English", "German"]), Join(Texts(sut)));
            Assert.Equal(Join(["da-DK", "de-DE", "en-GB", "en-US"]), Join(Names(sut).Order(StringComparer.Ordinal)));
            Assert.All(sut.Items, x => Assert.False(x.ShowsCountry));
            Assert.All(sut.Items, x => Assert.NotNull(x.Image));
        });
    }

    [StaFact]
    public void All_languages_are_still_named_with_their_country()
    {
        var sut = new LanguageSelector { UseOnlySupportedLanguages = false, UpdateUiCultureOnChangeEvent = false };

        RunInWindow(sut, () =>
        {
            Assert.True(sut.Items.Count > 50);
            Assert.All(sut.Items, x => Assert.True(x.ShowsCountry));
            Assert.Equal(Join(Texts(sut).Order(StringComparer.Create(new CultureInfo("en-US"), ignoreCase: true))), Join(Texts(sut)));
        });
    }

    [StaFact]
    public void The_app_wide_supported_languages_are_listed_when_the_selector_has_none_of_its_own()
    {
        Atc.Wpf.Translation.CultureManager.SupportedCultures = [new CultureInfo("en-US"), new CultureInfo("da-DK")];
        var appWide = new LanguageSelector { UpdateUiCultureOnChangeEvent = false };
        var own = new LanguageSelector { Cultures = Parse("de-DE"), UpdateUiCultureOnChangeEvent = false };
        var all = new LanguageSelector { UseOnlySupportedLanguages = false, UpdateUiCultureOnChangeEvent = false };
        var panel = new StackPanel();
        panel.Children.Add(appWide);
        panel.Children.Add(own);
        panel.Children.Add(all);

        RunInWindow(panel, () =>
        {
            Assert.Equal(Join(["en-US", "da-DK"]), Join(Names(appWide)));
            Assert.Equal(Join(["de-DE"]), Join(Names(own)));
            Assert.True(all.Items.Count > 50);
        });
    }

    [StaFact]
    public void SelectedCultureName_selects_the_language_and_switches_the_app_language()
    {
        var sut = new LanguageSelector
        {
            Cultures = Parse("en-US;da-DK"),
            SelectedCultureName = "da-DK",
        };

        RunInWindow(sut, () =>
        {
            Assert.Equal("1030", sut.SelectedKey);
            Assert.Equal("da-DK", ((LanguageItem)sut.CbLanguages.SelectedItem!).Culture.Name);
            Assert.Equal("da-DK", Atc.Wpf.Translation.CultureManager.UiCulture.Name);
        });
    }

    [StaFact]
    public void Picking_a_language_writes_its_name_to_a_bound_SelectedCultureName()
    {
        var model = new LanguageModel();
        var sut = new LanguageSelector
        {
            Cultures = Parse("en-US;da-DK"),
            UpdateUiCultureOnChangeEvent = false,
        };
        sut.SetBinding(LanguageSelector.SelectedCultureNameProperty, new Binding(nameof(LanguageModel.Language)) { Source = model });

        RunInWindow(sut, () =>
        {
            // The shown default (the app's language) is reported as well.
            Assert.Equal("en-US", model.Language);

            sut.CbLanguages.SelectedIndex = 1;

            Assert.Equal("da-DK", model.Language);
            Assert.Equal("1030", sut.SelectedKey);
            Assert.Equal("en-US", Atc.Wpf.Translation.CultureManager.UiCulture.Name);

            model.Language = "en-US";

            Assert.Equal("1033", sut.SelectedKey);
            Assert.Equal("en-US", ((LanguageItem)sut.CbLanguages.SelectedItem!).Culture.Name);
        });
    }

    [StaFact]
    public void Making_the_list_again_never_writes_an_empty_name_to_the_bound_SelectedCultureName()
    {
        var model = new LanguageModel();
        var sut = new LanguageSelector
        {
            Cultures = Parse("en-US;da-DK"),
            UpdateUiCultureOnChangeEvent = false,
        };
        sut.SetBinding(LanguageSelector.SelectedCultureNameProperty, new Binding(nameof(LanguageModel.Language)) { Source = model });

        RunInWindow(sut, () =>
        {
            sut.CbLanguages.SelectedIndex = 1;
            model.Writes.Clear();

            // The names in another language: the list is sorted again.
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");

            // Another name style: the list is made again.
            sut.NameStyle = LanguageNameStyle.Native;

            Assert.Empty(model.Writes);
            Assert.Equal("da-DK", model.Language);
            Assert.Equal("1030", sut.SelectedKey);
        });
    }

    [StaFact]
    public void A_picked_name_is_written_once_the_app_language_has_switched()
    {
        var model = new LanguageModel();
        var sut = new LanguageSelector
        {
            Cultures = Parse("en-US;da-DK"),
        };
        sut.SetBinding(LanguageSelector.SelectedCultureNameProperty, new Binding(nameof(LanguageModel.Language)) { Source = model });
        var seenBySelectorChanged = new List<string>();
        sut.SelectorChanged += (_, _) => seenBySelectorChanged.Add($"{sut.SelectedCultureName} {Atc.Wpf.Translation.CultureManager.UiCulture.Name}");

        RunInWindow(sut, () =>
        {
            model.Writes.Clear();
            seenBySelectorChanged.Clear();

            sut.CbLanguages.SelectedIndex = 1;

            Assert.Equal([("da-DK", "da-DK")], model.Writes);
            Assert.Equal(["da-DK da-DK"], seenBySelectorChanged);
        });
    }

    [StaFact]
    public void A_second_pick_right_after_the_first_switches_the_app_language_again()
    {
        var sut = new LanguageSelector
        {
            Cultures = Parse("en-US;da-DK;de-DE"),
        };

        RunInWindow(sut, () =>
        {
            sut.SelectedCultureName = "da-DK";
            Assert.Equal("da-DK", Atc.Wpf.Translation.CultureManager.UiCulture.Name);

            sut.SelectedCultureName = "de-DE";
            Assert.Equal("de-DE", Atc.Wpf.Translation.CultureManager.UiCulture.Name);
        });
    }

    [StaFact]
    public void SelectedKey_and_SelectedCultureName_stay_in_step()
    {
        var sut = new LanguageSelector
        {
            Cultures = Parse("en-US;da-DK;de-DE"),
            DropDownFirstItemType = DropDownFirstItemType.PleaseSelect,
            UpdateUiCultureOnChangeEvent = false,
        };

        RunInWindow(sut, () =>
        {
            Assert.Equal(string.Empty, sut.SelectedCultureName);

            sut.SelectedKey = "1031";
            Assert.Equal("de-DE", sut.SelectedCultureName);

            sut.SelectedCultureName = "da-dk";
            Assert.Equal("1030", sut.SelectedKey);
            Assert.Equal("da-DK", sut.SelectedCultureName);

            // A language the list doesn't hold: nothing is shown, and the given name is kept.
            sut.SelectedCultureName = "fr-FR";
            Assert.Equal("1036", sut.SelectedKey);
            Assert.Null(sut.CbLanguages.SelectedItem);
            Assert.Equal("fr-FR", sut.SelectedCultureName);

            // Cleared from outside: no language, and no key the drop-down has to read as an LCID.
            sut.SelectedCultureName = string.Empty;
            Assert.Equal(string.Empty, sut.SelectedKey);
            Assert.Null(sut.CbLanguages.SelectedItem);

            sut.SelectedKey = "1033";
            sut.SelectedKey = string.Empty;
            Assert.Null(sut.CbLanguages.SelectedItem);
            Assert.Equal(string.Empty, sut.SelectedCultureName);
        });
    }

    [StaFact]
    public void A_language_Atc_does_not_list_is_kept_through_a_language_change()
    {
        var sut = new LanguageSelector
        {
            Cultures = Parse("fr-FR;da"),
            UpdateUiCultureOnChangeEvent = false,
        };

        RunInWindow(sut, () =>
        {
            Assert.Equal(Join(["French", "Danish"]), Join(Texts(sut)));

            // A neutral culture has no country and no flag.
            var neutral = sut.Items[1];
            Assert.Null(neutral.Image);
            Assert.False(neutral.ShowsCountry);
            Assert.Equal(string.Empty, neutral.Culture.CountryCodeA2);

            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");

            Assert.Equal(Join(["fr-FR", "da"]), Join(Names(sut)));
            Assert.Equal("Fransk", sut.Items[0].Culture.LanguageDisplayName);
        });
    }

    [StaFact]
    public void Changing_the_list_settings_after_it_is_shown_makes_the_list_again()
    {
        var sut = new LanguageSelector
        {
            Cultures = Parse("en-US;da-DK"),
            UpdateUiCultureOnChangeEvent = false,
        };

        RunInWindow(sut, () =>
        {
            Assert.Equal("1033", sut.SelectedKey);

            sut.Cultures = Parse("de-DE;da-DK");

            Assert.Equal(Join(["de-DE", "da-DK"]), Join(Names(sut)));

            // The shown default is chosen again: the app's language is not listed now, so the first language is shown.
            Assert.Equal("1031", sut.SelectedKey);
            Assert.Equal("de-DE", sut.SelectedCultureName);
            Assert.Equal("en-US", Atc.Wpf.Translation.CultureManager.UiCulture.Name);

            sut.NameStyle = LanguageNameStyle.Native;

            Assert.Equal(Join(["Deutsch", "Dansk"]), Join(Texts(sut)));
            Assert.Equal("1031", sut.SelectedKey);
        });
    }

    [StaFact]
    public void A_second_culture_with_the_same_LCID_is_left_out_and_a_custom_culture_is_chosen_by_name()
    {
        var custom = CultureInfo
            .GetCultures(CultureTypes.SpecificCultures)
            .Where(x => x.LCID == 4096)
            .Take(2)
            .ToList();
        if (custom.Count < 2)
        {
            Assert.Skip("This machine has fewer than two custom cultures.");
        }

        var sut = new LanguageSelector
        {
            Cultures = [custom[0], custom[1], new CultureInfo("da-DK")],
            SelectedCultureName = custom[0].Name,
        };

        RunInWindow(sut, () =>
        {
            Assert.Equal(Join([custom[0].Name, "da-DK"]), Join(Names(sut)));
            Assert.Equal("4096", sut.SelectedKey);
            Assert.Equal(custom[0].Name, Atc.Wpf.Translation.CultureManager.UiCulture.Name);
        });
    }

    private static List<CultureInfo> Parse(string names)
        => names
            .Split(';')
            .Select(x => new CultureInfo(x))
            .ToList();

    private static string Join(IEnumerable<string> values)
        => string.Join(" | ", values);

    private static IEnumerable<string> Names(LanguageSelector selector)
        => selector.Items
            .Where(x => x.Culture.Lcid > 0)
            .Select(x => x.Culture.Name)
            .ToList();

    private static IEnumerable<string> Texts(LanguageSelector selector)
        => selector.Items
            .Where(x => x.Culture.Lcid > 0)
            .Select(x => x.Culture.LanguageDisplayName)
            .ToList();

    private static void RunInWindow(
        FrameworkElement content,
        Action action)
    {
        var window = new Window
        {
            Content = content,
            Width = 300,
            Height = 400,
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

    private sealed class LanguageModel : INotifyPropertyChanged
    {
        private string? language;

        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Gets each name written, with the app's language at that moment.</summary>
        public List<(string? Name, string UiCulture)> Writes { get; } = [];

        public string? Language
        {
            get => language;
            set
            {
                Writes.Add((value, Atc.Wpf.Translation.CultureManager.UiCulture.Name));
                language = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Language)));
            }
        }
    }
}