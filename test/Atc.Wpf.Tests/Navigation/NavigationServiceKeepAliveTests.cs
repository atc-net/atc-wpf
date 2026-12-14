namespace Atc.Wpf.Tests.Navigation;

/// <summary>
/// A view model the user leaves is kept by its history entry: back, forward and a navigation to the same page show the
/// same instance again. One that is not kept is made anew, and the service releases a view model once nothing holds it.
/// </summary>
public sealed class NavigationServiceKeepAliveTests
{
    private readonly Dictionary<Type, int> created = [];
    private readonly Dictionary<Type, object> singletons = [];
    private readonly NavigationService sut;

    public NavigationServiceKeepAliveTests()
        => sut = new NavigationService(Create);

    [Fact]
    public void GoBackAndForward_ShowTheSameInstances_MadeOnce()
    {
        // Arrange
        sut.NavigateTo<HomeViewModel>();
        var home = sut.CurrentViewModel;
        sut.NavigateTo<SettingsViewModel>();
        var settings = sut.CurrentViewModel;

        // Act
        sut.GoBack();
        var afterBack = sut.CurrentViewModel;
        sut.GoForward();
        var afterForward = sut.CurrentViewModel;

        // Assert
        Assert.Same(home, afterBack);
        Assert.Same(settings, afterForward);
        Assert.Equal(1, created[typeof(HomeViewModel)]);
        Assert.Equal(1, created[typeof(SettingsViewModel)]);
    }

    [Fact]
    public void GoBack_HandsTheEntrysParametersBack()
    {
        // Arrange
        var parameters = new NavigationParameters().WithParameter("Id", 1);
        sut.NavigateTo<RecordingViewModel>(parameters);
        var details = Assert.IsType<RecordingViewModel>(sut.CurrentViewModel);
        sut.NavigateTo<HomeViewModel>();

        // Act
        sut.GoBack();

        // Assert
        Assert.Same(details, sut.CurrentViewModel);
        Assert.Equal(1, details.LastParameters?.GetValue<int>("Id"));
        Assert.Equal(["To", "From", "To"], details.Calls);
    }

    [Fact]
    public void NavigateTo_TheSameTypeAndParameters_ShowsTheKeptInstanceAgain()
    {
        // Arrange
        sut.NavigateTo<HomeViewModel>();
        var home = sut.CurrentViewModel;
        sut.NavigateTo<SettingsViewModel>();

        // Act
        var result = sut.NavigateTo<HomeViewModel>();

        // Assert
        Assert.True(result);
        Assert.Same(home, sut.CurrentViewModel);
        Assert.Equal(1, created[typeof(HomeViewModel)]);
        Assert.True(sut.CanGoBack);
        sut.GoBack();
        Assert.IsType<SettingsViewModel>(sut.CurrentViewModel);
    }

    [Fact]
    public void NavigateTo_TheSameTypeWithOtherParameters_MakesANewInstance()
    {
        // Arrange
        sut.NavigateTo<RecordingViewModel>(new NavigationParameters().WithParameter("Id", 1));
        var first = sut.CurrentViewModel;

        // Act
        sut.NavigateTo<RecordingViewModel>(new NavigationParameters().WithParameter("Id", 2));
        var second = sut.CurrentViewModel;
        sut.GoBack();

        // Assert
        Assert.NotSame(first, second);
        Assert.Same(first, sut.CurrentViewModel);
        Assert.Equal(2, created[typeof(RecordingViewModel)]);
    }

    [Fact]
    public void NavigateTo_AViewModelKeptInTheForwardHistory_ShowsItAgainAndDropsTheRest()
    {
        // Arrange
        sut.NavigateTo<HomeViewModel>();
        sut.NavigateTo<SettingsViewModel>();
        var settings = sut.CurrentViewModel;
        sut.GoBack();

        // Act
        sut.NavigateTo<SettingsViewModel>();

        // Assert
        Assert.Same(settings, sut.CurrentViewModel);
        Assert.False(sut.CanGoForward);
        Assert.Equal(1, created[typeof(SettingsViewModel)]);
    }

    [Fact]
    public void NavigateTo_TheCurrentPage_ShowsItAgainWithoutANewEntry()
    {
        // Arrange
        sut.NavigateTo<GuardedRecordingViewModel>();
        var current = Assert.IsType<GuardedRecordingViewModel>(sut.CurrentViewModel);
        NavigatedEventArgs? navigated = null;
        sut.Navigated += (_, e) => navigated = e;

        // Act
        var result = sut.NavigateTo<GuardedRecordingViewModel>();

        // Assert
        Assert.True(result);
        Assert.Same(current, sut.CurrentViewModel);
        Assert.False(sut.CanGoBack);
        Assert.Equal(1, current.GuardCalls);
        Assert.Equal(["To", "From", "To"], current.Calls);
        Assert.NotNull(navigated);
        Assert.Same(current, navigated.PreviousViewModel);
        Assert.Same(current, navigated.CurrentViewModel);
    }

    [Fact]
    public void NavigateTo_TheCurrentPage_IsBlockedByItsGuard()
    {
        // Arrange
        sut.NavigateTo<GuardedRecordingViewModel>();
        var current = Assert.IsType<GuardedRecordingViewModel>(sut.CurrentViewModel);
        current.AllowNavigation = false;
        var navigatedCount = 0;
        sut.Navigated += (_, _) => navigatedCount++;

        // Act
        var result = sut.NavigateTo<GuardedRecordingViewModel>();

        // Assert
        Assert.False(result);
        Assert.Same(current, sut.CurrentViewModel);
        Assert.Equal(["To"], current.Calls);
        Assert.Equal(0, navigatedCount);
        Assert.False(sut.CanGoBack);
    }

    [Fact]
    public async Task NavigateToAsync_TheCurrentPage_IsBlockedByItsGuard()
    {
        // Arrange
        await sut.NavigateToAsync<GuardedRecordingViewModel>(
            cancellationToken: TestContext.Current.CancellationToken);
        var current = Assert.IsType<GuardedRecordingViewModel>(sut.CurrentViewModel);
        current.AllowNavigation = false;

        // Act
        var result = await sut.NavigateToAsync<GuardedRecordingViewModel>(
            cancellationToken: TestContext.Current.CancellationToken);

        // Assert
        Assert.False(result);
        Assert.Same(current, sut.CurrentViewModel);
        Assert.Equal(["To"], current.Calls);
    }

    [Fact]
    public void NavigateTo_TheCurrentPageWithUnsavedChanges_KeepsThemAndStillBlocksLeaving()
    {
        // Arrange: a settings page that takes its values as saved when it is shown
        sut.NavigateTo<EditingViewModel>();
        var settings = Assert.IsType<EditingViewModel>(sut.CurrentViewModel);
        settings.Theme = "Light";

        // Act
        var sameResult = sut.NavigateTo<EditingViewModel>();
        var homeResult = sut.NavigateTo<HomeViewModel>();

        // Assert
        Assert.False(sameResult);
        Assert.False(homeResult);
        Assert.True(settings.HasUnsavedChanges);
        Assert.Same(settings, sut.CurrentViewModel);
    }

    [Fact]
    public void NavigateTo_ATargetThatAgrees_KeepsTheInstanceAndHandsTheNewParametersBackLater()
    {
        // Arrange
        sut.NavigateTo<SearchViewModel>(new NavigationParameters().WithParameter("Query", "a"));
        var search = Assert.IsType<SearchViewModel>(sut.CurrentViewModel);

        // Act
        sut.NavigateTo<SearchViewModel>(new NavigationParameters().WithParameter("Query", "b"));
        var canGoBackAfterSecondSearch = sut.CanGoBack;
        sut.NavigateTo<HomeViewModel>();
        sut.GoBack();

        // Assert
        Assert.Same(search, sut.CurrentViewModel);
        Assert.False(canGoBackAfterSecondSearch);
        Assert.Equal("b", search.LastParameters?.GetValue<string>("Query"));
        Assert.Equal(1, created[typeof(SearchViewModel)]);
    }

    [Fact]
    public void NavigateTo_ATargetThatDeclines_MakesANewInstance()
    {
        // Arrange
        sut.NavigateTo<SearchViewModel>();
        var first = Assert.IsType<SearchViewModel>(sut.CurrentViewModel);
        first.Accepts = false;

        // Act
        sut.NavigateTo<SearchViewModel>();

        // Assert
        Assert.NotSame(first, sut.CurrentViewModel);
        Assert.True(sut.CanGoBack);
    }

    [Fact]
    public void AViewModelThatIsNotKept_IsMadeAnewOnBack_AndReleasedWhenLeft()
    {
        // Arrange
        sut.NavigateTo<NotKeptViewModel>();
        var first = Assert.IsType<NotKeptViewModel>(sut.CurrentViewModel);

        // Act
        sut.NavigateTo<HomeViewModel>();
        var releasedWhenLeft = first.ReleasedCount;
        sut.GoBack();

        // Assert
        Assert.Equal(1, releasedWhenLeft);
        Assert.NotSame(first, sut.CurrentViewModel);
        Assert.IsType<NotKeptViewModel>(sut.CurrentViewModel);
        Assert.Equal(2, created[typeof(NotKeptViewModel)]);
    }

    [Fact]
    public void KeepAliveByDefaultOff_MakesViewModelsAnewOnBack()
    {
        // Arrange
        sut.KeepAliveByDefault = false;
        sut.NavigateTo<RecordingViewModel>();
        var first = Assert.IsType<RecordingViewModel>(sut.CurrentViewModel);
        sut.NavigateTo<HomeViewModel>();

        // Act
        sut.GoBack();

        // Assert
        Assert.NotSame(first, sut.CurrentViewModel);
        Assert.Equal(1, first.ReleasedCount);
    }

    [Fact]
    public void KeepAliveByDefaultOff_StillKeepsAViewModelThatAsks()
    {
        // Arrange
        sut.KeepAliveByDefault = false;
        sut.NavigateTo<KeptViewModel>();
        var kept = sut.CurrentViewModel;
        sut.NavigateTo<HomeViewModel>();

        // Act
        sut.GoBack();

        // Assert
        Assert.Same(kept, sut.CurrentViewModel);
    }

    [Fact]
    public void NavigateTo_ReleasesTheDroppedForwardHistoryOnce()
    {
        // Arrange
        sut.NavigateTo<HomeViewModel>();
        sut.NavigateTo<RecordingViewModel>(new NavigationParameters().WithParameter("Id", 1));
        var first = Assert.IsType<RecordingViewModel>(sut.CurrentViewModel);
        sut.NavigateTo<RecordingViewModel>(new NavigationParameters().WithParameter("Id", 2));
        var second = Assert.IsType<RecordingViewModel>(sut.CurrentViewModel);
        sut.GoBack();
        sut.GoBack();

        // Act
        sut.NavigateTo<SettingsViewModel>();

        // Assert
        Assert.Equal(1, first.ReleasedCount);
        Assert.Equal(1, second.ReleasedCount);
        Assert.False(sut.CanGoForward);
    }

    [Fact]
    public void AnInstanceStillKeptByAnotherEntry_IsNotReleased()
    {
        // Arrange: Home is shown twice, so two back entries keep the same instance
        sut.NavigateTo<RecordingViewModel>();
        var home = Assert.IsType<RecordingViewModel>(sut.CurrentViewModel);
        sut.NavigateTo<SettingsViewModel>();
        sut.NavigateTo<RecordingViewModel>();
        sut.GoBack();

        // Act: drops the forward entry that kept Home; the first entry still keeps it
        sut.NavigateTo<HomeViewModel>();
        var releasedWhileKept = home.ReleasedCount;
        sut.ClearHistory();

        // Assert
        Assert.Equal(0, releasedWhileKept);
        Assert.Equal(1, home.ReleasedCount);
    }

    [Fact]
    public void ClearHistory_ReleasesTheKeptViewModels_ButNotTheCurrentOne()
    {
        // Arrange
        sut.NavigateTo<RecordingViewModel>(new NavigationParameters().WithParameter("Id", 1));
        var kept = Assert.IsType<RecordingViewModel>(sut.CurrentViewModel);
        sut.NavigateTo<RecordingViewModel>(new NavigationParameters().WithParameter("Id", 2));
        var current = Assert.IsType<RecordingViewModel>(sut.CurrentViewModel);

        // Act
        sut.ClearHistory();
        var currentReleasedByClear = current.ReleasedCount;
        sut.NavigateTo<HomeViewModel>();

        // Assert
        Assert.Equal(1, kept.ReleasedCount);
        Assert.Equal(0, currentReleasedByClear);
        Assert.Equal(1, current.ReleasedCount);
        Assert.False(sut.CanGoBack);
    }

    [Fact]
    public void ASharedInstanceFromTheFactory_IsNotReleasedWhileItIsCurrent()
    {
        // Arrange
        sut.KeepAliveByDefault = false;
        sut.NavigateTo<SharedViewModel>();
        var shared = Assert.IsType<SharedViewModel>(sut.CurrentViewModel);
        sut.NavigateTo<HomeViewModel>();
        var releasedWhenLeft = shared.ReleasedCount;

        // Act
        sut.NavigateTo<SharedViewModel>();

        // Assert
        Assert.Equal(1, releasedWhenLeft);
        Assert.Same(shared, sut.CurrentViewModel);
        Assert.Equal(1, shared.ReleasedCount);
    }

    [Fact]
    public void AViewModelShownAgainByANavigatedHandler_IsNotReleased()
    {
        // Arrange
        sut.KeepAliveByDefault = false;
        sut.NavigateTo<SharedViewModel>();
        var shared = Assert.IsType<SharedViewModel>(sut.CurrentViewModel);
        var navigateBack = true;
        sut.Navigated += (_, _) =>
        {
            if (navigateBack)
            {
                navigateBack = false;
                sut.NavigateTo<SharedViewModel>();
            }
        };

        // Act
        sut.NavigateTo<HomeViewModel>();

        // Assert
        Assert.Same(shared, sut.CurrentViewModel);
        Assert.Equal(0, shared.ReleasedCount);
    }

    [Fact]
    public void AReleaseThatThrows_LeavesTheNavigationDone_AndReleasesTheOthers()
    {
        // Arrange
        sut.NavigateTo<HomeViewModel>();
        sut.NavigateTo<ThrowingReleaseViewModel>();
        sut.NavigateTo<RecordingViewModel>();
        var other = Assert.IsType<RecordingViewModel>(sut.CurrentViewModel);
        sut.GoBack();
        sut.GoBack();

        // Act
        var exception = Record.Exception(() => sut.NavigateTo<SettingsViewModel>());

        // Assert
        Assert.IsType<InvalidOperationException>(exception);
        Assert.IsType<SettingsViewModel>(sut.CurrentViewModel);
        Assert.False(sut.CanGoForward);
        Assert.Equal(1, other.ReleasedCount);
    }

    [Fact]
    public void ANavigatedHandlerThatThrows_StillReleasesTheDroppedViewModels()
    {
        // Arrange
        sut.NavigateTo<NotKeptViewModel>();
        var left = Assert.IsType<NotKeptViewModel>(sut.CurrentViewModel);
        sut.Navigated += (_, _) => throw new InvalidOperationException("The handler failed.");

        // Act
        var exception = Record.Exception(() => sut.NavigateTo<HomeViewModel>());

        // Assert
        Assert.IsType<InvalidOperationException>(exception);
        Assert.IsType<HomeViewModel>(sut.CurrentViewModel);
        Assert.Equal(1, left.ReleasedCount);
    }

    [Fact]
    public void APropertyChangedHandlerThatThrows_StillReleasesWhatClearHistoryDrops()
    {
        // Arrange
        sut.NavigateTo<RecordingViewModel>();
        var kept = Assert.IsType<RecordingViewModel>(sut.CurrentViewModel);
        sut.NavigateTo<HomeViewModel>();
        sut.PropertyChanged += (_, _) => throw new InvalidOperationException("The handler failed.");

        // Act
        var exception = Record.Exception(() => sut.ClearHistory());

        // Assert
        Assert.IsType<InvalidOperationException>(exception);
        Assert.False(sut.CanGoBack);
        Assert.Equal(1, kept.ReleasedCount);
    }

    [Fact]
    public void PropertyChanged_FollowsNavigationAndAClearedHistory()
    {
        // Arrange
        var changes = new List<string?>();
        sut.PropertyChanged += (_, e) => changes.Add(e.PropertyName);

        // Act & Assert
        sut.NavigateTo<HomeViewModel>();
        Assert.Equal([nameof(NavigationService.CurrentViewModel)], changes);

        changes.Clear();
        sut.NavigateTo<SettingsViewModel>();
        Assert.Equal([nameof(NavigationService.CanGoBack), nameof(NavigationService.CurrentViewModel)], changes);

        changes.Clear();
        sut.GoBack();
        Assert.Equal(
            [nameof(NavigationService.CanGoBack), nameof(NavigationService.CanGoForward), nameof(NavigationService.CurrentViewModel)],
            changes);

        changes.Clear();
        sut.ClearHistory();
        Assert.Equal([nameof(NavigationService.CanGoForward)], changes);
    }

    [Fact]
    public void PropertyChanged_IsRaisedBeforeNavigated()
    {
        // Arrange
        var order = new List<string>();
        sut.PropertyChanged += (_, e) => order.Add(e.PropertyName!);
        sut.Navigated += (_, _) => order.Add("Navigated");

        // Act
        sut.NavigateTo<HomeViewModel>();

        // Assert
        Assert.Equal([nameof(NavigationService.CurrentViewModel), "Navigated"], order);
    }

    [Fact]
    public void AGuardThatBlocks_KeepsAndReleasesNothing()
    {
        // Arrange
        sut.NavigateTo<RecordingViewModel>();
        var first = Assert.IsType<RecordingViewModel>(sut.CurrentViewModel);
        sut.NavigateTo<GuardedRecordingViewModel>();
        var guarded = Assert.IsType<GuardedRecordingViewModel>(sut.CurrentViewModel);
        guarded.AllowNavigation = false;

        // Act
        var result = sut.GoBack();

        // Assert
        Assert.False(result);
        Assert.Same(guarded, sut.CurrentViewModel);
        Assert.Equal(0, first.ReleasedCount);
        Assert.Equal(["To", "From"], first.Calls);
    }

    private object Create(Type type)
    {
        created[type] = created.GetValueOrDefault(type) + 1;

        if (type == typeof(SharedViewModel))
        {
            if (!singletons.TryGetValue(type, out var singleton))
            {
                singleton = new SharedViewModel();
                singletons[type] = singleton;
            }

            return singleton;
        }

        return Activator.CreateInstance(type)!;
    }

    private sealed class HomeViewModel;

    private sealed class SettingsViewModel;

    private class RecordingViewModel : INavigationAware, INavigationReleasable
    {
        public List<string> Calls { get; } = [];

        public NavigationParameters? LastParameters { get; private set; }

        public int ReleasedCount { get; private set; }

        public void OnNavigatedTo(NavigationParameters? parameters)
        {
            Calls.Add("To");
            LastParameters = parameters;
        }

        public void OnNavigatedFrom()
            => Calls.Add("From");

        public virtual void OnNavigationReleased()
            => ReleasedCount++;
    }

    private sealed class GuardedRecordingViewModel : RecordingViewModel, INavigationGuard
    {
        public bool AllowNavigation { get; set; } = true;

        public int GuardCalls { get; private set; }

        public bool CanNavigateAway()
        {
            GuardCalls++;
            return AllowNavigation;
        }

        public Task<bool> CanNavigateAwayAsync(
            CancellationToken cancellationToken = default)
            => Task.FromResult(CanNavigateAway());
    }

    private sealed class EditingViewModel : INavigationAware, INavigationGuard
    {
        private string savedTheme = string.Empty;

        public string Theme { get; set; } = "Dark";

        public bool HasUnsavedChanges { get; private set; }

        public void OnNavigatedTo(NavigationParameters? parameters)
        {
            savedTheme = Theme;
            HasUnsavedChanges = false;
        }

        public void OnNavigatedFrom()
            => HasUnsavedChanges = false;

        public bool CanNavigateAway()
        {
            HasUnsavedChanges = !string.Equals(Theme, savedTheme, StringComparison.Ordinal);
            return !HasUnsavedChanges;
        }

        public Task<bool> CanNavigateAwayAsync(
            CancellationToken cancellationToken = default)
            => Task.FromResult(CanNavigateAway());
    }

    private sealed class SearchViewModel : RecordingViewModel, INavigationTarget
    {
        public bool Accepts { get; set; } = true;

        public bool IsNavigationTarget(NavigationParameters? parameters)
            => Accepts;
    }

    private sealed class NotKeptViewModel : RecordingViewModel, INavigationKeepAlive
    {
        public bool KeepAlive => false;
    }

    private sealed class KeptViewModel : INavigationKeepAlive
    {
        public bool KeepAlive => true;
    }

    private sealed class SharedViewModel : RecordingViewModel;

    private sealed class ThrowingReleaseViewModel : INavigationReleasable
    {
        public void OnNavigationReleased()
            => throw new InvalidOperationException("The release failed.");
    }
}