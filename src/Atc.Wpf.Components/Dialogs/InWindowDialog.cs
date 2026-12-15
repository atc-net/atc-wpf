namespace Atc.Wpf.Components.Dialogs;

/// <summary>
/// Connects a <see cref="FlyoutHost"/> to an <see cref="InWindowDialogService"/> from XAML, so a view model's
/// questions are shown inside its own window without code-behind:
/// <c>&lt;atc:FlyoutHost atc:InWindowDialog.Service="{Binding Questions}" /&gt;</c>.
/// </summary>
/// <remarks>
/// The host is handed to the service when it loads and taken back when it leaves its window for good (it is taken
/// out, or its window closes): a question still open on it is then answered as if Escape was pressed, and the service
/// shows its dialogs as windows until a host loads again. A host that only moves in its window, or is on a tab the
/// user switches away from, stays the service's: its question waits for the user to come back, and a question asked
/// meanwhile is shown there too. A view model shown by a second window takes that window's host.
/// </remarks>
public static partial class InWindowDialog
{
    /// <summary>
    /// The window a host on a hidden tab waits in: when it closes, the host is let go of.
    /// </summary>
    private static readonly ConditionalWeakTable<FlyoutHost, Window> WaitingIn = new();

    /// <summary>
    /// The Get/Set methods stay hand-written: they have their own documentation each, and the generator would copy
    /// one text to both.
    /// </summary>
    [AttachedProperty(
        PropertyChangedCallback = nameof(OnServiceChanged),
        GenerateClrAccessors = false)]
    private static InWindowDialogService? service;

    /// <summary>
    /// Gets the service the <see cref="FlyoutHost"/> shows the dialogs of.
    /// </summary>
    /// <param name="element">The flyout host.</param>
    /// <returns>The service, or <see langword="null"/>.</returns>
    public static InWindowDialogService? GetService(DependencyObject element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (InWindowDialogService?)element.GetValue(ServiceProperty);
    }

    /// <summary>
    /// Sets the service the <see cref="FlyoutHost"/> shows the dialogs of.
    /// </summary>
    /// <param name="element">The flyout host.</param>
    /// <param name="value">The service, or <see langword="null"/>.</param>
    public static void SetService(
        DependencyObject element,
        InWindowDialogService? value)
    {
        ArgumentNullException.ThrowIfNull(element);
        element.SetValue(ServiceProperty, value);
    }

    private static void OnServiceChanged(
        DependencyObject d,
        DependencyPropertyChangedEventArgs e)
    {
        if (d is not FlyoutHost host)
        {
            Trace.TraceWarning(
                $"{nameof(InWindowDialog)}.Service is set on a {d.GetType().Name}; it works only on a {nameof(FlyoutHost)}.");
            return;
        }

        host.Loaded -= OnHostLoaded;
        host.Unloaded -= OnHostUnloaded;

        if (e.OldValue is InWindowDialogService oldService)
        {
            oldService.ReleaseHost(host);
        }

        if (e.NewValue is not InWindowDialogService newService)
        {
            return;
        }

        host.Loaded += OnHostLoaded;
        host.Unloaded += OnHostUnloaded;

        if (host.IsLoaded)
        {
            newService.SetHost(host);
        }
    }

    private static void OnHostLoaded(
        object sender,
        RoutedEventArgs e)
    {
        var host = (FlyoutHost)sender;
        GetService(host)?.SetHost(host);
    }

    /// <summary>
    /// A host moved to another panel or on a tab switched away unloads too: a turn later, it is let go of only when it
    /// has left its window.
    /// </summary>
    private static void OnHostUnloaded(
        object sender,
        RoutedEventArgs e)
    {
        var host = (FlyoutHost)sender;
        _ = host.Dispatcher.BeginInvoke(
            DispatcherPriority.Loaded,
            () => ReleaseIfGone(host));
    }

    private static void ReleaseIfGone(FlyoutHost host)
    {
        if (host.IsLoaded || GetService(host) is not { } hostService)
        {
            return;
        }

        if (Window.GetWindow(host) is { IsLoaded: true } window)
        {
            WaitForClose(host, window);
            return;
        }

        hostService.ReleaseHost(host);
    }

    /// <summary>
    /// A host on a hidden tab gets no Unloaded when its window closes.
    /// </summary>
    private static void WaitForClose(
        FlyoutHost host,
        Window window)
    {
        if (WaitingIn.TryGetValue(host, out var waiting) && ReferenceEquals(waiting, window))
        {
            return;
        }

        WaitingIn.AddOrUpdate(host, window);
        window.Closed += OnClosed;

        void OnClosed(
            object? sender,
            EventArgs e)
        {
            window.Closed -= OnClosed;
            WaitingIn.Remove(host);

            if (!host.IsLoaded)
            {
                GetService(host)?.ReleaseHost(host);
            }
        }
    }
}