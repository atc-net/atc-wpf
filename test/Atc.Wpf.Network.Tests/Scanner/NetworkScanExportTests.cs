namespace Atc.Wpf.Network.Tests.Scanner;

public sealed class NetworkScanExportTests
{
    [Fact]
    public void ToCsv_WritesAHeaderAndOneLinePerHost()
    {
        var host = Host("10.0.0.1", "nas.lan", 22, 80);

        var csv = NetworkScanExport.ToCsv([host]);

        var lines = csv.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(2, lines.Length);
        Assert.StartsWith("IP address,", lines[0], StringComparison.Ordinal);
        Assert.StartsWith("10.0.0.1,", lines[1], StringComparison.Ordinal);
        Assert.Contains("nas.lan", lines[1], StringComparison.Ordinal);
    }

    [Fact]
    public void ToCsv_QuotesValuesWithCommasAndQuotes()
    {
        var host = Host("10.0.0.1", "say \"hi\"", 22, 80);

        var csv = NetworkScanExport.ToCsv([host]);

        Assert.Contains("\"say \"\"hi\"\"\"", csv, StringComparison.Ordinal);
        Assert.Contains("\"22,80\"", csv, StringComparison.Ordinal);
    }

    [Fact]
    public void ToJson_WritesTheHostsWithTheirPorts()
    {
        var host = Host("10.0.0.1", "nas.lan", 22, 80);

        var json = NetworkScanExport.ToJson([host]);

        using var document = System.Text.Json.JsonDocument.Parse(json);
        var item = Assert.Single(document.RootElement.EnumerateArray());
        Assert.Equal("10.0.0.1", item.GetProperty("ipAddress").GetString());
        Assert.Equal("nas.lan", item.GetProperty("hostname").GetString());
        Assert.Equal([22, 80], item.GetProperty("openPorts").EnumerateArray().Select(x => x.GetInt32()));
    }

    [StaFact]
    public void GetVisibleEntries_FollowsTheFilters()
    {
        using var sut = new NetworkScannerViewModel();
        sut.Filter.ShowOnlySuccess = false;
        sut.Filter.ShowOnlyWithOpenPorts = true;
        sut.ApplyProgress(Result("10.0.0.1", 80), 2, 1, 50);
        sut.ApplyProgress(Result("10.0.0.2"), 2, 2, 100);

        var visible = sut.GetVisibleEntries();

        Assert.Equal(IPAddress.Parse("10.0.0.1"), Assert.Single(visible).IpAddress);
    }

    /// <summary>
    /// A device on the LAN picks its own mDNS/NetBIOS/ONVIF names, so a name that starts like a
    /// spreadsheet formula must be exported as text.
    /// </summary>
    [Theory]
    [InlineData("=cmd|'/c calc'!A1")]
    [InlineData("+1+1")]
    [InlineData("-1")]
    [InlineData("@SUM(A1)")]
    [InlineData("\tx")]
    [InlineData("\rx")]
    public void ToCsv_PrefixesFormulaLeadingValuesWithAnApostrophe(
        string hostname)
    {
        var host = Host("10.0.0.1", hostname, 80);

        var csv = NetworkScanExport.ToCsv([host]);

        Assert.Contains($"\"'{hostname}\"", csv, StringComparison.Ordinal);
        Assert.DoesNotContain($",{hostname},", csv, StringComparison.Ordinal);
    }

    [Fact]
    public void ToCsv_LeavesOrdinaryValuesUnchanged()
    {
        var host = Host("10.0.0.1", "nas-01", 80);

        var csv = NetworkScanExport.ToCsv([host]);

        Assert.Contains(",nas-01,", csv, StringComparison.Ordinal);
        Assert.DoesNotContain("'", csv, StringComparison.Ordinal);
    }

    [Fact]
    public void ToCsv_NeutralisesEveryTextColumn()
    {
        var host = Host("10.0.0.1", "=host", 80);
        host.DeviceName = "=device";
        host.Workgroup = "=group";
        host.MacVendor = "=vendor";
        host.Model = "=model";
        host.Services = ["=svc"];

        var csv = NetworkScanExport.ToCsv([host]);

        var line = csv.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)[1];
        Assert.Equal(6, line.Split("\"'=").Length - 1);
    }

    /// <summary>
    /// A read-only or missing target must not throw out of the Export command.
    /// </summary>
    [Fact]
    public void TryWriteExport_WithAMissingDirectory_ReturnsTheError()
    {
        var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"), "scan.csv");

        var error = NetworkScannerViewModel.TryWriteExport(path, "a,b");

        Assert.IsAssignableFrom<System.IO.IOException>(error);
        Assert.False(System.IO.File.Exists(path));
    }

    [StaFact]
    public void Export_UsesChooseExportFileWhenSet()
    {
        var folder = System.IO.Directory.CreateTempSubdirectory("atc-scan-export-");

        try
        {
            using var sut = new NetworkScannerViewModel();
            sut.ApplyProgress(Result("10.0.0.1", 80), 1, 1, 100);
            string? suggested = null;
            var path = System.IO.Path.Combine(folder.FullName, "hosts.csv");
            sut.ChooseExportFile = name =>
            {
                suggested = name;
                return path;
            };

            sut.ExportCommand.Execute(parameter: null);

            Assert.Equal("network-scan.csv", suggested);
            var lines = System.IO.File.ReadAllLines(path);
            Assert.StartsWith("IP address,", lines[0], StringComparison.Ordinal);
            Assert.StartsWith("10.0.0.1,", lines[1], StringComparison.Ordinal);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [StaFact]
    public void Export_ToAJsonPath_WritesJson()
    {
        var folder = System.IO.Directory.CreateTempSubdirectory("atc-scan-export-");

        try
        {
            using var sut = new NetworkScannerViewModel();
            sut.ApplyProgress(Result("10.0.0.1", 80), 1, 1, 100);
            var path = System.IO.Path.Combine(folder.FullName, "hosts.json");
            sut.ChooseExportFile = _ => path;

            sut.ExportCommand.Execute(parameter: null);

            Assert.StartsWith("[", System.IO.File.ReadAllText(path).TrimStart(), StringComparison.Ordinal);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [StaFact]
    public void Export_CancelledByChooseExportFile_WritesNothing()
    {
        var folder = System.IO.Directory.CreateTempSubdirectory("atc-scan-export-");

        try
        {
            using var sut = new NetworkScannerViewModel();
            sut.ApplyProgress(Result("10.0.0.1", 80), 1, 1, 100);
            var asked = 0;
            sut.ChooseExportFile = _ =>
            {
                asked++;
                return null;
            };

            sut.ExportCommand.Execute(parameter: null);

            Assert.Equal(1, asked);
            Assert.Empty(folder.GetFiles());
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    /// <summary>
    /// A failed write is told through the app's dialog service, such as an in-window one, not a dialog box of the
    /// view model's own.
    /// </summary>
    [StaFact]
    public void Export_WriteFails_ShowsTheErrorThroughTheDialogService()
    {
        var dialogs = new TestDialogService();
        using var sut = new NetworkScannerViewModel { DialogService = dialogs };
        sut.ApplyProgress(Result("10.0.0.1", 80), 1, 1, 100);
        var path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"), "scan.csv");
        sut.ChooseExportFile = _ => path;
        var windowsBefore = OpenWindows().Count;

        sut.ExportCommand.Execute(parameter: null);
        DispatcherPump.Idle();

        var question = Assert.Single(dialogs.Questions);
        Assert.Equal(DialogQuestionKind.Error, question.Kind);
        Assert.Equal(Atc.Wpf.Network.Resources.Resources.ExportFailed, question.Title);
        Assert.Equal(
            string.Format(
                CultureInfo.CurrentCulture,
                Atc.Wpf.Network.Resources.Resources.CouldNotExportFormat1,
                NetworkScannerViewModel.TryWriteExport(path, string.Empty)!.Message),
            question.Message);
        Assert.Equal(windowsBefore, OpenWindows().Count);
        Assert.False(System.IO.File.Exists(path));
    }

    [StaFact]
    public void Export_WriteSucceeds_ShowsNothing()
    {
        var folder = System.IO.Directory.CreateTempSubdirectory("atc-scan-export-");

        try
        {
            var dialogs = new TestDialogService();
            using var sut = new NetworkScannerViewModel { DialogService = dialogs };
            sut.ApplyProgress(Result("10.0.0.1", 80), 1, 1, 100);
            sut.ChooseExportFile = _ => System.IO.Path.Combine(folder.FullName, "hosts.csv");

            sut.ExportCommand.Execute(parameter: null);

            Assert.Empty(dialogs.Questions);
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    /// <summary>
    /// With no dialog service and no window to own a dialog box (no application here), a failed write shows
    /// nothing and does not throw out of the command.
    /// </summary>
    [StaFact]
    public void Export_WriteFails_WithoutADialogServiceOrAWindow_ShowsNothing()
    {
        using var sut = new NetworkScannerViewModel();
        sut.ApplyProgress(Result("10.0.0.1", 80), 1, 1, 100);
        sut.ChooseExportFile = _ => System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"), "scan.csv");
        var windowsBefore = OpenWindows().Count;

        sut.ExportCommand.Execute(parameter: null);
        DispatcherPump.Idle();

        Assert.Equal(windowsBefore, OpenWindows().Count);
    }

    /// <summary>
    /// The windows shown on this thread: without an application there is no window list, but each shown window has a
    /// source. The sources are the whole process's, and other tests show windows on their own threads.
    /// </summary>
    private static List<Window> OpenWindows()
        => PresentationSource.CurrentSources
            .OfType<System.Windows.Interop.HwndSource>()
            .Where(source => source.CheckAccess())
            .Select(source => source.RootVisual)
            .OfType<Window>()
            .ToList();

    private static NetworkHostViewModel Host(
        string ipAddress,
        string hostname,
        params ushort[] ports)
    {
        var result = Result(ipAddress, ports);
        result.Hostname = hostname;
        return new NetworkHostViewModel(result);
    }

    private static IPScanResult Result(
        string ipAddress,
        params ushort[] ports)
    {
        var address = IPAddress.Parse(ipAddress);
        var result = new IPScanResult(address)
        {
            PingStatus = new PingStatusResult(address, IPStatus.Success, pingInMs: 5),
        };

        foreach (var port in ports)
        {
            result.Ports.Add(new IPScanPortResult { Port = port, TransportProtocol = TransportProtocolType.Tcp, CanConnect = true });
        }

        return result;
    }
}