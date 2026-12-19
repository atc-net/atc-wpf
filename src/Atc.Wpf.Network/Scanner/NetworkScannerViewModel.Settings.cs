namespace Atc.Wpf.Network.Scanner;

/// <content>
/// The settings to save and apply again, and the port presets.
/// </content>
public partial class NetworkScannerViewModel
{
    /// <summary>
    /// Gets the current settings, to store them.
    /// </summary>
    /// <returns>The settings.</returns>
    public NetworkScannerSettings GetSettings()
        => new()
        {
            StartIpAddress = StartIpAddress,
            EndIpAddress = EndIpAddress,
            PortNumbers = [.. PortsNumbers],
            IcmpPing = Options.IcmpPing,
            ResolveHostName = Options.ResolveHostName,
            ResolveNetBiosName = Options.ResolveNetBiosName,
            ResolveMacAddress = Options.ResolveMacAddress,
            ResolveVendorFromMacAddress = Options.ResolveVendorFromMacAddress,
            DiscoverServices = Options.DiscoverServices,
            DiscoverOnvif = Options.DiscoverOnvif,
            TreatOpenPortsAsWebServices = Options.TreatOpenPortsAsWebServices,
            TimeoutPingInMs = Options.TimeoutPingInMs,
            TimeoutTcpInMs = Options.TimeoutTcpInMs,
            TimeoutHttpInMs = Options.TimeoutHttpInMs,
            TimeoutDiscoveryInMs = Options.TimeoutDiscoveryInMs,
            TimeoutNetBiosInMs = Options.TimeoutNetBiosInMs,
            ShowOnlySuccess = Filter.ShowOnlySuccess,
            ShowOnlyWithOpenPorts = Filter.ShowOnlyWithOpenPorts,
            ShowOnlyReachable = Filter.ShowOnlyReachable,
            HiddenColumns = ColumnVisibilityProperties
                .Where(x => !(bool)x.GetValue(Columns)!)
                .Select(x => x.Name[ColumnPropertyPrefix.Length..])
                .ToList(),
        };

    /// <summary>
    /// Restores stored settings.
    /// </summary>
    /// <param name="settings">The settings.</param>
    public void ApplySettings(NetworkScannerSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        StartIpAddress = settings.StartIpAddress;
        EndIpAddress = settings.EndIpAddress;
        PortsNumbers = [.. settings.PortNumbers];
        Options.IcmpPing = settings.IcmpPing;
        Options.ResolveHostName = settings.ResolveHostName;
        Options.ResolveNetBiosName = settings.ResolveNetBiosName;
        Options.ResolveMacAddress = settings.ResolveMacAddress;
        Options.ResolveVendorFromMacAddress = settings.ResolveVendorFromMacAddress;
        Options.DiscoverServices = settings.DiscoverServices;
        Options.DiscoverOnvif = settings.DiscoverOnvif;
        Options.TreatOpenPortsAsWebServices = settings.TreatOpenPortsAsWebServices;
        Options.TimeoutPingInMs = settings.TimeoutPingInMs;
        Options.TimeoutTcpInMs = settings.TimeoutTcpInMs;
        Options.TimeoutHttpInMs = settings.TimeoutHttpInMs;
        Options.TimeoutDiscoveryInMs = settings.TimeoutDiscoveryInMs;
        Options.TimeoutNetBiosInMs = settings.TimeoutNetBiosInMs;
        Filter.ShowOnlySuccess = settings.ShowOnlySuccess;
        Filter.ShowOnlyWithOpenPorts = settings.ShowOnlyWithOpenPorts;
        Filter.ShowOnlyReachable = settings.ShowOnlyReachable;

        var hiddenColumns = new HashSet<string>(settings.HiddenColumns, StringComparer.Ordinal);

        foreach (var property in ColumnVisibilityProperties)
        {
            property.SetValue(Columns, !hiddenColumns.Contains(property.Name[ColumnPropertyPrefix.Length..]));
        }
    }

    /// <summary>
    /// Gets the port presets; add your own to offer them in the settings view.
    /// </summary>
    public ObservableCollection<NetworkPortPreset> PortPresets { get; } = [.. NetworkPortPreset.CreateDefaults()];

    /// <summary>
    /// Gets the port presets as key and name, for <c>LabelComboBox</c>.
    /// </summary>
    public Dictionary<string, string> PortPresetItems
        => PortPresets.ToDictionary(x => x.Key, x => x.Name, StringComparer.Ordinal);

    /// <summary>
    /// Gets or sets the key of the selected port preset.
    /// </summary>
    public string? SelectedPortPresetKey
    {
        get => SelectedPortPreset?.Key;
        set => SelectedPortPreset = PortPresets.FirstOrDefault(x => string.Equals(x.Key, value, StringComparison.Ordinal));
    }

    /// <summary>
    /// Gets or sets the port numbers as a comma-separated text string.
    /// </summary>
    /// <remarks>
    /// Accepts comma, semicolon, or space-separated port numbers.
    /// Invalid values are silently ignored during parsing.
    /// </remarks>
    public string PortsNumbersText
    {
        get => string.Join(", ", PortsNumbers);
        set
        {
            var ports = new List<ushort>();

            if (!string.IsNullOrWhiteSpace(value))
            {
                var parts = value.Split([',', ';', ' '], StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in parts)
                {
                    if (ushort.TryParse(part.Trim(), out var port))
                    {
                        ports.Add(port);
                    }
                }
            }

            PortsNumbers = ports;
        }
    }

    private void ApplySelectedPortPreset()
    {
        if (SelectedPortPreset is not null)
        {
            PortsNumbers = [.. SelectedPortPreset.Ports];
        }
    }
}