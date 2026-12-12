namespace Atc.Wpf.Hotkeys;

/// <summary>
/// Lists a window's keyboard shortcuts for a shortcuts sheet: its key bindings that have a
/// <see cref="DescriptionProperty">Description</see> (or whose command describes itself, see
/// <see cref="DescribeCommand"/>), the <see cref="GetEntries">entries</see> for keys that are not bindings, and the
/// hotkeys of an <see cref="IHotkeyService"/>, with the keys named in the user's language ("Strg+1" in German).
/// </summary>
/// <example>
/// <code language="xml">
/// &lt;Window.InputBindings&gt;
///     &lt;KeyBinding
///         Key="D1"
///         Modifiers="Control"
///         Command="{Binding Path=ShowLiveViewCommand}"
///         atc:KeyboardShortcuts.Description="Live view"
///         atc:KeyboardShortcuts.Group="Views" /&gt;
/// &lt;/Window.InputBindings&gt;
/// </code>
/// </example>
public static class KeyboardShortcuts
{
    private const string RangeSeparator = " \u2013 ";

    private static readonly ConditionalWeakTable<ICommand, CommandDescription> DescribedCommands = new();

    /// <summary>
    /// What a key binding does, as the sheet shows it. A binding without one is not listed.
    /// </summary>
    public static readonly DependencyProperty DescriptionProperty = DependencyProperty.RegisterAttached(
        "Description",
        typeof(string),
        typeof(KeyboardShortcuts),
        new PropertyMetadata(defaultValue: null));

    /// <summary>
    /// The group a key binding is listed under, such as "Views". Bindings without one come first.
    /// </summary>
    public static readonly DependencyProperty GroupProperty = DependencyProperty.RegisterAttached(
        "Group",
        typeof(string),
        typeof(KeyboardShortcuts),
        new PropertyMetadata(defaultValue: null));

    /// <summary>
    /// Leaves a key binding off the sheet, though it has a description.
    /// </summary>
    public static readonly DependencyProperty IsHiddenProperty = DependencyProperty.RegisterAttached(
        "IsHidden",
        typeof(bool),
        typeof(KeyboardShortcuts),
        new PropertyMetadata(BooleanBoxes.FalseBox));

    /// <summary>
    /// The last key of a range of key bindings that the described binding starts, such as
    /// <see cref="Key.D9"/> on the binding of Ctrl+1: the sheet shows one row, "Ctrl+1 \u2013 Ctrl+9", and the other
    /// bindings of the range need no description.
    /// </summary>
    public static readonly DependencyProperty RangeEndKeyProperty = DependencyProperty.RegisterAttached(
        "RangeEndKey",
        typeof(Key),
        typeof(KeyboardShortcuts),
        new PropertyMetadata(Key.None));

    /// <summary>
    /// The keyboard shortcuts of an element that are not key bindings (see <see cref="GetEntries"/>). Registered under
    /// another name, so XAML adds to the list <see cref="GetEntries"/> makes.
    /// </summary>
    public static readonly DependencyProperty EntriesProperty = DependencyProperty.RegisterAttached(
        "ShadowEntries",
        typeof(KeyboardShortcutEntryCollection),
        typeof(KeyboardShortcuts),
        new PropertyMetadata(defaultValue: null));

    /// <summary>
    /// Gives the key bindings to a command a description, and a group, when they have none of their own: a library
    /// describes its own commands this way, so the app's binding to one needs no text (the shortcuts sheet's
    /// <c>ShowCommand</c> is "Keyboard shortcuts" in the user's language). Describing a command again replaces it.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="description">Gives the description when the sheet is made, so it follows the user's language.</param>
    /// <param name="group">Gives the group, or <see langword="null"/> for none.</param>
    public static void DescribeCommand(
        ICommand command,
        Func<string> description,
        Func<string?>? group = null)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(description);

        DescribedCommands.AddOrUpdate(command, new CommandDescription(description, group));
    }

    /// <summary>
    /// Gets the keyboard shortcuts of an element that are not key bindings: keys a control handles itself, keys
    /// handled in code, and mouse gestures. The sheet lists them after the element's key bindings. The list is made
    /// the first time it is asked for, so XAML can add to it:
    /// <c>&lt;atc:KeyboardShortcuts.Entries&gt;&lt;atc:KeyboardShortcutEntry ... /&gt;&lt;/atc:KeyboardShortcuts.Entries&gt;</c>.
    /// </summary>
    /// <param name="element">The element.</param>
    /// <returns>The element's entries.</returns>
    public static KeyboardShortcutEntryCollection GetEntries(UIElement element)
    {
        ArgumentNullException.ThrowIfNull(element);

        if (element.GetValue(EntriesProperty) is not KeyboardShortcutEntryCollection entries)
        {
            entries = new KeyboardShortcutEntryCollection();
            element.SetValue(EntriesProperty, entries);
        }

        return entries;
    }

    /// <summary>
    /// Gets the last key of the range a key binding starts.
    /// </summary>
    /// <param name="binding">The key binding.</param>
    /// <returns>The key, or <see cref="Key.None"/>.</returns>
    [AttachedPropertyBrowsableForType(typeof(InputBinding))]
    public static Key GetRangeEndKey(InputBinding binding)
    {
        ArgumentNullException.ThrowIfNull(binding);
        return (Key)binding.GetValue(RangeEndKeyProperty);
    }

    /// <summary>
    /// Sets the last key of the range a key binding starts.
    /// </summary>
    /// <param name="binding">The key binding.</param>
    /// <param name="value">The key; <see cref="Key.None"/> for one key.</param>
    public static void SetRangeEndKey(
        InputBinding binding,
        Key value)
    {
        ArgumentNullException.ThrowIfNull(binding);
        binding.SetValue(RangeEndKeyProperty, value);
    }

    /// <summary>
    /// Gets what a key binding does.
    /// </summary>
    /// <param name="binding">The key binding.</param>
    /// <returns>The description, or <see langword="null"/>.</returns>
    [AttachedPropertyBrowsableForType(typeof(InputBinding))]
    public static string? GetDescription(InputBinding binding)
    {
        ArgumentNullException.ThrowIfNull(binding);
        return (string?)binding.GetValue(DescriptionProperty);
    }

    /// <summary>
    /// Sets what a key binding does.
    /// </summary>
    /// <param name="binding">The key binding.</param>
    /// <param name="value">The description.</param>
    public static void SetDescription(
        InputBinding binding,
        string? value)
    {
        ArgumentNullException.ThrowIfNull(binding);
        binding.SetValue(DescriptionProperty, value);
    }

    /// <summary>
    /// Gets the group a key binding is listed under.
    /// </summary>
    /// <param name="binding">The key binding.</param>
    /// <returns>The group, or <see langword="null"/>.</returns>
    [AttachedPropertyBrowsableForType(typeof(InputBinding))]
    public static string? GetGroup(InputBinding binding)
    {
        ArgumentNullException.ThrowIfNull(binding);
        return (string?)binding.GetValue(GroupProperty);
    }

    /// <summary>
    /// Sets the group a key binding is listed under.
    /// </summary>
    /// <param name="binding">The key binding.</param>
    /// <param name="value">The group.</param>
    public static void SetGroup(
        InputBinding binding,
        string? value)
    {
        ArgumentNullException.ThrowIfNull(binding);
        binding.SetValue(GroupProperty, value);
    }

    /// <summary>
    /// Gets a value indicating whether a key binding is left off the sheet.
    /// </summary>
    /// <param name="binding">The key binding.</param>
    /// <returns><see langword="true"/> when it is left off.</returns>
    [AttachedPropertyBrowsableForType(typeof(InputBinding))]
    public static bool GetIsHidden(InputBinding binding)
    {
        ArgumentNullException.ThrowIfNull(binding);
        return (bool)binding.GetValue(IsHiddenProperty);
    }

    /// <summary>
    /// Sets a value indicating whether a key binding is left off the sheet.
    /// </summary>
    /// <param name="binding">The key binding.</param>
    /// <param name="value"><see langword="true"/> to leave it off.</param>
    public static void SetIsHidden(
        InputBinding binding,
        bool value)
    {
        ArgumentNullException.ThrowIfNull(binding);
        binding.SetValue(IsHiddenProperty, BooleanBoxes.Box(value));
    }

    /// <summary>
    /// Lists the window's keyboard shortcuts: the described key bindings and the entries of the window and of the
    /// elements shown in it (the window's own first, then in the order they appear), then the described hotkeys of
    /// <paramref name="hotkeys"/>. A shortcut listed twice is shown once, and an entry that is a
    /// <see cref="KeyboardShortcutEntry.IsFallback">fallback</see> is left out when another shortcut has its keys.
    /// </summary>
    /// <param name="window">The window.</param>
    /// <param name="hotkeys">A hotkey service whose described registrations are listed too, or <see langword="null"/>.</param>
    /// <param name="culture">The language for the key names; the default is the one Atc's texts are shown in.</param>
    /// <returns>The shortcuts, in order.</returns>
    public static IReadOnlyList<KeyboardShortcut> Collect(
        Window window,
        IHotkeyService? hotkeys = null,
        CultureInfo? culture = null)
    {
        ArgumentNullException.ThrowIfNull(window);

        culture ??= TextCulture;
        var found = new List<FoundShortcut>();

        foreach (var element in SelfAndVisualDescendants(window))
        {
            foreach (var binding in element.InputBindings.OfType<InputBinding>())
            {
                if (!GetIsHidden(binding) &&
                    ToShortcut(binding, culture) is { } shortcut)
                {
                    var gesture = binding.Gesture is KeyGesture keyGesture && GetRangeEndKey(binding) == Key.None
                        ? (keyGesture.Modifiers, keyGesture.Key)
                        : ((ModifierKeys, Key)?)null;
                    found.Add(new FoundShortcut(shortcut, gesture, IsFallback: false));
                }
            }

            if (element.GetValue(EntriesProperty) is KeyboardShortcutEntryCollection entries)
            {
                foreach (var entry in entries)
                {
                    if (ToShortcut(entry, culture) is { } shortcut)
                    {
                        var gesture = entry.Key != Key.None && entry.RangeEndKey == Key.None && NullIfBlank(entry.KeysText) is null
                            ? (entry.Modifiers, entry.Key)
                            : ((ModifierKeys, Key)?)null;
                        found.Add(new FoundShortcut(shortcut, gesture, entry.IsFallback));
                    }
                }
            }
        }

        foreach (var registration in hotkeys?.Registrations ?? [])
        {
            if (string.IsNullOrWhiteSpace(registration.Description))
            {
                continue;
            }

            var keys = registration.Chord is { } chord
                ? FormatChord(chord, culture)
                : FormatKeys(registration.Modifiers, registration.Key, culture);
            var gesture = registration.Chord is null
                ? (registration.Modifiers, registration.Key)
                : ((ModifierKeys, Key)?)null;
            found.Add(new FoundShortcut(new KeyboardShortcut(keys, registration.Description, Group: null), gesture, IsFallback: false));
        }

        return ListOnce(found);
    }

    /// <summary>
    /// Names a key and its modifiers in the user's language: "Ctrl+Shift+S", "Strg+Umschalt+S" in German. Modifiers
    /// come in the order Ctrl, Alt, Shift, Windows. Digits are written as digits, punctuation keys as the character
    /// they have on the user's keyboard layout, and arrow keys as arrows.
    /// </summary>
    /// <param name="modifiers">The modifier keys.</param>
    /// <param name="key">The key; <see cref="Key.None"/> names only the modifiers.</param>
    /// <param name="culture">The language; the default is the one Atc's texts are shown in.</param>
    /// <returns>The keys, joined with "+".</returns>
    public static string FormatKeys(
        ModifierKeys modifiers,
        Key key,
        CultureInfo? culture = null)
    {
        culture ??= TextCulture;
        var parts = new List<string>(5);

        if (modifiers.HasFlag(ModifierKeys.Control))
        {
            parts.Add(Text("KeyControl", culture));
        }

        if (modifiers.HasFlag(ModifierKeys.Alt))
        {
            parts.Add(Text("KeyAlt", culture));
        }

        if (modifiers.HasFlag(ModifierKeys.Shift))
        {
            parts.Add(Text("KeyShift", culture));
        }

        if (modifiers.HasFlag(ModifierKeys.Windows))
        {
            parts.Add(Text("KeyWindows", culture));
        }

        if (key != Key.None)
        {
            parts.Add(KeyName(key, culture));
        }

        return string.Join('+', parts);
    }

    /// <summary>
    /// Names a two-stroke chord in the user's language, such as "Strg+K, Strg+C".
    /// </summary>
    /// <param name="chord">The chord.</param>
    /// <param name="culture">The language; the default is the one Atc's texts are shown in.</param>
    /// <returns>The two strokes, separated by a comma.</returns>
    public static string FormatChord(
        HotkeyChord chord,
        CultureInfo? culture = null)
    {
        ArgumentNullException.ThrowIfNull(chord);

        return $"{FormatKeys(chord.FirstModifiers, chord.FirstKey, culture)}, {FormatKeys(chord.SecondModifiers, chord.SecondKey, culture)}";
    }

    private static CultureInfo TextCulture
        => Resources.Word.Culture ?? CultureInfo.CurrentUICulture;

    /// <summary>
    /// The shortcuts in order, each once, without a fallback entry whose keys another shortcut has (found before or
    /// after it): the app's own row for those keys wins.
    /// </summary>
    private static List<KeyboardShortcut> ListOnce(List<FoundShortcut> found)
    {
        var takenKeys = new HashSet<string>(StringComparer.Ordinal);
        var takenGestures = new HashSet<(ModifierKeys, Key)>();

        foreach (var shortcut in found.Where(x => !x.IsFallback))
        {
            takenKeys.Add(shortcut.Shortcut.Keys);

            if (shortcut.Gesture is { } gesture)
            {
                takenGestures.Add(gesture);
            }
        }

        var shortcuts = new List<KeyboardShortcut>();
        var listed = new HashSet<KeyboardShortcut>();

        foreach (var shortcut in found)
        {
            if (shortcut.IsFallback &&
                (takenKeys.Contains(shortcut.Shortcut.Keys) ||
                 (shortcut.Gesture is { } gesture && takenGestures.Contains(gesture))))
            {
                continue;
            }

            if (listed.Add(shortcut.Shortcut))
            {
                shortcuts.Add(shortcut.Shortcut);
            }
        }

        return shortcuts;
    }

    /// <summary>
    /// The element and the elements shown in it, in the order they appear.
    /// </summary>
    private static IEnumerable<UIElement> SelfAndVisualDescendants(
        UIElement root)
    {
        var stack = new Stack<DependencyObject>();
        stack.Push(root);

        while (stack.Count > 0)
        {
            var current = stack.Pop();

            if (current is UIElement element)
            {
                yield return element;
            }

            if (current is not (Visual or System.Windows.Media.Media3D.Visual3D))
            {
                continue;
            }

            for (var i = VisualTreeHelper.GetChildrenCount(current) - 1; i >= 0; i--)
            {
                stack.Push(VisualTreeHelper.GetChild(current, i));
            }
        }
    }

    private static KeyboardShortcut? ToShortcut(
        InputBinding binding,
        CultureInfo culture)
    {
        CommandDescription? described = null;

        if (binding.Command is { } command &&
            DescribedCommands.TryGetValue(command, out var commandDescription))
        {
            described = commandDescription;
        }

        var description = NullIfBlank(GetDescription(binding)) ?? NullIfBlank(described?.Description());
        var end = GetRangeEndKey(binding);
        var keys = end != Key.None && binding.Gesture is KeyGesture keyGesture
            ? FormatRange(keyGesture.Modifiers, keyGesture.Key, end, culture)
            : FormatGesture(binding.Gesture, culture);

        return description is null || keys is null
            ? null
            : new KeyboardShortcut(keys, description, NullIfBlank(GetGroup(binding)) ?? NullIfBlank(described?.Group?.Invoke()));
    }

    private static KeyboardShortcut? ToShortcut(
        KeyboardShortcutEntry entry,
        CultureInfo culture)
    {
        var keys = NullIfBlank(entry.KeysText) ?? (entry.Key, entry.RangeEndKey) switch
        {
            (Key.None, _) => null,
            (var key, Key.None) => FormatKeys(entry.Modifiers, key, culture),
            var (key, end) => FormatRange(entry.Modifiers, key, end, culture),
        };

        return NullIfBlank(entry.Description) is not { } description || keys is null
            ? null
            : new KeyboardShortcut(keys, description, NullIfBlank(entry.Group));
    }

    private static string FormatRange(
        ModifierKeys modifiers,
        Key first,
        Key last,
        CultureInfo culture)
        => FormatKeys(modifiers, first, culture) + RangeSeparator + FormatKeys(modifiers, last, culture);

    private static string? NullIfBlank(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value;

    private static string? FormatGesture(
        InputGesture? gesture,
        CultureInfo culture)
        => gesture switch
        {
            KeyGesture { DisplayString.Length: > 0 } keyGesture => keyGesture.DisplayString,
            KeyGesture keyGesture => FormatKeys(keyGesture.Modifiers, keyGesture.Key, culture),
            _ => null,
        };

    private static string KeyName(
        Key key,
        CultureInfo culture)
        => key switch
        {
            >= Key.D0 and <= Key.D9 => Digit(key - Key.D0),
            >= Key.NumPad0 and <= Key.NumPad9 => "Num " + Digit(key - Key.NumPad0),
            >= Key.A and <= Key.Z => key.ToString(),
            >= Key.F1 and <= Key.F24 => key.ToString(),
            Key.Enter => Text("KeyEnter", culture),
            Key.Escape => Text("KeyEscape", culture),
            Key.Space => Text("KeySpace", culture),
            Key.Back => Text("KeyBackspace", culture),
            Key.Tab => Text("KeyTab", culture),
            Key.Delete => Text("KeyDelete", culture),
            Key.Insert => Text("KeyInsert", culture),
            Key.Home => Text("KeyHome", culture),
            Key.End => Text("KeyEnd", culture),
            Key.PageUp => Text("KeyPageUp", culture),
            Key.PageDown => Text("KeyPageDown", culture),
            Key.PrintScreen => Text("KeyPrintScreen", culture),
            Key.LeftCtrl or Key.RightCtrl => Text("KeyControl", culture),
            Key.LeftAlt or Key.RightAlt => Text("KeyAlt", culture),
            Key.LeftShift or Key.RightShift => Text("KeyShift", culture),
            Key.LWin or Key.RWin => Text("KeyWindows", culture),
            Key.Left => "\u2190",
            Key.Up => "\u2191",
            Key.Right => "\u2192",
            Key.Down => "\u2193",
            Key.Add => "Num +",
            Key.Subtract => "Num -",
            Key.Multiply => "Num *",
            Key.Divide => "Num /",
            Key.Decimal => "Num " + (CharacterOnKeyboard(key, culture) ?? "."),
            _ => CharacterOnKeyboard(key, culture) ?? new KeyConverter().ConvertToInvariantString(key) ?? key.ToString(),
        };

    private static string Digit(int value)
        => value.ToString(CultureInfo.InvariantCulture);

    /// <summary>
    /// The character a key has on the user's keyboard layout, such as "," for <see cref="Key.OemComma"/>.
    /// </summary>
    private static string? CharacterOnKeyboard(
        Key key,
        CultureInfo culture)
    {
        var virtualKey = KeyInterop.VirtualKeyFromKey(key);
        if (virtualKey == 0)
        {
            return null;
        }

        // The low word is the character; the top bit marks a dead key (an accent), whose character is still right.
        var character = (char)(NativeMethods.MapVirtualKey((uint)virtualKey, NativeMethods.MapVirtualKeyToChar) & 0xFFFF);

        return character == '\0' || char.IsControl(character) || char.IsWhiteSpace(character)
            ? null
            : char.ToUpper(character, culture).ToString();
    }

    private static string Text(
        string name,
        CultureInfo culture)
        => Resources.Word.ResourceManager.GetString(name, culture) ?? name;

    private sealed record CommandDescription(
        Func<string> Description,
        Func<string?>? Group);

    /// <summary>
    /// A shortcut found for the sheet, with its key and modifiers when it is one key (not a range, a chord or text).
    /// </summary>
    private sealed record FoundShortcut(
        KeyboardShortcut Shortcut,
        (ModifierKeys Modifiers, Key Key)? Gesture,
        bool IsFallback);
}