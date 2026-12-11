namespace Atc.Wpf.Controls.Tests.Progressing;

public sealed class OverlayTests : IDisposable
{
    private const string TemplateXaml = """
        <ControlTemplate
            xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
            xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
            xmlns:progressing="clr-namespace:Atc.Wpf.Controls.Progressing;assembly=Atc.Wpf.Controls"
            TargetType="progressing:Overlay">
            <Grid>
                <ContentPresenter />
                <Grid x:Name="PART_OverlayPanel" Visibility="Collapsed" Opacity="0">
                    <Rectangle x:Name="PART_DimmingRect" Fill="Black" />
                    <ContentPresenter x:Name="PART_OverlayContentPresenter" Content="{TemplateBinding OverlayContent}" />
                </Grid>
            </Grid>
        </ControlTemplate>
        """;

    public void Dispose()
        => Dispatcher.FromThread(Thread.CurrentThread)?.InvokeShutdown();

    [StaFact]
    public void AutoClose_ClickOnTheDimmingArea_WritesFalseBackThroughATwoWayBindingAndKeepsIt()
    {
        var viewModel = new OverlayViewModel { ShowOverlay = true };
        var sut = CreateTemplated(viewModel, BindingMode.TwoWay);

        ClickDimmingArea(sut);

        Assert.False(sut.IsActive);
        Assert.False(viewModel.ShowOverlay);
        Assert.NotNull(BindingOperations.GetBindingExpression(sut, Overlay.IsActiveProperty));

        viewModel.ShowOverlay = true;

        Assert.True(sut.IsActive);
    }

    [StaFact]
    public void AutoClose_ClickOnTheDimmingArea_KeepsAOneWayBinding()
    {
        var viewModel = new OverlayViewModel { ShowOverlay = true };
        var sut = CreateTemplated(viewModel, BindingMode.OneWay);

        ClickDimmingArea(sut);

        Assert.False(sut.IsActive);
        Assert.NotNull(BindingOperations.GetBindingExpression(sut, Overlay.IsActiveProperty));

        viewModel.ShowOverlay = false;
        viewModel.ShowOverlay = true;

        Assert.True(sut.IsActive);
    }

    [StaFact]
    public void AutoClose_Off_ClickOnTheDimmingArea_KeepsTheOverlayOpen()
    {
        var viewModel = new OverlayViewModel { ShowOverlay = true };
        var sut = CreateTemplated(viewModel, BindingMode.Default);
        sut.AutoClose = false;

        ClickDimmingArea(sut);

        Assert.True(sut.IsActive);
        Assert.True(viewModel.ShowOverlay);
    }

    [StaFact]
    public void IsActive_BeforeTheTemplateIsApplied_RaisesActivatedAndDeactivated()
    {
        var sut = new Overlay();
        var raised = new List<string>();
        sut.Activated += (_, _) => raised.Add("Activated");
        sut.Deactivated += (_, _) => raised.Add("Deactivated");

        sut.IsActive = true;
        sut.IsActive = false;

        Assert.Equal(["Activated", "Deactivated"], raised);
    }

    [StaFact]
    public void IsActive_DefaultBindingToAGetOnlyProperty_Works()
    {
        var sut = new Overlay { DataContext = new BusyViewModel() };

        BindingOperations.SetBinding(sut, Overlay.IsActiveProperty, new Binding(nameof(BusyViewModel.IsBusy)));

        Assert.True(sut.IsActive);
    }

    private static Overlay CreateTemplated(
        OverlayViewModel viewModel,
        BindingMode mode)
    {
        var overlay = new Overlay
        {
            AutoClose = true,
            Template = (ControlTemplate)XamlReader.Parse(TemplateXaml),
            DataContext = viewModel,
        };

        BindingOperations.SetBinding(
            overlay,
            Overlay.IsActiveProperty,
            new Binding(nameof(OverlayViewModel.ShowOverlay)) { Mode = mode });

        overlay.ApplyTemplate();
        return overlay;
    }

    private static void ClickDimmingArea(Overlay overlay)
    {
        var dimmingRect = (System.Windows.Shapes.Rectangle)overlay.Template.FindName("PART_DimmingRect", overlay);
        dimmingRect.RaiseEvent(
            new MouseButtonEventArgs(Mouse.PrimaryDevice, Environment.TickCount, MouseButton.Left)
            {
                RoutedEvent = UIElement.MouseLeftButtonDownEvent,
                Source = dimmingRect,
            });
    }

    private sealed class BusyViewModel
    {
        public bool IsBusy => true;
    }

    private sealed class OverlayViewModel : INotifyPropertyChanged
    {
        private bool showOverlay;

        public event PropertyChangedEventHandler? PropertyChanged;

        public bool ShowOverlay
        {
            get => showOverlay;
            set
            {
                if (showOverlay == value)
                {
                    return;
                }

                showOverlay = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowOverlay)));
            }
        }
    }
}