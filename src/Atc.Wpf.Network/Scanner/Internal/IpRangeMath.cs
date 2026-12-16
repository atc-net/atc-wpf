namespace Atc.Wpf.Network.Scanner.Internal;

/// <summary>
/// The address arithmetic of the network scanner: parsing ranges and CIDR blocks, counting and comparing addresses.
/// </summary>
internal static class IpRangeMath
{
    /// <summary>
    /// Parses a list of IPv4 CIDR blocks separated by commas or semicolons, such as <c>192.168.1.0/24, 10.0.0.0/30</c>.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The first and last address of each block; <see langword="null"/> when a block is not valid. Empty for
    /// no blocks.</returns>
    public static List<(IPAddress Start, IPAddress End)>? ParseCidrRanges(
        string? text)
    {
        var parts = (text ?? string.Empty).Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var ranges = new List<(IPAddress Start, IPAddress End)>();

        foreach (var part in parts)
        {
            if (!TryParseIpv4Cidr(part, out var address, out var prefixLength))
            {
                return null;
            }

            ranges.Add(IPv4AddressHelper.GetFirstAndLastAddressInRange(address, prefixLength));
        }

        return ranges;
    }

    /// <summary>
    /// Whether an address lies in a range: between the start and the end for IPv4, the start itself for IPv6.
    /// </summary>
    /// <param name="address">The address.</param>
    /// <param name="start">The start of the range.</param>
    /// <param name="end">The end of the range.</param>
    /// <returns><see langword="true"/> when the address is in the range.</returns>
    public static bool IsInRange(
        IPAddress address,
        IPAddress start,
        IPAddress end)
        => address.AddressFamily == start.AddressFamily &&
           (address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork
               ? ToUInt32(address) >= ToUInt32(start) && ToUInt32(address) <= ToUInt32(end)
               : address.Equals(start));

    /// <summary>
    /// A single IPv6 address can be scanned (ranges are IPv4 only): the start address, with no end address
    /// or the same one.
    /// </summary>
    /// <param name="start">The start address.</param>
    /// <param name="end">The end address.</param>
    /// <returns><see langword="true"/> for one IPv6 address.</returns>
    public static bool IsSingleIpv6Address(
        string? start,
        string? end)
        => IPAddress.TryParse(start, out var startAddress) &&
           startAddress.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6 &&
           (string.IsNullOrWhiteSpace(end) ||
            (IPAddress.TryParse(end, out var endAddress) && endAddress.Equals(startAddress)));

    /// <summary>
    /// The scanner only handles IPv4 ranges whose start is not above the end; anything else makes
    /// <c>GetAddressesInRange</c> throw, so it must never reach the scan.
    /// </summary>
    /// <param name="start">The start address.</param>
    /// <param name="end">The end address.</param>
    /// <returns><see langword="true"/> for a range the scanner can scan.</returns>
    public static bool IsValidIpv4Range(
        string? start,
        string? end)
        => TryParseIpv4(start, out var startAddress) &&
           TryParseIpv4(end, out var endAddress) &&
           ToUInt32(startAddress) <= ToUInt32(endAddress);

    /// <summary>
    /// The number of addresses in a range; an IPv6 range is one address.
    /// </summary>
    /// <param name="range">The range.</param>
    /// <returns>The number of addresses.</returns>
    public static long CountAddresses((IPAddress Start, IPAddress End) range)
        => range.Start.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6
            ? 1
            : (long)ToUInt32(range.End) - ToUInt32(range.Start) + 1;

    private static bool TryParseIpv4Cidr(
        string? text,
        out IPAddress address,
        out int prefixLength)
    {
        address = IPAddress.None;
        prefixLength = 0;
        var parts = text?.Split('/', StringSplitOptions.TrimEntries);
        return parts is [var addressText, var prefixText] &&
               TryParseIpv4(addressText, out address) &&
               int.TryParse(prefixText, NumberStyles.None, CultureInfo.InvariantCulture, out prefixLength) &&
               prefixLength <= 32;
    }

    private static bool TryParseIpv4(
        string? text,
        out IPAddress address)
    {
        if (IPAddress.TryParse(text, out var parsed) &&
            parsed.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
        {
            address = parsed;
            return true;
        }

        address = IPAddress.None;
        return false;
    }

    private static uint ToUInt32(IPAddress address)
    {
        var bytes = address.GetAddressBytes();
        return ((uint)bytes[0] << 24) | ((uint)bytes[1] << 16) | ((uint)bytes[2] << 8) | bytes[3];
    }
}