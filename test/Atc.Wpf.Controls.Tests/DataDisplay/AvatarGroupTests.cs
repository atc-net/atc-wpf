namespace Atc.Wpf.Controls.Tests.DataDisplay;

[Collection(nameof(PackResourceTestGroup))]
public sealed class AvatarGroupTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void MoreAvatarsThanMaxVisible_ShowsMaxVisible_AndAnOverflowCount()
    {
        var sut = new AvatarGroup { MaxVisible = 3, Size = AvatarSize.Small, Spacing = -8 };

        for (var i = 0; i < 5; i++)
        {
            sut.Children.Add(new Avatar { Initials = $"A{i}" });
        }

        var window = Show(sut);

        try
        {
            var shown = Host(sut).Children.OfType<Avatar>().ToList();

            Assert.Equal(4, shown.Count);
            Assert.Equal(["A0", "A1", "A2", "+2"], shown.Select(x => x.Initials), StringComparer.Ordinal);
            Assert.All(shown, x => Assert.Equal(AvatarSize.Small, x.Size));
            Assert.Equal(new Thickness(0), shown[0].Margin);
            Assert.All(shown.Skip(1), x => Assert.Equal(new Thickness(-8, 0, 0, 0), x.Margin));

            // Later avatars are drawn on top of earlier ones.
            Assert.Equal([0, 1, 2, 3], shown.Select(Panel.GetZIndex));
        }
        finally
        {
            window.Close();
        }
    }

    [StaFact]
    public void ChangingTheAvatarsOrMaxVisible_LaysTheGroupOutAgain()
    {
        var sut = new AvatarGroup { MaxVisible = 2 };
        sut.Children.Add(new Avatar { Initials = "A" });
        sut.Children.Add(new Avatar { Initials = "B" });
        sut.Children.Add(new Avatar { Initials = "C" });

        var window = Show(sut);

        try
        {
            Assert.Equal(["A", "B", "+1"], Initials(sut), StringComparer.Ordinal);

            sut.Children.RemoveAt(2);
            Assert.Equal(["A", "B"], Initials(sut), StringComparer.Ordinal);

            sut.MaxVisible = 1;
            Assert.Equal(["A", "+1"], Initials(sut), StringComparer.Ordinal);

            sut.Size = AvatarSize.Large;
            Assert.All(Host(sut).Children.OfType<Avatar>(), x => Assert.Equal(AvatarSize.Large, x.Size));
        }
        finally
        {
            window.Close();
        }
    }

    private static IEnumerable<string?> Initials(AvatarGroup group)
        => Host(group).Children.OfType<Avatar>().Select(x => x.Initials).ToList();

    private static StackPanel Host(AvatarGroup group)
        => ThemedHost.Part<StackPanel>(group, "PART_ItemsHost");

    private static Window Show(AvatarGroup group)
        => ThemedHost.Show(
            group,
            "DataDisplay/Avatar.xaml",
            (typeof(AvatarGroup), "AtcApps.Styles.AvatarGroup"),
            (typeof(Avatar), "AtcApps.Styles.Avatar"));
}