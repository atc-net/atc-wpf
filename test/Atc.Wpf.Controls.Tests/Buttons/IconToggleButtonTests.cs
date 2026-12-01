namespace Atc.Wpf.Controls.Tests.Buttons;

/// <summary>
/// The icon toggle button: an icon (and, if wanted, a label) for its state, from a built-in pair (<see cref="IconToggleKind"/>),
/// an application's own pair (<see cref="IconTogglePreset"/>) or two icons of its own. The default labels are
/// translated, own labels win, the label is always the tooltip and the automation name, and the value is a plain true or false.
/// </summary>
public sealed class IconToggleButtonTests
{
    public static TheoryData<IconToggleKind> BuiltInKinds()
    {
        var data = new TheoryData<IconToggleKind>();
        foreach (var kind in Enum.GetValues<IconToggleKind>().Where(x => x != IconToggleKind.Custom))
        {
            data.Add(kind);
        }

        return data;
    }

    [StaFact]
    public void ALock_ShowsAClosedLockAndLocked_WhenOn_AndAnOpenOneAndUnlocked_WhenOff()
        => InEnglish(() =>
        {
            var toggle = new IconToggleButton { Kind = IconToggleKind.Lock, IsOn = true };

            Assert.Same(IconToggleIcons.LockClosed, toggle.ActualIcon);
            Assert.Equal("Locked", toggle.ActualLabel);
            toggle.IsOn = false;
            Assert.Same(IconToggleIcons.LockOpen, toggle.ActualIcon);
            Assert.Equal("Unlocked", toggle.ActualLabel);
        });

    [StaTheory]
    [MemberData(nameof(BuiltInKinds))]
    public void EveryBuiltInKind_HasAnIconAndALabelForOnAndForOff_ThatDiffer(
        IconToggleKind kind)
        => InEnglish(() =>
        {
            var toggle = new IconToggleButton { Kind = kind, IsOn = true };
            var onIcon = toggle.ActualIcon;
            var onLabel = toggle.ActualLabel;

            toggle.IsOn = false;

            Assert.NotNull(onIcon);
            Assert.NotNull(toggle.ActualIcon);
            Assert.NotSame(onIcon, toggle.ActualIcon);
            Assert.False(string.IsNullOrWhiteSpace(onLabel));
            Assert.False(string.IsNullOrWhiteSpace(toggle.ActualLabel));
            Assert.NotEqual(onLabel, toggle.ActualLabel, StringComparer.Ordinal);
        });

    [StaFact]
    public void TheDefaultLabels_AreTranslated()
    {
        var culture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo("da-DK");

            var toggle = new IconToggleButton { Kind = IconToggleKind.Lock, IsOn = true };

            Assert.Equal("Låst", toggle.ActualLabel);
        }
        finally
        {
            CultureInfo.CurrentUICulture = culture;
        }
    }

    [StaFact]
    public void APreset_WinsOverTheKind_AndOwnLabelsWinOverThePreset()
        => InEnglish(() =>
        {
            var on = IconToggleIcons.Create("M0,0 L10,10");
            var off = IconToggleIcons.Create("M10,0 L0,10");
            var preset = new IconTogglePreset(on, off, () => "Branch", () => "Straight", Brushes.Orange, Brushes.Blue);

            var toggle = new IconToggleButton { Kind = IconToggleKind.Lock, Preset = preset, IsOn = true };

            Assert.Same(on, toggle.ActualIcon);
            Assert.Equal("Branch", toggle.ActualLabel);
            toggle.CheckedLabel = "Turnout to the branch";
            Assert.Equal("Turnout to the branch", toggle.ActualLabel);
            toggle.IsOn = false;
            Assert.Same(off, toggle.ActualIcon);
            Assert.Equal("Straight", toggle.ActualLabel);
        });

    [StaFact]
    public void ACustomToggle_ShowsTheIconsAndLabelsItIsGiven()
        => InEnglish(() =>
        {
            var on = IconToggleIcons.Create("M0,0 L10,10");
            var off = IconToggleIcons.Create("M10,0 L0,10");

            var toggle = new IconToggleButton
            {
                Kind = IconToggleKind.Custom,
                CheckedIcon = on,
                UncheckedIcon = off,
                CheckedLabel = "Snap on",
                UncheckedLabel = "Snap off",
            };

            Assert.Same(off, toggle.ActualIcon);
            Assert.Equal("Snap off", toggle.ActualLabel);
            toggle.IsOn = true;
            Assert.Same(on, toggle.ActualIcon);
        });

    [StaFact]
    public void InColour_EachStateHasItsColour_AndInBlackAndWhite_TheForegroundIsUsed()
        => InEnglish(() =>
        {
            var foreground = new SolidColorBrush(Colors.Black);
            var toggle = new IconToggleButton { Kind = IconToggleKind.Lock, IsOn = true, Foreground = foreground };

            toggle.ColorMode = IconToggleColorMode.Colored;
            Assert.Same(IconToggleIcons.LockedBrush, toggle.ActualIconBrush);
            toggle.CheckedBrush = Brushes.Red;
            Assert.Same(Brushes.Red, toggle.ActualIconBrush);
            toggle.ColorMode = IconToggleColorMode.Monochrome;
            Assert.Same(foreground, toggle.ActualIconBrush);
        });

    [StaFact]
    public void AFavorite_IsAFilledStar_WhenOn_AndAnOutline_WhenOff()
        => InEnglish(() =>
        {
            var toggle = new IconToggleButton { Kind = IconToggleKind.Favorite, IsOn = true, ColorMode = IconToggleColorMode.Colored };

            Assert.Same(toggle.ActualIconBrush, toggle.ActualIconFill);
            toggle.IsOn = false;
            Assert.Null(toggle.ActualIconFill);
        });

    [StaFact]
    public void TheLabel_IsTheTooltipAndTheAutomationName_WithOrWithoutTheLabelShown()
        => InEnglish(() =>
        {
            var toggle = new IconToggleButton { Kind = IconToggleKind.Visibility, IsOn = true };

            Assert.Equal("Visible", toggle.ToolTip);
            Assert.Equal("Visible", AutomationProperties.GetName(toggle));
            toggle.ShowLabel = false;
            toggle.IsOn = false;
            Assert.Equal("Hidden", toggle.ToolTip);
            toggle.ShowToolTip = false;
            Assert.Null(toggle.ToolTip);
        });

    [StaFact]
    public void AnOwnTooltip_IsLeftAlone()
        => InEnglish(() =>
        {
            var toggle = new IconToggleButton { Kind = IconToggleKind.Lock, ToolTip = "Lock the layer" };

            toggle.IsOn = true;

            Assert.Equal("Lock the layer", toggle.ToolTip);
        });

    [StaFact]
    public void TheValue_IsAPlainTrueOrFalse_AndAToggleOnlyFlipsIt()
    {
        var toggle = new IconToggleButton { Kind = IconToggleKind.Lock };
        var provider = (IToggleProvider)new ToggleButtonAutomationPeer(toggle);

        Assert.False(toggle.IsOn);
        toggle.IsThreeState = true;
        Assert.False(toggle.IsThreeState);
        provider.Toggle();
        Assert.True(toggle.IsOn);
        Assert.True(toggle.IsChecked);
        provider.Toggle();
        Assert.False(toggle.IsOn);
        toggle.IsChecked = null;
        Assert.False(toggle.IsOn);
        Assert.False(toggle.IsChecked);
    }

    [StaTheory]
    [InlineData(IconToggleKind.Expand, true)]
    [InlineData(IconToggleKind.Direction, true)]
    [InlineData(IconToggleKind.SidePanel, true)]
    [InlineData(IconToggleKind.ExpandAll, false)]
    [InlineData(IconToggleKind.Lock, false)]
    [InlineData(IconToggleKind.Notification, false)]
    [InlineData(IconToggleKind.Play, false)]
    [InlineData(IconToggleKind.Custom, false)]
    public void OnlyAnIconWithADirection_IsMirroredRightToLeft(
        IconToggleKind kind,
        bool isDirectional)
    {
        var toggle = new IconToggleButton { Kind = kind, FlowDirection = FlowDirection.RightToLeft };

        Assert.Equal(isDirectional, toggle.IsActualIconDirectional);
        toggle.IsOn = true;
        Assert.Equal(isDirectional, toggle.IsActualIconDirectional);
    }

    [StaFact]
    public void AnApplicationsOwnPair_IsNotMirrored_UnlessItSaysItHasADirection()
    {
        var plain = new IconTogglePreset(IconToggleIcons.LockClosed, IconToggleIcons.LockOpen, () => "On", () => "Off", Brushes.Black, Brushes.Gray);
        var directional = new IconTogglePreset(IconToggleIcons.ArrowRight, IconToggleIcons.ArrowLeft, () => "On", () => "Off", Brushes.Black, Brushes.Gray, isDirectional: true);
        var toggle = new IconToggleButton { Kind = IconToggleKind.Expand, Preset = plain };

        Assert.False(toggle.IsActualIconDirectional);
        toggle.Preset = directional;
        Assert.True(toggle.IsActualIconDirectional);
    }

    [Fact]
    public void EveryIcon_IsFrozenAndDrawsSomething_SoItCanBeSharedByAnyNumberOfButtons()
    {
        var icons = typeof(IconToggleIcons)
            .GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Where(x => x.PropertyType == typeof(Geometry))
            .Select(x => (x.Name, Icon: (Geometry)x.GetValue(obj: null)!))
            .ToList();

        Assert.NotEmpty(icons);
        Assert.All(icons, x => Assert.True(x.Icon.IsFrozen, x.Name));
        Assert.All(icons, x => Assert.False(x.Icon.Bounds.IsEmpty, x.Name));
    }

    [StaFact]
    public void HighlightWhenOn_IsOff_ByDefault()
        => Assert.False(new IconToggleButton().HighlightWhenOn);

    private static void InEnglish(Action test)
    {
        var culture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo("en-US");
            test();
        }
        finally
        {
            CultureInfo.CurrentUICulture = culture;
        }
    }
}