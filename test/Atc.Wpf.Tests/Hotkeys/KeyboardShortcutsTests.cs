namespace Atc.Wpf.Tests.Hotkeys;

public sealed class KeyboardShortcutsTests
{
    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en-US");
    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");
    private static readonly CultureInfo Danish = CultureInfo.GetCultureInfo("da-DK");

    [Theory]
    [InlineData("en-US", "Ctrl+1")]
    [InlineData("da-DK", "Ctrl+1")]
    [InlineData("de-DE", "Strg+1")]
    public void The_keys_are_named_in_the_language_asked_for(
        string cultureName,
        string expected)
        => Assert.Equal(expected, KeyboardShortcuts.FormatKeys(ModifierKeys.Control, Key.D1, CultureInfo.GetCultureInfo(cultureName)));

    [Fact]
    public void Modifiers_come_in_a_fixed_order_and_keys_are_named_plainly()
    {
        Assert.Equal(
            "Strg+Alt+Umschalt+Win+S",
            KeyboardShortcuts.FormatKeys(ModifierKeys.Windows | ModifierKeys.Shift | ModifierKeys.Alt | ModifierKeys.Control, Key.S, German));
        Assert.Equal("Ctrl+Skift+Mellemrum", KeyboardShortcuts.FormatKeys(ModifierKeys.Control | ModifierKeys.Shift, Key.Space, Danish));

        string[] english =
        [
            KeyboardShortcuts.FormatKeys(ModifierKeys.None, Key.F5, English),
            KeyboardShortcuts.FormatKeys(ModifierKeys.None, Key.Enter, English),
            KeyboardShortcuts.FormatKeys(ModifierKeys.None, Key.Escape, English),
            KeyboardShortcuts.FormatKeys(ModifierKeys.None, Key.PageDown, English),
            KeyboardShortcuts.FormatKeys(ModifierKeys.Alt, Key.Left, English),
            KeyboardShortcuts.FormatKeys(ModifierKeys.None, Key.NumPad3, English),
            KeyboardShortcuts.FormatKeys(ModifierKeys.Control, Key.Add, English),
            KeyboardShortcuts.FormatKeys(ModifierKeys.Control, Key.OemComma, English),
            KeyboardShortcuts.FormatKeys(ModifierKeys.Control, Key.OemPeriod, English),
            KeyboardShortcuts.FormatKeys(ModifierKeys.Control, Key.None, English),
        ];
        Assert.Equal("F5|Enter|Esc|Page Down|Alt+\u2190|Num 3|Ctrl+Num +|Ctrl+,|Ctrl+.|Ctrl", string.Join("|", english));

        string[] german =
        [
            KeyboardShortcuts.FormatKeys(ModifierKeys.None, Key.Enter, German),
            KeyboardShortcuts.FormatKeys(ModifierKeys.None, Key.Delete, German),
            KeyboardShortcuts.FormatKeys(ModifierKeys.None, Key.Home, German),
            KeyboardShortcuts.FormatKeys(ModifierKeys.None, Key.PageUp, German),
            KeyboardShortcuts.FormatKeys(ModifierKeys.None, Key.Back, German),
            KeyboardShortcuts.FormatKeys(ModifierKeys.None, Key.LeftCtrl, German),
        ];
        Assert.Equal("Eingabe|Entf|Pos1|Bild auf|R\u00fccktaste|Strg", string.Join("|", german));
    }

    [Fact]
    public void A_chord_is_two_strokes_separated_by_a_comma()
        => Assert.Equal(
            "Strg+K, Strg+C",
            KeyboardShortcuts.FormatChord(new HotkeyChord(ModifierKeys.Control, Key.K, ModifierKeys.Control, Key.C), German));

    [StaFact]
    public void Collect_lists_the_described_bindings_of_the_window_and_its_content_in_order_then_the_hotkeys()
    {
        var command = ApplicationCommands.NotACommand;
        var content = new Grid();
        content.InputBindings.Add(Described(new KeyBinding(command, Key.D2, ModifierKeys.Control), "Dashboard", "Views"));
        content.InputBindings.Add(Described(new KeyBinding(command, Key.D1, ModifierKeys.Control), "Live view", "Views"));

        var window = new Window
        {
            Content = content,
            Left = -10000,
            Top = -10000,
            Width = 200,
            Height = 100,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };
        window.InputBindings.Add(Described(new KeyBinding(command, Key.D1, ModifierKeys.Control), "Live view", "Views"));
        window.InputBindings.Add(Described(new KeyBinding(command, Key.F5, ModifierKeys.None), "Reload", group: ""));
        window.InputBindings.Add(new KeyBinding(command, Key.F6, ModifierKeys.None));
        window.InputBindings.Add(Described(new KeyBinding(command, Key.F7, ModifierKeys.None), "  ", group: null));
        var hidden = Described(new KeyBinding(command, Key.F8, ModifierKeys.None), "Secret", group: null);
        KeyboardShortcuts.SetIsHidden(hidden, value: true);
        window.InputBindings.Add(hidden);
        window.InputBindings.Add(Described(new KeyBinding(command, new KeyGesture(Key.OemPlus, ModifierKeys.Control, "Ctrl+Plus")), "Zoom in", group: null));
        window.InputBindings.Add(Described(new MouseBinding(command, new MouseGesture(MouseAction.LeftDoubleClick)), "Open", group: null));

        IHotkeyRegistration[] registrations =
        [
            Registration(ModifierKeys.Control | ModifierKeys.Alt, Key.S, "Show the app", chord: null),
            Registration(ModifierKeys.Control, Key.K, "Comment", new HotkeyChord(ModifierKeys.Control, Key.K, ModifierKeys.Control, Key.C)),
            Registration(ModifierKeys.Control, Key.Q, description: null, chord: null),
        ];
        var hotkeys = Substitute.For<IHotkeyService>();
        hotkeys.Registrations.Returns(registrations);

        window.Show();

        try
        {
            var shortcuts = KeyboardShortcuts.Collect(window, hotkeys, English);

            Assert.Equal(
                "Ctrl+1|Live view|Views, F5|Reload|, Ctrl+Plus|Zoom in|, Ctrl+2|Dashboard|Views, Ctrl+Alt+S|Show the app|, Ctrl+K, Ctrl+C|Comment|",
                string.Join(", ", shortcuts.Select(x => $"{x.Keys}|{x.Description}|{x.Group}")));
            Assert.Equal("Strg+1", KeyboardShortcuts.Collect(window, culture: German)[0].Keys);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_command_that_describes_itself_is_listed_without_a_description_of_its_own()
    {
        var command = new RoutedCommand("Help", typeof(KeyboardShortcutsTests));
        KeyboardShortcuts.DescribeCommand(command, () => "Help", () => "General");
        var window = NewWindow(new Grid());
        window.InputBindings.Add(new KeyBinding(command, Key.F1, ModifierKeys.None));
        window.InputBindings.Add(Described(new KeyBinding(command, Key.F1, ModifierKeys.Shift), "Help for the field", group: null));
        var hidden = new KeyBinding(command, Key.F2, ModifierKeys.None);
        KeyboardShortcuts.SetIsHidden(hidden, value: true);
        window.InputBindings.Add(hidden);
        window.InputBindings.Add(new KeyBinding(ApplicationCommands.NotACommand, Key.F3, ModifierKeys.None));

        ShowAndCollect(window, shortcuts => Assert.Equal(
            "F1|Help|General, Shift+F1|Help for the field|General",
            Format(shortcuts)));
    }

    [StaFact]
    public void A_range_of_keys_is_one_row_with_its_first_and_last_keys()
    {
        var window = NewWindow(new Grid());
        var first = Described(new KeyBinding(ApplicationCommands.NotACommand, Key.D1, ModifierKeys.Control), "Switch layout", "Layouts");
        KeyboardShortcuts.SetRangeEndKey(first, Key.D9);
        window.InputBindings.Add(first);

        for (var key = Key.D2; key <= Key.D9; key++)
        {
            window.InputBindings.Add(new KeyBinding(ApplicationCommands.NotACommand, key, ModifierKeys.Control));
        }

        ShowAndCollect(window, shortcuts =>
        {
            Assert.Equal("Ctrl+1 – Ctrl+9|Switch layout|Layouts", Format(shortcuts));
            Assert.Equal("Strg+1 – Strg+9", KeyboardShortcuts.Collect(window, culture: German)[0].Keys);
        });
    }

    [StaFact]
    public void Entries_list_keys_that_are_not_bindings_after_the_bindings_of_their_element()
    {
        var content = (Grid)XamlReader.Parse("""
            <Grid xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                  xmlns:atc="https://github.com/atc-net/atc-wpf/tree/main/schemas">
                <atc:KeyboardShortcuts.Entries>
                    <atc:KeyboardShortcutEntry Key="Enter" Description="Open the recording" Group="Recordings" />
                    <atc:KeyboardShortcutEntry Key="D1" Modifiers="Control+Alt" RangeEndKey="D4" Description="Grid size" />
                    <atc:KeyboardShortcutEntry KeysText="Ctrl+Wheel" Description="Zoom the timeline" />
                    <atc:KeyboardShortcutEntry Key="Escape" />
                    <atc:KeyboardShortcutEntry Description="No keys" />
                </atc:KeyboardShortcuts.Entries>
            </Grid>
            """);
        content.InputBindings.Add(Described(new KeyBinding(ApplicationCommands.NotACommand, Key.F5, ModifierKeys.None), "Reload", group: null));
        var window = NewWindow(content);

        ShowAndCollect(window, shortcuts => Assert.Equal(
            "F5|Reload|, Enter|Open the recording|Recordings, Ctrl+Alt+1 – Ctrl+Alt+4|Grid size|, Ctrl+Wheel|Zoom the timeline|",
            Format(shortcuts)));
        Assert.Same(KeyboardShortcuts.GetEntries(content), KeyboardShortcuts.GetEntries(content));
    }

    [StaFact]
    public void A_fallback_entry_gives_way_to_any_other_shortcut_with_its_keys()
    {
        var command = ApplicationCommands.NotACommand;
        var content = new Grid();
        content.InputBindings.Add(Described(new KeyBinding(command, Key.Z, ModifierKeys.Control), "Undo the edit", "Edit"));
        content.InputBindings.Add(Described(new KeyBinding(command, new KeyGesture(Key.OemPlus, ModifierKeys.Control, "Ctrl+Plus")), "Zoom in", group: null));
        KeyboardShortcuts.GetEntries(content).Add(new KeyboardShortcutEntry { Key = Key.Y, Modifiers = ModifierKeys.Control, Description = "Redo the edit", Group = "Edit" });

        var window = NewWindow(content);
        var entries = KeyboardShortcuts.GetEntries(window);
        entries.Add(Fallback(Key.Z, ModifierKeys.Control, "Undo"));
        entries.Add(Fallback(Key.Y, ModifierKeys.Control, "Redo"));
        entries.Add(Fallback(Key.OemPlus, ModifierKeys.Control, "Zoom"));
        entries.Add(Fallback(Key.H, ModifierKeys.Control | ModifierKeys.Shift, "Find"));
        entries.Add(Fallback(Key.Y, ModifierKeys.Control | ModifierKeys.Shift, "Redo all"));
        entries.Add(Fallback(Key.Y, ModifierKeys.Control | ModifierKeys.Shift, "Redo all"));

        IHotkeyRegistration[] registrations = [Registration(ModifierKeys.Control | ModifierKeys.Shift, Key.H, "Find everywhere", chord: null)];
        var hotkeys = Substitute.For<IHotkeyService>();
        hotkeys.Registrations.Returns(registrations);

        window.Show();

        try
        {
            Assert.Equal(
                "Ctrl+Shift+Y|Redo all|, Ctrl+Z|Undo the edit|Edit, Ctrl+Plus|Zoom in|, Ctrl+Y|Redo the edit|Edit, Ctrl+Shift+H|Find everywhere|",
                Format(KeyboardShortcuts.Collect(window, hotkeys, English)));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_fallback_entry_is_listed_when_no_other_shortcut_has_its_keys()
    {
        var content = new Grid();
        content.InputBindings.Add(Described(new KeyBinding(ApplicationCommands.NotACommand, Key.F5, ModifierKeys.None), "Reload", group: null));
        KeyboardShortcuts.GetEntries(content).Add(Fallback(Key.Z, ModifierKeys.Control, "Undo"));
        var window = NewWindow(content);

        Assert.False(new KeyboardShortcutEntry().IsFallback);
        ShowAndCollect(window, shortcuts => Assert.Equal("F5|Reload|, Ctrl+Z|Undo|", Format(shortcuts)));
    }

    [StaFact]
    public void The_attached_properties_are_read_back_and_refuse_no_binding()
    {
        var binding = new KeyBinding(ApplicationCommands.NotACommand, Key.F1, ModifierKeys.None);

        Assert.Null(KeyboardShortcuts.GetDescription(binding));
        Assert.Null(KeyboardShortcuts.GetGroup(binding));
        Assert.False(KeyboardShortcuts.GetIsHidden(binding));

        KeyboardShortcuts.SetDescription(binding, "Help");
        KeyboardShortcuts.SetGroup(binding, "General");
        KeyboardShortcuts.SetIsHidden(binding, value: true);

        Assert.Equal("Help", KeyboardShortcuts.GetDescription(binding));
        Assert.Equal("General", KeyboardShortcuts.GetGroup(binding));
        Assert.True(KeyboardShortcuts.GetIsHidden(binding));
        Assert.Throws<ArgumentNullException>(() => KeyboardShortcuts.GetDescription(null!));
        Assert.Throws<ArgumentNullException>(() => KeyboardShortcuts.Collect(null!));
    }

    private static Window NewWindow(UIElement content)
        => new()
        {
            Content = content,
            Left = -10000,
            Top = -10000,
            Width = 200,
            Height = 100,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };

    private static void ShowAndCollect(
        Window window,
        Action<IReadOnlyList<KeyboardShortcut>> assert)
    {
        window.Show();

        try
        {
            assert(KeyboardShortcuts.Collect(window, culture: English));
        }
        finally
        {
            window.Close();
        }
    }

    private static string Format(IEnumerable<KeyboardShortcut> shortcuts)
        => string.Join(", ", shortcuts.Select(x => $"{x.Keys}|{x.Description}|{x.Group}"));

    private static T Described<T>(
        T binding,
        string description,
        string? group)
        where T : InputBinding
    {
        KeyboardShortcuts.SetDescription(binding, description);
        KeyboardShortcuts.SetGroup(binding, group);
        return binding;
    }

    private static KeyboardShortcutEntry Fallback(
        Key key,
        ModifierKeys modifiers,
        string description)
        => new()
        {
            Key = key,
            Modifiers = modifiers,
            Description = description,
            IsFallback = true,
        };

    private static IHotkeyRegistration Registration(
        ModifierKeys modifiers,
        Key key,
        string? description,
        HotkeyChord? chord)
    {
        var registration = Substitute.For<IHotkeyRegistration>();
        registration.Modifiers.Returns(modifiers);
        registration.Key.Returns(key);
        registration.Description.Returns(description);
        registration.Chord.Returns(chord);
        return registration;
    }
}