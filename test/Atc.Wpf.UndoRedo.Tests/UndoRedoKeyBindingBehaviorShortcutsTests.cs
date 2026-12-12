namespace Atc.Wpf.UndoRedo.Tests;

/// <summary>
/// <see cref="UndoRedoKeyBindingBehavior"/> lists the keys it handles on the keyboard shortcuts sheet while it is
/// attached, in the app's language, and gives way to the app's own rows for the same keys.
/// </summary>
/// <remarks>
/// The behaviours are attached to the window itself, which the sheet reads first, so the window is never shown: another
/// test class of the project makes an <see cref="Application"/> on its own thread, beside which a window shown here
/// would not load its content.
/// </remarks>
[Collection(nameof(UiCultureTestGroup))]
public sealed class UndoRedoKeyBindingBehaviorShortcutsTests
{
    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en-US");
    private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

    [StaFact]
    public void An_attached_behaviour_lists_its_keys_on_the_sheet()
        => InLanguage(English, () =>
        {
            var window = new Window();
            Interaction.GetBehaviors(window).Add(new UndoRedoKeyBindingBehavior());

            Assert.Equal(
                "Ctrl+Z|Undo|, Ctrl+Y|Redo|, Ctrl+Shift+Z|Redo|, Ctrl+Shift+Y|Redo All|",
                Format(KeyboardShortcuts.Collect(window)));
        });

    [StaFact]
    public void The_descriptions_follow_a_language_switch()
        => InLanguage(English, () =>
        {
            var window = new Window();
            Interaction.GetBehaviors(window).Add(new UndoRedoKeyBindingBehavior());

            Assert.Equal("Ctrl+Z|Undo|", Format(KeyboardShortcuts.Collect(window).Take(1)));

            CultureManager.UiCulture = German;

            Assert.Equal(
                "Strg+Z|Rückgängig|, Strg+Y|Wiederherstellen|, Strg+Umschalt+Z|Wiederherstellen|, Strg+Umschalt+Y|Alles wiederherstellen|",
                Format(KeyboardShortcuts.Collect(window)));
        });

    [StaFact]
    public void The_apps_own_rows_for_the_same_keys_win_and_two_behaviours_list_them_once()
        => InLanguage(English, () =>
        {
            var window = new Window();
            var undo = new KeyBinding(ApplicationCommands.NotACommand, Key.Z, ModifierKeys.Control);
            KeyboardShortcuts.SetDescription(undo, "Undo the drawing");
            KeyboardShortcuts.SetGroup(undo, "Drawing");
            window.InputBindings.Add(undo);
            KeyboardShortcuts.GetEntries(window).Add(
                new KeyboardShortcutEntry { Key = Key.Y, Modifiers = ModifierKeys.Control, Description = "Redo the drawing", Group = "Drawing" });
            Interaction.GetBehaviors(window).Add(new UndoRedoKeyBindingBehavior());
            Interaction.GetBehaviors(window).Add(new UndoRedoKeyBindingBehavior());

            Assert.Equal(
                "Ctrl+Z|Undo the drawing|Drawing, Ctrl+Y|Redo the drawing|Drawing, Ctrl+Shift+Z|Redo|, Ctrl+Shift+Y|Redo All|",
                Format(KeyboardShortcuts.Collect(window)));
        });

    [StaFact]
    public void A_detached_behaviour_takes_its_rows_away_and_leaves_the_apps_entries()
        => InLanguage(English, () =>
        {
            var window = new Window();
            var appEntry = new KeyboardShortcutEntry { Key = Key.Enter, Description = "Open" };
            KeyboardShortcuts.GetEntries(window).Add(appEntry);
            var behavior = new UndoRedoKeyBindingBehavior();
            Interaction.GetBehaviors(window).Add(behavior);

            Assert.Equal(5, KeyboardShortcuts.Collect(window).Count);

            Interaction.GetBehaviors(window).Remove(behavior);

            Assert.Equal("Enter|Open|", Format(KeyboardShortcuts.Collect(window)));
            Assert.Same(appEntry, Assert.Single(KeyboardShortcuts.GetEntries(window)));
        });

    private static void InLanguage(
        CultureInfo culture,
        Action test)
    {
        var uiCulture = CultureManager.UiCulture;

        try
        {
            CultureManager.UiCulture = culture;
            test();
        }
        finally
        {
            CultureManager.UiCulture = uiCulture;
        }
    }

    private static string Format(IEnumerable<KeyboardShortcut> shortcuts)
        => string.Join(", ", shortcuts.Select(x => $"{x.Keys}|{x.Description}|{x.Group}"));
}