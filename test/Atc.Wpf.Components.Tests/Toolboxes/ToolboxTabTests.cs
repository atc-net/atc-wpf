namespace Atc.Wpf.Components.Tests.Toolboxes;

/// <summary>
/// <see cref="ToolboxTab"/> filters its items by text and category, offers only the categories with items, groups
/// by group name and follows changes to its items.
/// </summary>
[Collection(nameof(PackResourceTestGroup))]
public sealed class ToolboxTabTests
{
    [StaFact]
    public void The_filter_matches_the_title_or_the_automation_id_ignoring_case()
    {
        var tab = ToolboxTestItems.ShapesTab();

        tab.ApplyFilter("TRI");
        Assert.Equal(["Triangle"], Shown(tab));
        Assert.Equal(1, tab.ShownCount);

        tab.ApplyFilter("shape_arr");
        Assert.Equal(["Arrow"], Shown(tab));

        tab.ApplyFilter("  ");
        Assert.Equal(4, tab.ShownCount);
    }

    [StaFact]
    public void A_tab_can_match_by_its_own_rule()
    {
        var tab = new ToolboxTab(
            "Shapes",
            "Shapes",
            ShapeIcons.Circle,
            [ToolboxTestItems.Square, ToolboxTestItems.Circle],
            matches: (item, text) => item.ToolTip?.StartsWith(text, StringComparison.Ordinal) == true);

        tab.ApplyFilter("Circle s");

        Assert.Equal(["Circle"], Shown(tab));
    }

    [StaFact]
    public void Only_categories_with_items_are_offered_after_the_all_choice()
    {
        var tab = ToolboxTestItems.ShapesTab();

        Assert.True(tab.HasCategories);
        Assert.Equal(["Straight", "Round"], tab.Categories.Select(x => x.Key), StringComparer.Ordinal);
        Assert.Equal([ToolboxTab.AllCategoryKey, "Straight", "Round"], tab.CategoryChoices.Select(x => x.Key), StringComparer.Ordinal);
        Assert.Equal(Atc.Wpf.Resources.Word.All, tab.CategoryChoices[0].DisplayText);
        Assert.Null(tab.CategoryChoices[0].Icon);
        Assert.Equal("ToolboxCategory_Round", tab.CategoryChoices[2].AutomationId);
    }

    [StaFact]
    public void A_category_and_the_filter_narrow_the_list_together()
    {
        var tab = ToolboxTestItems.ShapesTab();

        tab.SelectedCategoryKey = "Straight";
        Assert.Equal(["Square", "Triangle", "Arrow"], Shown(tab));

        tab.ApplyFilter("a");
        Assert.Equal(["Square", "Triangle", "Arrow"], Shown(tab));

        tab.ApplyFilter("ar");
        Assert.Equal(["Square", "Arrow"], Shown(tab));

        tab.SelectedCategoryKey = "Round";
        Assert.Empty(Shown(tab));
        Assert.Equal(0, tab.ShownCount);
    }

    [StaFact]
    public void A_key_the_tab_does_not_offer_means_all()
    {
        var tab = ToolboxTestItems.ShapesTab();
        tab.SelectedCategoryKey = "Round";

        // Curly has no items, so it is not offered.
        tab.SelectedCategoryKey = "Curly";
        Assert.Equal(ToolboxTab.AllCategoryKey, tab.SelectedCategoryKey);

        tab.SelectedCategoryKey = "Round";
        tab.SelectedCategoryKey = null!;
        Assert.Equal(ToolboxTab.AllCategoryKey, tab.SelectedCategoryKey);
        Assert.Equal(4, tab.ShownCount);
    }

    [StaFact]
    public void Fewer_than_two_categories_with_items_offer_none()
    {
        var tab = new ToolboxTab(
            "Shapes",
            "Shapes",
            ShapeIcons.Circle,
            [ToolboxTestItems.Square, ToolboxTestItems.Triangle],
            categories: [ToolboxTestItems.Straight, ToolboxTestItems.Round],
            categoryOf: x => (x as ToolboxTestItems.ShapeItem)?.Kind);

        Assert.False(tab.HasCategories);
        Assert.Empty(tab.Categories);
        Assert.Empty(tab.CategoryChoices);

        // A round item makes two.
        var changes = new List<string?>();
        tab.PropertyChanged += (_, e) => changes.Add(e.PropertyName);
        tab.Items.Add(ToolboxTestItems.Circle);

        Assert.True(tab.HasCategories);
        Assert.Contains(nameof(ToolboxTab.CategoryChoices), changes, StringComparer.Ordinal);
        Assert.Contains(nameof(ToolboxTab.HasCategories), changes, StringComparer.Ordinal);
        Assert.Contains(nameof(ToolboxTab.ShownCount), changes, StringComparer.Ordinal);
    }

    [StaFact]
    public void A_chosen_category_whose_items_go_falls_back_to_all()
    {
        var tab = ToolboxTestItems.ShapesTab();
        tab.SelectedCategoryKey = "Round";

        tab.Items.Remove(ToolboxTestItems.Circle);

        Assert.False(tab.HasCategories);
        Assert.Equal(ToolboxTab.AllCategoryKey, tab.SelectedCategoryKey);
        Assert.Equal(3, tab.ShownCount);
    }

    [StaFact]
    public void Items_are_grouped_only_when_one_has_a_group_name()
    {
        var shapes = ToolboxTestItems.ShapesTab();
        Assert.Equal(["Basic", "Arrows"], shapes.ItemsView.Groups!.Cast<CollectionViewGroup>().Select(x => (string)x.Name), StringComparer.Ordinal);

        var text = ToolboxTestItems.TextTab();
        Assert.Empty(text.ItemsView.GroupDescriptions);

        text.Items.Add(new ToolboxTestItems.ShapeItem("Box", "Frames", kind: null));
        Assert.Single(text.ItemsView.GroupDescriptions);

        text.Items.RemoveAt(2);
        Assert.Empty(text.ItemsView.GroupDescriptions);
    }

    [StaFact]
    public void A_language_switch_names_the_all_choice_anew_and_keeps_the_chosen_category()
    {
        var tab = ToolboxTestItems.ShapesTab();
        tab.SelectedCategoryKey = "Round";
        var uiCulture = Atc.Wpf.Translation.CultureManager.UiCulture;

        try
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = new CultureInfo("da-DK");

            Assert.Equal("Alle", tab.CategoryChoices[0].DisplayText);
            Assert.Equal("Round", tab.SelectedCategoryKey);
        }
        finally
        {
            Atc.Wpf.Translation.CultureManager.UiCulture = uiCulture;
        }
    }

    [StaFact]
    public void A_tab_is_described_by_its_key()
    {
        var tab = ToolboxTestItems.ShapesTab();

        Assert.Equal("ToolboxTab_Shapes", tab.AutomationId);
        Assert.Throws<ArgumentNullException>(() => new ToolboxTab(
            "Shapes",
            "Shapes",
            ShapeIcons.Circle,
            [],
            categories: [ToolboxTestItems.Round]));
        Assert.Throws<ArgumentException>(() => new ToolboxTab(" ", "Shapes", ShapeIcons.Circle, []));
    }

    [Fact]
    public void A_category_shows_its_text_or_else_its_title()
    {
        Assert.Equal("~", ToolboxTestItems.Curly.DisplayText);
        Assert.Equal("Round shapes", ToolboxTestItems.Round.DisplayText);
        Assert.Throws<ArgumentException>(() => new ToolboxCategory(string.Empty, "Empty"));
    }

    [StaFact]
    public void A_category_shows_its_picture_before_its_line_icon()
    {
        var flag = CountryFlags.Get("DE")!;

        var signals = new ToolboxCategory("DB", "Deutsche Bahn", image: flag);
        var both = new ToolboxCategory("Both", "Both", ShapeIcons.Circle, image: flag);

        Assert.Same(flag, signals.Image);
        Assert.Null(signals.Icon);
        Assert.Same(flag, signals.DisplayIcon);
        Assert.Same(flag, both.DisplayIcon);
        Assert.Same(ShapeIcons.Circle, ToolboxTestItems.Round.DisplayIcon);
        Assert.Null(ToolboxTestItems.Curly.DisplayIcon);
    }

    private static List<string> Shown(ToolboxTab tab)
        => tab.ItemsView.Cast<IToolboxItem>().Select(x => x.Title).ToList();
}