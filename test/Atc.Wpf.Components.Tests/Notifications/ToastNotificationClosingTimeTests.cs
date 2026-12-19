namespace Atc.Wpf.Components.Tests.Notifications;

/// <summary>
/// A restyled toast's closing storyboards: the toast is removed when the longest has ended, whatever the storyboards
/// hold (no animations, animations without a duration, begin times on the storyboard or on an animation).
/// </summary>
public sealed class ToastNotificationClosingTimeTests
{
    [StaFact]
    public void NoStoryboards_IsZero()
        => Assert.Equal(TimeSpan.Zero, ToastNotification.GetClosingAnimationTime([]));

    [StaFact]
    public void StoryboardWithoutAnimations_IsZero()
        => Assert.Equal(TimeSpan.Zero, ToastNotification.GetClosingAnimationTime([new Storyboard()]));

    [StaFact]
    public void AnimationWithoutADuration_TakesWpfsOneSecond()
    {
        var storyboard = new Storyboard();
        storyboard.Children.Add(new DoubleAnimation { To = 0 });

        Assert.Equal(TimeSpan.FromSeconds(1), ToastNotification.GetClosingAnimationTime([storyboard]));
    }

    [StaFact]
    public void BeginTimes_OfTheStoryboardAndOfAnAnimation_AreAdded()
    {
        var storyboard = new Storyboard { BeginTime = TimeSpan.FromMilliseconds(100) };
        storyboard.Children.Add(new DoubleAnimation(0, TimeSpan.FromMilliseconds(300)));
        storyboard.Children.Add(new DoubleAnimation(0, TimeSpan.FromMilliseconds(300)) { BeginTime = TimeSpan.FromMilliseconds(200) });

        Assert.Equal(TimeSpan.FromMilliseconds(600), ToastNotification.GetClosingAnimationTime([storyboard]));
    }

    [StaFact]
    public void StoryboardDuration_CutsItsAnimationsShort()
    {
        var storyboard = new Storyboard { Duration = TimeSpan.FromMilliseconds(250) };
        storyboard.Children.Add(new DoubleAnimation(0, TimeSpan.FromSeconds(2)));

        Assert.Equal(TimeSpan.FromMilliseconds(250), ToastNotification.GetClosingAnimationTime([storyboard]));
    }

    [StaFact]
    public void TheLongestStoryboard_Counts()
    {
        var shorter = new Storyboard();
        shorter.Children.Add(new DoubleAnimation(0, TimeSpan.FromMilliseconds(200)));
        var longer = new Storyboard();
        longer.Children.Add(new DoubleAnimation(0, TimeSpan.FromMilliseconds(500)));

        Assert.Equal(TimeSpan.FromMilliseconds(500), ToastNotification.GetClosingAnimationTime([shorter, longer]));
    }

    [StaFact]
    public void ForeverAnimation_IsNotWaitedFor()
    {
        var storyboard = new Storyboard();
        storyboard.Children.Add(new DoubleAnimation(0, TimeSpan.FromMilliseconds(300)));
        storyboard.Children.Add(new DoubleAnimation { To = 0, Duration = Duration.Forever });

        Assert.Equal(TimeSpan.FromMilliseconds(300), ToastNotification.GetClosingAnimationTime([storyboard]));
    }
}