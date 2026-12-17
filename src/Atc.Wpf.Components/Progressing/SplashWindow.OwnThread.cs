namespace Atc.Wpf.Components.Progressing;

/// <content>
/// The splash on a thread of its own.
/// </content>
public sealed partial class SplashWindow
{
    private const string BarStyleSource = "pack://application:,,,/Atc.Wpf.Theming;component/Styles/BaseControls/ProgressBar.xaml";
    private const string BarStyleKey = "AtcApps.Styles.ProgressBar";
    private const string FluentStylesRoot = "pack://application:,,,/Atc.Wpf.Theming;component/Styles/Fluent/";

    private static readonly TimeSpan FirstFrameTimeout = TimeSpan.FromSeconds(2);

    private ResourceDictionary? themeSnapshot;
    private bool closeNow;

    /// <summary>
    /// Shows a splash on a thread of its own, so it keeps drawing and moving while the app's UI thread is busy (such
    /// as while the main window is built). It returns once the splash has drawn its first frame, or after a short
    /// time.
    /// </summary>
    /// <param name="options">What it shows. Its pictures and brushes are copied frozen; the app's own objects are
    /// not changed. One that can't be frozen (a picture still downloading) is left out with a trace warning.</param>
    /// <returns>The handle to close, hide and show the splash from any thread.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The size is not positive, or a time is negative.</exception>
    /// <remarks>
    /// <para>
    /// Call it on the app's UI thread. Reports made with <see cref="SplashProgress.Report(string, double?)"/> reach
    /// the splash at once from any thread, and values written to <see cref="MessageListener"/> and
    /// <see cref="PercentListener"/> also reach it. The splash copies the app's current theme and follows its
    /// changes. It is never one of the app's windows, and it closes at once when the app's thread shuts down.
    /// </para>
    /// <para>
    /// Motion (<see cref="SplashOptions.FadeInDuration"/>, <see cref="SplashOptions.SmoothProgress"/>,
    /// <see cref="SplashOptions.AnimatePicture"/>) plays only here, and only while Windows shows animations.
    /// </para>
    /// </remarks>
    public static SplashHandle ShowOnOwnThread(SplashOptions options)
        => ShowOnOwnThread(options, SplashThemeSnapshot.CurrentAppTheme, createWindow: null);

    /// <summary>
    /// <see cref="ShowOnOwnThread(SplashOptions)"/> with the theme source and the window made for tests.
    /// </summary>
    internal static SplashHandle ShowOnOwnThread(
        SplashOptions options,
        Func<ResourceDictionary?> themeSource,
        Func<SplashOptions, SplashWindow>? createWindow)
    {
        ValidateOptions(options);

        // The app's look is found here, on the app's thread: the splash's thread can't read the app's resources.
        var copy = FreezeForOtherThread(options);
        copy.AppLook ??= FindAppLook();

        var handle = new SplashHandle(themeSource);
        handle.Start(
            copy,
            createWindow ?? (x => new SplashWindow(x, ownThread: true)),
            FirstFrameTimeout);

        return handle;
    }

    /// <summary>
    /// A copy of the options whose pictures and brushes can be used on another thread.
    /// </summary>
    internal static SplashOptions FreezeForOtherThread(SplashOptions options)
    {
        var copy = options.Clone();
        copy.Logo = Frozen(options.Logo, nameof(SplashOptions.Logo));
        copy.Picture = Frozen(options.Picture, nameof(SplashOptions.Picture));
        copy.Background = Frozen(options.Background, nameof(SplashOptions.Background));
        copy.Foreground = Frozen(options.Foreground, nameof(SplashOptions.Foreground));
        copy.Accent = Frozen(options.Accent, nameof(SplashOptions.Accent));
        copy.Scrim = Frozen(options.Scrim, nameof(SplashOptions.Scrim));
        return copy;
    }

    /// <summary>
    /// Shows a change of the progress; <see langword="null"/> leaves that value as it is.
    /// </summary>
    internal void ShowProgress(
        string? message,
        double? percent)
    {
        if (message is not null)
        {
            View.Message = message;
        }

        if (percent is { } value && !View.IsIndeterminate)
        {
            SetPercent(value);
        }
    }

    /// <summary>
    /// Puts the theme's brushes and colours under the window's own resources (a look from
    /// <see cref="SplashOptions.LookSource"/> wins over them).
    /// </summary>
    internal void ApplyThemeSnapshot(
        IReadOnlyList<KeyValuePair<object, object>> entries)
    {
        if (themeSnapshot is not null)
        {
            Resources.MergedDictionaries.Remove(themeSnapshot);
        }

        themeSnapshot = SplashThemeSnapshot.ToDictionary(entries);
        Resources.MergedDictionaries.Insert(0, themeSnapshot);
    }

    /// <summary>
    /// Closes the window at once, without waiting or fading.
    /// </summary>
    internal void CloseNow()
    {
        closeNow = true;
        Close();
    }

    /// <summary>
    /// On its own thread the bar's look comes with the window: the app's styles belong to the app's thread. A look
    /// from LookSource still wins with a bar style of its own.
    /// </summary>
    private void UseOwnBarStyle()
    {
        var bars = new ResourceDictionary { Source = new Uri(BarStyleSource, UriKind.Absolute) };
        bars[typeof(ProgressBar)] = new Style(typeof(ProgressBar), (Style)bars[BarStyleKey]);
        Resources.MergedDictionaries.Insert(0, bars);
    }

    /// <summary>
    /// On its own thread a Fluent app's splash loads the Fluent pieces it needs (the sizes, the fonts and the bar of
    /// a look from LookSource without a bar style of its own); the theme's brushes come with the theme's copy.
    /// </summary>
    private void UseOwnFluentStyles()
    {
        var bars = new ResourceDictionary { Source = new Uri(FluentStylesRoot + "BaseControls/ProgressBar.xaml", UriKind.Absolute) };
        bars[typeof(ProgressBar)] = new Style(typeof(ProgressBar), (Style)bars[BarStyleKey]);
        Resources.MergedDictionaries.Insert(0, bars);
        Resources.MergedDictionaries.Insert(0, new ResourceDictionary { Source = new Uri(FluentStylesRoot + "Fonts.xaml", UriKind.Absolute) });
        Resources.MergedDictionaries.Insert(0, new ResourceDictionary { Source = new Uri(FluentStylesRoot + "Sizes.xaml", UriKind.Absolute) });
    }

    private static T? Frozen<T>(
        T? value,
        string name)
        where T : Freezable
    {
        if (value is null || value.IsFrozen)
        {
            return value;
        }

        if (value.CheckAccess() && value.CanFreeze)
        {
            return (T)value.GetAsFrozen();
        }

        Trace.TraceWarning($"{nameof(SplashWindow)}: the {name} can't be frozen for the splash's own thread (a picture still downloading, a brush that shows an element, or one made on another thread), so the splash shows without it.");
        return null;
    }
}