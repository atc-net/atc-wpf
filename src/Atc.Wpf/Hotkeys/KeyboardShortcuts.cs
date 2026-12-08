namespace Atc.Wpf.Hotkeys;

/// <summary>
/// Lists a window's keyboard shortcuts for a shortcuts sheet: its key bindings that have a
/// <see cref="DescriptionProperty">Description</see>, and the hotkeys of an <see cref="IHotkeyService"/>, with the
/// keys named in the user's language ("Strg+1" in German).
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
    /// Lists the window's keyboard shortcuts: the described key bindings of the window and of the elements shown in
    /// it (the window's own first, then in the order they appear), then the described hotkeys of
    /// <paramref name="hotkeys"/>. A shortcut listed twice is shown once.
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
        var shortcuts = new List<KeyboardShortcut>();
        var listed = new HashSet<KeyboardShortcut>();

        foreach (var element in SelfAndVisualDescendants(window))
        {
            foreach (var binding in element.InputBindings.OfType<InputBinding>())
            {
                var description = GetDescription(binding);

                if (GetIsHidden(binding) ||
                    string.IsNullOrWhiteSpace(description) ||
                    FormatGesture(binding.Gesture, culture) is not { } keys)
                {
                    continue;
                }

                var group = GetGroup(binding);
                Add(new KeyboardShortcut(keys, description, string.IsNullOrWhiteSpace(group) ? null : group));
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
            Add(new KeyboardShortcut(keys, registration.Description, Group: null));
        }

        return shortcuts;

        void Add(KeyboardShortcut shortcut)
        {
            if (listed.Add(shortcut))
            {
                shortcuts.Add(shortcut);
            }
        }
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
}