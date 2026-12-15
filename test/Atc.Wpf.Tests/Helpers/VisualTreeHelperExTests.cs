namespace Atc.Wpf.Tests.Helpers;

/// <summary>
/// Atc.Wpf has two FindChild methods: the helper by type, and the extension by type and, when given, name. Without a
/// name they are the same search.
/// </summary>
public sealed class VisualTreeHelperExTests
{
    [StaFact]
    public void FindChild_and_the_extension_without_a_name_find_the_same_first_descendant_depth_first()
    {
        // Arrange
        var (root, inner, _) = Tree();

        // Act
        var byHelper = VisualTreeHelperEx.FindChild<TextBlock>(root);
        var byExtension = root.FindChild<TextBlock>();

        // Assert
        Assert.Same(inner, byHelper);
        Assert.Same(inner, byExtension);
    }

    [StaFact]
    public void The_extension_finds_a_descendant_by_its_name()
    {
        // Arrange
        var (root, _, second) = Tree();

        // Act
        var found = root.FindChild<TextBlock>("Second");

        // Assert
        Assert.Same(second, found);
    }

    [StaFact]
    public void Neither_returns_the_element_searched_from()
    {
        // Arrange
        var alone = new TextBlock();

        // Act & Assert
        Assert.Null(VisualTreeHelperEx.FindChild<TextBlock>(alone));
        Assert.Null(alone.FindChild<TextBlock>());
    }

    [StaFact]
    public void The_helper_refuses_null_while_the_extension_finds_nothing()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => VisualTreeHelperEx.FindChild<TextBlock>(null!));
        Assert.Null(((DependencyObject?)null).FindChild<TextBlock>());
    }

    private static (StackPanel Root, TextBlock Inner, TextBlock Second) Tree()
    {
        var inner = new TextBlock { Name = "Inner" };
        var second = new TextBlock { Name = "Second" };
        var root = new StackPanel();
        root.Children.Add(new Border { Child = inner });
        root.Children.Add(second);
        return (root, inner, second);
    }
}