namespace Atc.Wpf.Controls.Tests.Progressing;

[Collection(nameof(PackResourceTestGroup))]
public sealed class SkeletonElementTests : IDisposable
{
    private const string Dictionary = "Progressing/SkeletonElement.xaml";

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    /// <summary>
    /// Windows' "Show animations" switched on. The test says so, as a build server has it switched off.
    /// </summary>
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AShownActivePlaceholder_Animates(AtcLook look)
    {
        var sut = new SkeletonElement
        {
            AnimationType = SkeletonAnimationType.Pulse,
            AreAnimationsEnabled = static () => true,
        };

        var window = Show(sut, look);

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
    /// A skeleton's placeholders are collapsed once the content has loaded; they must not keep animating. Windows'
    /// "Show animations" is switched on, as in the test above.
    /// </summary>
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void APlaceholderThatIsNotSeen_StopsAnimating_AndStartsAgainWhenShown(
        AtcLook look)
    {
        var sut = new SkeletonElement
        {
            AnimationType = SkeletonAnimationType.Pulse,
            AreAnimationsEnabled = static () => true,
        };
        var host = new Border { Child = sut };

        var window = Show(host, look);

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

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AnInactivePlaceholder_DoesNotAnimate(AtcLook look)
    {
        var sut = new SkeletonElement { AnimationType = SkeletonAnimationType.Pulse, IsActive = false };

        var window = Show(sut, look);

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
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void WithoutWindowsAnimations_ThePlaceholderStandsStill(AtcLook look)
    {
        var sut = new SkeletonElement
        {
            AnimationType = SkeletonAnimationType.Pulse,
            AreAnimationsEnabled = static () => false,
        };

        var window = Show(sut, look);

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
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void WindowsAnimationsSwitchedOnWhileShown_ThePlaceholderAnimates(
        AtcLook look)
    {
        var animationsEnabled = false;
        var sut = new SkeletonElement
        {
            AnimationType = SkeletonAnimationType.Pulse,
            AreAnimationsEnabled = () => animationsEnabled,
        };

        var window = Show(sut, look);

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

    private static Window Show(
        FrameworkElement content,
        AtcLook look)
        => ThemedHost.Show(content, ThemedHost.InLook(Dictionary, look), (typeof(SkeletonElement), "AtcApps.Styles.SkeletonElement"));
}