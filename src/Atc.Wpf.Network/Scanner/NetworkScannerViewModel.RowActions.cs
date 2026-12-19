namespace Atc.Wpf.Network.Scanner;

/// <content>
/// The actions on a host's row: copy, open in a browser, Wake-on-LAN, VNC, Remote Desktop, traceroute,
/// scan again, and the known hosts that were offline.
/// </content>
public partial class NetworkScannerViewModel
{
    private bool CanCopy()
        => SelectedEntry is not null;

    [RelayCommand(CanExecute = nameof(CanCopy))]
    private void CopyIpAddress()
    {
        if (SelectedEntry is not null)
        {
            ClipboardHelper.TrySetText(SelectedEntry.IpAddress.ToString());
        }
    }

    [RelayCommand(CanExecute = nameof(CanCopy))]
    private void CopyHostname()
    {
        if (SelectedEntry?.Hostname is not null)
        {
            ClipboardHelper.TrySetText(SelectedEntry.Hostname);
        }
    }

    [RelayCommand(CanExecute = nameof(CanCopy))]
    private void CopyMacAddress()
    {
        if (SelectedEntry?.MacAddress is not null)
        {
            ClipboardHelper.TrySetText(SelectedEntry.MacAddress);
        }
    }

    [RelayCommand(CanExecute = nameof(CanCopy))]
    private void CopyAllInfo()
    {
        if (SelectedEntry is not null)
        {
            ClipboardHelper.TrySetText(SelectedEntry.ToAllInfoText());
        }
    }

    private bool CanOpenInBrowser()
        => SelectedEntry?.WebUrls.Count > 0;

    [RelayCommand(CanExecute = nameof(CanOpenInBrowser))]
    private void OpenInBrowser()
        => OpenUrl(SelectedEntry!.WebUrls[0]);

    private bool CanWakeOnLan()
        => !string.IsNullOrEmpty(SelectedEntry?.MacAddress);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "User-facing error handling requires catching all exceptions.")]
    [RelayCommand(CanExecute = nameof(CanWakeOnLan))]
    private async Task WakeOnLan(CancellationToken cancellationToken)
    {
        try
        {
            await WakeOnLanSender(SelectedEntry!.MacAddress!, cancellationToken).ConfigureAwait(true);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            ErrorMessage = string.Format(CultureInfo.CurrentCulture, Resources.Resources.NetworkErrorFormat1, ex.Message);
        }
    }

    private bool CanConnectWithVnc()
        => SelectedEntry?.VncPort is not null;

    [RelayCommand(CanExecute = nameof(CanConnectWithVnc))]
    private void ConnectWithVnc()
        => VncRequested?.Invoke(this, new NetworkHostConnectEventArgs(SelectedEntry!, SelectedEntry!.VncPort!.Value));

    private bool CanRescanHost()
        => SelectedEntry is not null && !IsBusy;

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "User-facing error handling requires catching all exceptions.")]
    [RelayCommand(CanExecute = nameof(CanRescanHost))]
    private async Task RescanHost(CancellationToken cancellationToken)
    {
        var host = SelectedEntry!;
        var scanner = ScannerFactory(CreateScannerConfig());

        try
        {
            var results = await scanner.Scan(host.IpAddress, cancellationToken).ConfigureAwait(true);
            var result = results.CollectedResults.FirstOrDefault(x => x.IPAddress.Equals(host.IpAddress));
            if (result is not null)
            {
                host.Update(result);
                HostUpdated?.Invoke(this, new NetworkHostEventArgs(host, result));
                HostCompleted?.Invoke(this, new NetworkHostEventArgs(host, result));
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            ErrorMessage = string.Format(CultureInfo.CurrentCulture, Resources.Resources.ScanErrorFormat1, ex.Message);
        }
        finally
        {
            (scanner as IDisposable)?.Dispose();
        }
    }

    private static void OpenInDefaultBrowser(Uri uri)
        => Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true })?.Dispose();

    [RelayCommand(CanExecute = nameof(CanCopy))]
    private void Traceroute()
        => TracerouteRequested?.Invoke(this, new NetworkHostSelectedEventArgs(SelectedEntry));

    private bool CanConnectWithRemoteDesktop()
        => AllowRemoteDesktop && SelectedEntry?.IsRemoteDesktopOpen == true;

    [RelayCommand(CanExecute = nameof(CanConnectWithRemoteDesktop))]
    private void ConnectWithRemoteDesktop()
        => RemoteDesktopLauncher(SelectedEntry!.IpAddress);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "User-facing error handling requires catching all exceptions.")]
    [RelayCommand]
    private async Task WakeOfflineHost(
        NetworkKnownHost? host,
        CancellationToken cancellationToken)
    {
        if (host is null)
        {
            return;
        }

        try
        {
            await WakeOnLanSender(host.MacAddress, cancellationToken).ConfigureAwait(true);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            ErrorMessage = string.Format(CultureInfo.CurrentCulture, Resources.Resources.NetworkErrorFormat1, ex.Message);
        }
    }

    /// <summary>
    /// Remembers the hosts that answered with a MAC address, and lists the remembered hosts in the scanned ranges
    /// that didn't answer this time.
    /// </summary>
    private void UpdateOfflineHosts(
        IReadOnlyList<(IPAddress Start, IPAddress End)> ranges)
    {
        var now = DateTime.Now;

        foreach (var host in Entries)
        {
            if (host.HasConnection && !string.IsNullOrEmpty(host.MacAddress))
            {
                knownHosts[host.IpAddress] = new NetworkKnownHost(host.IpAddress, host.MacAddress, host.DeviceName, now);
            }
        }

        foreach (var known in knownHosts.Values)
        {
            var isAnswering = entriesByIp.TryGetValue(known.IpAddress, out var host) && host.HasConnection;
            var offline = OfflineHosts.FirstOrDefault(x => x.IpAddress.Equals(known.IpAddress));

            if (isAnswering)
            {
                if (offline is not null)
                {
                    OfflineHosts.Remove(offline);
                }
            }
            else if (offline is null && ranges.Any(x => IpRangeMath.IsInRange(known.IpAddress, x.Start, x.End)))
            {
                OfflineHosts.Add(known);
            }
        }
    }

    private static void StartRemoteDesktop(IPAddress address)
        => Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "mstsc.exe"), $"/v:{address}"))?.Dispose();
}