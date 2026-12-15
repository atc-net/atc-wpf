namespace Atc.Wpf.Controls.Tests.Progressing;

[Collection(nameof(PackResourceTestGroup))]
public sealed class SkeletonElementTests : IDisposable
{
    private const string Dictionary = "Progressing/SkeletonElement.xaml";

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void AShownActivePlaceholder_Animates()
    {
        var sut = new SkeletonElement { AnimationType = SkeletonAnimationType.Pulse };

        var window = Show(sut);

        try
        {
            Assert.True(sut.IsAnimating);
            Assert.True(Root(sut).HasAnimatedProperties);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// A skeleton's placeholders are collapsed once the content has loaded; they must not keep animating.
    /// </summary>
    [StaFact]
    public void APlaceholderThatIsNotSeen_StopsAnimating_AndStartsAgainWhenShown()
    {
        var sut = new SkeletonElement { AnimationType = SkeletonAnimationType.Pulse };
        var host = new Border { Child = sut };

        var window = Show(host);

        try
        {
            host.Visibility = Visibility.Collapsed;
            ThemedHost.Pump();
            Assert.False(sut.IsAnimating);
            Assert.False(Root(sut).HasAnimatedProperties);

            host.Visibility = Visibility.Visible;
            ThemedHost.Pump();
            Assert.True(sut.IsAnimating);
            Assert.True(Root(sut).HasAnimatedProperties);
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void AnInactivePlaceholder_DoesNotAnimate()
    {
        var sut = new SkeletonElement { AnimationType = SkeletonAnimationType.Pulse, IsActive = false };

        var window = Show(sut);

        try
        {
            Assert.False(sut.IsAnimating);
            Assert.False(Root(sut).HasAnimatedProperties);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Windows' "Show animations" switched off: a static placeholder.
    /// </summary>
    [StaFact]
    public void WithoutWindowsAnimations_ThePlaceholderStandsStill()
    {
        var sut = new SkeletonElement
        {
            AnimationType = SkeletonAnimationType.Pulse,
            AreAnimationsEnabled = static () => false,
        };

        var window = Show(sut);

        try
        {
            Assert.False(sut.IsAnimating);
            Assert.False(Root(sut).HasAnimatedProperties);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// Windows' "Show animations" switched on while the placeholder is shown: it starts moving.
    /// </summary>
    [StaFact]
    public void WindowsAnimationsSwitchedOnWhileShown_ThePlaceholderAnimates()
    {
        var animationsEnabled = false;
        var sut = new SkeletonElement
        {
            AnimationType = SkeletonAnimationType.Pulse,
            AreAnimationsEnabled = () => animationsEnabled,
        };

        var window = Show(sut);

        try
        {
            Assert.False(sut.IsAnimating);

            animationsEnabled = true;
            WindowsAnimationSetting.RaiseChanged();
            ThemedHost.Pump();

            Assert.True(sut.IsAnimating);
        }
        finally
        {
            window.Close();
        }
    }

    private static Border Root(SkeletonElement element)
        => ThemedHost.Part<Border>(element, "PART_Root");

    private static Window Show(FrameworkElement content)
        => ThemedHost.Show(content, Dictionary, (typeof(SkeletonElement), "AtcApps.Styles.SkeletonElement"));
}