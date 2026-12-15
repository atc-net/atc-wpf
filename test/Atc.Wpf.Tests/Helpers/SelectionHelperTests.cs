namespace Atc.Wpf.Tests.Helpers;

/// <summary>
/// SelectionHelper.SelectedItems keeps a view model's list in step with a list box's or a data grid's selection, both
/// ways, and leaves a view model's list alone when the control moves on to another.
/// </summary>
public sealed class SelectionHelperTests
{
    [StaFact]
    public void The_selection_goes_into_the_list_and_out_again()
    {
        // Arrange
        var model = new Model();
        var listBox = CreateListBox(model);

        // Act
        listBox.SelectedItems.Add(model.Tiles[0]);
        listBox.SelectedItems.Add(model.Tiles[2]);
        listBox.SelectedItems.Remove(model.Tiles[0]);

        // Assert
        model.Selected.Should().Equal(model.Tiles[2]);
    }

    [StaFact]
    public void Changes_to_the_list_select_and_deselect_in_the_control()
    {
        // Arrange
        var model = new Model();
        var listBox = CreateListBox(model);

        // Act & Assert
        model.Selected.Add(model.Tiles[1]);
        model.Selected.Add(model.Tiles[2]);
        listBox.SelectedItems.Cast<Tile>().Should().BeEquivalentTo([model.Tiles[1], model.Tiles[2]]);

        model.Selected.Remove(model.Tiles[1]);
        listBox.SelectedItems.Cast<Tile>().Should().Equal(model.Tiles[2]);

        model.Selected.Clear();
        listBox.SelectedItems.Cast<object>().Should().BeEmpty();

        model.Selected.Add(new Tile("Not in the list"));
        listBox.SelectedItems.Cast<object>().Should().BeEmpty();
    }

    [StaFact]
    public void When_bound_the_control_selects_what_the_list_holds_also_before_its_items_come()
    {
        // Arrange
        var model = new Model();
        model.Selected.Add(model.Tiles[1]);
        var listBox = new ListBox { SelectionMode = SelectionMode.Extended };
        listBox.Items.Add(new Tile("Before"));
        listBox.SelectedIndex = 0;
        listBox.Items.Clear();

        // Act
        SelectionHelper.SetSelectedItems(listBox, model.Selected);
        listBox.ItemsSource = model.Tiles;

        // Assert
        listBox.SelectedItems.Cast<Tile>().Should().Equal(model.Tiles[1]);
        model.Selected.Should().Equal(model.Tiles[1]);
    }

    [StaFact]
    public void An_empty_list_clears_the_selection_the_control_had()
    {
        // Arrange
        var model = new Model();
        var listBox = new ListBox { SelectionMode = SelectionMode.Extended, ItemsSource = model.Tiles };
        listBox.SelectedItems.Add(model.Tiles[0]);

        // Act
        SelectionHelper.SetSelectedItems(listBox, model.Selected);

        // Assert
        listBox.SelectedItems.Cast<object>().Should().BeEmpty();
        model.Selected.Should().BeEmpty();
    }

    /// <summary>
    /// Another view model's list arrives with its own items: the old one keeps its selection, and the control shows each
    /// one's own, whichever of the two bindings WPF updates first.
    /// </summary>
    [StaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void A_new_data_context_leaves_the_old_view_models_list_alone(
        bool itemsSourceBoundFirst)
    {
        // Arrange
        var first = new Model();
        var second = new Model();
        second.Selected.Add(second.Tiles[1]);
        var listBox = new ListBox { SelectionMode = SelectionMode.Extended };

        if (itemsSourceBoundFirst)
        {
            listBox.SetBinding(ItemsControl.ItemsSourceProperty, nameof(Model.Tiles));
            listBox.SetBinding(SelectionHelper.SelectedItemsProperty, nameof(Model.Selected));
        }
        else
        {
            listBox.SetBinding(SelectionHelper.SelectedItemsProperty, nameof(Model.Selected));
            listBox.SetBinding(ItemsControl.ItemsSourceProperty, nameof(Model.Tiles));
        }

        var window = Show(listBox);

        try
        {
            SetDataContext(listBox, first);
            listBox.SelectedItems.Add(first.Tiles[0]);
            listBox.SelectedItems.Add(first.Tiles[2]);
            first.Selected.Should().Equal([first.Tiles[0], first.Tiles[2]], "the selection goes into the list");

            // Act & Assert
            SetDataContext(listBox, second);
            first.Selected.Should().Equal([first.Tiles[0], first.Tiles[2]], "a new data context leaves the old list alone");
            second.Selected.Should().Equal(second.Tiles[1]);
            listBox.SelectedItems.Cast<Tile>().Should().Equal(second.Tiles[1]);

            SetDataContext(listBox, first);
            second.Selected.Should().Equal(second.Tiles[1]);
            listBox.SelectedItems.Cast<Tile>().Should().BeEquivalentTo([first.Tiles[0], first.Tiles[2]]);

            SetDataContext(listBox, dataContext: null);
            first.Selected.Should().Equal([first.Tiles[0], first.Tiles[2]], "no data context leaves the list alone");
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void An_item_taken_out_of_the_items_leaves_the_list()
    {
        // Arrange
        var model = new Model();
        var listBox = CreateListBox(model);
        model.Selected.Add(model.Tiles[0]);
        model.Selected.Add(model.Tiles[1]);

        // Act
        model.Tiles.RemoveAt(0);

        // Assert
        model.Selected.Should().Equal(model.Tiles[0]);
        listBox.SelectedItems.Cast<Tile>().Should().Equal(model.Tiles[0]);
    }

    [StaFact]
    public void A_selection_change_from_a_combo_box_in_a_row_is_not_taken()
    {
        // Arrange
        var model = new Model();
        var listBox = CreateListBox(model);

        // Act
        listBox.RaiseEvent(new SelectionChangedEventArgs(Selector.SelectionChangedEvent, Array.Empty<object>(), new object[] { model.Tiles[0] })
        {
            Source = new ComboBox(),
        });

        // Assert
        model.Selected.Should().BeEmpty();
    }

    [StaFact]
    public void With_single_selection_the_control_selects_the_first_of_the_list_it_has()
    {
        // Arrange
        var model = new Model();
        model.Selected.Add(new Tile("Not in the list"));
        model.Selected.Add(model.Tiles[2]);
        model.Selected.Add(model.Tiles[0]);
        var listBox = new ListBox { SelectionMode = SelectionMode.Single, ItemsSource = model.Tiles };

        // Act
        SelectionHelper.SetSelectedItems(listBox, model.Selected);
        var shown = listBox.SelectedItem;
        listBox.SelectedItem = model.Tiles[1];

        // Assert
        shown.Should().Be(model.Tiles[2]);
        model.Selected.Should().Contain(model.Tiles[1]).And.NotContain(model.Tiles[2]);
    }

    [StaFact]
    public void A_data_grid_keeps_its_rows_in_step_and_never_the_new_row()
    {
        // Arrange
        var rows = new ObservableCollection<Row> { new() { Name = "A" }, new() { Name = "B" } };
        var selected = new ObservableCollection<Row>();
        var dataGrid = new DataGrid { ItemsSource = rows, CanUserAddRows = true, SelectionMode = DataGridSelectionMode.Extended };
        SelectionHelper.SetSelectedItems(dataGrid, selected);
        var window = Show(dataGrid);

        try
        {
            // Act
            dataGrid.SelectAll();
            var afterSelectAll = selected.ToList();
            selected.Remove(rows[0]);

            // Assert
            afterSelectAll.Should().Equal(rows);
            dataGrid.SelectedItems.Cast<object>().Should().NotContain(rows[0]);
            selected.Cast<object>().Should().NotContain(CollectionView.NewItemPlaceholder);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void A_list_changed_on_another_thread_is_selected_on_the_controls_thread()
    {
        // Arrange
        var model = new Model();
        var listBox = CreateListBox(model);

        // Act
        Task.Run(() => model.Selected.Add(model.Tiles[1]), TestContext.Current.CancellationToken).Wait(TestContext.Current.CancellationToken);
        var selected = DispatcherPump.Until(() => listBox.SelectedItems.Count == 1, TimeSpan.FromSeconds(5));

        // Assert
        selected.Should().BeTrue();
        listBox.SelectedItem.Should().Be(model.Tiles[1]);
    }

    [StaFact]
    public void A_list_that_cannot_change_is_followed_and_warned_about_once()
    {
        // Arrange
        var model = new Model();
        var listBox = new ListBox { SelectionMode = SelectionMode.Extended, ItemsSource = model.Tiles };
        using var trace = TraceCapture.Start();

        // Act
        SelectionHelper.SetSelectedItems(listBox, new ReadOnlyCollection<Tile>([model.Tiles[1]]));
        listBox.SelectedItems.Add(model.Tiles[0]);
        listBox.SelectedItems.Add(model.Tiles[2]);

        // Assert
        listBox.SelectedItems.Cast<object>().Should().HaveCount(3);
        trace.Count(nameof(SelectionHelper)).Should().Be(1);
    }

    /// <summary>
    /// A view model that lives on (a singleton, a tab's model) must not keep a closed view's list box alive.
    /// </summary>
    [StaFact]
    [SuppressMessage("Major Code Smell", "S1215:\"GC.Collect\" should not be called", Justification = "Forcing a collection is how the leak is detected.")]
    public void The_control_is_collected_while_the_view_models_list_lives_on()
    {
        // Arrange
        var model = new Model();

        // Act
        var control = BindAndForget(model);
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        // Assert
        control.IsAlive.Should().BeFalse();
        GC.KeepAlive(model);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference BindAndForget(Model model)
    {
        var listBox = CreateListBox(model);
        model.Selected.Add(model.Tiles[0]);
        return new WeakReference(listBox);
    }

    private static void SetDataContext(
        FrameworkElement element,
        object? dataContext)
    {
        element.DataContext = dataContext;
        DispatcherPump.For(TimeSpan.FromMilliseconds(30));
    }

    private static ListBox CreateListBox(Model model)
    {
        var listBox = new ListBox { SelectionMode = SelectionMode.Extended, ItemsSource = model.Tiles };
        SelectionHelper.SetSelectedItems(listBox, model.Selected);
        return listBox;
    }

    private static Window Show(FrameworkElement content)
    {
        var window = new Window
        {
            Content = content,
            Left = -10000,
            Top = -10000,
            Width = 300,
            Height = 200,
            ShowInTaskbar = false,
            ShowActivated = false,
            WindowStyle = WindowStyle.None,
        };
        window.Show();
        DispatcherPump.For(TimeSpan.FromMilliseconds(50));
        return window;
    }

    private sealed record Tile(string Name);

    private sealed class Row
    {
        public string Name { get; set; } = string.Empty;
    }

    private sealed class Model
    {
        public ObservableCollection<Tile> Tiles { get; } = [new("A"), new("B"), new("C")];

        public ObservableCollection<Tile> Selected { get; } = [];
    }
}