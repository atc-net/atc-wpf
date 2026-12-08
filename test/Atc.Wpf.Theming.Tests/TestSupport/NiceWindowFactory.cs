namespace Atc.Wpf.Theming.Tests.TestSupport;

/// <summary>
/// Makes a <see cref="NiceWindow"/> with its style taken straight from its own dictionary: the theme dictionary
/// (Generic.xaml) registers the ATC themes at the process-wide ThemeManager, which other tests use from other threads.
/// </summary>
internal static class NiceWindowFactory
{
    public static NiceWindow Create(Action<NiceWindow>? configure = null)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Application).TypeHandle);
        var styles = new ResourceDictionary
        {
            Source = new Uri("pack://application:,,,/Atc.Wpf.Theming;component/Themes/Windows/NiceWindow.xaml", UriKind.Absolute),
        };

        var window = new NiceWindow
        {
            OverridesDefaultStyle = true,
            Style = (Style)styles[typeof(NiceWindow)],
            ShowActivated = false,
            ShowInTaskbar = false,
        };
        window.Resources["AtcApps.Brushes.ThemeBackground"] = Brushes.White;
        window.Resources["AtcApps.Brushes.WindowTitle"] = Brushes.Blue;
        window.Resources["AtcApps.Brushes.WindowTitle.NonActive"] = Brushes.Blue;
        window.Resources["AtcApps.Brushes.ThemeForeground"] = Brushes.Black;
        window.Resources["AtcApps.Brushes.IdealForeground"] = Brushes.Yellow;
        configure?.Invoke(window);

        // A window created in code gets its default style when it is initialized.
        window.BeginInit();
        window.EndInit();
        return window;
    }

    /// <summary>Runs the dispatcher until the layout and render work queued so far is done.</summary>
    public static void Pump()
        => Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);

    /// <summary>
    /// Runs the dispatcher until <paramref name="condition"/> holds, or at most 3 seconds: a window's new size can
    /// reach its layout a little later when the machine is busy (other tests run at the same time).
    /// </summary>
    /// <param name="condition">What to wait for.</param>
    public static void PumpUntil(Func<bool> condition)
    {
        var stopwatch = Stopwatch.StartNew();
        Pump();

        while (!condition() &&
               stopwatch.Elapsed < TimeSpan.FromSeconds(3))
        {
            var frame = new DispatcherFrame();
            var timer = new DispatcherTimer(
                TimeSpan.FromMilliseconds(20),
                DispatcherPriority.Background,
                (_, _) => frame.Continue = false,
                Dispatcher.CurrentDispatcher);
            timer.Start();
            Dispatcher.PushFrame(frame);
            timer.Stop();
        }
    }
}