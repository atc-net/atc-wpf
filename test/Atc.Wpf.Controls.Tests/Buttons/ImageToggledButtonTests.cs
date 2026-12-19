namespace Atc.Wpf.Controls.Tests.Buttons;

public sealed class ImageToggledButtonTests
{
    [StaFact]
    public void Off_ShowsTheOffButtonOnly()
    {
        // Arrange
        var sut = new ImageToggledButton { OnContent = "Pause", OffContent = "Play" };

        // Act
        using var host = OffScreenHost.Show(sut);

        // Assert
        Assert.Equal("Play", Assert.Single(VisibleButtons(sut)).Content);
    }

    [StaFact]
    public void On_ShowsTheOnButtonOnly()
    {
        // Arrange
        var sut = new ImageToggledButton { OnContent = "Pause", OffContent = "Play" };
        using var host = OffScreenHost.Show(sut);

        // Act
        sut.IsToggled = true;
        host.Settle();

        // Assert
        Assert.Equal("Pause", Assert.Single(VisibleButtons(sut)).Content);
    }

    /// <summary>
    /// The click runs the shown state's command; the owner flips IsToggled (the readme binds it to the view model).
    /// </summary>
    [StaTheory]
    [InlineData(false, "Off")]
    [InlineData(true, "On")]
    public void AClick_RunsTheCommandOfTheShownState_AndLeavesTheStateToTheOwner(
        bool isToggled,
        string expectedCommand)
    {
        // Arrange
        var ran = new List<string>();
        var sut = new ImageToggledButton
        {
            IsToggled = isToggled,
            OnCommand = new Atc.XamlToolkit.Command.RelayCommand(() => ran.Add("On")),
            OffCommand = new Atc.XamlToolkit.Command.RelayCommand(() => ran.Add("Off")),
        };
        using var host = OffScreenHost.Show(sut);

        // Act
        var peer = new ButtonAutomationPeer(Assert.Single(VisibleButtons(sut)));
        ((IInvokeProvider)peer.GetPattern(PatternInterface.Invoke)!).Invoke();
        host.Settle();

        // Assert
        Assert.Equal([expectedCommand], ran);
        Assert.Equal(isToggled, sut.IsToggled);
    }

    [StaFact]
    public void IsToggledChanged_IsRaisedOncePerChange()
    {
        // Arrange
        var sut = new ImageToggledButton();
        var raised = 0;
        sut.IsToggledChanged += (_, _) => raised++;

        // Act
        sut.IsToggled = true;
        sut.IsToggled = true;
        sut.IsToggled = false;

        // Assert
        Assert.Equal(2, raised);
    }

    [StaFact]
    public void TheImage_IsOnTheLeftByDefault()
    {
        // Arrange
        var sut = new ImageToggledButton();

        // Act
        using var host = OffScreenHost.Show(sut);

        // Assert
        Assert.Equal(ImageLocation.Left, sut.ImageLocation);
        Assert.All(Buttons(sut), b => Assert.Equal(ImageLocation.Left, b.ImageLocation));
    }

    [StaFact]
    public void TheSharedSettings_ReachBothButtons()
    {
        // Arrange
        var sut = new ImageToggledButton { ImageWidth = 24, ImageHeight = 20, IsBusy = true };

        // Act
        using var host = OffScreenHost.Show(sut);

        // Assert
        Assert.All(
            Buttons(sut),
            b =>
            {
                Assert.Equal(24, b.ImageWidth);
                Assert.Equal(20, b.ImageHeight);
                Assert.True(b.IsBusy);
            });
    }

    private static ImageButton[] Buttons(ImageToggledButton button)
        => Assert.IsType<Grid>(button.Content).Children.OfType<ImageButton>().ToArray();

    private static ImageButton[] VisibleButtons(ImageToggledButton button)
        => Buttons(button).Where(b => b.Visibility == Visibility.Visible).ToArray();
}