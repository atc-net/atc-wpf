namespace Atc.Wpf.Network.Tests.Discovery;

/// <summary>
/// The Cancel buttons of <see cref="ServiceDiscoveryView"/> and <see cref="OnvifCameraView"/> stop the running work.
/// </summary>
[SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope", Justification = "Disposed at the end of each test, after the running command has ended.")]
public sealed class CancelButtonViewTests
{
    [StaFact]
    public void ServiceDiscoveryView_CancelButton_EndsTheDiscovery()
    {
        using var trace = BindingTraceCapture.Start();
        var viewModel = new ServiceDiscoveryViewModel(new WaitingDiscoverer());
        using var host = OffScreenHost.Show(new ServiceDiscoveryView { DataContext = viewModel });
        var discovering = viewModel.DiscoverCommand.ExecuteAsync(null);
        host.Settle();

        var cancel = host.Find<Button>("ServiceDiscoveryCancel");
        Assert.True(viewModel.IsBusy);
        Assert.Equal(Visibility.Visible, cancel.Visibility);
        cancel.Command.Execute(cancel.CommandParameter);
        Assert.True(DispatcherPump.Until(() => discovering.IsCompleted));
        host.Settle();

        Assert.False(viewModel.IsBusy);
        Assert.Equal(Visibility.Collapsed, cancel.Visibility);
        trace.ThrowIfAny();
        viewModel.Dispose();
    }

    [StaFact]
    public void OnvifCameraView_CancelButton_EndsTheRead()
    {
        using var trace = BindingTraceCapture.Start();
        var viewModel = new OnvifCameraViewModel(new WaitingOnvifCameraReader())
        {
            DeviceServiceUrl = "http://192.168.1.132/onvif/device_service",
        };
        using var host = OffScreenHost.Show(new OnvifCameraView { DataContext = viewModel });
        var reading = viewModel.ReadCommand.ExecuteAsync(null);
        host.Settle();

        var cancel = host.Find<Button>("OnvifCameraReadCancel");
        Assert.Same(viewModel.ReadCancelCommand, cancel.Command);
        cancel.Command.Execute(cancel.CommandParameter);
        Assert.True(DispatcherPump.Until(() => reading.IsCompleted));

        Assert.False(viewModel.IsBusy);
        trace.ThrowIfAny();
        viewModel.Dispose();
    }

    private sealed class WaitingDiscoverer : IServiceDiscoverer
    {
        public IAsyncEnumerable<MdnsServiceInstance> BrowseMdns(
            TimeSpan duration,
            CancellationToken cancellationToken)
            => Wait<MdnsServiceInstance>(cancellationToken);

        public IAsyncEnumerable<SsdpDevice> SearchSsdp(
            TimeSpan duration,
            CancellationToken cancellationToken)
            => Wait<SsdpDevice>(cancellationToken);

        public IAsyncEnumerable<OnvifDevice> ProbeOnvif(
            TimeSpan duration,
            CancellationToken cancellationToken)
            => Wait<OnvifDevice>(cancellationToken);

        private static async IAsyncEnumerable<T> Wait<T>(
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            yield break;
        }
    }

    private sealed class WaitingOnvifCameraReader : IOnvifCameraReader
    {
        public async Task<OnvifCameraDetails> Read(
            Uri deviceServiceUrl,
            NetworkCredential credential,
            CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            throw new InvalidOperationException("Only a cancellation ends the wait.");
        }
    }
}