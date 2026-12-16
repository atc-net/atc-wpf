namespace Atc.Wpf.Controls.Tests.Zoom;

public sealed class ZoomMiniMapTests : IDisposable
{
    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    /// <summary>
    /// The canvas is 10x wider than the laid-out minimap, so an on-screen thickness of 1 is 10 content units.
    /// </summary>
    private const string TemplateXaml = """
        <ControlTemplate
            xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
            xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
            xmlns:zoom="clr-namespace:Atc.Wpf.Controls.Zoom;assembly=Atc.Wpf.Controls"
            TargetType="zoom:ZoomMiniMap">
            <Canvas x:Name="PART_Content" Width="1000" Height="500">
                <Border x:Name="PART_DraggingBorder" BorderBrush="Blue" BorderThickness="10" />
                <Border x:Name="PART_SizingBorder" BorderBrush="Blue" BorderThickness="10" />
            </Canvas>
        </ControlTemplate>
        """;

    [StaFact]
    public void ViewportBorderBrush_SetBeforeTemplate_IsAppliedToTheViewportBorders()
    {
        var sut = new ZoomMiniMap { ViewportBorderBrush = Brushes.Red };

        var (dragging, sizing) = ApplyTemplate(sut);

        Assert.Same(Brushes.Red, dragging.BorderBrush);
        Assert.Same(Brushes.Red, sizing.BorderBrush);
    }

    [StaFact]
    public void ViewportBorderBrush_ChangedAfterTemplate_UpdatesTheViewportBorders()
    {
        var sut = new ZoomMiniMap();
        var (dragging, sizing) = ApplyTemplate(sut);

        sut.ViewportBorderBrush = Brushes.Green;

        Assert.Same(Brushes.Green, dragging.BorderBrush);
        Assert.Same(Brushes.Green, sizing.BorderBrush);
    }

    [StaFact]
    public void ViewportBorderBrush_ResetToNull_RestoresTheTemplateBrush()
    {
        var sut = new ZoomMiniMap { ViewportBorderBrush = Brushes.Red };
        var (dragging, _) = ApplyTemplate(sut);

        sut.ViewportBorderBrush = null;

        Assert.Equal(Colors.Blue, ((SolidColorBrush)dragging.BorderBrush).Color);
    }

    [StaFact]
    public void ViewportBorderThickness_Set_IsScaledToContentUnits()
    {
        var sut = new ZoomMiniMap { BorderThickness = new Thickness(1), ViewportBorderThickness = 2 };

        var (dragging, sizing) = ApplyTemplateAndLayout(sut);

        Assert.Equal(new Thickness(20), dragging.BorderThickness);
        Assert.Equal(new Thickness(20), sizing.BorderThickness);
    }

    [StaFact]
    public void ViewportBorderThickness_ChangedAfterLayout_UpdatesTheViewportBorders()
    {
        var sut = new ZoomMiniMap { BorderThickness = new Thickness(1) };
        var (dragging, sizing) = ApplyTemplateAndLayout(sut);

        sut.ViewportBorderThickness = 3;

        Assert.Equal(new Thickness(30), dragging.BorderThickness);
        Assert.Equal(new Thickness(30), sizing.BorderThickness);
    }

    [StaFact]
    public void ViewportBorderThickness_ResetToNull_FallsBackToBorderThickness()
    {
        var sut = new ZoomMiniMap { BorderThickness = new Thickness(1), ViewportBorderThickness = 2 };
        var (dragging, _) = ApplyTemplateAndLayout(sut);

        sut.ViewportBorderThickness = null;

        Assert.Equal(new Thickness(10), dragging.BorderThickness);
    }

    [StaFact]
    public void VisualElement_Replaced_StopsFollowingTheSizeOfThePreviousElement()
    {
        var first = new Border { Width = 100, Height = 50 };
        var second = new Border { Width = 200, Height = 100 };
        var host = new StackPanel();
        host.Children.Add(first);
        host.Children.Add(second);
        LayoutHost(host);
        var sut = new ZoomMiniMap();
        ApplyTemplate(sut);
        var canvas = (Canvas)sut.Template.FindName("PART_Content", sut);

        sut.VisualElement = first;
        sut.VisualElement = second;
        first.Width = 300;
        LayoutHost(host);

        Assert.Equal(200d, canvas.Width);
    }

    [StaFact]
    public void MouseDown_DataContextIsNotAZoomControl_IsIgnored()
    {
        var sut = new ZoomMiniMap { DataContext = "not a zoom control" };
        ApplyTemplate(sut);

        var exception = Record.Exception(() => sut.RaiseEvent(
            new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left) { RoutedEvent = Mouse.MouseDownEvent }));

        Assert.Null(exception);
    }

    [StaFact]
    public void ZoomBoxProperty_TheViewportFollowsAndDrivesTheBox()
    {
        // Arrange
        var box = NewZoomBox();
        var sut = new ZoomMiniMap { Width = 200, Height = 100, DataContext = "not a zoom control", ZoomBox = box };
        using var host = OffScreenHost.Show(new StackPanel { Children = { box, sut } });
        var dragging = (Border)sut.Template.FindName("PART_DraggingBorder", sut);

        // Act
        box.ContentOffsetX = 120;
        host.Settle();

        // Assert
        Assert.Equal(120d, Canvas.GetLeft(dragging));
        Canvas.SetLeft(dragging, 200);
        Assert.Equal(200d, box.ContentOffsetX);
    }

    [StaFact]
    public void ZoomBoxProperty_WinsOverTheDataContext()
    {
        // Arrange
        var fromDataContext = NewZoomBox();
        var given = NewZoomBox();
        var sut = new ZoomMiniMap { Width = 200, Height = 100, DataContext = fromDataContext, ZoomBox = given };
        using var host = OffScreenHost.Show(new StackPanel { Children = { fromDataContext, given, sut } });
        var dragging = (Border)sut.Template.FindName("PART_DraggingBorder", sut);

        // Act
        given.ContentOffsetX = 120;
        fromDataContext.ContentOffsetX = 40;
        host.Settle();

        // Assert
        Assert.Equal(120d, Canvas.GetLeft(dragging));
    }

    [StaFact]
    public void ZoomBoxProperty_Cleared_FallsBackToTheDataContext()
    {
        // Arrange
        var fromDataContext = NewZoomBox();
        var given = NewZoomBox();
        var sut = new ZoomMiniMap { Width = 200, Height = 100, DataContext = fromDataContext, ZoomBox = given };
        using var host = OffScreenHost.Show(new StackPanel { Children = { fromDataContext, given, sut } });
        var dragging = (Border)sut.Template.FindName("PART_DraggingBorder", sut);
        given.ContentOffsetX = 120;
        fromDataContext.ContentOffsetX = 40;
        host.Settle();

        // Act
        sut.ZoomBox = null;
        host.Settle();

        // Assert
        Assert.Equal(40d, Canvas.GetLeft(dragging));
        given.ContentOffsetX = 300;
        host.Settle();
        Assert.Equal(40d, Canvas.GetLeft(dragging));
    }

    [StaFact]
    public void ZoomBoxProperty_ShowsTheBoxContentAsTheBackground()
    {
        // Arrange
        var box = NewZoomBox();
        var sut = new ZoomMiniMap { Width = 200, Height = 100, ZoomBox = box };

        // Act
        using var host = OffScreenHost.Show(new StackPanel { Children = { box, sut } });

        // Assert
        var canvas = (Canvas)sut.Template.FindName("PART_Content", sut);
        var brush = Assert.IsType<VisualBrush>(canvas.Background);
        Assert.Same(box.Content, brush.Visual);
    }

    [StaFact]
    public void ZoomBoxProperty_ClearedWithNoBoxToFallBackTo_DropsTheOldBoxContent()
    {
        // Arrange
        var box = NewZoomBox();
        var content = (Border)box.Content!;
        var sut = new ZoomMiniMap { Width = 200, Height = 100, DataContext = new object(), ZoomBox = box };
        using var host = OffScreenHost.Show(new StackPanel { Children = { box, sut } });
        var canvas = (Canvas)sut.Template.FindName("PART_Content", sut);

        // Act
        sut.ZoomBox = null;
        content.Width = 2000;
        host.Settle();

        // Assert
        Assert.Null(canvas.Background);
        Assert.NotEqual(2000d, canvas.Width);
    }

    [StaFact]
    public void ZoomBoxProperty_BoundToAZoomScrollViewersZoomContent_FollowsItsBox()
    {
        // Arrange
        var viewer = new ZoomScrollViewer
        {
            Width = 300,
            Height = 150,
            UseAnimations = false,
            Content = new Border { Width = 1000, Height = 500, Background = Brushes.LightGray },
        };
        var sut = new ZoomMiniMap { Width = 200, Height = 100 };
        sut.SetBinding(ZoomMiniMap.ZoomBoxProperty, new Binding(nameof(ZoomScrollViewer.ZoomContent)) { Source = viewer });
        using var host = OffScreenHost.Show(new StackPanel { Children = { viewer, sut } });
        var dragging = (Border)sut.Template.FindName("PART_DraggingBorder", sut);
        var box = viewer.ZoomContent!;
        box.ConstraintMode = ZoomConstraintMode.Free;

        // Act
        box.ContentOffsetX = 120;
        host.Settle();

        // Assert
        Assert.Same(box, sut.ZoomBox);
        Assert.Equal(120d, Canvas.GetLeft(dragging));
    }

    private static ZoomBox NewZoomBox()
        => new()
        {
            Width = 300,
            Height = 150,
            UseAnimations = false,
            ConstraintMode = ZoomConstraintMode.Free,
            Content = new Border { Width = 1000, Height = 500, Background = Brushes.LightGray },
        };

    private static void LayoutHost(UIElement host)
    {
        host.Measure(new Size(1000, 1000));
        host.Arrange(new Rect(0, 0, 1000, 1000));
        host.UpdateLayout();
    }

    private static (Border Dragging, Border Sizing) ApplyTemplate(
        ZoomMiniMap miniMap)
    {
        miniMap.Template = (ControlTemplate)XamlReader.Parse(TemplateXaml);
        miniMap.ApplyTemplate();

        return (
            (Border)miniMap.Template.FindName("PART_DraggingBorder", miniMap),
            (Border)miniMap.Template.FindName("PART_SizingBorder", miniMap));
    }

    private static (Border Dragging, Border Sizing) ApplyTemplateAndLayout(
        ZoomMiniMap miniMap)
    {
        var borders = ApplyTemplate(miniMap);
        miniMap.Measure(new Size(100, 50));
        miniMap.Arrange(new Rect(0, 0, 100, 50));
        miniMap.UpdateLayout();
        return borders;
    }
}