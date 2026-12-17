namespace Atc.Wpf.Controls.Tests.DataDisplay;

[Collection(nameof(PackResourceTestGroup))]
public sealed class AlertTests
{
    private const string Dictionary = "DataDisplay/Alert.xaml";

    [StaTheory]
    [InlineData(AtcLook.Classic, AlertVariant.Filled)]
    [InlineData(AtcLook.Classic, AlertVariant.Outlined)]
    [InlineData(AtcLook.Classic, AlertVariant.Text)]
    [InlineData(AtcLook.Fluent, AlertVariant.Filled)]
    [InlineData(AtcLook.Fluent, AlertVariant.Outlined)]
    [InlineData(AtcLook.Fluent, AlertVariant.Text)]
    public void EverySeverity_HasItsOwnColors(
        AtcLook look,
        AlertVariant variant)
    {
        var looks = new List<string>();

        foreach (var severity in Enum.GetValues<AlertSeverity>())
        {
            var alert = new Alert { Severity = severity, Variant = variant, Content = "Message" };
            var window = Show(alert, look);

            try
            {
                var border = ThemedHost.Part<Border>(alert, "PART_Border");
                looks.Add($"{Describe(border.Background)}|{Describe(border.BorderBrush)}|{Describe(alert.Foreground)}|{Describe(DefaultIconColor(alert))}");
            }
            finally
            {
                window.Close();
            }
        }

        Assert.Equal(looks.Count, looks.Distinct(StringComparer.Ordinal).Count());
    }

    [StaTheory]
    [InlineData(AtcLook.Classic, AlertVariant.Filled, AlertSeverity.Error)]
    [InlineData(AtcLook.Classic, AlertVariant.Outlined, AlertSeverity.Success)]
    [InlineData(AtcLook.Classic, AlertVariant.Text, AlertSeverity.Warning)]
    [InlineData(AtcLook.Fluent, AlertVariant.Filled, AlertSeverity.Error)]
    [InlineData(AtcLook.Fluent, AlertVariant.Outlined, AlertSeverity.Success)]
    [InlineData(AtcLook.Fluent, AlertVariant.Text, AlertSeverity.Warning)]
    public void OverrideBrushes_WinOverTheSeverityColors(
        AtcLook look,
        AlertVariant variant,
        AlertSeverity severity)
    {
        var background = new SolidColorBrush(Colors.Olive);
        var foreground = new SolidColorBrush(Colors.Navy);
        var border = new SolidColorBrush(Colors.Maroon);
        var alert = new Alert
        {
            Severity = severity,
            Variant = variant,
            AlertBackground = background,
            AlertForeground = foreground,
            AlertBorderBrush = border,
        };

        var window = Show(alert, look);

        try
        {
            var partBorder = ThemedHost.Part<Border>(alert, "PART_Border");
            Assert.Same(background, partBorder.Background);
            Assert.Same(border, partBorder.BorderBrush);
            Assert.Same(foreground, alert.Foreground);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void CloseButton_IsHiddenUnlessDismissible(AtcLook look)
    {
        var alert = new Alert();

        var window = Show(alert, look);

        try
        {
            var button = ThemedHost.Part<Button>(alert, "PART_CloseButton");
            Assert.Equal(Visibility.Collapsed, button.Visibility);

            alert.IsDismissible = true;
            ThemedHost.Pump();

            Assert.Equal(Visibility.Visible, button.Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void ClickingClose_RaisesCloseClickOnce(AtcLook look)
    {
        var alert = new Alert { IsDismissible = true };
        var closed = 0;
        alert.CloseClick += (_, _) => closed++;

        var window = Show(alert, look);

        try
        {
            var button = ThemedHost.Part<Button>(alert, "PART_CloseButton");
            var args = new RoutedEventArgs(ButtonBase.ClickEvent);

            button.RaiseEvent(args);

            Assert.Equal(1, closed);
            Assert.True(args.Handled);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void CustomIcon_ReplacesTheDefaultIcon_AndShowIconFalseHidesBoth(
        AtcLook look)
    {
        var alert = new Alert { Icon = "!" };

        var window = Show(alert, look);

        try
        {
            Assert.Equal(Visibility.Visible, ThemedHost.Part<UIElement>(alert, "PART_Icon").Visibility);
            Assert.Equal(Visibility.Collapsed, ThemedHost.Part<UIElement>(alert, "PART_DefaultIcon").Visibility);

            alert.ShowIcon = false;
            ThemedHost.Pump();

            Assert.Equal(Visibility.Collapsed, ThemedHost.Part<UIElement>(alert, "PART_Icon").Visibility);
            Assert.Equal(Visibility.Collapsed, ThemedHost.Part<UIElement>(alert, "PART_DefaultIcon").Visibility);
        }
        finally
        {
            window.Close();
        }
    }

    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void Pulsing_AnimatesTheBorderOpacity_UntilTurnedOff(AtcLook look)
    {
        var alert = new Alert { IsPulsing = true };

        var window = Show(alert, look);

        try
        {
            var border = ThemedHost.Part<Border>(alert, "PART_Border");
            Assert.True(border.HasAnimatedProperties);

            alert.IsPulsing = false;

            Assert.False(border.HasAnimatedProperties);
            Assert.Equal(1.0, border.Opacity);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// A pulse repeats forever; an alert taken off screen (e.g. dismissed) must not keep its animation clock
    /// running, and it pulses again when it is shown again.
    /// </summary>
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void PulsingAlert_StopsWhenUnloaded_AndResumesWhenLoadedAgain(
        AtcLook look)
    {
        var alert = new Alert { IsPulsing = true };
        var host = new ContentControl { Content = alert };

        var window = Show(host, look);

        try
        {
            var border = ThemedHost.Part<Border>(alert, "PART_Border");
            Assert.True(border.HasAnimatedProperties);

            host.Content = null;
            ThemedHost.Pump();
            Assert.False(border.HasAnimatedProperties);

            host.Content = alert;
            ThemedHost.Pump();
            Assert.True(ThemedHost.Part<Border>(alert, "PART_Border").HasAnimatedProperties);
            Assert.True(alert.IsPulsing);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// A keyboard user tabs to the close button, and a screen reader names it.
    /// </summary>
    [StaTheory]
    [InlineData(AtcLook.Classic)]
    [InlineData(AtcLook.Fluent)]
    public void CloseButton_IsATabStop_WithANameAndATooltip(AtcLook look)
    {
        var alert = new Alert { IsDismissible = true, Content = "Saved" };

        var window = Show(alert, look);

        try
        {
            var button = ThemedHost.Part<Button>(alert, "PART_CloseButton");

            Assert.True(button.Focusable);
            Assert.True(button.IsTabStop);
            Assert.False(string.IsNullOrWhiteSpace(AutomationProperties.GetName(button)));
            Assert.False(string.IsNullOrWhiteSpace(button.ToolTip as string));
            Assert.Equal(AutomationProperties.GetName(button), button.ToolTip);
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>
    /// A screen reader announces an alert when it is shown: an error at once, the others when it is idle.
    /// </summary>
    [StaTheory]
    [InlineData(AlertSeverity.Info, AutomationLiveSetting.Polite)]
    [InlineData(AlertSeverity.Success, AutomationLiveSetting.Polite)]
    [InlineData(AlertSeverity.Warning, AutomationLiveSetting.Polite)]
    [InlineData(AlertSeverity.Error, AutomationLiveSetting.Assertive)]
    public void Alert_IsALiveRegion_ThatFollowsTheSeverity(
        AlertSeverity severity,
        AutomationLiveSetting expected)
    {
        var alert = new Alert { Severity = severity, Content = "Message" };

        var peer = UIElementAutomationPeer.CreatePeerForElement(alert);

        Assert.NotNull(peer);
        Assert.Equal(expected, peer.GetLiveSetting());
        Assert.Equal("Message", peer.GetName());
        Assert.Equal(nameof(Alert), peer.GetClassName());
    }

    [StaFact]
    public void Alert_LiveSettingSetByTheApp_Wins()
    {
        var alert = new Alert { Severity = AlertSeverity.Error };
        AutomationProperties.SetLiveSetting(alert, AutomationLiveSetting.Polite);

        var peer = UIElementAutomationPeer.CreatePeerForElement(alert);

        Assert.Equal(AutomationLiveSetting.Polite, peer.GetLiveSetting());
    }

    private static string Describe(Brush? brush)
        => brush switch
        {
            SolidColorBrush solid => solid.Color.ToString(CultureInfo.InvariantCulture),
            null => "none",
            _ => brush.GetType().Name,
        };

    /// <summary>
    /// The color of the default icon: the fill or stroke of its first shape (in the Fluent look, the severity's circle).
    /// </summary>
    private static Brush? DefaultIconColor(Alert alert)
    {
        var shape = Descendants(ThemedHost.Part<DependencyObject>(alert, "PART_DefaultIcon"))
            .OfType<System.Windows.Shapes.Shape>()
            .First(x => x.Fill is not null || x.Stroke is not null);
        return shape.Fill ?? shape.Stroke;
    }

    private static IEnumerable<DependencyObject> Descendants(
        DependencyObject root)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            yield return child;

            foreach (var inner in Descendants(child))
            {
                yield return inner;
            }
        }
    }

    private static Window Show(
        FrameworkElement content,
        AtcLook look)
        => ThemedHost.Show(content, ThemedHost.InLook(Dictionary, look), (typeof(Alert), "AtcApps.Styles.Alert"));
}