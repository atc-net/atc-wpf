namespace Atc.Wpf.Sample.SamplesWpfComponents.Layers;

/// <summary>
/// The owner of the sample's layers: it keeps them (bottom first), puts every change from the panel on its undo stack,
/// hands the layers back to the panel and draws them.
/// </summary>
public sealed class LayersPanelDemoViewModel : ViewModelBase
{
    public const string LabelsKey = "Labels";
    public const string RectanglesKey = "Rectangles";
    public const string CirclesKey = "Circles";

    private static readonly Brush[] Palette =
    [
        Frozen(0x59, 0xA1, 0x4F),
        Frozen(0x4E, 0x79, 0xA7),
        Frozen(0xF2, 0x8E, 0x2B),
        Frozen(0xE1, 0x57, 0x59),
        Frozen(0x76, 0xB7, 0xB2),
        Frozen(0xED, 0xC9, 0x48),
        Frozen(0xB0, 0x7A, 0xA1),
    ];

    private readonly Stack<List<LayersPanelLayer>> undo = new();
    private List<LayersPanelLayer> model;
    private int added;

    public LayersPanelDemoViewModel()
    {
        LayersPanel = new LayersPanelViewModel
        {
            Features = LayersPanelFeatures.All,
            Switches = [new LayerSwitch(LabelsKey, IconTogglePresets.Text)],
            ContentSwitches =
            [
                new LayerSwitch(RectanglesKey, Preset(ShapeIcons.Rectangle, "Rectangles")),
                new LayerSwitch(CirclesKey, Preset(ShapeIcons.Circle, "Circles")),
            ],
            FormatElevation = x => x.ToString("0.0", CultureInfo.CurrentCulture) + " m",
        };

        model =
        [
            new LayersPanelLayer("ground", "Ground", Elevation: 0, SwitchesOn: Keys(LabelsKey), Tag: Palette[0]),
            new LayersPanelLayer("walls", "Walls", Elevation: 1.2, SwitchesOn: Keys(LabelsKey), Tag: Palette[1]),
            new LayersPanelLayer("furniture", "Furniture", Elevation: 2.4, HiddenContent: Keys(CirclesKey), Tag: Palette[2]),
            new LayersPanelLayer("roof", "Roof", IsShown: false, IsLocked: true, Elevation: 3.6, Tag: Palette[3]),
        ];

        LayersPanel.LayersChanged += OnLayersChanged;
        LayersPanel.LayersReordered += OnLayersReordered;
        ShowModel();
    }

    public LayersPanelViewModel LayersPanel { get; }

    public ObservableCollection<SampleDrawingLayer> Drawing { get; } = [];

    public ObservableCollection<string> Events { get; } = [];

    public IRelayCommand UndoCommand
        => field ??= new RelayCommand(Undo, () => undo.Count > 0);

    public IRelayCommand AddLayerCommand
        => field ??= new RelayCommand(AddLayer);

    public bool HasRename
    {
        get => Has(LayersPanelFeatures.Rename);
        set => Set(LayersPanelFeatures.Rename, value);
    }

    public bool HasLock
    {
        get => Has(LayersPanelFeatures.Lock);
        set => Set(LayersPanelFeatures.Lock, value);
    }

    public bool HasElevation
    {
        get => Has(LayersPanelFeatures.Elevation);
        set => Set(LayersPanelFeatures.Elevation, value);
    }

    public bool HasEditElevation
    {
        get => Has(LayersPanelFeatures.EditElevation);
        set => Set(LayersPanelFeatures.EditElevation, value);
    }

    public bool HasReorder
    {
        get => Has(LayersPanelFeatures.Reorder);
        set => Set(LayersPanelFeatures.Reorder, value);
    }

    public bool HasSwitches
    {
        get => Has(LayersPanelFeatures.Switches);
        set => Set(LayersPanelFeatures.Switches, value);
    }

    public bool HasContent
    {
        get => Has(LayersPanelFeatures.Content);
        set => Set(LayersPanelFeatures.Content, value);
    }

    private static Brush Frozen(
        byte r,
        byte g,
        byte b)
    {
        var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
        brush.Freeze();
        return brush;
    }

    private static IReadOnlySet<string> Keys(params string[] keys)
        => new HashSet<string>(keys, StringComparer.Ordinal);

    // A content switch: the shape when it is shown, the shape struck through when it is hidden.
    private static IconTogglePreset Preset(
        Geometry icon,
        string what)
    {
        var off = new GeometryGroup();
        off.Children.Add(icon);
        off.Children.Add(Geometry.Parse("M3,3 L21,21"));
        off.Freeze();

        return new IconTogglePreset(
            icon,
            off,
            () => what + " shown",
            () => what + " hidden",
            IconBrushes.On,
            IconBrushes.Off);
    }

    private static string Describe(
        LayersPanelLayer before,
        LayersPanelLayer after)
    {
        if (!string.Equals(before.Name, after.Name, StringComparison.Ordinal))
        {
            return $"Renamed {before.Name} to {after.Name}";
        }

        if (before.IsShown != after.IsShown)
        {
            return (after.IsShown ? "Showed " : "Hid ") + after.Name;
        }

        if (before.IsLocked != after.IsLocked)
        {
            return (after.IsLocked ? "Locked " : "Unlocked ") + after.Name;
        }

        if (System.Math.Abs(before.Elevation - after.Elevation) > 1e-9)
        {
            return string.Create(CultureInfo.CurrentCulture, $"Raised {after.Name} to {after.Elevation:0.0} m");
        }

        return "Changed the switches of " + after.Name;
    }

    private bool Has(LayersPanelFeatures feature)
        => LayersPanel.Features.HasFlag(feature);

    private void Set(
        LayersPanelFeatures feature,
        bool isOn,
        [CallerMemberName] string? propertyName = null)
    {
        LayersPanel.Features = isOn
            ? LayersPanel.Features | feature
            : LayersPanel.Features & ~feature;
        RaisePropertyChanged(propertyName);
    }

    // One change from the panel is one undo step: the owner applies it to its own layers and hands them back.
    private void OnLayersChanged(
        object? sender,
        LayersPanelEventArgs e)
    {
        Remember();

        foreach (var layer in e.Layers)
        {
            var at = model.FindIndex(x => string.Equals(x.Id, layer.Id, StringComparison.Ordinal));

            if (at < 0)
            {
                continue;
            }

            if (e.Layers.Count == 1)
            {
                Log(Describe(model[at], layer));
            }

            model[at] = layer;
        }

        if (e.Layers.Count > 1)
        {
            Log((e.Layers[0].IsShown ? "Showed " : "Hid ") + string.Join(", ", e.Layers.Select(x => x.Name)));
        }

        ShowModel();
    }

    private void OnLayersReordered(
        object? sender,
        LayersPanelEventArgs e)
    {
        Remember();
        model = e.Layers.ToList();
        Log("Order, bottom first: " + string.Join(", ", model.Select(x => x.Name)));
        ShowModel();
    }

    private void Undo()
    {
        if (undo.Count == 0)
        {
            return;
        }

        model = undo.Pop();
        Log("Undo");
        ShowModel();
    }

    // A new layer on top, its name ready to type over.
    private void AddLayer()
    {
        Remember();
        added++;
        var id = string.Create(CultureInfo.InvariantCulture, $"new{added}");
        var top = model.Count == 0 ? 0 : model.Max(x => x.Elevation) + 1.2;
        model.Add(new LayersPanelLayer(
            id,
            string.Create(CultureInfo.CurrentCulture, $"Layer {model.Count + 1}"),
            Elevation: top,
            Tag: Palette[(model.Count + added) % Palette.Length]));
        Log("Added a layer");
        ShowModel();

        var row = LayersPanel.Layers.First(x => string.Equals(x.Id, id, StringComparison.Ordinal));
        LayersPanel.SelectedLayer = row;

        if (LayersPanel.HasRename && LayersPanel.AskName is null)
        {
            row.BeginRename();
        }
    }

    private void Remember()
    {
        undo.Push(model.ToList());
        UndoCommand.RaiseCanExecuteChanged();
    }

    private void Log(string text)
        => Events.Insert(0, text);

    private void ShowModel()
    {
        LayersPanel.Show(model);
        Drawing.Clear();

        for (var i = 0; i < model.Count; i++)
        {
            Drawing.Add(new SampleDrawingLayer(model[i], i));
        }

        UndoCommand.RaiseCanExecuteChanged();
    }
}