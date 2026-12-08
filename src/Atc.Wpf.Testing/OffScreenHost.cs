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
        window.Content = view;
        window.Show();

        var host = new OffScreenHost(window, view);
        host.Settle();
        return host;
    }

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
    {
        Settle();

        var width = System.Math.Max(1, (int)System.Math.Ceiling(View.ActualWidth));
        var height = System.Math.Max(1, (int)System.Math.Ceiling(View.ActualHeight));
        var bounds = new Rect(0, 0, width, height);

        var drawing = new DrawingVisual();
        using (var context = drawing.RenderOpen())
        {
            if (Window.Background is { } background)
            {
                context.DrawRectangle(background, pen: null, bounds);
            }

            context.DrawRectangle(
                new VisualBrush(View)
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
    {
        ArgumentException.ThrowIfNullOrEmpty(path);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(Picture()));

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
            Left = -20000,
            Top = -20000,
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

        if (options.IncludeAtcStyles)
        {
            Add(resources, ThemingStyles + "Controls.xaml");
            Add(resources, ThemingStyles + "Bootstrap.xaml");
            Add(resources, ThemingStyles + "Icons.xaml");
            Add(resources, ThemingStyles + "Fonts.xaml");
        }
        else
        {
            Add(resources, ThemingStyles + "Bootstrap.xaml");
        }

        Add(resources, $"{ThemingStyles}Themes/{options.ThemeBaseColor}.{options.ThemeAccent}.xaml");

        if (options.IncludeAtcStyles)
        {
            foreach (var assemblyName in AtcStyleAssemblies.Where(CanLoad))
            {
                Add(resources, $"pack://application:,,,/{assemblyName};component/Styles/Controls.xaml");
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

    // A peer of an element counts when the element is the root or inside it; an item's peer (which has no element of
    // its own) counts when its list does.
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