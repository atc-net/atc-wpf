namespace Atc.Wpf.Hotkeys;

/// <summary>
/// Provides keyboard shortcut management with support for global (system-wide)
/// and local (window-scoped) hotkeys, two-stroke chords, and conflict detection.
/// </summary>
public sealed class HotkeyService : IHotkeyService
{
    private const int WmHotkey = 0x0312;

    /// <summary>
    /// MOD_NOREPEAT: a held global hotkey is reported once, not on every keyboard auto-repeat (Windows 7 and later).
    /// </summary>
    private const uint ModNoRepeat = 0x4000;
    private static readonly TimeSpan ChordTimeout = TimeSpan.FromMilliseconds(1500);
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly Dispatcher dispatcher;
    private readonly Lock registrationLock = new();
    private readonly List<HotkeyRegistration> registrations = [];

    // Ids of local hotkeys that KeyGesture refuses (letters and digits without Control/Alt/Windows);
    // they are matched in the window's PreviewKeyDown instead of through an InputBinding.
    private readonly HashSet<int> keyDownMatchedIds = [];

    private int nextId;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "Disposed in DestroyListener() via StopListening().")]
    private HwndSource? hwndSource;
    private Window? targetWindow;
    private bool disposed;

    /// <summary>
    /// Chord state
    /// </summary>
    private HotkeyRegistration? pendingChordFirstStroke;
    private DispatcherTimer? chordTimer;

    /// <summary>
    /// Initializes a new instance of the <see cref="HotkeyService"/> class.
    /// </summary>
    public HotkeyService(Dispatcher? dispatcher = null)
    {
        this.dispatcher = dispatcher
            ?? Application.Current?.Dispatcher
            ?? Dispatcher.CurrentDispatcher;
    }

    /// <inheritdoc />
    public event EventHandler<HotkeyPressedEventArgs>? HotkeyPressed;

    /// <inheritdoc />
    public event EventHandler<HotkeyConflictEventArgs>? ConflictDetected;

    /// <inheritdoc />
    public event EventHandler<HotkeyRegistrationFailedEventArgs>? RegistrationFailed;

    /// <inheritdoc />
    public IReadOnlyList<IHotkeyRegistration> Registrations
    {
        get
        {
            lock (registrationLock)
            {
                return registrations.ToList().AsReadOnly();
            }
        }
    }

    /// <inheritdoc />
    public bool IsListening => hwndSource is not null;

    /// <inheritdoc />
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "Registration logic with conflict detection and scope handling.")]
    public IHotkeyRegistration Register(
        ModifierKeys modifiers,
        Key key,
        Action<HotkeyPressedEventArgs> callback,
        string? description = null,
        HotkeyScope scope = HotkeyScope.Local)
    {
        ArgumentNullException.ThrowIfNull(callback);

        var id = Interlocked.Increment(ref nextId);

        var registration = new HotkeyRegistration(
            id,
            modifiers,
            key,
            callback,
            description,
            scope,
            chord: null,
            unregisterCallback: r => Unregister(r));

        lock (registrationLock)
        {
            var existing = registrations.Find(r =>
                r.Chord is null &&
                r.Modifiers == modifiers &&
                r.Key == key &&
                r.Scope == scope);

            if (existing is not null)
            {
                ConflictDetected?.Invoke(this, new HotkeyConflictEventArgs(existing, registration));
            }

            registrations.Add(registration);
        }

        RunOnDispatcher(() =>
        {
            if (scope == HotkeyScope.Global && hwndSource is not null)
            {
                RegisterGlobalHotkey(registration);
            }
            else if (scope == HotkeyScope.Local && targetWindow is not null)
            {
                RegisterLocalHotkey(registration);
            }
        });

        return registration;
    }

    /// <inheritdoc />
    public IHotkeyRegistration RegisterChord(
        ModifierKeys firstModifiers,
        Key firstKey,
        ModifierKeys secondModifiers,
        Key secondKey,
        Action<HotkeyPressedEventArgs> callback,
        string? description = null)
    {
        ArgumentNullException.ThrowIfNull(callback);

        var id = Interlocked.Increment(ref nextId);

        var chord = new HotkeyChord(firstModifiers, firstKey, secondModifiers, secondKey);

        var registration = new HotkeyRegistration(
            id,
            firstModifiers,
            firstKey,
            callback,
            description,
            HotkeyScope.Local,
            chord,
            unregisterCallback: r => Unregister(r));

        lock (registrationLock)
        {
            var existing = registrations.Find(r =>
                r.Chord is not null &&
                r.Chord.Equals(chord));

            if (existing is not null)
            {
                ConflictDetected?.Invoke(this, new HotkeyConflictEventArgs(existing, registration));
            }

            registrations.Add(registration);
        }

        return registration;
    }

    /// <inheritdoc />
    public void Unregister(IHotkeyRegistration registration)
    {
        ArgumentNullException.ThrowIfNull(registration);

        if (registration is not HotkeyRegistration reg)
        {
            return;
        }

        lock (registrationLock)
        {
            if (!registrations.Remove(reg))
            {
                return;
            }
        }

        RunOnDispatcher(() =>
        {
            if (reg.Scope == HotkeyScope.Global && hwndSource is not null)
            {
                UnregisterGlobalHotkey(reg);
            }
            else if (reg.Scope == HotkeyScope.Local && targetWindow is not null)
            {
                RemoveLocalHotkey(reg);
            }
        });
    }

    /// <inheritdoc />
    /// <remarks>
    /// Called again with another window (the main window after a login or splash window), the local hotkeys and chords
    /// move to that window; the global hotkeys stay registered. When the window closes, the service lets go of it and
    /// keeps the global hotkeys until <see cref="StopListening"/>.
    /// </remarks>
    public void StartListening(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);

        if (dispatcher.CheckAccess())
        {
            StartListeningOn(window);
        }
        else
        {
            dispatcher.Invoke(() => StartListeningOn(window));
        }
    }

    /// <inheritdoc />
    public void StopListening()
    {
        if (hwndSource is null)
        {
            return;
        }

        if (dispatcher.CheckAccess())
        {
            DestroyListener();
        }
        else
        {
            dispatcher.Invoke(DestroyListener);
        }
    }

    /// <inheritdoc />
    public void SaveBindings(string filePath)
    {
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        List<HotkeyBindingDefinition> definitions;

        lock (registrationLock)
        {
            definitions = registrations
                .Select(r =>
                {
                    var def = new HotkeyBindingDefinition
                    {
                        Modifiers = r.Modifiers,
                        Key = r.Key,
                        Description = r.Description,
                        Scope = r.Scope,
                    };

                    if (r.Chord is not null)
                    {
                        def.SecondModifiers = r.Chord.SecondModifiers;
                        def.SecondKey = r.Chord.SecondKey;
                    }

                    return def;
                })
                .ToList();
        }

        var json = JsonSerializer.Serialize(definitions, JsonOptions);
        File.WriteAllText(filePath, json);
    }

    /// <inheritdoc />
    public void LoadBindings(string filePath)
    {
        ArgumentException.ThrowIfNullOrEmpty(filePath);

        var json = File.ReadAllText(filePath);
        var definitions = JsonSerializer.Deserialize<List<HotkeyBindingDefinition>>(
            json,
            JsonOptions);

        if (definitions is null)
        {
            return;
        }

        foreach (var def in definitions)
        {
            LoadBinding(def);
        }
    }

    /// <summary>
    /// A saved binding is the user's choice of keys for something the app registers in code (matched by description),
    /// or a binding the app does not know (added; it fires only HotkeyPressed). Keys that are already taken are skipped.
    /// </summary>
    private void LoadBinding(HotkeyBindingDefinition definition)
    {
        var chord = definition is { SecondModifiers: { } secondModifiers, SecondKey: { } secondKey }
            ? new HotkeyChord(definition.Modifiers, definition.Key, secondModifiers, secondKey)
            : null;

        HotkeyRegistration? sameDescription;
        bool keysTaken;

        lock (registrationLock)
        {
            sameDescription = string.IsNullOrEmpty(definition.Description)
                ? null
                : registrations.Find(r =>
                    string.Equals(r.Description, definition.Description, StringComparison.Ordinal) &&
                    (r.Chord is null) == (chord is null));
            keysTaken = registrations.Exists(r => HasKeys(r, definition, chord));
        }

        if (sameDescription is not null)
        {
            if (HasKeys(sameDescription, definition, chord) || keysTaken)
            {
                return;
            }

            Unregister(sameDescription);
            RegisterLoaded(definition, chord, sameDescription.Callback);
            return;
        }

        if (!keysTaken)
        {
            RegisterLoaded(definition, chord, static _ => { });
        }
    }

    private void RegisterLoaded(
        HotkeyBindingDefinition definition,
        HotkeyChord? chord,
        Action<HotkeyPressedEventArgs> callback)
    {
        if (chord is null)
        {
            Register(definition.Modifiers, definition.Key, callback, definition.Description, definition.Scope);
        }
        else
        {
            RegisterChord(chord.FirstModifiers, chord.FirstKey, chord.SecondModifiers, chord.SecondKey, callback, definition.Description);
        }
    }

    private static bool HasKeys(
        HotkeyRegistration registration,
        HotkeyBindingDefinition definition,
        HotkeyChord? chord)
        => chord is null
            ? registration.Chord is null &&
              registration.Modifiers == definition.Modifiers &&
              registration.Key == definition.Key &&
              registration.Scope == definition.Scope
            : chord.Equals(registration.Chord);

    /// <inheritdoc />
    public void Dispose()
    {
        if (disposed)
        {
            return;
        }

        disposed = true;
        CancelChordPending();
        StopListening();

        lock (registrationLock)
        {
            registrations.Clear();
        }
    }

    /// <summary>
    /// Gets the modifiers to register a global hotkey with: MOD_NOREPEAT (0x4000) tells Windows to report a held
    /// hotkey once instead of on every keyboard auto-repeat.
    /// </summary>
    internal static uint GetGlobalHotkeyModifiers(ModifierKeys modifiers)
        => GetWin32Modifiers(modifiers) | ModNoRepeat;

    private void StartListeningOn(Window window)
    {
        if (hwndSource is null)
        {
            CreateListener();
        }

        if (ReferenceEquals(targetWindow, window))
        {
            return;
        }

        DetachWindow();
        AttachWindow(window);
    }

    private static uint GetWin32Modifiers(ModifierKeys modifiers)
    {
        uint result = 0;

        if (modifiers.HasFlag(ModifierKeys.Alt))
        {
            result |= 0x0001; // MOD_ALT
        }

        if (modifiers.HasFlag(ModifierKeys.Control))
        {
            result |= 0x0002; // MOD_CONTROL
        }

        if (modifiers.HasFlag(ModifierKeys.Shift))
        {
            result |= 0x0004; // MOD_SHIFT
        }

        if (modifiers.HasFlag(ModifierKeys.Windows))
        {
            result |= 0x0008; // MOD_WIN
        }

        return result;
    }

    private void CreateListener()
    {
        var parameters = new HwndSourceParameters("HotkeyListener")
        {
            ParentWindow = new nint(-3), // HWND_MESSAGE
            Width = 0,
            Height = 0,
        };

        hwndSource = new HwndSource(parameters);
        hwndSource.AddHook(WndProc);

        // Register existing global hotkeys
        List<HotkeyRegistration> globalRegistrations;

        lock (registrationLock)
        {
            globalRegistrations = registrations
                .Where(r => r.Scope == HotkeyScope.Global && r.Chord is null)
                .ToList();
        }

        foreach (var reg in globalRegistrations)
        {
            RegisterGlobalHotkey(reg);
        }
    }

    /// <summary>
    /// Makes <paramref name="window"/> the window of the local hotkeys and chords.
    /// </summary>
    private void AttachWindow(Window window)
    {
        targetWindow = window;

        // Register existing local hotkeys
        List<HotkeyRegistration> localRegistrations;

        lock (registrationLock)
        {
            localRegistrations = registrations
                .Where(r => r.Scope == HotkeyScope.Local && r.Chord is null)
                .ToList();
        }

        foreach (var reg in localRegistrations)
        {
            RegisterLocalHotkey(reg);
        }

        // Hook PreviewKeyDown for chord detection, and let go of the window when it closes
        window.PreviewKeyDown += OnWindowPreviewKeyDown;
        window.Closed += OnTargetWindowClosed;
    }

    /// <summary>
    /// Takes the local hotkeys and chords off the current window, so the service no longer holds it.
    /// </summary>
    private void DetachWindow()
    {
        var window = targetWindow;
        if (window is null)
        {
            return;
        }

        window.PreviewKeyDown -= OnWindowPreviewKeyDown;
        window.Closed -= OnTargetWindowClosed;
        CancelChordPending();

        List<HotkeyRegistration> localRegistrations;

        lock (registrationLock)
        {
            localRegistrations = registrations
                .Where(r => r.Scope == HotkeyScope.Local && r.Chord is null)
                .ToList();
        }

        foreach (var reg in localRegistrations)
        {
            RemoveLocalHotkey(reg);
        }

        targetWindow = null;
    }

    private void OnTargetWindowClosed(
        object? sender,
        EventArgs e)
    {
        if (ReferenceEquals(sender, targetWindow))
        {
            DetachWindow();
        }
    }

    private void DestroyListener()
    {
        DetachWindow();
        CancelChordPending();

        // Unregister all global hotkeys
        List<HotkeyRegistration> globalRegistrations;

        lock (registrationLock)
        {
            globalRegistrations = registrations
                .Where(r => r.Scope == HotkeyScope.Global && r.Chord is null)
                .ToList();
        }

        foreach (var reg in globalRegistrations)
        {
            UnregisterGlobalHotkey(reg);
        }

        // Remove local input bindings
        List<HotkeyRegistration> localRegistrations;

        lock (registrationLock)
        {
            localRegistrations = registrations
                .Where(r => r.Scope == HotkeyScope.Local && r.Chord is null)
                .ToList();
        }

        foreach (var reg in localRegistrations)
        {
            RemoveLocalHotkey(reg);
        }

        if (hwndSource is not null)
        {
            hwndSource.RemoveHook(WndProc);
            hwndSource.Dispose();
            hwndSource = null;
        }

        targetWindow = null;
    }

    private void RegisterGlobalHotkey(HotkeyRegistration registration)
    {
        if (hwndSource is null)
        {
            return;
        }

        var vk = (uint)KeyInterop.VirtualKeyFromKey(registration.Key);
        var mods = GetGlobalHotkeyModifiers(registration.Modifiers);

        if (!NativeMethods.RegisterHotKey(hwndSource.Handle, registration.Id, mods, vk))
        {
            // Typically ERROR_HOTKEY_ALREADY_REGISTERED: another application owns this combination.
            RegistrationFailed?.Invoke(
                this,
                new HotkeyRegistrationFailedEventArgs(registration, Marshal.GetLastWin32Error()));
        }
    }

    private void UnregisterGlobalHotkey(HotkeyRegistration registration)
    {
        if (hwndSource is null)
        {
            return;
        }

        NativeMethods.UnregisterHotKey(hwndSource.Handle, registration.Id);
    }

    private void RegisterLocalHotkey(HotkeyRegistration registration)
    {
        if (targetWindow is null)
        {
            return;
        }

        KeyGesture gesture;

        try
        {
            gesture = new KeyGesture(registration.Key, registration.Modifiers);
        }
        catch (NotSupportedException)
        {
            // KeyGesture refuses letters and digits with no modifier or Shift only.
            lock (registrationLock)
            {
                keyDownMatchedIds.Add(registration.Id);
            }

            return;
        }

        var command = new HotkeyRoutedCommand(registration, this);
        var binding = new InputBinding(command, gesture) { CommandParameter = registration };
        targetWindow.InputBindings.Add(binding);
    }

    private void RemoveLocalHotkey(HotkeyRegistration registration)
    {
        lock (registrationLock)
        {
            keyDownMatchedIds.Remove(registration.Id);
        }

        if (targetWindow is null)
        {
            return;
        }

        for (var i = targetWindow.InputBindings.Count - 1; i >= 0; i--)
        {
            if (targetWindow.InputBindings[i].CommandParameter is HotkeyRegistration reg &&
                reg.Id == registration.Id)
            {
                targetWindow.InputBindings.RemoveAt(i);
            }
        }
    }

    private nint WndProc(
        nint hwnd,
        int msg,
        nint wParam,
        nint lParam,
        ref bool handled)
    {
        if (msg != WmHotkey)
        {
            return nint.Zero;
        }

        handled = true;

        var id = wParam.ToInt32();

        HotkeyRegistration? registration;

        lock (registrationLock)
        {
            registration = registrations.Find(r => r.Id == id);
        }

        if (registration is not null)
        {
            InvokeCallback(registration);
        }

        return nint.Zero;
    }

    private void OnWindowPreviewKeyDown(
        object sender,
        KeyEventArgs e)
    {
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        var isTextInputFocused = e.OriginalSource is TextBoxBase or PasswordBox;
        if (ProcessPreviewKeyDown(key, Keyboard.Modifiers, isTextInputFocused))
        {
            e.Handled = true;
        }
    }

    /// <summary>
    /// Feeds one key-down into the chord state machine, and matches the local hotkeys
    /// that cannot be bound as a <see cref="KeyGesture"/>.
    /// </summary>
    /// <param name="key">The pressed key (the system key for Alt combinations).</param>
    /// <param name="modifiers">The modifier keys held while the key was pressed.</param>
    /// <param name="isTextInputFocused">Whether the key goes to a text input (a text box or password box).</param>
    /// <returns><see langword="true"/> when the key was consumed as a chord stroke or a local hotkey.</returns>
    internal bool ProcessPreviewKeyDown(
        Key key,
        ModifierKeys modifiers,
        bool isTextInputFocused = false)
    {
        if (pendingChordFirstStroke is not null)
        {
            // A bare modifier key-down (the user releasing and re-pressing Ctrl between the strokes)
            // is not the second stroke, so keep waiting for the real key.
            if (IsModifierKey(key))
            {
                return false;
            }

            return HandleChordSecondStroke(key, modifiers);
        }

        // Check if this key combo matches the first stroke of any chord
        List<HotkeyRegistration> chordRegistrations;

        lock (registrationLock)
        {
            chordRegistrations = registrations
                .Where(r =>
                    r.Chord is not null &&
                    r.Chord.FirstModifiers == modifiers &&
                    r.Chord.FirstKey == key)
                .ToList();
        }

        if (chordRegistrations.Count == 0)
        {
            return !isTextInputFocused &&
                   InvokeKeyDownMatchedHotkeys(key, modifiers);
        }

        pendingChordFirstStroke = chordRegistrations[0];
        StartChordTimer();
        return true;
    }

    private bool InvokeKeyDownMatchedHotkeys(
        Key key,
        ModifierKeys modifiers)
    {
        List<HotkeyRegistration> matches;

        lock (registrationLock)
        {
            if (keyDownMatchedIds.Count == 0)
            {
                return false;
            }

            matches = registrations
                .Where(r =>
                    keyDownMatchedIds.Contains(r.Id) &&
                    r.Modifiers == modifiers &&
                    r.Key == key)
                .ToList();
        }

        foreach (var match in matches)
        {
            InvokeCallback(match);
        }

        return matches.Count > 0;
    }

    private void RunOnDispatcher(Action action)
    {
        if (dispatcher.CheckAccess())
        {
            action();
        }
        else
        {
            dispatcher.Invoke(action);
        }
    }

    private bool HandleChordSecondStroke(
        Key key,
        ModifierKeys modifiers)
    {
        CancelChordPending();

        List<HotkeyRegistration> matches;

        lock (registrationLock)
        {
            matches = registrations
                .Where(r =>
                    r.Chord is not null &&
                    r.Chord.FirstModifiers == pendingChordFirstStroke!.Chord!.FirstModifiers &&
                    r.Chord.FirstKey == pendingChordFirstStroke.Chord.FirstKey &&
                    r.Chord.SecondModifiers == modifiers &&
                    r.Chord.SecondKey == key)
                .ToList();
        }

        pendingChordFirstStroke = null;

        foreach (var match in matches)
        {
            InvokeCallback(match);
        }

        return matches.Count > 0;
    }

    private static bool IsModifierKey(Key key)
        => key is Key.LeftCtrl or Key.RightCtrl
            or Key.LeftShift or Key.RightShift
            or Key.LeftAlt or Key.RightAlt
            or Key.LWin or Key.RWin;

    private void StartChordTimer()
    {
        chordTimer = new DispatcherTimer(DispatcherPriority.Normal, dispatcher)
        {
            Interval = ChordTimeout,
        };

        chordTimer.Tick += OnChordTimeout;
        chordTimer.Start();
    }

    private void OnChordTimeout(
        object? sender,
        EventArgs e)
    {
        CancelChordPending();
        pendingChordFirstStroke = null;
    }

    private void CancelChordPending()
    {
        if (chordTimer is null)
        {
            return;
        }

        chordTimer.Stop();
        chordTimer.Tick -= OnChordTimeout;
        chordTimer = null;
    }

    internal void InvokeCallback(HotkeyRegistration registration)
    {
        var args = new HotkeyPressedEventArgs(registration);
        registration.Callback(args);
        HotkeyPressed?.Invoke(this, args);
    }

    /// <summary>
    /// An ICommand implementation used internally for local hotkey InputBindings.
    /// </summary>
    private sealed class HotkeyRoutedCommand(
        HotkeyRegistration registration,
        HotkeyService service) : ICommand
    {
        public event EventHandler? CanExecuteChanged
        {
            add
            {
                // Intentionally empty — CanExecute is always true.
            }

            remove
            {
                // Intentionally empty — CanExecute is always true.
            }
        }

        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter)
        {
            service.InvokeCallback(registration);
        }
    }
}