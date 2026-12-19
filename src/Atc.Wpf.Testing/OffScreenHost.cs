namespace Atc.Wpf.Testing;

/// <summary>
/// Shows a view in a themed window off the screen, for a test to drive its view model and check what it shows: which
/// parts are there, visible and enabled, what UI Automation sees, and a picture to look at.
/// </summary>
/// <remarks>
/// The theme goes on the window, not on an <see cref="Application"/>: there is none, as the test framework's threads
/// would share it. The dictionaries are loaded anew for each window, on its thread, so tests on other threads (with
/// other themes) can show views at the same time. Theme brushes reach the view as in the app, through
/// <c>DynamicResource</c>. Dispose the host (or close <see cref="Window"/>) when the test is done.
/// <para>
/// A synthetic mouse press carries no position: <see cref="Mouse.GetPosition"/> reads the real pointer. A view that
/// works out what was clicked from the pointer is tested by calling what it calls with the point (a view model method
/// that takes it), not by raising mouse events.
/// </para>
/// </remarks>
public sealed class OffScreenHost : IDisposable
{
    private const string ThemingStyles = "pack://application:,,,/Atc.Wpf.Theming;component/Styles/";
    private const string ThemeBackgroundKey = "AtcApps.Brushes.ThemeBackground";
    private const double OffScreen = -20000;

    private static readonly string[] AtcStyleAssemblies = ["Atc.Wpf.Controls", "Atc.Wpf.Components"];

    private bool isDisposed;

    private OffScreenHost(
        Window window,
        FrameworkElement view)
    {
        Window = window;
        View = view;
    }

    /// <summary>
    /// Gets the window the view is shown in.
    /// </summary>
    public Window Window { get; }

    /// <summary>
    /// Gets the view.
    /// </summary>
    public FrameworkElement View { get; }

    /// <summary>
    /// Shows a view in a themed window off the screen and lets it settle. Call it on an STA thread: in
    /// <see cref="StaRunner.Run(Action)"/>, or in a test the framework runs on one.
    /// </summary>
    /// <param name="view">The view.</param>
    /// <param name="options">How to show it; the defaults when <see langword="null"/>.</param>
    /// <returns>The host; dispose it when the test is done.</returns>
    /// <exception cref="InvalidOperationException">The thread is not an STA thread.</exception>
    public static OffScreenHost Show(
        FrameworkElement view,
        OffScreenHostOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(view);

        if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA)
        {
            throw new InvalidOperationException("WPF needs an STA thread: show the view in StaRunner.Run, or in a test the test framework runs on an STA thread.");
        }

        options ??= new OffScreenHostOptions();
        WpfStaticInitialization.EnsureInitialized();

        if (options.Culture is not null)
        {
            Thread.CurrentThread.CurrentCulture = options.Culture;
        }

        if (options.UiCulture is not null)
        {
            Thread.CurrentThread.CurrentUICulture = options.UiCulture;
        }

        var window = CreateWindow(options);
        var root = new OffScreenRoot(window, options.Width, options.Height) { Child = view };
        window.Content = root;
        window.Show();

        var host = new OffScreenHost(window, view);
        host.Settle();
        root.FollowWindowSize();

        if (DescribeWindowNotLoaded(window, ApplicationThreadOtherThanThis()) is { } problem)
        {
            window.Close();
            throw new InvalidOperationException(problem);
        }

        return host;
    }

    /// <summary>
    /// Shows an app's own window off the screen and lets it settle, with the theme in
    /// <see cref="Application.Resources"/> before the window is made, for a window whose XAML takes
    /// <c>StaticResource</c>s from there while it is built. Call it in <see cref="OffScreenApplication.Run(Action)"/>.
    /// </summary>
    /// <remarks>
    /// The window keeps its own resources, style and background; it is moved off the screen, not activated and not in
    /// the taskbar, and a maximized window is shown normal. The theme and the app's dictionaries in the options take
    /// the place of the ones the window before had; <see cref="OffScreenHostOptions.ThemeBackground"/> does not apply.
    /// A window can't be bigger than the screen allows. <see cref="View"/> is the window.
    /// </remarks>
    /// <param name="create">Makes the window, on the application's thread.</param>
    /// <param name="options">How to show it; the defaults when <see langword="null"/>.</param>
    /// <returns>The host; dispose it when the test is done.</returns>
    /// <exception cref="InvalidOperationException">Not on the application's thread, or the window did not load or stay off the screen.</exception>
    public static OffScreenHost ShowWindow(
        Func<Window> create,
        OffScreenHostOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(create);

        if (Application.Current is not { } application || !application.Dispatcher.CheckAccess())
        {
            throw new InvalidOperationException("An app's own window is made on the Application's thread, where its resources are: call OffScreenHost.ShowWindow in OffScreenApplication.Run.");
        }

        options ??= new OffScreenHostOptions();

        if (options.Culture is not null)
        {
            Thread.CurrentThread.CurrentCulture = options.Culture;
        }

        if (options.UiCulture is not null)
        {
            Thread.CurrentThread.CurrentUICulture = options.UiCulture;
        }

        OffScreenApplication.UseTheme(application, CreateResources(options));

        var window = create() ?? throw new InvalidOperationException("The window factory gave no window.");
        PlaceOffScreen(window, options);
        window.Show();

        var host = new OffScreenHost(window, window);
        host.Settle();

        if (DescribeWindowNotLoaded(window, applicationThread: null) is { } problem)
        {
            window.Close();
            throw new InvalidOperationException(problem);
        }

        // The app's own code (a placement it restores) may have moved it: once back, it has to stay.
        if (!IsOffScreen(window))
        {
            window.Left = OffScreen;
            window.Top = OffScreen;
            host.Settle();

            if (!IsOffScreen(window))
            {
                window.Close();
                throw new InvalidOperationException("The window moves itself back on the screen (a placement it restores?): turn that off in the test.");
            }
        }

        return host;
    }

    /// <summary>
    /// Explains a host window that did not load, naming an <see cref="Application"/> made on another thread as the
    /// likely cause when there is one.
    /// </summary>
    /// <param name="window">The host window, shown and settled.</param>
    /// <param name="applicationThread">The thread of an <see cref="Application"/> made on another thread, if any.</param>
    /// <returns>The explanation, or <see langword="null"/> when the window loaded.</returns>
    internal static string? DescribeWindowNotLoaded(
        Window window,
        Thread? applicationThread)
    {
        if (window.IsLoaded)
        {
            return null;
        }

        var problem = "The host's window did not load, so the view has no templates and no layout.";
        return applicationThread is null
            ? problem
            : $"{problem} An Application was made on another thread ({Describe(applicationThread)}), which there is one " +
              "of per process, for good: what it holds belongs to that thread. Don't make an Application in tests " +
              "that use OffScreenHost (WpfStaticInitialization makes pack://application URIs work without one).";

        static string Describe(Thread thread)
            => string.IsNullOrEmpty(thread.Name)
                ? $"managed thread {thread.ManagedThreadId.ToString(CultureInfo.InvariantCulture)}"
                : $"'{thread.Name}', managed thread {thread.ManagedThreadId.ToString(CultureInfo.InvariantCulture)}";
    }

    private static void PlaceOffScreen(
        Window window,
        OffScreenHostOptions options)
    {
        window.WindowStartupLocation = WindowStartupLocation.Manual;

        if (window.WindowState != WindowState.Normal)
        {
            window.WindowState = WindowState.Normal;
        }

        window.Left = OffScreen;
        window.Top = OffScreen;
        window.ShowActivated = false;
        window.ShowInTaskbar = false;
        window.Topmost = false;

        if (options.Width is { } width)
        {
            window.Width = width;
        }

        if (options.Height is { } height)
        {
            window.Height = height;
        }

        if (options.FlowDirection != FlowDirection.LeftToRight)
        {
            window.FlowDirection = options.FlowDirection;
        }

        if (options.Culture is not null)
        {
            window.Language = XmlLanguage.GetLanguage(options.Culture.IetfLanguageTag);
        }
    }

    private static bool IsOffScreen(Window window)
        => window.Left <= OffScreen / 2 || window.Top <= OffScreen / 2;

    private static Thread? ApplicationThreadOtherThanThis()
        => Application.Current?.Dispatcher.Thread is { } thread && thread != Thread.CurrentThread
            ? thread
            : null;

    /// <summary>
    /// Lets the view settle: lays it out and runs the dispatcher until it is idle, a few times, so bound lists fill and
    /// templates load. Call it after changing the view model.
    /// </summary>
    public void Settle()
    {
        Window.Dispatcher.VerifyAccess();

        for (var i = 0; i < 3; i++)
        {
            Window.UpdateLayout();
            DispatcherPump.Idle(rounds: 1);
        }
    }

    /// <summary>
    /// Finds a part of the view by its <c>x:Name</c> or its automation id.
    /// </summary>
    /// <typeparam name="T">The type of the part.</typeparam>
    /// <param name="name">The name or automation id.</param>
    /// <returns>The part.</returns>
    /// <exception cref="InvalidOperationException">There is no such part.</exception>
    public T Find<T>(string name)
        where T : FrameworkElement
        => TryFind<T>(name)
           ?? throw new InvalidOperationException($"The view has no {typeof(T).Name} with the name or automation id '{name}'.");

    /// <summary>
    /// Finds a part of the view by its <c>x:Name</c> or its automation id: in the view's name scope, then in what is
    /// shown (templates too), then in what is not shown (such as the content of a closed tab).
    /// </summary>
    /// <typeparam name="T">The type of the part.</typeparam>
    /// <param name="name">The name or automation id.</param>
    /// <returns>The part, or <see langword="null"/> when there is none.</returns>
    public T? TryFind<T>(string name)
        where T : FrameworkElement
    {
        ArgumentException.ThrowIfNullOrEmpty(name);

        if (View.FindName(name) is T named)
        {
            return named;
        }

        return VisualDescendants(View).OfType<T>().FirstOrDefault(x => IsCalled(x, name))
               ?? LogicalDescendants(View).OfType<T>().FirstOrDefault(x => IsCalled(x, name));
    }

    /// <summary>
    /// Gets what UI Automation sees of the view (or a part of it): the automation peers, in tree order, of the
    /// elements and items a screen reader or a UI test would find.
    /// </summary>
    /// <param name="below">The part to look in; the whole view when <see langword="null"/>.</param>
    /// <returns>The peers.</returns>
    public IReadOnlyList<AutomationPeer> AutomationPeers(
        FrameworkElement? below = null)
    {
        Window.Dispatcher.VerifyAccess();

        var root = below ?? View;
        var peers = new List<AutomationPeer>();

        if (UIElementAutomationPeer.CreatePeerForElement(Window) is { } windowPeer)
        {
            Collect(windowPeer, root, parentInside: false, peers);
        }

        return peers;
    }

    /// <summary>
    /// Gets the automation ids UI Automation sees in the view (or a part of it), in tree order.
    /// </summary>
    /// <param name="below">The part to look in; the whole view when <see langword="null"/>.</param>
    /// <returns>The automation ids; peers without one are left out.</returns>
    public IReadOnlyList<string> AutomationIds(FrameworkElement? below = null)
        => AutomationPeers(below)
            .Select(x => x.GetAutomationId())
            .Where(x => !string.IsNullOrEmpty(x))
            .ToList();

    /// <summary>
    /// Takes a picture of the view as it is shown, on the window's background.
    /// </summary>
    /// <returns>The picture, at 96 dpi and the view's size.</returns>
    public BitmapSource Picture()
        => Picture(View);

    /// <summary>
    /// Takes a picture of a part of the view at the part's own size, on the window's background: all of it, also what
    /// is out of sight in a scroll viewer (a drawing's canvas, say).
    /// </summary>
    /// <param name="part">The view or an element inside it.</param>
    /// <returns>The picture, at 96 dpi and the part's size.</returns>
    /// <exception cref="ArgumentException">The part is not inside the view.</exception>
    public BitmapSource Picture(FrameworkElement part)
    {
        ArgumentNullException.ThrowIfNull(part);

        if (!ReferenceEquals(part, View) && !part.IsDescendantOf(View))
        {
            throw new ArgumentException("The part is not inside the view.", nameof(part));
        }

        Settle();

        var width = System.Math.Max(1, (int)System.Math.Ceiling(part.ActualWidth));
        var height = System.Math.Max(1, (int)System.Math.Ceiling(part.ActualHeight));
        var bounds = new Rect(0, 0, width, height);

        var drawing = new DrawingVisual();
        using (var context = drawing.RenderOpen())
        {
            if (Window.Background is { } background)
            {
                context.DrawRectangle(background, pen: null, bounds);
            }

            context.DrawRectangle(
                new VisualBrush(part)
                {
                    Viewbox = bounds,
                    ViewboxUnits = BrushMappingMode.Absolute,
                    Stretch = Stretch.None,
                    AlignmentX = AlignmentX.Left,
                    AlignmentY = AlignmentY.Top,
                },
                pen: null,
                bounds);
        }

        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(drawing);
        bitmap.Freeze();
        return bitmap;
    }

    /// <summary>
    /// Saves a picture of the view as a PNG file, to look at; the folder is made when it is missing.
    /// </summary>
    /// <param name="path">The file.</param>
    public void SavePicture(string path)
        => SavePicture(path, View);

    /// <summary>
    /// Saves a picture of a part of the view, at the part's own size, as a PNG file; the folder is made when it is
    /// missing.
    /// </summary>
    /// <param name="path">The file.</param>
    /// <param name="part">The view or an element inside it.</param>
    /// <exception cref="ArgumentException">The part is not inside the view.</exception>
    public void SavePicture(
        string path,
        FrameworkElement part)
    {
        ArgumentException.ThrowIfNullOrEmpty(path);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(Picture(part)));

        var folder = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        using var stream = File.Create(path);
        encoder.Save(stream);
    }

    /// <summary>
    /// Closes the window.
    /// </summary>
    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;
        Window.Close();
    }

    private static Window CreateWindow(OffScreenHostOptions options)
    {
        var window = new Window
        {
            Resources = CreateResources(options),
            Left = OffScreen,
            Top = OffScreen,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
            ResizeMode = ResizeMode.NoResize,
            FlowDirection = options.FlowDirection,
            SizeToContent = (options.Width, options.Height) switch
            {
                (null, null) => SizeToContent.WidthAndHeight,
                (null, _) => SizeToContent.Width,
                (_, null) => SizeToContent.Height,
                _ => SizeToContent.Manual,
            },
        };

        if (options.Width is { } width)
        {
            window.Width = width;
        }

        if (options.Height is { } height)
        {
            window.Height = height;
        }

        if (options.Culture is not null)
        {
            window.Language = XmlLanguage.GetLanguage(options.Culture.IetfLanguageTag);
        }

        if (options.ThemeBackground)
        {
            window.SetResourceReference(Control.BackgroundProperty, ThemeBackgroundKey);
        }

        return window;
    }

    private static ResourceDictionary CreateResources(
        OffScreenHostOptions options)
    {
        if (!string.Equals(options.ThemeBaseColor, "Light", StringComparison.Ordinal) &&
            !string.Equals(options.ThemeBaseColor, "Dark", StringComparison.Ordinal))
        {
            throw new ArgumentException($"The theme's base colour is Light or Dark, not '{options.ThemeBaseColor}'.", nameof(options));
        }

        var resources = new ResourceDictionary();
        var isFluent = options.Look == AtcLook.Fluent;

        if (options.IncludeAtcStyles)
        {
            Add(resources, ThemingStyles + (isFluent ? "Fluent/Controls.xaml" : "Controls.xaml"));
            Add(resources, ThemingStyles + "Bootstrap.xaml");
            Add(resources, ThemingStyles + "Icons.xaml");
            Add(resources, ThemingStyles + "Fonts.xaml");

            if (isFluent)
            {
                Add(resources, ThemingStyles + "Fluent/Sizes.xaml");
                Add(resources, ThemingStyles + "Fluent/Fonts.xaml");
            }
        }
        else
        {
            Add(resources, ThemingStyles + "Bootstrap.xaml");
        }

        Add(resources, $"{ThemingStyles}Themes/{options.ThemeBaseColor}.{options.ThemeAccent}.xaml");

        if (options.IncludeAtcStyles)
        {
            // The Fluent dictionary of each package merges its Controls.xaml, then the Fluent overrides of its controls.
            var styles = isFluent ? "Styles/Fluent.xaml" : "Styles/Controls.xaml";

            foreach (var assemblyName in AtcStyleAssemblies.Where(CanLoad))
            {
                Add(resources, $"pack://application:,,,/{assemblyName};component/{styles}");
            }
        }

        foreach (var source in options.ExtraResources)
        {
            resources.MergedDictionaries.Add(new ResourceDictionary { Source = source });
        }

        return resources;
    }

    private static void Add(
        ResourceDictionary resources,
        string source)
        => resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(source, UriKind.Absolute) });

    private static bool CanLoad(string assemblyName)
    {
        try
        {
            _ = Assembly.Load(assemblyName);
            return true;
        }
        catch (FileNotFoundException)
        {
            return false;
        }
        catch (FileLoadException)
        {
            return false;
        }
    }

    private static bool IsCalled(
        FrameworkElement element,
        string name)
        => string.Equals(element.Name, name, StringComparison.Ordinal) ||
           string.Equals(AutomationProperties.GetAutomationId(element), name, StringComparison.Ordinal);

    private static IEnumerable<DependencyObject> VisualDescendants(
        DependencyObject parent)
    {
        var count = VisualTreeHelper.GetChildrenCount(parent);

        for (var i = 0; i < count; i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            yield return child;

            foreach (var descendant in VisualDescendants(child))
            {
                yield return descendant;
            }
        }
    }

    private static IEnumerable<DependencyObject> LogicalDescendants(
        DependencyObject parent)
    {
        foreach (var child in LogicalTreeHelper.GetChildren(parent).OfType<DependencyObject>())
        {
            yield return child;

            foreach (var descendant in LogicalDescendants(child))
            {
                yield return descendant;
            }
        }
    }

    /// <summary>
    /// A peer of an element counts when the element is the root or inside it; an item's peer (which has no element of
    /// its own) counts when its list does.
    /// </summary>
    private static void Collect(
        AutomationPeer peer,
        Visual root,
        bool parentInside,
        List<AutomationPeer> peers)
    {
        var inside = peer is UIElementAutomationPeer { Owner: var owner }
            ? ReferenceEquals(owner, root) || root.IsAncestorOf(owner)
            : parentInside;

        if (inside)
        {
            peers.Add(peer);
        }

        foreach (var child in peer.GetChildren() ?? [])
        {
            Collect(child, root, inside, peers);
        }
    }
}