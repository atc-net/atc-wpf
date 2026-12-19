namespace Atc.Wpf.Controls.Tests.DataDisplay;

[Collection(nameof(PackResourceTestGroup))]
public sealed class CarouselTests
{
    #region Constructor Tests

    [StaFact]
    public void Constructor_SetsDefaultValues()
    {
        // Arrange & Act
        var carousel = new Carousel();

        // Assert
        Assert.True(carousel.ShowNavigationArrows);
        Assert.True(carousel.ShowIndicators);
        Assert.Equal(IndicatorPosition.Bottom, carousel.IndicatorPosition);
        Assert.False(carousel.AutoPlay);
        Assert.Equal(5000.0, carousel.AutoPlayInterval);
        Assert.True(carousel.PauseOnHover);
        Assert.True(carousel.IsInfiniteLoop);
        Assert.Equal(CarouselTransitionType.Slide, carousel.TransitionType);
        Assert.Equal(300.0, carousel.TransitionDuration);
        Assert.Equal(10.0, carousel.IndicatorSize);
        Assert.Equal(8.0, carousel.IndicatorSpacing);
        Assert.True(carousel.IsDragEnabled);
        Assert.Equal(0.2, carousel.DragThreshold);
    }

    #endregion

    #region ShowNavigationArrows Property Tests

    [StaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void ShowNavigationArrows_CanBeSet(bool expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.ShowNavigationArrows = expected;

        // Assert
        Assert.Equal(expected, carousel.ShowNavigationArrows);
    }

    #endregion

    #region ShowIndicators Property Tests

    [StaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void ShowIndicators_CanBeSet(bool expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.ShowIndicators = expected;

        // Assert
        Assert.Equal(expected, carousel.ShowIndicators);
    }

    #endregion

    #region IndicatorPosition Property Tests

    [StaTheory]
    [InlineData(IndicatorPosition.Bottom)]
    [InlineData(IndicatorPosition.Top)]
    [InlineData(IndicatorPosition.Left)]
    [InlineData(IndicatorPosition.Right)]
    public void IndicatorPosition_CanBeSet(IndicatorPosition expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.IndicatorPosition = expected;

        // Assert
        Assert.Equal(expected, carousel.IndicatorPosition);
    }

    #endregion

    #region AutoPlay Property Tests

    [StaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void AutoPlay_CanBeSet(bool expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.AutoPlay = expected;

        // Assert
        Assert.Equal(expected, carousel.AutoPlay);
    }

    #endregion

    #region AutoPlayInterval Property Tests

    [StaTheory]
    [InlineData(1000.0)]
    [InlineData(3000.0)]
    [InlineData(5000.0)]
    [InlineData(10000.0)]
    public void AutoPlayInterval_CanBeSet(double expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.AutoPlayInterval = expected;

        // Assert
        Assert.Equal(expected, carousel.AutoPlayInterval);
    }

    #endregion

    #region PauseOnHover Property Tests

    [StaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void PauseOnHover_CanBeSet(bool expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.PauseOnHover = expected;

        // Assert
        Assert.Equal(expected, carousel.PauseOnHover);
    }

    #endregion

    #region IsInfiniteLoop Property Tests

    [StaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void IsInfiniteLoop_CanBeSet(bool expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.IsInfiniteLoop = expected;

        // Assert
        Assert.Equal(expected, carousel.IsInfiniteLoop);
    }

    #endregion

    #region TransitionType Property Tests

    [StaTheory]
    [InlineData(CarouselTransitionType.None)]
    [InlineData(CarouselTransitionType.Slide)]
    [InlineData(CarouselTransitionType.Fade)]
    [InlineData(CarouselTransitionType.SlideAndFade)]
    public void TransitionType_CanBeSet(CarouselTransitionType expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.TransitionType = expected;

        // Assert
        Assert.Equal(expected, carousel.TransitionType);
    }

    #endregion

    #region TransitionDuration Property Tests

    [StaTheory]
    [InlineData(100.0)]
    [InlineData(300.0)]
    [InlineData(500.0)]
    [InlineData(1000.0)]
    public void TransitionDuration_CanBeSet(double expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.TransitionDuration = expected;

        // Assert
        Assert.Equal(expected, carousel.TransitionDuration);
    }

    #endregion

    #region IndicatorSize Property Tests

    [StaTheory]
    [InlineData(8.0)]
    [InlineData(10.0)]
    [InlineData(12.0)]
    [InlineData(16.0)]
    public void IndicatorSize_CanBeSet(double expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.IndicatorSize = expected;

        // Assert
        Assert.Equal(expected, carousel.IndicatorSize);
    }

    #endregion

    #region IndicatorSpacing Property Tests

    [StaTheory]
    [InlineData(4.0)]
    [InlineData(8.0)]
    [InlineData(12.0)]
    [InlineData(16.0)]
    public void IndicatorSpacing_CanBeSet(double expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.IndicatorSpacing = expected;

        // Assert
        Assert.Equal(expected, carousel.IndicatorSpacing);
    }

    #endregion

    #region CornerRadius Property Tests

    [StaFact]
    public void CornerRadius_CanBeSet()
    {
        // Arrange
        var carousel = new Carousel();
        var expected = new CornerRadius(8);

        // Act
        carousel.CornerRadius = expected;

        // Assert
        Assert.Equal(expected, carousel.CornerRadius);
    }

    [StaFact]
    public void CornerRadius_CanBeSetWithDifferentValues()
    {
        // Arrange
        var carousel = new Carousel();
        var expected = new CornerRadius(4, 8, 12, 16);

        // Act
        carousel.CornerRadius = expected;

        // Assert
        Assert.Equal(expected, carousel.CornerRadius);
    }

    #endregion

    #region IsDragEnabled Property Tests

    [StaTheory]
    [InlineData(true)]
    [InlineData(false)]
    public void IsDragEnabled_CanBeSet(bool expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.IsDragEnabled = expected;

        // Assert
        Assert.Equal(expected, carousel.IsDragEnabled);
    }

    #endregion

    #region DragThreshold Property Tests

    [StaTheory]
    [InlineData(0.1)]
    [InlineData(0.2)]
    [InlineData(0.3)]
    [InlineData(0.5)]
    public void DragThreshold_CanBeSet(double expected)
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.DragThreshold = expected;

        // Assert
        Assert.Equal(expected, carousel.DragThreshold);
    }

    #endregion

    #region Navigation Tests

    [StaFact]
    public void Next_WithNoItems_DoesNotChangeIndex()
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.Next();

        // Assert
        Assert.Equal(-1, carousel.SelectedIndex);
    }

    [StaFact]
    public void Previous_WithNoItems_DoesNotChangeIndex()
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.Previous();

        // Assert
        Assert.Equal(-1, carousel.SelectedIndex);
    }

    [StaFact]
    public void GoToSlide_WithNoItems_DoesNotChangeIndex()
    {
        // Arrange
        var carousel = new Carousel();

        // Act
        carousel.GoToSlide(2);

        // Assert
        Assert.Equal(-1, carousel.SelectedIndex);
    }

    [StaFact]
    public void GoToSlide_WithNegativeIndex_ClampsToZero()
    {
        // Arrange
        var carousel = new Carousel
        {
            TransitionType = CarouselTransitionType.None,
        };
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.SelectedIndex = 1;

        // Act
        carousel.GoToSlide(-5);

        // Assert
        Assert.Equal(0, carousel.SelectedIndex);
    }

    [StaFact]
    public void GoToSlide_WithIndexBeyondCount_ClampsToLastIndex()
    {
        // Arrange
        var carousel = new Carousel
        {
            TransitionType = CarouselTransitionType.None,
        };
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.SelectedIndex = 0;

        // Act
        carousel.GoToSlide(100);

        // Assert
        Assert.Equal(2, carousel.SelectedIndex);
    }

    [StaFact]
    public void GoToSlide_WithValidIndex_NavigatesToSlide()
    {
        // Arrange
        var carousel = new Carousel
        {
            TransitionType = CarouselTransitionType.None,
        };
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.SelectedIndex = 0;

        // Act
        carousel.GoToSlide(2);

        // Assert
        Assert.Equal(2, carousel.SelectedIndex);
    }

    #endregion

    #region Infinite Loop Tests

    [StaFact]
    public void Next_AtLastSlide_WithInfiniteLoop_WrapsToFirst()
    {
        // Arrange
        var carousel = new Carousel
        {
            IsInfiniteLoop = true,
            TransitionType = CarouselTransitionType.None,
        };
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.SelectedIndex = 2;

        // Act
        carousel.Next();

        // Assert
        Assert.Equal(0, carousel.SelectedIndex);
    }

    [StaFact]
    public void Previous_AtFirstSlide_WithInfiniteLoop_WrapsToLast()
    {
        // Arrange
        var carousel = new Carousel
        {
            IsInfiniteLoop = true,
            TransitionType = CarouselTransitionType.None,
        };
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.SelectedIndex = 0;

        // Act
        carousel.Previous();

        // Assert
        Assert.Equal(2, carousel.SelectedIndex);
    }

    [StaFact]
    public void Next_AtLastSlide_WithoutInfiniteLoop_StaysAtLast()
    {
        // Arrange
        var carousel = new Carousel
        {
            IsInfiniteLoop = false,
            TransitionType = CarouselTransitionType.None,
        };
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.SelectedIndex = 2;

        // Act
        carousel.Next();

        // Assert
        Assert.Equal(2, carousel.SelectedIndex);
    }

    [StaFact]
    public void Previous_AtFirstSlide_WithoutInfiniteLoop_StaysAtFirst()
    {
        // Arrange
        var carousel = new Carousel
        {
            IsInfiniteLoop = false,
            TransitionType = CarouselTransitionType.None,
        };
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.Items.Add(new Border());
        carousel.SelectedIndex = 0;

        // Act
        carousel.Previous();

        // Assert
        Assert.Equal(0, carousel.SelectedIndex);
    }

    #endregion

    #region Event Args Tests

    [Fact]
    public void CarouselSlideChangedEventArgs_StoresIndices()
    {
        // Arrange & Act
        var args = new CarouselSlideChangedEventArgs(1, 2);

        // Assert
        Assert.Equal(1, args.OldIndex);
        Assert.Equal(2, args.NewIndex);
    }

    [Fact]
    public void CarouselSlideChangingEventArgs_StoresIndices()
    {
        // Arrange & Act
        var args = new CarouselSlideChangingEventArgs(1, 2);

        // Assert
        Assert.Equal(1, args.CurrentIndex);
        Assert.Equal(2, args.TargetIndex);
        Assert.False(args.Cancel);
    }

    [Fact]
    public void CarouselSlideChangingEventArgs_CancelCanBeSet()
    {
        // Arrange
        var args = new CarouselSlideChangingEventArgs(1, 2);

        // Act
        args.Cancel = true;

        // Assert
        Assert.True(args.Cancel);
    }

    #endregion

    #region UI Automation Tests

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Carousel_ShowsItsSlideAndNamedArrowsToUiAutomation(AtcLook look)
    {
        // Arrange
        var carousel = CreateCarousel("Slide 1", "Slide 2");
        var window = Show(carousel, look);

        try
        {
            // Act
            var peer = UIElementAutomationPeer.CreatePeerForElement(carousel);
            var children = peer.GetChildren();

            // Assert: a group with the slide, the arrows and the dots, not an empty list
            Assert.IsType<CarouselAutomationPeer>(peer);
            Assert.Equal(AutomationControlType.Group, peer.GetAutomationControlType());
            Assert.Equal(
                ["Slide 1", Atc.Wpf.Controls.Resources.Miscellaneous.Previous, Atc.Wpf.Controls.Resources.Miscellaneous.Next],
                children
                    .Where(x => !x.IsOffscreen() && x.GetAutomationControlType() != AutomationControlType.RadioButton)
                    .Select(x => x.GetName()),
                StringComparer.Ordinal);
            var arrows = children.Where(x => !x.IsOffscreen() && x.GetAutomationControlType() == AutomationControlType.Button).ToList();
            Assert.Equal(2, arrows.Count);
            Assert.All(arrows, x => Assert.NotNull(x.GetPattern(PatternInterface.Invoke)));
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AfterASlideChange_UiAutomationShowsOnlyTheNewSlide(AtcLook look)
    {
        // Arrange
        var carousel = CreateCarousel("Slide 1", "Slide 2");
        carousel.TransitionDuration = 20;
        var changed = false;
        carousel.SlideChanged += (_, _) => changed = true;
        var window = Show(carousel, look);

        try
        {
            var peer = UIElementAutomationPeer.CreatePeerForElement(carousel);

            // Act
            carousel.Next();
            WaitUntil(() => changed);
            peer.ResetChildrenCache();

            // Assert: the presenter that slid the new slide in no longer holds it as well (with text slides each
            // presenter makes its own text block, so a slide left there would show up twice)
            Assert.Equal(
                ["Slide 2"],
                peer.GetChildren()
                    .Where(x => x.GetAutomationControlType() == AutomationControlType.Text)
                    .Select(x => x.GetName()),
                StringComparer.Ordinal);
        }
        finally
        {
            window.Close();
        }
    }

    #endregion

    #region Accessibility Tests

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AutoPlay_ThePausePlayButton_PausesAndResumes(AtcLook look)
    {
        var carousel = CreateCarousel("Slide 1", "Slide 2");
        carousel.AutoPlay = true;
        carousel.AreAnimationsEnabled = static () => true;
        var window = Show(carousel, look);

        try
        {
            var button = PlayPauseButton(carousel);

            Assert.Equal(Visibility.Visible, button.Visibility);
            Assert.True(carousel.IsAutoPlayRunning);
            Assert.Equal(Atc.Wpf.Controls.Resources.Miscellaneous.PauseSlideShow, AutomationProperties.GetName(button));

            Click(button);

            Assert.True(carousel.IsAutoPlayPaused);
            Assert.False(carousel.IsAutoPlayRunning);
            Assert.Equal(Atc.Wpf.Controls.Resources.Miscellaneous.PlaySlideShow, AutomationProperties.GetName(button));

            Click(button);

            Assert.False(carousel.IsAutoPlayPaused);
            Assert.True(carousel.IsAutoPlayRunning);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void WithoutAutoPlay_ThereIsNoPausePlayButton(AtcLook look)
    {
        var carousel = CreateCarousel("Slide 1", "Slide 2");
        var window = Show(carousel, look);

        try
        {
            Assert.Equal(Visibility.Collapsed, PlayPauseButton(carousel).Visibility);
            Assert.False(carousel.IsAutoPlayRunning);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AutoPlayPaused_SetFromCode_StopsAndRestartsTheTimer(
        AtcLook look)
    {
        var carousel = CreateCarousel("Slide 1", "Slide 2");
        carousel.AutoPlay = true;
        carousel.AreAnimationsEnabled = static () => true;
        var window = Show(carousel, look);

        try
        {
            carousel.IsAutoPlayPaused = true;
            Assert.False(carousel.IsAutoPlayRunning);

            carousel.IsAutoPlayPaused = false;
            Assert.True(carousel.IsAutoPlayRunning);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void WithoutWindowsAnimations_AutoPlayStartsPaused_AndSlidesChangeAtOnce(
        AtcLook look)
    {
        var carousel = CreateCarousel("Slide 1", "Slide 2");
        carousel.AutoPlay = true;
        carousel.TransitionType = CarouselTransitionType.Slide;
        carousel.AreAnimationsEnabled = static () => false;
        var window = Show(carousel, look);

        try
        {
            Assert.True(carousel.IsAutoPlayPaused);
            Assert.False(carousel.IsAutoPlayRunning);

            carousel.Next();

            Assert.Equal(1, carousel.SelectedIndex);

            // The user can still start it
            Click(PlayPauseButton(carousel));
            Assert.True(carousel.IsAutoPlayRunning);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void AKeyPressedInTheCarousel_PausesAutoPlay_UntilTheFocusLeaves(
        AtcLook look)
    {
        var other = new Button { Content = "Other" };
        var carousel = CreateCarousel("Slide 1", "Slide 2");
        carousel.AutoPlay = true;
        carousel.AreAnimationsEnabled = static () => true;
        var window = Show(new StackPanel { Children = { carousel, other } }, look);

        try
        {
            window.Activate();
            var dot = Dot(carousel, 0);
            dot.Focus();

            if (!dot.IsKeyboardFocused)
            {
                Assert.Skip("The test window could not get the keyboard focus on this machine.");
            }

            // The focus alone (here from code, as from a mouse click) leaves auto-play running
            Assert.True(carousel.IsAutoPlayRunning);

            dot.RaiseEvent(KeyPress.CreateArgs(Keyboard.PreviewKeyDownEvent, Key.Tab));
            Assert.False(carousel.IsAutoPlayRunning);

            other.Focus();
            Assert.True(carousel.IsAutoPlayRunning);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Dots_AreUpdatedInPlace_AndTheShownSlidesDotIsTheTabStop(
        AtcLook look)
    {
        var carousel = CreateCarousel("Slide 1", "Slide 2", "Slide 3");
        carousel.TransitionType = CarouselTransitionType.None;
        var window = Show(carousel, look);

        try
        {
            var dots = Dots(carousel);

            carousel.GoToSlide(2);

            Assert.Equal(dots, Dots(carousel));
            Assert.Equal([false, false, true], dots.Select(x => x.IsSelected));
            Assert.Equal([false, false, true], dots.Select(KeyboardNavigation.GetIsTabStop));
            Assert.All(dots, x => Assert.True(x.Focusable));

            carousel.Items.Add("Slide 4");

            Assert.Equal(4, Dots(carousel).Count);
            Assert.Equal([false, false, true, false], Dots(carousel).Select(x => x.IsSelected));
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Dots_ClickingOne_GoesToItsSlide(AtcLook look)
    {
        var carousel = CreateCarousel("Slide 1", "Slide 2", "Slide 3");
        carousel.TransitionType = CarouselTransitionType.None;
        var window = Show(carousel, look);

        try
        {
            Dot(carousel, 2).RaiseEvent(
                new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
                {
                    RoutedEvent = Mouse.MouseDownEvent,
                });

            Assert.Equal(2, carousel.SelectedIndex);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Dots_KeepTheirSize_AndReactToTheMouseAroundASmallDot(
        AtcLook look)
    {
        var carousel = CreateCarousel("Slide 1", "Slide 2");
        var window = Show(carousel, look);

        try
        {
            // The dot and the space after it (10 + 8 in the Classic look, 6 + 8 in the Fluent look)
            var dot = Dot(carousel, 0);
            Assert.Equal(carousel.IndicatorSize + carousel.IndicatorSpacing, dot.ActualWidth);
            Assert.Equal(carousel.IndicatorSize, dot.ActualHeight);

            // 3 px above the dot's own box, still inside the 18 px square around it
            var hit = VisualTreeHelper.HitTest(dot, new Point(dot.ActualWidth / 2, -3));

            Assert.Same(dot, hit?.VisualHit);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Dots_TheArrowKeysChangeTheSlide_AndTheFocusFollows(AtcLook look)
    {
        var carousel = CreateCarousel("Slide 1", "Slide 2", "Slide 3");
        carousel.TransitionType = CarouselTransitionType.None;
        var window = Show(carousel, look);

        try
        {
            Dot(carousel, 0).Focus();

            KeyPress.Send(Dot(carousel, 0), Key.Right);

            Assert.Equal(1, carousel.SelectedIndex);
            Assert.True(Dot(carousel, 1).IsFocused);

            KeyPress.Send(Dot(carousel, 1), Key.End);

            Assert.Equal(2, carousel.SelectedIndex);
            Assert.True(Dot(carousel, 2).IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Dots_OnTheSide_UseUpAndDown_AndAreSpacedAlongThePanel(
        AtcLook look)
    {
        var carousel = CreateCarousel("Slide 1", "Slide 2", "Slide 3");
        carousel.TransitionType = CarouselTransitionType.None;
        carousel.IndicatorPosition = IndicatorPosition.Right;
        var window = Show(carousel, look);

        try
        {
            var dot = Dot(carousel, 0);
            Assert.Equal(carousel.IndicatorSize, dot.ActualWidth);
            Assert.Equal(carousel.IndicatorSize + carousel.IndicatorSpacing, dot.ActualHeight);

            dot.Focus();
            KeyPress.Send(dot, Key.Down);

            Assert.Equal(1, carousel.SelectedIndex);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Dots_FollowIndicatorSizeAndSpacingChangedAfterLoad(AtcLook look)
    {
        var carousel = CreateCarousel("Slide 1", "Slide 2");
        var window = Show(carousel, look);

        try
        {
            carousel.IndicatorSize = 14;
            carousel.IndicatorSpacing = 10;
            ThemedHost.Pump();

            Assert.Equal(24, Dot(carousel, 0).ActualWidth);
            Assert.Equal(14, Dot(carousel, 0).ActualHeight);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic, true, true, true)]
    [InlineData(AtcLook.Classic, false, false, false)]
    [InlineData(AtcLook.Fluent, true, true, true)]
    [InlineData(AtcLook.Fluent, false, false, false)]
    public void Arrows_WithoutALoop_AreOffAtTheEnds(
        AtcLook look,
        bool isInfiniteLoop,
        bool previousEnabledAtStart,
        bool nextEnabledAtEnd)
    {
        var carousel = CreateCarousel("Slide 1", "Slide 2");
        carousel.IsInfiniteLoop = isInfiniteLoop;
        carousel.TransitionType = CarouselTransitionType.None;
        var window = Show(carousel, look);

        try
        {
            var previous = (Button)carousel.Template.FindName("PART_PreviousButton", carousel);
            var next = (Button)carousel.Template.FindName("PART_NextButton", carousel);

            Assert.Equal(previousEnabledAtStart, previous.IsEnabled);
            Assert.True(next.IsEnabled);

            carousel.Next();

            Assert.True(previous.IsEnabled);
            Assert.Equal(nextEnabledAtEnd, next.IsEnabled);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Arrows_TheNextArrowTurnedOffWithTheFocus_LeavesTheFocusInTheCarousel(
        AtcLook look)
    {
        var carousel = CreateCarousel("Slide 1", "Slide 2");
        carousel.IsInfiniteLoop = false;
        carousel.TransitionType = CarouselTransitionType.None;
        var window = Show(carousel, look);

        try
        {
            var next = (Button)carousel.Template.FindName("PART_NextButton", carousel);
            next.Focus();

            Click(next);

            Assert.False(next.IsEnabled);
            Assert.True(carousel.IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ASlideWithTheFocus_LeavesTheFocusInTheCarouselWhenItGoes(
        AtcLook look)
    {
        var first = new Button { Content = "First" };
        var carousel = new Carousel { Width = 400, Height = 200, TransitionType = CarouselTransitionType.None };
        carousel.Items.Add(first);
        carousel.Items.Add(new Button { Content = "Second" });
        var window = Show(carousel, look);

        try
        {
            first.Focus();
            Assert.True(first.IsFocused);

            carousel.Next();

            Assert.True(carousel.IsFocused);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void UiAutomation_TheDotsAreRadioButtons_AndTheShownSlideIsTheSelection(
        AtcLook look)
    {
        var carousel = CreateCarousel("First", "Second", "Third");
        carousel.TransitionType = CarouselTransitionType.None;
        var window = Show(carousel, look);

        try
        {
            var peer = UIElementAutomationPeer.CreatePeerForElement(carousel);
            var dots = peer.GetChildren()
                .Where(x => x.GetAutomationControlType() == AutomationControlType.RadioButton)
                .ToList();

            Assert.Equal(
                new[] { 1, 2, 3 }.Select(x => string.Format(CultureInfo.CurrentCulture, Atc.Wpf.Controls.Resources.Miscellaneous.Slide1, x)),
                dots.Select(x => x.GetName()),
                StringComparer.Ordinal);
            Assert.Equal([1, 2, 3], dots.Select(x => x.GetPositionInSet()));
            Assert.All(dots, x => Assert.Equal(3, x.GetSizeOfSet()));
            Assert.Equal([true, false, false], dots.Select(x => SelectionItem(x).IsSelected));
            Assert.Equal(carousel.GetSlidePositionText(0), peer.GetItemStatus());

            var selection = (ISelectionProvider)peer.GetPattern(PatternInterface.Selection);
            Assert.False(selection.CanSelectMultiple);
            Assert.Single(selection.GetSelection());

            SelectionItem(dots[2]).Select();

            Assert.Equal(2, carousel.SelectedIndex);
            Assert.True(SelectionItem(dots[2]).IsSelected);
            Assert.Equal(
                string.Format(CultureInfo.CurrentCulture, Atc.Wpf.Controls.Resources.Miscellaneous.SlideOf2, 3, 3),
                peer.GetItemStatus());
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Rendering_AndChangingSlides_LogsNoBindingErrors(AtcLook look)
    {
        using var trace = BindingTraceCapture.Start();
        var carousel = CreateCarousel("Slide 1", "Slide 2", "Slide 3");
        carousel.AutoPlay = true;
        carousel.TransitionDuration = 20;
        var window = Show(carousel, look);

        try
        {
            carousel.GoToSlide(2);
            WaitUntil(() => carousel.SelectedIndex == 2);
            carousel.IsAutoPlayPaused = true;
            carousel.IndicatorPosition = IndicatorPosition.Left;
            ThemedHost.Pump();

            Assert.True(
                trace.Events.Count == 0,
                string.Join(Environment.NewLine, trace.Events.Select(x => $"{x.Id}: {x.Message}")));
        }
        finally
        {
            window.Close();
        }
    }

    #endregion

    #region Helpers

    private static Carousel CreateCarousel(params string[] slides)
    {
        var carousel = new Carousel { Width = 400, Height = 200 };

        foreach (var slide in slides)
        {
            carousel.Items.Add(slide);
        }

        return carousel;
    }

    private static Button PlayPauseButton(Carousel carousel)
        => (Button)carousel.Template.FindName("PART_PlayPauseButton", carousel);

    private static CarouselIndicator Dot(
        Carousel carousel,
        int index)
        => Assert.IsType<CarouselIndicator>(carousel.GetIndicator(index));

    private static List<CarouselIndicator> Dots(Carousel carousel)
        => Enumerable.Range(0, carousel.Items.Count)
            .Select(i => Dot(carousel, i))
            .ToList();

    private static ISelectionItemProvider SelectionItem(AutomationPeer peer)
        => (ISelectionItemProvider)peer.GetPattern(PatternInterface.SelectionItem);

    private static void Click(Button button)
        => button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));

    private static Window Show(
        FrameworkElement content,
        AtcLook look)
        => ThemedHost.Show(content, ThemedHost.InLook("DataDisplay/Carousel.xaml", look), (typeof(Carousel), "AtcApps.Styles.Carousel"));

    private static void WaitUntil(Func<bool> condition)
    {
        var stopwatch = Stopwatch.StartNew();

        while (!condition())
        {
            Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(5), "Timed out.");
            DispatcherHelper.DoEvents();
            Thread.Sleep(10);
        }

        DispatcherHelper.DoEvents();
    }

    #endregion
}