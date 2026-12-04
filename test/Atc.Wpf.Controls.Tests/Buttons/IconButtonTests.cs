namespace Atc.Wpf.Controls.Tests.Buttons;

/// <summary>
/// The icon button: a single icon for an action, from a built-in kind (<see cref="IconButtonKind"/>) or an icon of its
/// own (any line drawing, the icon toggle's included). The default labels are translated, an own label wins, the label
/// is the tooltip and the automation name, and only an icon with a direction is mirrored right to left.
/// </summary>
public sealed class IconButtonTests
{
    public static TheoryData<IconButtonKind> BuiltInKinds()
    {
        var data = new TheoryData<IconButtonKind>();

        foreach (var kind in Enum.GetValues<IconButtonKind>().Where(x => x != IconButtonKind.Custom))
        {
            data.Add(kind);
        }

        return data;
    }

    [StaFact]
    public void Defaults_MatchTheIconToggle()
    {
        var sut = new IconButton();

        Assert.Equal(IconButtonKind.Custom, sut.Kind);
        Assert.True(sut.ShowLabel);
        Assert.True(sut.ShowToolTip);
        Assert.Equal(IconColorMode.Monochrome, sut.ColorMode);
        Assert.Equal(16d, sut.IconSize);
        Assert.Null(sut.ActualIcon);
        Assert.Equal(string.Empty, sut.ActualLabel);
        Assert.Null(sut.ToolTip);
    }

    [StaFact]
    public void AKind_ShowsItsIconAndLabel()
        => InEnglish(() =>
        {
            var sut = new IconButton { Kind = IconButtonKind.Delete };

            Assert.Same(ActionIcons.Trash, sut.ActualIcon);
            Assert.Equal("Delete", sut.ActualLabel);

            sut.Kind = IconButtonKind.Add;

            Assert.Same(ActionIcons.Plus, sut.ActualIcon);
            Assert.Equal("Add", sut.ActualLabel);
        });

    [StaTheory]
    [MemberData(nameof(BuiltInKinds))]
    public void EveryBuiltInKind_HasAnIconAndALabel(IconButtonKind kind)
        => InEnglish(() =>
        {
            var sut = new IconButton { Kind = kind };

            Assert.NotNull(sut.ActualIcon);
            Assert.False(string.IsNullOrWhiteSpace(sut.ActualLabel));
        });

    [StaFact]
    public void EveryBuiltInKind_HasAnIconAndALabelOfItsOwn()
        => InEnglish(() =>
        {
            var kinds = Enum.GetValues<IconButtonKind>().Where(x => x != IconButtonKind.Custom).ToList();
            var buttons = kinds.Select(x => new IconButton { Kind = x }).ToList();

            Assert.Equal(kinds.Count, buttons.Select(x => x.ActualIcon).Distinct().Count());
            Assert.Equal(kinds.Count, buttons.Select(x => x.ActualLabel).Distinct(StringComparer.Ordinal).Count());
        });

    [StaTheory]
    [InlineData("da-DK", "Slet")]
    [InlineData("de-DE", "Löschen")]
    public void TheDefaultLabels_AreTranslated(
        string cultureName,
        string expected)
    {
        var culture = CultureInfo.CurrentUICulture;

        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo(cultureName);

            var sut = new IconButton { Kind = IconButtonKind.Delete };

            Assert.Equal(expected, sut.ActualLabel);
        }
        finally
        {
            CultureInfo.CurrentUICulture = culture;
        }
    }

    [StaFact]
    public void AnOwnIconAndLabel_WinOverTheKind()
        => InEnglish(() =>
        {
            var sut = new IconButton { Kind = IconButtonKind.Delete, Icon = ObjectIcons.Pin, Label = "Pin the panel" };

            Assert.Same(ObjectIcons.Pin, sut.ActualIcon);
            Assert.Equal("Pin the panel", sut.ActualLabel);
            Assert.Equal("Pin the panel", sut.ToolTip);

            sut.Icon = null;
            sut.Label = null;

            Assert.Same(ActionIcons.Trash, sut.ActualIcon);
            Assert.Equal("Delete", sut.ActualLabel);
        });

    [StaFact]
    public void InColour_TheKindHasItsColour_AnOwnBrushWins_AndInBlackAndWhite_TheForegroundIsUsed()
        => InEnglish(() =>
        {
            var foreground = new SolidColorBrush(Colors.Black);
            var sut = new IconButton { Kind = IconButtonKind.Delete, Foreground = foreground };

            Assert.Same(foreground, sut.ActualIconBrush);

            sut.ColorMode = IconColorMode.Colored;

            Assert.Same(IconBrushes.Bad, sut.ActualIconBrush);

            sut.IconBrush = Brushes.Orange;

            Assert.Same(Brushes.Orange, sut.ActualIconBrush);

            sut.ColorMode = IconColorMode.Monochrome;

            Assert.Same(foreground, sut.ActualIconBrush);
        });

    [StaFact]
    public void AnOwnIcon_InColourWithoutABrush_TakesTheForeground()
    {
        var foreground = new SolidColorBrush(Colors.Black);
        var sut = new IconButton { Icon = ObjectIcons.Pin, ColorMode = IconColorMode.Colored, Foreground = foreground };

        Assert.Same(foreground, sut.ActualIconBrush);
    }

    [StaFact]
    public void TheLabel_IsTheTooltipAndTheAutomationName_WithOrWithoutTheLabelShown()
        => InEnglish(() =>
        {
            var sut = new IconButton { Kind = IconButtonKind.Save };

            Assert.Equal("Save", sut.ToolTip);
            Assert.Equal("Save", AutomationProperties.GetName(sut));

            sut.ShowLabel = false;

            Assert.Equal("Save", sut.ToolTip);

            sut.ShowToolTip = false;

            Assert.Null(sut.ToolTip);
            Assert.Equal("Save", AutomationProperties.GetName(sut));
        });

    [StaFact]
    public void AnOwnTooltipAndAutomationName_AreLeftAlone()
        => InEnglish(() =>
        {
            var sut = new IconButton { ToolTip = "Delete the layer" };
            AutomationProperties.SetName(sut, "Delete layer");

            sut.Kind = IconButtonKind.Delete;

            Assert.Equal("Delete the layer", sut.ToolTip);
            Assert.Equal("Delete layer", AutomationProperties.GetName(sut));
        });

    [StaFact]
    public void AClick_RunsTheCommand()
    {
        var runs = 0;
        var sut = new IconButton { Kind = IconButtonKind.Refresh, Command = new Atc.XamlToolkit.Command.RelayCommand(() => runs++) };

        ((IInvokeProvider)new ButtonAutomationPeer(sut).GetPattern(PatternInterface.Invoke)!).Invoke();
        Dispatcher.CurrentDispatcher.Invoke(static () => { }, DispatcherPriority.ContextIdle);

        Assert.Equal(1, runs);
    }

    [StaTheory]
    [InlineData(IconButtonKind.Back, true)]
    [InlineData(IconButtonKind.Forward, true)]
    [InlineData(IconButtonKind.Undo, true)]
    [InlineData(IconButtonKind.Redo, true)]
    [InlineData(IconButtonKind.Delete, false)]
    [InlineData(IconButtonKind.Play, false)]
    [InlineData(IconButtonKind.MoveUp, false)]
    [InlineData(IconButtonKind.Custom, false)]
    public void OnlyAnIconWithADirection_IsMirroredRightToLeft(
        IconButtonKind kind,
        bool isDirectional)
    {
        var sut = new IconButton { Kind = kind, FlowDirection = FlowDirection.RightToLeft };

        Assert.Equal(isDirectional, sut.IsActualIconDirectional);
    }

    [StaFact]
    public void AnOwnIcon_IsNotMirrored_UnlessItSaysItHasADirection()
    {
        var sut = new IconButton { Kind = IconButtonKind.Back, Icon = NavigationIcons.ArrowRight };

        Assert.False(sut.IsActualIconDirectional);

        sut.IsIconDirectional = true;

        Assert.True(sut.IsActualIconDirectional);
    }

    [StaFact]
    public void EveryKindsIcon_IsOneOfTheSharedIcons_SoItLooksLikeTheToggles()
    {
        var shared = BuiltInIcons.All().Select(x => x.Icon).ToHashSet();

        foreach (var kind in Enum.GetValues<IconButtonKind>().Where(x => x != IconButtonKind.Custom))
        {
            Assert.Contains(new IconButton { Kind = kind }.ActualIcon, shared);
        }
    }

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