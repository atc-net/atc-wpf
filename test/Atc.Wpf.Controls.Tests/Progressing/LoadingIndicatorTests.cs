namespace Atc.Wpf.Controls.Tests.Progressing;

[Collection(nameof(PackResourceTestGroup))]
public sealed class LoadingIndicatorTests : IDisposable
{
    private const string Dictionary = "Progressing/LoadingIndicator.xaml";

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    /// <summary>
    /// Windows' "Show animations" switched on. The test says so, as a build server has it switched off.
    /// </summary>
    [StaTheory]
    [InlineData(LoadingIndicatorType.ArcsRing)]
    [InlineData(LoadingIndicatorType.Ring)]
    [InlineData(LoadingIndicatorType.ThreeDots)]
    public void AShownActiveIndicator_Animates(LoadingIndicatorType mode)
    {
        var sut = new LoadingIndicator
        {
            Mode = mode,
            AreAnimationsEnabled = static () => true,
        };

        var window = Show(sut);

        try
        {
            Assert.Equal("Active", ActiveState(sut));
            Assert.False(IsPaused(sut));
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// An indicator that is not seen (a collapsed busy overlay, a closed tab) must not keep the render loop busy.
    /// </summary>
    [StaFact]
    public void AnIndicatorThatIsNotSeen_StopsAnimating_AndStartsAgainWhenShown()
    {
        var sut = new LoadingIndicator();
        var host = new Border { Child = sut };

        var window = Show(host);

        try
        {
            host.Visibility = Visibility.Collapsed;
            ThemedHost.Pump();
            Assert.Equal("Inactive", ActiveState(sut));

            host.Visibility = Visibility.Visible;
            ThemedHost.Pump();
            Assert.Equal("Active", ActiveState(sut));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void AnIndicatorTakenOutOfTheWindow_StopsAnimating()
    {
        var sut = new LoadingIndicator();
        var host = new ContentControl { Content = sut };

        var window = Show(host);

        try
        {
            var border = ThemedHost.Part<Border>(sut, LoadingIndicator.TemplateBorderName);

            host.Content = null;
            ThemedHost.Pump();

            Assert.Equal("Inactive", ActiveState(border));
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Windows' "Show animations" switched off: the indicator is shown, but it stands still.
    /// </summary>
    [StaFact]
    public void WithoutWindowsAnimations_TheIndicatorStandsStill()
    {
        var sut = new LoadingIndicator { AreAnimationsEnabled = static () => false };

        var window = Show(sut);

        try
        {
            Assert.Equal("Active", ActiveState(sut));
            Assert.True(IsPaused(sut));
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Windows' "Show animations" switched on while the indicator is shown: it starts moving.
    /// </summary>
    [StaFact]
    public void WindowsAnimationsSwitchedOnWhileShown_TheIndicatorAnimates()
    {
        var animationsEnabled = false;
        var sut = new LoadingIndicator { AreAnimationsEnabled = () => animationsEnabled };

        var window = Show(sut);

        try
        {
            Assert.True(IsPaused(sut));

            animationsEnabled = true;
            WindowsAnimationSetting.RaiseChanged();

            // A resumed storyboard goes on at the next frame.
            Assert.True(DispatcherPump.Until(() => !IsPaused(sut), TimeSpan.FromSeconds(5)));
            Assert.Equal("Active", ActiveState(sut));
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Windows' "Show animations" switched off while the indicator is shown: it stands still.
    /// </summary>
    [StaFact]
    public void WindowsAnimationsSwitchedOffWhileShown_TheIndicatorStandsStill()
    {
        var animationsEnabled = true;
        var sut = new LoadingIndicator { AreAnimationsEnabled = () => animationsEnabled };

        var window = Show(sut);

        try
        {
            Assert.False(IsPaused(sut));

            animationsEnabled = false;
            WindowsAnimationSetting.RaiseChanged();

            // A paused storyboard stops at the next frame.
            Assert.True(DispatcherPump.Until(() => IsPaused(sut), TimeSpan.FromSeconds(5)));
        }
        finally
        {
            window.Close();
        }
    }

    private static string? ActiveState(LoadingIndicator indicator)
        => ActiveState(ThemedHost.Part<Border>(indicator, LoadingIndicator.TemplateBorderName));

    private static string? ActiveState(Border border)
        => VisualStateManager
            .GetVisualStateGroups(border)
            .OfType<VisualStateGroup>()
            .First(x => x.Name == "ActiveStates")
            .CurrentState?
            .Name;

    private static bool IsPaused(LoadingIndicator indicator)
    {
        var border = ThemedHost.Part<Border>(indicator, LoadingIndicator.TemplateBorderName);
        var state = VisualStateManager
            .GetVisualStateGroups(border)
            .OfType<VisualStateGroup>()
            .First(x => x.Name == "ActiveStates")
            .CurrentState!;
        return state.Storyboard.GetIsPaused(border);
    }

    private static Window Show(FrameworkElement content)
        => ThemedHost.Show(content, Dictionary, (typeof(LoadingIndicator), "AtcApps.Styles.LoadingIndicator"));
}