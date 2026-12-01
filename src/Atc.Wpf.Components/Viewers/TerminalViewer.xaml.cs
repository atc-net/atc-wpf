using ComponentsMisc = Atc.Wpf.Components.Resources.Miscellaneous;
using TerminalViewerStrings = Atc.Wpf.Components.Resources.TerminalViewer;

namespace Atc.Wpf.Components.Viewers;

public sealed partial class TerminalViewer : IDisposable
{
    private const double TailDetectionThresholdPixels = 2d;

    private const double MinFontSize = 6d;
    private const double MaxFontSize = 48d;
    private const double FontSizeStep = 1d;
    private const double DefaultFontSizeValue = 12d;

    private const int DefaultMaxLines = 10000;

    // Lines received but not yet shown. Any thread writes; only the drain loop takes. It holds at most MaxLines
    // lines (older ones would be trimmed on display anyway), so a paused viewer cannot grow without limit, and a
    // clear advances its generation so a batch already on its way to the UI thread is discarded.
    private readonly BoundedBatchQueue<string> pendingLines = new(DefaultMaxLines);

    private readonly TerminalLineBuffer lineBuffer = new();

    // Moves received lines to the list; it runs only while the viewer is loaded.
    private readonly RestartableLoop queueLoop;

    private int nextLineNumber = 1;
    private AnsiSgrState ansiState = AnsiSgrState.Default;
    private bool isDisposed;
    private ScrollViewer? cachedScrollViewer;

    // Snapshot fields read by the background drain loop. Reading DP-backed
    // properties from a non-UI thread throws InvalidOperationException
    // ("calling thread cannot access this DispatcherObject"), which would
    // kill the drain task and silently strand all subsequent input. The
    // PropertyChangedCallbacks below keep these snapshots in sync.
    private volatile bool isPausedSnapshot;
    private volatile bool autoScrollSnapshot = true;
    private volatile bool enableAnsiParsingSnapshot = true;
    private volatile string? terminalIdSnapshot;

    // True when the user has manually scrolled away from the tail. Only a
    // user-driven scroll (ScrollChangedEventArgs.VerticalChange != 0) flips
    // this — layout-induced events (content overflowed the viewport but the
    // user didn't move) leave it alone.
    private volatile bool isUserDetachedSnapshot;

    // True while we're driving the scroller ourselves (ScrollIntoView /
    // ScrollToBottom). Without this guard, our own programmatic scroll fires
    // ScrollChanged with VerticalChange != 0; under virtualization the
    // post-scroll position is NOT exactly at ScrollableHeight (extent grows
    // as more items realize), the at-tail check returns false, and the
    // handler wrongly latches isUserDetachedSnapshot = true — silently
    // disabling auto-scroll for the rest of the session.
    private bool isPerformingProgrammaticScroll;

    /// <summary>
    /// Initializes a new instance of the <see cref="TerminalViewer"/> class.
    /// </summary>
    public TerminalViewer()
    {
        InitializeComponent();

        ListViewTerminal.ItemsSource = lineBuffer.Lines;
        queueLoop = new RestartableLoop(ProcessQueueContinuously);

        // Intentionally NOT setting DataContext = this. Doing so would
        // override the inherited DataContext on the <atc:TerminalViewer>
        // element itself, which silently breaks any consumer-side binding
        // like <atc:TerminalViewer AutoScroll="{Binding ViewModelProp}" />.
        // All internal bindings inside the XAML reference the control via
        // RelativeSource AncestorType=UserControl (or the ListView's Tag for
        // the ContextMenu), so they don't depend on DataContext being self.
        Messenger.Default.Register<TerminalReceivedDataEventArgs>(
            this,
            TerminalReceivedDataHandle);
        Messenger.Default.Register<TerminalClearEventArgs>(
            this,
            TerminalClearEventArgsHandle);

        // Lines that arrive while unloaded (e.g. in a tab that is not selected) wait in the bounded
        // queue and show when the viewer is loaded again; only the drain loop stops.
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
    }

    /// <summary>
    /// Identifies this viewer for messages that carry a <c>TerminalId</c>. Messages without an id are a
    /// broadcast and are shown by every viewer; messages with an id only reach the viewer with that id.
    /// </summary>
    [DependencyProperty(PropertyChangedCallback = nameof(OnTerminalIdChanged))]
    private string? terminalId;

    [DependencyProperty(DefaultValue = "Black")]
    private Brush terminalBackground;

    [DependencyProperty(DefaultValue = "Consolas")]
    private FontFamily terminalFontFamily;

    [DependencyProperty(DefaultValue = "12.0")]
    private double terminalFontSize;

    [DependencyProperty(DefaultValue = "Teal")]
    private Brush defaultTextColor;

    [DependencyProperty(DefaultValue = "Red")]
    private Brush errorTextColor;

    [DependencyProperty]
    private IList<string>? termsError;

    [DependencyProperty(DefaultValue = "LimeGreen")]
    private Brush successfulTextColor;

    [DependencyProperty]
    private IList<string>? termsSuccessful;

    [DependencyProperty(DefaultValue = "Chocolate")]
    private Brush terms1TextColor;

    [DependencyProperty]
    private IList<string>? terms1;

    [DependencyProperty(DefaultValue = "DarkOrange")]
    private Brush terms2TextColor;

    [DependencyProperty]
    private IList<string>? terms2;

    [DependencyProperty(DefaultValue = "CornflowerBlue")]
    private Brush terms3TextColor;

    [DependencyProperty]
    private IList<string>? terms3;

    [DependencyProperty(DefaultValue = true)]
    private bool showToolbar;

    [DependencyProperty(DefaultValue = true)]
    private bool showClearInToolbar;

    [DependencyProperty(DefaultValue = true)]
    private bool showCopyInToolbar;

    [DependencyProperty(DefaultValue = true)]
    private bool showAutoScrollInToolbar;

    [DependencyProperty(DefaultValue = true)]
    private bool showPauseInToolbar;

    [DependencyProperty(DefaultValue = true)]
    private bool showSearchInToolbar;

    [DependencyProperty(DefaultValue = false)]
    private bool showExportInToolbar;

    [DependencyProperty(DefaultValue = true)]
    private bool showWrapInToolbar;

    /// <summary>
    /// How the toolbar icons are drawn: <see cref="IconToggleColorMode.Colored"/> (the default; the accent colour for
    /// commands, a colour per state for toggles) or <see cref="IconToggleColorMode.Monochrome"/> (the theme's text
    /// colour).
    /// </summary>
    [DependencyProperty(DefaultValue = IconToggleColorMode.Colored)]
    private IconToggleColorMode iconColorMode;

    /// <summary>
    /// When <c>true</c>, new lines auto-scroll into view as long as the user
    /// is at the tail of the list. Detected via <see cref="ScrollViewer.ScrollChanged"/>.
    /// Default <c>true</c>.
    /// </summary>
    [DependencyProperty(
        DefaultValue = true,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnAutoScrollChanged))]
    private bool autoScroll;

    /// <summary>
    /// When <c>true</c>, the drain loop stops dispatching incoming lines while
    /// it keeps capturing them (the newest <see cref="MaxLines"/> lines). The
    /// Pause toolbar toggle shows the live <see cref="BufferedCount"/> while
    /// paused. Default <c>false</c>.
    /// </summary>
    [DependencyProperty(
        DefaultValue = false,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnIsPausedChanged))]
    private bool isPaused;

    /// <summary>
    /// Maximum number of lines kept in the visible buffer. When new lines push
    /// the count past this value, the oldest lines are dropped. <c>0</c>
    /// disables the cap (only safe for short-running sessions). Default <c>10000</c>.
    /// While paused, at most this many received lines are kept for display.
    /// </summary>
    [DependencyProperty(
        DefaultValue = DefaultMaxLines,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnMaxLinesChanged))]
    private int maxLines;

    /// <summary>
    /// Search pattern applied to incoming lines. Empty disables the filter.
    /// When <see cref="UseRegex"/> is <c>true</c> this is treated as a .NET
    /// regex (case-insensitive); otherwise as a substring (case-insensitive).
    /// </summary>
    [DependencyProperty(
        DefaultValue = "",
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnSearchInputChanged))]
    private string searchText;

    [DependencyProperty(
        DefaultValue = false,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnSearchInputChanged))]
    private bool useRegex;

    /// <summary>
    /// When <c>true</c>, lines that don't match <see cref="SearchText"/> are
    /// hidden via the underlying <see cref="ItemCollection.Filter"/>. When
    /// <c>false</c>, all lines remain visible — matches are still highlighted
    /// in-line and counted in <see cref="MatchCount"/>.
    /// </summary>
    [DependencyProperty(
        DefaultValue = false,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnSearchInputChanged))]
    private bool hideNonMatching;

    /// <summary>
    /// Prepend an <c>HH:mm:ss.fff</c> timestamp to each line. Default <c>false</c>.
    /// </summary>
    [DependencyProperty(
        DefaultValue = false,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)]
    private bool showTimestamps;

    /// <summary>
    /// Prepend a 5-digit line number to each line. Default <c>false</c>.
    /// </summary>
    [DependencyProperty(
        DefaultValue = false,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)]
    private bool showLineNumbers;

    /// <summary>
    /// Wrap long lines instead of horizontally scrolling. Default <c>true</c>.
    /// Toggle from the toolbar Wrap button or set programmatically.
    /// </summary>
    [DependencyProperty(
        DefaultValue = true,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault)]
    private bool wordWrap;

    /// <summary>
    /// When <c>true</c>, incoming lines are scanned for ANSI escape sequences
    /// (CSI <c>[ ... m</c>) and rendered with their original colours / bold /
    /// italic / underline. Strips non-SGR sequences (cursor movement, screen
    /// clear, etc.) silently. Default <c>true</c>.
    /// </summary>
    [DependencyProperty(
        DefaultValue = true,
        Flags = FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
        PropertyChangedCallback = nameof(OnEnableAnsiParsingChanged))]
    private bool enableAnsiParsing;

    private static void OnTerminalIdChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is TerminalViewer tv)
        {
            tv.terminalIdSnapshot = e.NewValue as string;
        }
    }

    private static void OnAutoScrollChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is TerminalViewer tv)
        {
            tv.autoScrollSnapshot = (bool)e.NewValue;
        }
    }

    private static void OnIsPausedChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is TerminalViewer tv)
        {
            tv.isPausedSnapshot = (bool)e.NewValue;
        }
    }

    private static void OnMaxLinesChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is TerminalViewer tv)
        {
            tv.pendingLines.Capacity = (int)e.NewValue;
        }
    }

    private static void OnEnableAnsiParsingChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is TerminalViewer tv)
        {
            tv.enableAnsiParsingSnapshot = (bool)e.NewValue;
        }
    }

    [DependencyProperty(DefaultValue = false)]
    private bool isDetachedFromTail;

    [DependencyProperty(DefaultValue = 0)]
    private int newSinceDetached;

    [DependencyProperty(DefaultValue = 0)]
    private int bufferedCount;

    [DependencyProperty(DefaultValue = 0)]
    private int matchCount;

    /// <inheritdoc />
    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;

        Messenger.Default.UnRegister<TerminalReceivedDataEventArgs>(this, TerminalReceivedDataHandle);
        Messenger.Default.UnRegister<TerminalClearEventArgs>(this, TerminalClearEventArgsHandle);

        pendingLines.Complete();
        queueLoop.Stop();
    }

    private void OnLoaded(
        object sender,
        RoutedEventArgs e)
    {
        if (isDisposed || DesignerProperties.GetIsInDesignMode(this))
        {
            return;
        }

        queueLoop.Start();
    }

    private void OnUnloaded(
        object sender,
        RoutedEventArgs e)
        => queueLoop.Stop();

    /// <summary>
    /// Programmatically scrolls to the tail of the list and resets the
    /// detached state. Safe to call when there are no entries.
    /// </summary>
    public void JumpToLive()
    {
        if (ListViewTerminal.Items.Count <= 0)
        {
            return;
        }

        ScrollToTail();
        IsDetachedFromTail = false;
        NewSinceDetached = 0;
        isUserDetachedSnapshot = false;
    }

    private static void OnSearchInputChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is TerminalViewer tv)
        {
            tv.lineBuffer.ApplySearch(tv.SearchText, tv.UseRegex, tv.HideNonMatching);
            tv.SyncMatchCount();
        }
    }

    private bool LineMatches(string text)
        => lineBuffer.Matcher.IsMatch(text);

    private void SyncMatchCount()
    {
        MatchCount = lineBuffer.MatchCount;
        NextMatchCommand.RaiseCanExecuteChanged();
        PreviousMatchCommand.RaiseCanExecuteChanged();
    }

    [RelayCommand]
    private void FocusSearch()
    {
        if (PartSearchTextBox is null)
        {
            return;
        }

        PartSearchTextBox.Focus();
        PartSearchTextBox.SelectAll();
    }

    [RelayCommand]
    private void ClearSearch()
    {
        SearchText = string.Empty;
    }

    private bool CanExecuteHasMatches()
        => MatchCount > 0;

    [RelayCommand(CanExecute = nameof(CanExecuteHasMatches))]
    private void NextMatch()
        => MoveToMatch(forward: true);

    [RelayCommand(CanExecute = nameof(CanExecuteHasMatches))]
    private void PreviousMatch()
        => MoveToMatch(forward: false);

    private void MoveToMatch(bool forward)
    {
        if (ListViewTerminal.Items.Count == 0)
        {
            return;
        }

        var startIndex = ListViewTerminal.SelectedIndex;
        var count = ListViewTerminal.Items.Count;
        for (var step = 1; step <= count; step++)
        {
            var probe = forward
                ? (startIndex + step) % count
                : (((startIndex - step) % count) + count) % count;

            if (ListViewTerminal.Items[probe] is TerminalLineItem line && LineMatches(line.Text))
            {
                ListViewTerminal.SelectedIndex = probe;
                ListViewTerminal.ScrollIntoView(ListViewTerminal.Items[probe]!);
                return;
            }
        }
    }

    [RelayCommand]
    private void TogglePause()
        => IsPaused = !IsPaused;

    [RelayCommand]
    private void JumpToLiveCommandHandler()
        => JumpToLive();

    private bool CanExport()
        => ListViewTerminal.Items.Count > 0;

    [RelayCommand(CanExecute = nameof(CanExport))]
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Surface failures to the user instead of crashing the viewer.")]
    private void Export()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "Text (*.txt)|*.txt|Log (*.log)|*.log",
            FilterIndex = 1,
            FileName = "terminal-" + DateTime.Now.ToString("yyyyMMdd-HHmmss", GlobalizationConstants.EnglishCultureInfo) + ".txt",
            AddExtension = true,
            Title = TerminalViewerStrings.ExportTerminalOutput,
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        try
        {
            var dir = Path.GetDirectoryName(dialog.FileName);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var sb = new StringBuilder();
            foreach (var item in ListViewTerminal.Items)
            {
                if (item is TerminalLineItem line)
                {
                    sb.AppendLine(line.Text);
                }
            }

            File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            ShowExportFailureDialog(ex);
        }
    }

    private static void ShowExportFailureDialog(Exception ex)
    {
        var owner = Application.Current?.MainWindow;
        if (owner is null)
        {
            return;
        }

        var settings = new DialogBoxSettings(DialogBoxType.Ok, LogCategoryType.Error)
        {
            TitleBarText = ComponentsMisc.ExportFailed,
        };

        var message = string.Format(
            CultureInfo.CurrentCulture,
            TerminalViewerStrings.CouldNotExportTerminalOutputFormat1,
            ex.Message);

        var dialog = new InfoDialogBox(owner, settings, message);
        dialog.ShowDialog();
    }

    private bool CanExecuteHasItems()
        => ListViewTerminal.Items.Count > 0;

    [RelayCommand(CanExecute = nameof(CanExecuteHasItems))]
    private void CopyToClipboard()
    {
        var sb = new StringBuilder();
        foreach (var item in ListViewTerminal.Items)
        {
            if (item is TerminalLineItem terminalLineItem)
            {
                sb.AppendLine(terminalLineItem.Text);
            }
        }

        if (sb.Length > 0)
        {
            ClipboardHelper.TrySetText(sb.ToString());
        }
    }

    private bool CanCopySelected()
        => ListViewTerminal.SelectedItems.Count > 0;

    [RelayCommand(CanExecute = nameof(CanCopySelected))]
    private void CopySelectedToClipboard()
    {
        var sb = new StringBuilder();
        foreach (var item in ListViewTerminal.SelectedItems)
        {
            if (item is TerminalLineItem terminalLineItem)
            {
                sb.AppendLine(terminalLineItem.Text);
            }
        }

        if (sb.Length > 0)
        {
            ClipboardHelper.TrySetText(sb.ToString());
        }
    }

    [RelayCommand(CanExecute = nameof(CanExecuteHasItems))]
    private void ClearScreen()
    {
        lineBuffer.ClearUnpinned();

        // Reset the line-number counter so the next received line starts fresh.
        // Pinned lines keep their original numbers (purely informational).
        nextLineNumber = 1;

        ResetTailState();
        SyncMatchCount();
    }

    [RelayCommand]
    private void TogglePinSelected()
    {
        var lines = lineBuffer.Lines;
        var indices = new List<int>();
        foreach (var item in ListViewTerminal.SelectedItems)
        {
            if (item is TerminalLineItem line)
            {
                var idx = lines.IndexOf(line);
                if (idx >= 0)
                {
                    indices.Add(idx);
                }
            }
        }

        // Replace each selected item with a pin-toggled copy. Done in a
        // separate pass since the indices reference the live collection.
        foreach (var idx in indices)
        {
            var line = lines[idx];
            lines[idx] = line with { IsPinned = !line.IsPinned };
        }
    }

    [RelayCommand]
    private void ZoomIn()
        => TerminalFontSize = global::System.Math.Min(MaxFontSize, TerminalFontSize + FontSizeStep);

    [RelayCommand]
    private void ZoomOut()
        => TerminalFontSize = global::System.Math.Max(MinFontSize, TerminalFontSize - FontSizeStep);

    [RelayCommand]
    private void ZoomReset()
        => TerminalFontSize = DefaultFontSizeValue;

    private void TerminalReceivedDataHandle(TerminalReceivedDataEventArgs obj)
    {
        if (!TerminalMessageRouting.Accepts(obj.TerminalId, terminalIdSnapshot))
        {
            return;
        }

        pendingLines.EnqueueRange(obj.Lines);
    }

    private void TerminalClearEventArgsHandle(TerminalClearEventArgs obj)
    {
        if (!TerminalMessageRouting.Accepts(obj.TerminalId, terminalIdSnapshot))
        {
            return;
        }

        // Drop what is waiting and invalidate a batch already taken by the drain loop, so the cleared screen stays
        // clear. The drain loop is the only reader; clearing goes through the queue's lock instead of reading it.
        pendingLines.Clear();

        var dispatcher = ListViewTerminal.Dispatcher;
        if (dispatcher.CheckAccess())
        {
            ClearAllLines();
        }
        else
        {
            _ = dispatcher.InvokeAsync(
                ClearAllLines,
                DispatcherPriority.Render,
                CancellationToken.None);
        }
    }

    private void ClearAllLines()
    {
        lineBuffer.Clear();
        ResetTailState();
        SyncMatchCount();
    }

    private void ResetTailState()
    {
        isUserDetachedSnapshot = false;
        IsDetachedFromTail = false;
        NewSinceDetached = 0;
        UpdateBufferedCount();
        if (lineBuffer.Lines.Count == 0)
        {
            nextLineNumber = 1;
            ansiState = AnsiSgrState.Default;
        }
    }

    private async Task ProcessQueueContinuously(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                if (isPausedSnapshot)
                {
                    await Task.Delay(100, token).ConfigureAwait(false);
                    UpdateBufferedCount();
                    continue;
                }

                if (!await pendingLines.WaitToReadAsync(token).ConfigureAwait(false))
                {
                    return;
                }

                if (!await DrainAndDispatchBatchAsync(token).ConfigureAwait(false))
                {
                    return;
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Expected on shutdown.
        }
    }

    /// <summary>
    /// Takes everything currently waiting, dispatches it as a single batch on
    /// the UI thread (at Background priority, so input stays responsive under
    /// load), and (when auto-scroll is on) issues one tail scroll for the batch.
    /// Returns <c>false</c> when the loop should exit.
    /// </summary>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Drain loop must survive a failing batch and stop cleanly on shutdown.")]
    private async Task<bool> DrainAndDispatchBatchAsync(CancellationToken token)
    {
        if (isPausedSnapshot)
        {
            return true;
        }

        if (!pendingLines.TryTakeAll(out var batch))
        {
            return true;
        }

        var dispatcher = ListViewTerminal.Dispatcher;
        try
        {
            await dispatcher.InvokeAsync(
                () => CommitBatchOnUiThread(batch),
                DispatcherPriority.Background,
                token);

            UpdateBufferedCount();

            if (autoScrollSnapshot && !isUserDetachedSnapshot)
            {
                await ListViewTerminal.Dispatcher.InvokeAsync(
                    ScrollToTail,
                    DispatcherPriority.Background,
                    token);
            }

            return true;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
        catch (Exception ex)
        {
            if (isDisposed || token.IsCancellationRequested || dispatcher.HasShutdownStarted)
            {
                // App tearing down; give up cleanly.
                return false;
            }

            // One failing batch must not stop the output for good: drop it and keep draining.
            Trace.TraceWarning($"TerminalViewer dropped a batch of {batch.Items.Count} lines: {ex.Message}");
            return true;
        }
    }

    private void CommitBatchOnUiThread(BoundedBatch<string> batch)
    {
        if (batch.Generation != pendingLines.Generation)
        {
            // Cleared while this batch was on its way to the UI thread.
            return;
        }

        // Lines dropped while the queue was full keep their numbers, so the numbering shows the gap.
        nextLineNumber += batch.DroppedCount;

        var items = new List<TerminalLineItem>(batch.Items.Count);
        foreach (var line in batch.Items)
        {
            var text = line;
            IReadOnlyList<TerminalRun>? runs = null;
            if (enableAnsiParsingSnapshot && AnsiSequenceParser.ContainsEscapeSequence(line))
            {
                var (parsedRuns, newState) = AnsiSequenceParser.Parse(line, ansiState);
                ansiState = newState;
                runs = parsedRuns;

                // Keep the escape codes out of Text so copy, export, search and the keyword colouring
                // see what the terminal shows; the runs carry the colours for rendering.
                text = string.Concat(parsedRuns.Select(r => r.Text));
            }

            var item = new TerminalLineItem(
                text,
                GetColorForLine(text))
            {
                Timestamp = DateTimeOffset.Now,
                LineNumber = nextLineNumber++,
                Runs = runs,
            };
            items.Add(item);
        }

        // Adds, trims and keeps the search filter and match count current without resetting the list.
        lineBuffer.Add(items, MaxLines);

        if (isUserDetachedSnapshot && items.Count > 0)
        {
            NewSinceDetached += items.Count;
        }

        CopyToClipboardCommand.RaiseCanExecuteChanged();
        ClearScreenCommand.RaiseCanExecuteChanged();
        ExportCommand.RaiseCanExecuteChanged();
        SyncMatchCount();

        ListViewTerminal.UpdateLayout();
    }

    private void UpdateBufferedCount()
    {
        var count = pendingLines.Count;

        var dispatcher = ListViewTerminal.Dispatcher;
        if (dispatcher.HasShutdownStarted)
        {
            return;
        }

        if (dispatcher.CheckAccess())
        {
            BufferedCount = count;
        }
        else
        {
            _ = dispatcher.BeginInvoke(
                () => BufferedCount = count,
                DispatcherPriority.Background);
        }
    }

    private void ScrollToTail()
    {
        var count = ListViewTerminal.Items.Count;
        if (count <= 0)
        {
            return;
        }

        isPerformingProgrammaticScroll = true;
        try
        {
            // ScrollIntoView is the reliable path under WPF virtualization —
            // it forces the panel to realize the target item, then scrolls to
            // it. ScrollToBottom alone is unreliable because ScrollableHeight
            // is estimated from the realized-item subset.
            ListViewTerminal.ScrollIntoView(ListViewTerminal.Items[count - 1]!);

            // Belt and braces: also nudge the inner ScrollViewer to the
            // bottom in case any pixel-rounding / wrapping leaves us a row
            // short.
            var scrollViewer = cachedScrollViewer ??=
                VisualTreeHelperEx.FindChild<ScrollViewer>(ListViewTerminal);
            scrollViewer?.ScrollToBottom();
        }
        finally
        {
            // Reset the guard *after* the dispatcher has processed any
            // ScrollChanged events we just provoked. ScrollChanged fires at
            // ContextIdle when the layout pass completes; resetting at
            // ApplicationIdle guarantees the handler has already returned.
            _ = Dispatcher.BeginInvoke(
                new Action(() => isPerformingProgrammaticScroll = false),
                DispatcherPriority.ApplicationIdle);
        }
    }

    /// <summary>
    /// Tracks whether the user has manually scrolled away from the tail.
    /// We only react to user-driven scrolls (<see cref="ScrollChangedEventArgs.VerticalChange"/>
    /// != 0) — layout-induced events that change <c>ScrollableHeight</c> but
    /// not <c>VerticalOffset</c> (content overflowed the viewport while the
    /// user sat still) must not flip the detached state, otherwise auto-scroll
    /// would never engage on the very first overflow.
    /// </summary>
    private void OnListViewScrollChanged(
        object sender,
        ScrollChangedEventArgs e)
    {
        if (e.OriginalSource is not ScrollViewer sv)
        {
            return;
        }

        if (System.Math.Abs(e.VerticalChange) < double.Epsilon)
        {
            // Pure layout change (extent grew / shrank, viewport resized).
            // Leave the detached state alone — a user who hasn't moved has
            // not "detached".
            return;
        }

        if (isPerformingProgrammaticScroll)
        {
            // Our own ScrollIntoView / ScrollToBottom is the source. Don't
            // misread it as a user-driven detach.
            return;
        }

        var atTail = sv.VerticalOffset >= sv.ScrollableHeight - TailDetectionThresholdPixels;

        if (atTail)
        {
            isUserDetachedSnapshot = false;
            if (IsDetachedFromTail)
            {
                IsDetachedFromTail = false;
                NewSinceDetached = 0;
            }
        }
        else
        {
            isUserDetachedSnapshot = true;
            if (!IsDetachedFromTail)
            {
                IsDetachedFromTail = true;
            }
        }
    }

    private void OnJumpToLiveClick(
        object sender,
        RoutedEventArgs e)
        => JumpToLive();

    private void OnTerminalSelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
        => CopySelectedToClipboardCommand.RaiseCanExecuteChanged();

    private Brush GetColorForLine(string line)
    {
        var lineSpan = line.AsSpan();

        var checks = new (
            IEnumerable<string>? Terms,
            Brush Colour,
            StringComparison Comparison)[]
            {
                (TermsError,
                    ErrorTextColor,
                    StringComparison.OrdinalIgnoreCase),
                (TermsSuccessful,
                    SuccessfulTextColor,
                    StringComparison.OrdinalIgnoreCase),
                (Terms1,
                    Terms1TextColor,
                    StringComparison.OrdinalIgnoreCase),
                (Terms2,
                    Terms2TextColor,
                    StringComparison.OrdinalIgnoreCase),
                (Terms3,
                    Terms3TextColor,
                    StringComparison.OrdinalIgnoreCase),
            };

        foreach (var (terms, colour, cmp) in checks)
        {
            if (terms is null)
            {
                continue;
            }

            foreach (var term in terms)
            {
                if (TerminalTermMatcher.ContainsTermAsWord(
                        lineSpan,
                        term.AsSpan(),
                        cmp))
                {
                    return colour;
                }
            }
        }

        return DefaultTextColor;
    }
}