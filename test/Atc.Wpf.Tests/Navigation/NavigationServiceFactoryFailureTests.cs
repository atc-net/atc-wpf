namespace Atc.Wpf.Tests.Navigation;

/// <summary>
/// A view model factory (a DI container) can throw or return nothing; the navigation must then leave everything as it
/// was: the page that was current stays current, is not told it was left, and the history doesn't move. The view models
/// here are not kept, so back and forward ask the factory again.
/// </summary>
public sealed class NavigationServiceFactoryFailureTests
{
    private readonly NavigationService sut;
    private bool factoryFails;
    private bool factoryReturnsNull;

    public NavigationServiceFactoryFailureTests()
        => sut = new NavigationService(Create) { KeepAliveByDefault = false };

    [Fact]
    public void NavigateTo_FactoryThrows_KeepsTheCurrentPageAndTheHistory()
    {
        // Arrange
        sut.NavigateTo<SimpleViewModel>();
        sut.NavigateTo<AwareViewModel>();
        var current = Assert.IsType<AwareViewModel>(sut.CurrentViewModel);
        factoryFails = true;

        // Act
        var exception = Record.Exception(() => sut.NavigateTo<SimpleViewModel>());

        // Assert
        Assert.IsType<InvalidOperationException>(exception);
        Assert.Same(current, sut.CurrentViewModel);
        Assert.False(current.NavigatedFromCalled);
        Assert.True(sut.CanGoBack);
        Assert.False(sut.CanGoForward);

        factoryFails = false;
        Assert.True(sut.GoBack());
        Assert.IsType<SimpleViewModel>(sut.CurrentViewModel);
        Assert.False(sut.CanGoBack);
    }

    [Fact]
    public void GoBack_FactoryThrows_KeepsTheCurrentPageAndTheHistory()
    {
        // Arrange
        sut.NavigateTo<SimpleViewModel>();
        sut.NavigateTo<AwareViewModel>();
        var current = Assert.IsType<AwareViewModel>(sut.CurrentViewModel);
        factoryFails = true;

        // Act
        var exception = Record.Exception(() => sut.GoBack());

        // Assert
        Assert.IsType<InvalidOperationException>(exception);
        Assert.Same(current, sut.CurrentViewModel);
        Assert.False(current.NavigatedFromCalled);
        Assert.True(sut.CanGoBack);
        Assert.False(sut.CanGoForward);
    }

    [Fact]
    public void GoForward_FactoryThrows_KeepsTheCurrentPageAndTheHistory()
    {
        // Arrange
        sut.NavigateTo<AwareViewModel>();
        sut.NavigateTo<SimpleViewModel>();
        sut.GoBack();
        var current = Assert.IsType<AwareViewModel>(sut.CurrentViewModel);
        factoryFails = true;

        // Act
        var exception = Record.Exception(() => sut.GoForward());

        // Assert
        Assert.IsType<InvalidOperationException>(exception);
        Assert.Same(current, sut.CurrentViewModel);
        Assert.False(current.NavigatedFromCalled);
        Assert.False(sut.CanGoBack);
        Assert.True(sut.CanGoForward);
    }

    [Fact]
    public void NavigateTo_FactoryReturnsNull_ThrowsAndKeepsTheCurrentPage()
    {
        // Arrange
        sut.NavigateTo<AwareViewModel>();
        var current = Assert.IsType<AwareViewModel>(sut.CurrentViewModel);
        factoryReturnsNull = true;

        // Act
        var exception = Record.Exception(() => sut.NavigateTo<SimpleViewModel>());

        // Assert
        Assert.IsType<InvalidOperationException>(exception);
        Assert.Same(current, sut.CurrentViewModel);
        Assert.False(current.NavigatedFromCalled);
        Assert.False(sut.CanGoBack);
    }

    [Fact]
    public void GoBack_ToAKeptViewModel_DoesNotAskTheFactory()
    {
        // Arrange
        var keepingSut = new NavigationService(Create);
        keepingSut.NavigateTo<SimpleViewModel>();
        var kept = keepingSut.CurrentViewModel;
        keepingSut.NavigateTo<AwareViewModel>();
        factoryFails = true;

        // Act
        var result = keepingSut.GoBack();

        // Assert
        Assert.True(result);
        Assert.Same(kept, keepingSut.CurrentViewModel);
    }

    private object Create(Type type)
    {
        if (factoryFails)
        {
            throw new InvalidOperationException("The container could not make the view model.");
        }

        return factoryReturnsNull
            ? null!
            : Activator.CreateInstance(type)!;
    }
}