namespace Atc.Wpf.Controls.Tests.Progressing;

public sealed class SkeletonTests
{
    [StaFact]
    public void NotLoading_ShowsTheContent()
    {
        // Arrange
        var content = new TextBlock { Text = "Loaded" };
        var placeholder = new Border();
        var sut = new Skeleton { Content = content, LoadingContent = placeholder };

        // Act
        using var host = OffScreenHost.Show(sut);

        // Assert
        Assert.True(content.IsVisible);
        Assert.False(placeholder.IsVisible);
    }

    [StaFact]
    public void Loading_ShowsTheLoadingContentInsteadOfTheContent()
    {
        // Arrange
        var content = new TextBlock { Text = "Loaded" };
        var placeholder = new Border();
        var sut = new Skeleton { Content = content, LoadingContent = placeholder };
        using var host = OffScreenHost.Show(sut);

        // Act
        sut.IsLoading = true;
        host.Settle();

        // Assert
        Assert.False(content.IsVisible);
        Assert.True(placeholder.IsVisible);
    }

    [StaFact]
    public void LoadingDone_ShowsTheContentAgain()
    {
        // Arrange
        var content = new TextBlock { Text = "Loaded" };
        var placeholder = new Border();
        var sut = new Skeleton { Content = content, LoadingContent = placeholder, IsLoading = true };
        using var host = OffScreenHost.Show(sut);

        // Act
        sut.IsLoading = false;
        host.Settle();

        // Assert
        Assert.True(content.IsVisible);
        Assert.False(placeholder.IsVisible);
    }

    /// <summary>
    /// The readme's second example: a LoadingContentTemplate without LoadingContent.
    /// </summary>
    [StaFact]
    public void Loading_WithATemplateAndNoLoadingContent_ShowsTheTemplate()
    {
        // Arrange
        var sut = new Skeleton
        {
            Content = new TextBlock { Text = "Loaded" },
            LoadingContentTemplate = new DataTemplate { VisualTree = new FrameworkElementFactory(typeof(SkeletonElement)) },
            IsLoading = true,
        };

        // Act
        using var host = OffScreenHost.Show(sut);

        // Assert
        Assert.True(Assert.Single(sut.FindChildren<SkeletonElement>(forceUsingTheVisualTreeHelper: true)).IsVisible);
    }

    [StaFact]
    public void Loading_TheContentCanNotTakeTheKeyboardFocus()
    {
        // Arrange
        var box = new TextBox();
        var sut = new Skeleton { Content = box, LoadingContent = new Border(), IsLoading = true };
        using var host = OffScreenHost.Show(sut);

        // Act
        var focused = box.Focus();

        // Assert
        Assert.False(focused);
        Assert.False(sut.Focusable);
        Assert.False(sut.IsTabStop);
    }
}