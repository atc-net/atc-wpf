namespace Atc.Wpf.Network.Tests;

/// <summary>
/// The network views show the view model's error message while it has one, and hide the empty line otherwise.
/// </summary>
[SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "Disposed at the end of the test.")]
public sealed class ErrorTextViewTests
{
    private const string Error = "The device did not answer.";

    public static TheoryData<string> Views
        => ["TcpClient", "UdpClient", "NtpTime", "Traceroute", "WakeOnLan", "ServiceDiscovery", "OnvifCamera", "VncViewer"];

    [StaTheory]
    [MemberData(nameof(Views))]
    public void ErrorMessage_IsShown_OnlyWhileThereIsOne(string viewName)
    {
        var (view, viewModel, setError) = Create(viewName);
        using (var host = OffScreenHost.Show(view))
        {
            Assert.DoesNotContain(TextBlocks(view), x => x.IsVisible && x.Text.Length == 0 && IsErrorLine(x));

            setError(Error);
            host.Settle();

            var line = Assert.Single(TextBlocks(view), x => string.Equals(x.Text, Error, StringComparison.Ordinal));
            Assert.True(line.IsVisible);

            setError(null);
            host.Settle();

            Assert.False(line.IsVisible);
        }

        (viewModel as IDisposable)?.Dispose();
    }

    private static bool IsErrorLine(TextBlock textBlock)
        => BindingOperations.GetBindingExpression(textBlock, TextBlock.TextProperty)?.ParentBinding.Path.Path == "ErrorMessage";

    private static IEnumerable<TextBlock> TextBlocks(DependencyObject root)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is TextBlock textBlock)
            {
                yield return textBlock;
            }

            foreach (var descendant in TextBlocks(child))
            {
                yield return descendant;
            }
        }
    }

    private static (FrameworkElement View, object ViewModel, Action<string?> SetError) Create(
        string viewName)
    {
        switch (viewName)
        {
            case "TcpClient":
            {
                var viewModel = new TcpClientViewModel();
                return (new TcpClientView { DataContext = viewModel }, viewModel, x => viewModel.ErrorMessage = x);
            }

            case "UdpClient":
            {
                var viewModel = new UdpClientViewModel();
                return (new UdpClientView { DataContext = viewModel }, viewModel, x => viewModel.ErrorMessage = x);
            }

            case "NtpTime":
            {
                var viewModel = new NtpTimeViewModel();
                return (new NtpTimeView { DataContext = viewModel }, viewModel, x => viewModel.ErrorMessage = x);
            }

            case "Traceroute":
            {
                var viewModel = new TracerouteViewModel();
                return (new TracerouteView { DataContext = viewModel }, viewModel, x => viewModel.ErrorMessage = x);
            }

            case "WakeOnLan":
            {
                var viewModel = new WakeOnLanViewModel();
                return (new WakeOnLanView { DataContext = viewModel }, viewModel, x => viewModel.ErrorMessage = x);
            }

            case "ServiceDiscovery":
            {
                var viewModel = new ServiceDiscoveryViewModel();
                return (new ServiceDiscoveryView { DataContext = viewModel }, viewModel, x => viewModel.ErrorMessage = x);
            }

            case "OnvifCamera":
            {
                var viewModel = new OnvifCameraViewModel();
                return (new OnvifCameraView { DataContext = viewModel }, viewModel, x => viewModel.ErrorMessage = x);
            }

            case "VncViewer":
            {
                var viewModel = new VncViewerViewModel();
                return (new VncViewerView { DataContext = viewModel }, viewModel, x => viewModel.ErrorMessage = x);
            }

            default:
                throw new ArgumentOutOfRangeException(nameof(viewName), viewName, message: null);
        }
    }
}