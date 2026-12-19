namespace Atc.Wpf.Network.Scanner;

/// <content>
/// The range to scan: the start and end address, CIDR blocks and this machine's local networks.
/// </content>
public partial class NetworkScannerViewModel
{
    /// <summary>
    /// Gets or sets the scan range in CIDR notation, such as <c>192.168.1.0/24</c>; a valid value sets
    /// <see cref="StartIpAddress"/> and <see cref="EndIpAddress"/>.
    /// </summary>
    public string? RangeCidr
    {
        get => rangeCidr;
        set
        {
            rangeCidr = value;
            RaisePropertyChanged();

            if (IpRangeMath.ParseCidrRanges(value) is not { Count: > 0 } ranges)
            {
                return;
            }

            cidrRanges = ranges;
            StartIpAddress = ranges[0].Start.ToString();
            EndIpAddress = ranges[0].End.ToString();
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether an empty range is filled with the first physical local network.
    /// </summary>
    public bool DefaultToFirstLocalNetwork
    {
        get => defaultToFirstLocalNetwork;
        set
        {
            defaultToFirstLocalNetwork = value;

            if (value &&
                string.IsNullOrWhiteSpace(StartIpAddress) &&
                string.IsNullOrWhiteSpace(EndIpAddress))
            {
                var network = LocalNetworks.FirstOrDefault(x => !x.IsVirtual) ?? LocalNetworks.FirstOrDefault();
                if (network is not null)
                {
                    SelectedLocalNetworkKey = network.Cidr;
                }
            }
        }
    }

    /// <summary>
    /// Gets the ranges the next scan covers: every range of a <see cref="RangeCidr"/> with several ranges
    /// (while the start and end address are still its first range), else the start to the end address.
    /// </summary>
    /// <returns>The ranges.</returns>
    public IReadOnlyList<(IPAddress Start, IPAddress End)> GetRangesToScan()
    {
        if (cidrRanges.Count > 1 &&
            string.Equals(StartIpAddress, cidrRanges[0].Start.ToString(), StringComparison.Ordinal) &&
            string.Equals(EndIpAddress, cidrRanges[0].End.ToString(), StringComparison.Ordinal))
        {
            return cidrRanges;
        }

        if (IsValidIpv4Range(StartIpAddress, EndIpAddress))
        {
            return [(IPAddress.Parse(StartIpAddress!), IPAddress.Parse(EndIpAddress!))];
        }

        if (IpRangeMath.IsSingleIpv6Address(StartIpAddress, EndIpAddress))
        {
            var address = IPAddress.Parse(StartIpAddress!);
            return [(address, address)];
        }

        return [];
    }

    /// <summary>
    /// Gets the networks of this machine's network adapters.
    /// </summary>
    public ObservableCollection<LocalNetwork> LocalNetworks { get; } = [];

    /// <summary>
    /// Gets the local networks as key (CIDR) and name, for <c>LabelComboBox</c>.
    /// </summary>
    public Dictionary<string, string> LocalNetworkItems
        => LocalNetworks.ToDictionary(x => x.Cidr, x => x.ToString(), StringComparer.Ordinal);

    /// <summary>
    /// Gets or sets the CIDR of the selected local network; selecting one sets the range.
    /// </summary>
    public string? SelectedLocalNetworkKey
    {
        get => selectedLocalNetworkKey;
        set
        {
            selectedLocalNetworkKey = value;
            RaisePropertyChanged();
            var network = LocalNetworks.FirstOrDefault(x => string.Equals(x.Cidr, value, StringComparison.Ordinal));
            if (network is not null)
            {
                StartIpAddress = network.StartIpAddress.ToString();
                EndIpAddress = network.EndIpAddress.ToString();
            }
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Without readable adapters the picker is just empty.")]
    private static IReadOnlyList<LocalNetwork> GetLocalNetworksOrEmpty()
    {
        try
        {
            return LocalNetwork.GetAll();
        }
        catch (Exception)
        {
            return [];
        }
    }

    /// <summary>
    /// The scanner only handles IPv4 ranges whose start is not above the end (see <see cref="IpRangeMath"/>).
    /// </summary>
    internal static bool IsValidIpv4Range(
        string? start,
        string? end)
        => IpRangeMath.IsValidIpv4Range(start, end);
}