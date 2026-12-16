namespace Atc.Wpf.Network.Scanner;

/// <content>
/// The scan: the scanner made from the options, the confirmation of a large range, and the progress
/// reported from the scanner's threads applied on the UI thread.
/// </content>
public partial class NetworkScannerViewModel
{
    /// <summary>
    /// Creates the scanner configuration for the next scan from <see cref="Options"/>,
    /// <see cref="PortsNumbers"/> and <see cref="ConfigureScanner"/>.
    /// </summary>
    /// <returns>The configuration.</returns>
    public IPScannerConfig CreateScannerConfig()
    {
        var config = new IPScannerConfig(Options.TreatOpenPortsAsWebServices)
        {
            IcmpPing = Options.IcmpPing,
            ResolveHostName = Options.ResolveHostName,
            ResolveNetBiosName = Options.ResolveNetBiosName,
            ResolveMacAddress = Options.ResolveMacAddress,
            ResolveVendorFromMacAddress = Options.ResolveVendorFromMacAddress,
            DiscoverServices = Options.DiscoverServices,
            DiscoverOnvif = Options.DiscoverOnvif,
            TreatOpenPortsAsWebServices = Options.TreatOpenPortsAsWebServices,
            TimeoutPing = TimeSpan.FromMilliseconds(Options.TimeoutPingInMs),
            TimeoutTcp = TimeSpan.FromMilliseconds(Options.TimeoutTcpInMs),
            TimeoutHttp = TimeSpan.FromMilliseconds(Options.TimeoutHttpInMs),
            TimeoutDiscovery = TimeSpan.FromMilliseconds(Options.TimeoutDiscoveryInMs),
            TimeoutNetBios = TimeSpan.FromMilliseconds(Options.TimeoutNetBiosInMs),
        };

        if (PortsNumbers.Count > 0)
        {
            config.PortNumbers = PortsNumbers;
        }

        ConfigureScanner?.Invoke(config);
        return config;
    }

    private IIPScanner CreateDefaultScanner(IPScannerConfig config)
    {
        var logger = Logger ?? NullLogger.Instance;
        return MacAddressVendorLookup is null
            ? new IPScanner(logger, config)
            : new IPScanner(logger, config, MacAddressVendorLookup);
    }

    /// <summary>
    /// Scans the range from <see cref="StartIpAddress"/> to <see cref="EndIpAddress"/>.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the scan has ended and every report is applied.</returns>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "User-facing error handling requires catching all exceptions.")]
    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "Scan operation requires sequential setup, execution, and cleanup.")]
    public async Task ScanAsync(CancellationToken cancellationToken)
    {
        IsBusy = true;
        ErrorMessage = null;
        SelectedEntry = null;
        Entries.Clear();
        entriesByIp.Clear();

        BusyIndicatorMaximumValue = 0;
        BusyIndicatorCurrentValue = 0;
        BusyIndicatorPercentageValue = string.Empty;
        CompletionTime = null;

        IIPScanner? ipScanner = null;
        IPScanResults? ipScanResults = null;
        var isCancelled = false;

        // Linked to the command's token, so Dispose can stop a scan that is still running.
        using var scanCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        scanCancellation = scanCts;

        try
        {
            // Inside the try, so an invalid range ends up in ErrorMessage and releases IsBusy like every
            // other failure instead of escaping the command.
            var ranges = GetRangesToScan();
            scannedRanges = ranges;

            if (ranges.Count == 0)
            {
                // Reports the invalid address the same way as a failing scan.
                _ = IPAddress.Parse(StartIpAddress!);
                _ = IPAddress.Parse(EndIpAddress!);
                throw new FormatException($"{StartIpAddress} - {EndIpAddress}");
            }

            // Counted, not listed: a /8 is 16.7 million addresses.
            var addressCount = ranges.Sum(IpRangeMath.CountAddresses);

            if (addressCount > MaxAddressCount &&
                !await ConfirmLargeScan(addressCount, scanCts.Token).ConfigureAwait(true))
            {
                totalIpCount = 0;
                UpdateEntryCountInfo();
            }
            else
            {
                totalIpCount = (int)System.Math.Min(addressCount, int.MaxValue);
                UpdateEntryCountInfo();

                StartElapsedTimer();
                ScanStarted?.Invoke(this, EventArgs.Empty);

                // Several ranges are scanned one after another into the same list.
                var combinedResults = ranges.Count > 1 ? new IPScanResults() : null;

                foreach (var (startIp, endIp) in ranges)
                {
                    ipScanner = ScannerFactory(CreateScannerConfig());
                    ipScanner.ProgressReporting += IpScannerOnProgressReporting;

                    ipScanResults = startIp.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6
                        ? await ipScanner.Scan(startIp, scanCts.Token).ConfigureAwait(true)
                        : await ipScanner.ScanRange(startIp, endIp, scanCts.Token).ConfigureAwait(true);

                    ipScanner.ProgressReporting -= IpScannerOnProgressReporting;
                    (ipScanner as IDisposable)?.Dispose();
                    ipScanner = null;

                    if (combinedResults is not null)
                    {
                        foreach (var result in ipScanResults.CollectedResults)
                        {
                            combinedResults.CollectedResults.Add(result);
                        }
                    }
                }

                if (combinedResults is not null)
                {
                    combinedResults.End = DateTime.Now;
                    ipScanResults = combinedResults;
                }

                if (ipScanResults!.End.HasValue)
                {
                    CompletionTime = ipScanResults.TimeDiff;
                }
            }
        }
        catch (OperationCanceledException)
        {
            isCancelled = true;
            CompletionTime = null;
        }
        catch (ArgumentException ex)
        {
            ErrorMessage = string.Format(
                CultureInfo.CurrentCulture,
                Resources.Resources.InvalidIpRangeFormat1,
                ex.Message);
        }
        catch (UnauthorizedAccessException)
        {
            ErrorMessage = Resources.Resources.InsufficientPermissions;
        }
        catch (System.Net.Sockets.SocketException ex)
        {
            ErrorMessage = string.Format(
                CultureInfo.CurrentCulture,
                Resources.Resources.NetworkErrorFormat1,
                ex.Message);
        }
        catch (Exception ex)
        {
            ErrorMessage = string.Format(
                CultureInfo.CurrentCulture,
                Resources.Resources.ScanErrorFormat1,
                ex.Message);
        }
        finally
        {
            StopElapsedTimer();

            if (ipScanner is not null)
            {
                ipScanner.ProgressReporting -= IpScannerOnProgressReporting;
            }

            (ipScanner as IDisposable)?.Dispose();
            scanCancellation = null;

            // Reports still queued for the dispatcher are applied now, so the rows are complete when the scan ends.
            if (!pendingProgress.IsEmpty)
            {
                ApplyPendingProgress();
            }

            if (ipScanResults is not null)
            {
                ApplyFinalResults(ipScanResults);

                if (!isCancelled)
                {
                    UpdateOfflineHosts(scannedRanges);
                }
            }

            IsBusy = false;
        }

        ScanCompleted?.Invoke(this, new NetworkScanCompletedEventArgs(ipScanResults, isCancelled, ErrorMessage));
    }

    /// <summary>
    /// Asks before a scan of more than <see cref="MaxAddressCount"/> addresses, with No as the default. With no
    /// <see cref="DialogService"/> and no window to own a dialog box, the scan is refused with
    /// <see cref="ErrorMessage"/>.
    /// </summary>
    private async Task<bool> ConfirmLargeScan(
        long addressCount,
        CancellationToken cancellationToken)
    {
        var questionService = DialogService ??
            (Atc.Wpf.Components.Dialogs.DialogService.GetOwnerWindow() is null
                ? null
                : new Atc.Wpf.Components.Dialogs.DialogService());

        if (questionService is null)
        {
            ErrorMessage = string.Format(
                CultureInfo.CurrentCulture,
                Resources.Resources.ScanRangeTooLargeFormat2,
                addressCount,
                MaxAddressCount);
            return false;
        }

        return await questionService
            .ShowConfirmation(
                Resources.Resources.Scan,
                string.Format(
                    CultureInfo.CurrentCulture,
                    Resources.Resources.ScanLargeRangeQuestionFormat2,
                    addressCount,
                    MaxAddressCount),
                defaultToNo: true,
                cancellationToken)
            .ConfigureAwait(true);
    }

    private bool CanScan()
        => IsValidIpv4Range(StartIpAddress, EndIpAddress) ||
           IpRangeMath.IsSingleIpv6Address(StartIpAddress, EndIpAddress);

    [RelayCommand(CanExecute = nameof(CanScan), SupportsCancellation = true)]
    private Task Scan(CancellationToken cancellationToken)
        => ScanAsync(cancellationToken);

    private void IpScannerOnProgressReporting(
        object? sender,
        IPScannerProgressReport e)
    {
        if (e.LatestUpdate is null)
        {
            return;
        }

        // Capture values before queuing to avoid race conditions
        EnqueueProgress(
            e.LatestUpdate,
            e.TasksToProcessCount,
            e.TasksProcessedCount,
            e.PercentageCompleted);
    }

    /// <summary>
    /// Gets the number of dispatcher callbacks that applied queued progress reports.
    /// </summary>
    internal int ProgressDispatchCount { get; private set; }

    /// <summary>
    /// Queues one scanner progress report. Safe to call from any thread; one dispatcher callback
    /// applies every report queued until it runs, so a large range doesn't flood the dispatcher.
    /// </summary>
    internal void EnqueueProgress(
        IPScanResult latestUpdate,
        int tasksToProcess,
        int tasksProcessed,
        double percentageCompleted)
    {
        if (disposed)
        {
            return;
        }

        pendingProgress.Enqueue(new PendingProgress(latestUpdate, tasksToProcess, tasksProcessed, percentageCompleted));

        if (Interlocked.Exchange(ref progressDrainScheduled, 1) == 0)
        {
            _ = dispatcher.BeginInvoke(DispatcherPriority.Background, ApplyPendingProgress);
        }
    }

    private void ApplyPendingProgress()
    {
        // Cleared before draining: a report queued while draining schedules the next callback.
        Interlocked.Exchange(ref progressDrainScheduled, 0);

        if (disposed)
        {
            pendingProgress.Clear();
            return;
        }

        ProgressDispatchCount++;
        isApplyingPendingProgress = true;

        try
        {
            while (pendingProgress.TryDequeue(out var progress))
            {
                ApplyProgress(
                    progress.LatestUpdate,
                    progress.TasksToProcess,
                    progress.TasksProcessed,
                    progress.PercentageCompleted);
            }
        }
        finally
        {
            isApplyingPendingProgress = false;
        }

        UpdateEntryCountInfo();
    }

    /// <summary>
    /// Applies one scanner progress report. Runs on the UI thread.
    /// </summary>
    internal void ApplyProgress(
        IPScanResult latestUpdate,
        int tasksToProcess,
        int tasksProcessed,
        double percentageCompleted)
    {
        BusyIndicatorMaximumValue = tasksToProcess;
        BusyIndicatorCurrentValue = tasksProcessed;
        BusyIndicatorPercentageValue = $"{percentageCompleted:0.00} %";

        if (entriesByIp.TryGetValue(latestUpdate.IPAddress, out var vm))
        {
            vm.Update(latestUpdate);
            HostUpdated?.Invoke(this, new NetworkHostEventArgs(vm, latestUpdate));
        }
        else
        {
            vm = new NetworkHostViewModel(latestUpdate);
            entriesByIp[latestUpdate.IPAddress] = vm;
            Entries.Add(vm);
            HostFound?.Invoke(this, new NetworkHostEventArgs(vm, latestUpdate));
        }

        if (latestUpdate.IsCompleted)
        {
            HostCompleted?.Invoke(this, new NetworkHostEventArgs(vm, latestUpdate));
        }
    }

    /// <summary>
    /// The scanner attaches the services it discovered (mDNS, SSDP, ONVIF) to the results after its last
    /// progress report, so every row is updated once more from the returned results.
    /// </summary>
    private void ApplyFinalResults(IPScanResults ipScanResults)
    {
        foreach (var result in ipScanResults.CollectedResults)
        {
            if (entriesByIp.TryGetValue(result.IPAddress, out var host))
            {
                host.Update(result);
                HostUpdated?.Invoke(this, new NetworkHostEventArgs(host, result));
            }
        }

        view.Refresh();
        UpdateEntryCountInfo();
    }

    private void StartElapsedTimer()
    {
        stopwatch = Stopwatch.StartNew();
        elapsedTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(100),
        };
        elapsedTimer.Tick += (_, _) =>
        {
            CompletionTime = stopwatch.Elapsed.GetPrettyTime();
        };
        elapsedTimer.Start();
    }

    private void StopElapsedTimer()
    {
        stopwatch?.Stop();
        elapsedTimer?.Stop();
        elapsedTimer = null;
    }
}