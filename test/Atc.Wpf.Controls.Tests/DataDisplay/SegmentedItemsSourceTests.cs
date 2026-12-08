namespace Atc.Wpf.Controls.Tests.DataDisplay;

public sealed class SegmentedItemsSourceTests : IDisposable
{
    private static readonly Geometry SignalIcon = Geometry.Parse("M4,20 L4,4 M4,4 L12,8 L4,12");

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void Segments_are_made_from_the_objects_with_each_member_path()
    {
        var sut = CreateBound(CreateCategories());

        Assert.Equal(3, sut.Items.Count);

        var signals = sut.Items[1];
        Assert.Equal("signals", signals.Key);
        Assert.Equal("Signals", signals.Content);
        Assert.Equal("Signals and lights", signals.ToolTip);
        Assert.Equal("Category_signals", AutomationProperties.GetAutomationId(signals));
        Assert.Same(sut.ItemsSource is IList list ? list[1] : null, signals.DataContext);

        var icon = Assert.IsType<Viewbox>(signals.Icon);
        var path = Assert.IsType<System.Windows.Shapes.Path>(icon.Child);
        Assert.Same(SignalIcon, path.Data);
        Assert.Equal(PenLineCap.Round, path.StrokeStartLineCap);

        Assert.Null(sut.Items[0].Icon);
    }

    [StaFact]
    public void An_image_icon_is_shown_as_an_image()
    {
        var image = BitmapSource.Create(2, 2, 96, 96, PixelFormats.Bgra32, palette: null, new byte[16], 8);
        var sut = new Segmented
        {
            KeyMemberPath = nameof(Category.Key),
            IconMemberPath = nameof(Category.Icon),
            ItemsSource = new[] { new Category("photo", "Photo", image) },
        };

        var shown = Assert.IsType<Image>(sut.Items[0].Icon);
        Assert.Same(image, shown.Source);
    }

    [StaFact]
    public void Without_member_paths_the_objects_are_the_text_and_the_key()
    {
        var sut = new Segmented { ItemsSource = new[] { "Day", "Week", "Month" } };

        sut.Items[2].PerformClick();

        Assert.Equal(["Day", "Week", "Month"], sut.Items.Select(x => x.Content));
        Assert.Equal("Month", sut.SelectedKey);
        Assert.Equal(["Month"], sut.SelectedKeys);
    }

    [StaFact]
    public void Keys_that_are_not_text_are_turned_into_text_without_the_culture()
    {
        var sut = new Segmented
        {
            KeyMemberPath = nameof(KeyValuePair<int, string>.Key),
            DisplayMemberPath = nameof(KeyValuePair<int, string>.Value),
            ItemsSource = new Dictionary<double, string> { [1.5] = "One and a half", [2] = "Two" },
        };

        Assert.Equal(["1.5", "2"], sut.Items.Select(x => x.Key), StringComparer.Ordinal);
    }

    [StaFact]
    public void A_SegmentedItem_in_the_source_is_used_as_it_is()
    {
        var own = new SegmentedItem { Key = "own", Content = "Own" };
        var sut = new Segmented { ItemsSource = new object[] { "Plain", own } };

        Assert.Same(own, sut.Items[1]);
        Assert.Null(own.DataContext);
        Assert.Equal("Plain", sut.Items[0].Content);
    }

    [StaFact]
    public void Adding_and_removing_objects_adds_and_removes_segments_and_keeps_the_others()
    {
        var categories = CreateCategories();
        var sut = CreateBound(categories);
        var signals = sut.Items[1];

        categories.Add(new Category("tracks", "Tracks", null));
        categories.RemoveAt(0);

        Assert.Equal(["signals", "trains", "tracks"], sut.Items.Select(x => x.Key), StringComparer.Ordinal);
        Assert.Same(signals, sut.Items[0]);
    }

    [StaFact]
    public void SelectedKey_selects_its_segment_and_follows_a_click()
    {
        var sut = CreateBound(CreateCategories());

        sut.SelectedKey = "signals";

        Assert.Equal(1, sut.SelectedIndex);
        Assert.True(sut.Items[1].IsSelected);
        Assert.Equal(["signals"], sut.SelectedKeys);

        sut.Items[2].PerformClick();

        Assert.Equal("trains", sut.SelectedKey);
    }

    [StaFact]
    public void A_bound_SelectedKey_is_written_back_when_a_segment_is_clicked()
    {
        var viewModel = new ToolboxTab(CreateCategories(), "all");
        var sut = new Segmented { DataContext = viewModel };
        BindRow(sut, itemsFirst: true);
        Pump();

        Assert.True(sut.Items[0].IsSelected);

        sut.Items[1].PerformClick();

        Assert.Equal("signals", viewModel.SelectedCategoryKey);
    }

    [StaFact]
    public void The_selected_segment_survives_a_refill_without_events()
    {
        var categories = CreateCategories();
        var sut = CreateBound(categories);
        sut.SelectedKey = "trains";
        var keyEvents = 0;
        var selectionEvents = 0;
        sut.SelectedKeysChanged += (_, _) => keyEvents++;
        sut.SelectionChanged += (_, _) => selectionEvents++;

        categories.Move(2, 0);
        sut.ItemsSource = new ObservableCollection<Category>(CreateCategories().Reverse());
        categories.Clear();

        Assert.Equal("trains", sut.SelectedKey);
        Assert.Equal(["trains"], sut.SelectedKeys);
        Assert.Equal(0, sut.SelectedIndex);
        Assert.True(sut.Items[0].IsSelected);
        Assert.Equal(0, keyEvents);
        Assert.Equal(0, selectionEvents);
    }

    [StaFact]
    public void A_key_that_is_not_there_yet_selects_its_segment_when_it_arrives()
    {
        var categories = CreateCategories();
        var sut = CreateBound(categories);

        sut.SelectedKey = "tracks";

        Assert.Equal(-1, sut.SelectedIndex);
        Assert.Equal("tracks", sut.SelectedKey);

        categories.Add(new Category("tracks", "Tracks", null));

        Assert.Equal(3, sut.SelectedIndex);
        Assert.True(sut.Items[3].IsSelected);
        Assert.Equal("tracks", sut.SelectedKey);
    }

    [StaFact]
    public void Removing_the_selected_object_drops_its_key()
    {
        var categories = CreateCategories();
        var sut = CreateBound(categories);
        sut.SelectedKey = "signals";

        categories.RemoveAt(1);

        Assert.Null(sut.SelectedKey);
        Assert.Empty(sut.SelectedKeys);
        Assert.Equal(-1, sut.SelectedIndex);
    }

    [StaFact]
    public void Removing_the_selected_object_drops_a_bound_key_once_the_bindings_have_settled()
    {
        var viewModel = new ToolboxTab(CreateCategories(), "signals");
        var sut = new Segmented { DataContext = viewModel };
        BindRow(sut, itemsFirst: true);
        Pump();

        viewModel.Categories.RemoveAt(1);

        Assert.DoesNotContain(sut.Items, x => x.IsSelected);
        Assert.Equal("signals", viewModel.SelectedCategoryKey);

        Pump();

        Assert.Null(viewModel.SelectedCategoryKey);
    }

    [StaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_DataContext_swap_keeps_each_view_models_key(bool itemsFirst)
    {
        var first = new ToolboxTab(CreateCategories(), "signals");
        var second = new ToolboxTab(
            new ObservableCollection<Category>
            {
                new("all", "All", null),
                new("wagons", "Wagons", null),
                new("stations", "Stations", null),
            },
            "stations");
        var sut = new Segmented { DataContext = first };
        BindRow(sut, itemsFirst);
        Pump();

        first.Writes = 0;
        sut.DataContext = second;
        Pump();

        Assert.Equal("signals", first.SelectedCategoryKey);
        Assert.Equal(0, first.Writes);
        Assert.Equal("stations", second.SelectedCategoryKey);
        Assert.Equal("stations", sut.SelectedKey);
        Assert.True(sut.Items[2].IsSelected);

        second.Writes = 0;
        sut.DataContext = first;
        Pump();

        Assert.Equal("stations", second.SelectedCategoryKey);
        Assert.Equal(0, second.Writes);
        Assert.Equal("signals", first.SelectedCategoryKey);
        Assert.True(sut.Items[1].IsSelected);
    }

    [StaFact]
    public void Multiple_mode_SelectedKey_adds_the_segment_and_follows_the_most_recent_toggle()
    {
        var sut = CreateBound(CreateCategories());
        sut.SelectionMode = SegmentedSelectionMode.Multiple;

        sut.SelectedKey = "signals";
        sut.Items[2].PerformClick();

        Assert.Equal(["signals", "trains"], sut.SelectedKeys);
        Assert.Equal("trains", sut.SelectedKey);

        sut.SelectedKey = null;

        Assert.Equal(["signals", "trains"], sut.SelectedKeys);
    }

    [StaFact]
    public void Member_paths_set_after_the_source_rebind_the_segments()
    {
        var sut = new Segmented { ItemsSource = CreateCategories() };
        sut.SelectedKey = "all";

        sut.KeyMemberPath = nameof(Category.Key);
        sut.DisplayMemberPath = nameof(Category.Text);

        Assert.Equal(["all", "signals", "trains"], sut.Items.Select(x => x.Key), StringComparer.Ordinal);
        Assert.Equal("Signals", sut.Items[1].Content);
    }

    [StaFact]
    public void A_changed_text_on_the_object_shows_at_once()
    {
        var categories = CreateCategories();
        var sut = CreateBound(categories);

        categories[1].Text = "Signale";

        Assert.Equal("Signale", sut.Items[1].Content);
        Assert.Equal("signals", sut.Items[1].Key);
    }

    [StaFact]
    public void Icon_only_keeps_a_tooltip_from_the_member_path()
    {
        var categories = CreateCategories();
        categories[1].Title = null;
        var sut = CreateBound(categories);

        sut.IconOnly = true;
        categories[1].Title = "Signals and lights";

        Assert.True(BindingOperations.IsDataBound(sut.Items[1], FrameworkElement.ToolTipProperty));
        Assert.Equal("Signals and lights", sut.Items[1].ToolTip);
    }

    [StaFact]
    public void An_item_template_shows_the_object_and_the_display_member_names_it()
    {
        var template = new DataTemplate();
        var sut = new Segmented
        {
            DisplayMemberPath = nameof(Category.Text),
            ItemTemplate = template,
            ItemsSource = CreateCategories(),
        };

        var signals = sut.Items[1];

        Assert.IsType<Category>(signals.Content);
        Assert.Same(template, signals.ContentTemplate);
        Assert.Equal("Signals", AutomationProperties.GetName(signals));
        Assert.Equal("Signals", signals.Key);
    }

    [StaFact]
    public void Setting_ItemsSource_while_Items_has_segments_throws()
    {
        var sut = new Segmented();
        sut.Items.Add(new SegmentedItem { Content = "Written" });

        Assert.Throws<InvalidOperationException>(() => sut.ItemsSource = new[] { "From data" });
    }

    [StaFact]
    public void Changing_Items_while_ItemsSource_is_used_throws()
    {
        var sut = new Segmented { ItemsSource = new[] { "From data" } };

        Assert.Throws<InvalidOperationException>(() => sut.Items.Add(new SegmentedItem { Content = "Written" }));
    }

    [StaFact]
    public void Clearing_ItemsSource_removes_its_segments()
    {
        var sut = CreateBound(CreateCategories());

        sut.ItemsSource = null;

        Assert.Empty(sut.Items);
        sut.Items.Add(new SegmentedItem { Content = "Written" });
        Assert.Single(sut.Items);
    }

    private static ObservableCollection<Category> CreateCategories()
        =>
        [
            new("all", "All", null),
            new("signals", "Signals", SignalIcon) { Title = "Signals and lights" },
            new("trains", "Trains", null),
        ];

    private static Segmented CreateBound(IEnumerable categories)
        => new()
        {
            KeyMemberPath = nameof(Category.Key),
            DisplayMemberPath = nameof(Category.Text),
            IconMemberPath = nameof(Category.Icon),
            ToolTipMemberPath = nameof(Category.Title),
            AutomationIdMemberPath = nameof(Category.AutomationId),
            ItemsSource = categories,
        };

    private static void BindRow(
        Segmented sut,
        bool itemsFirst)
    {
        sut.KeyMemberPath = nameof(Category.Key);
        sut.DisplayMemberPath = nameof(Category.Text);

        if (itemsFirst)
        {
            BindingOperations.SetBinding(sut, Segmented.ItemsSourceProperty, new Binding(nameof(ToolboxTab.Categories)));
            BindingOperations.SetBinding(sut, Segmented.SelectedKeyProperty, new Binding(nameof(ToolboxTab.SelectedCategoryKey)));
        }
        else
        {
            BindingOperations.SetBinding(sut, Segmented.SelectedKeyProperty, new Binding(nameof(ToolboxTab.SelectedCategoryKey)));
            BindingOperations.SetBinding(sut, Segmented.ItemsSourceProperty, new Binding(nameof(ToolboxTab.Categories)));
        }
    }

    private static void Pump()
    {
        var frame = new DispatcherFrame();
        _ = Dispatcher.CurrentDispatcher.BeginInvoke(
            DispatcherPriority.Background,
            () => frame.Continue = false);
        Dispatcher.PushFrame(frame);
    }

    private sealed class Category : INotifyPropertyChanged
    {
        private string text;
        private string? title;

        public Category(
            string key,
            string text,
            object? icon)
        {
            Key = key;
            this.text = text;
            Icon = icon;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public string Key { get; }

        public object? Icon { get; }

        public string AutomationId => "Category_" + Key;

        public string Text
        {
            get => text;
            set
            {
                text = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Text)));
            }
        }

        public string? Title
        {
            get => title;
            set
            {
                title = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Title)));
            }
        }
    }

    private sealed class ToolboxTab
    {
        private string? selectedCategoryKey;

        public ToolboxTab(
            ObservableCollection<Category> categories,
            string? selectedCategoryKey)
        {
            Categories = categories;
            this.selectedCategoryKey = selectedCategoryKey;
        }

        public ObservableCollection<Category> Categories { get; }

        public int Writes { get; set; }

        public string? SelectedCategoryKey
        {
            get => selectedCategoryKey;
            set
            {
                Writes++;
                selectedCategoryKey = value;
            }
        }
    }
}