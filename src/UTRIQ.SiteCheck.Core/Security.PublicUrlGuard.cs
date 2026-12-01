using System.Net;
using System.Net.Sockets;
using UTRIQ.SiteCheck.Core.Contracts;

namespace UTRIQ.SiteCheck.Core.Security;

/// <summary>Rejects internal addresses. DNS results are checked AGAIN at the socket boundary.</summary>
public static class PublicUrlGuard
{
    public static Uri Parse(string? input)
    {
        if (string.IsNullOrWhiteSpace(input) || input.Length > 2048 ||
            !Uri.TryCreate(input.Trim(), UriKind.Absolute, out var uri))
            throw new ScanException("Enter a valid absolute HTTP(S) URL (maximum 2048 characters).");
        Validate(uri);
        return uri;
    }

    public static void Validate(Uri uri)
    {
        if (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
            throw new ScanException("Only HTTP and HTTPS URLs are allowed.");
        if (!string.IsNullOrEmpty(uri.UserInfo) || !string.IsNullOrEmpty(uri.Fragment))
            throw new ScanException("Credentials and URL fragments are not allowed.");
        if (!uri.IsDefaultPort && uri.Port is not (80 or 443))
            throw new ScanException("Only ports 80 and 443 are allowed.");
        var hostname = uri.IdnHost.TrimEnd('.');
        if (hostname.Length == 0 || !hostname.Contains('.') ||
            hostname.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase) ||
            hostname.EndsWith(".local", StringComparison.OrdinalIgnoreCase) ||
            hostname.EndsWith(".internal", StringComparison.OrdinalIgnoreCase))
            throw new ScanException("A publicly resolvable hostname is required.");
        if (IPAddress.TryParse(hostname, out var ip) && !IsPublicAddress(ip))
            throw new ScanException("Local, private, and special-use IP addresses are blocked.");
    }

    public static bool IsPublicAddress(IPAddress ip)
    {
        if (ip.IsIPv4MappedToIPv6) ip = ip.MapToIPv4();
        var b = ip.GetAddressBytes();
        if (ip.AddressFamily == AddressFamily.InterNetwork)
        {
            // Conservative: deny all non-global unicast and common special-use ranges.
            if (b[0] is 0 or 10 or 127 or 169 or 172 or 192 or 198 or 203 || b[0] >= 224)
            {
                if (b[0] == 172) return b[1] < 16 || b[1] > 31;
                if (b[0] == 169) return b[1] != 254;
                if (b[0] == 192)
                    return !(b[1] == 168 || b[1] == 0 || b[1] == 2 ||
                             (b[1] == 88 && b[2] == 99));
                if (b[0] == 198)
                    return !(b[1] is 18 or 19 || (b[1] == 51 && b[2] == 100));
                if (b[0] == 203) return !(b[1] == 0 && b[2] == 113);
                return false;
            }
            if (b[0] == 100 && b[1] is >= 64 and <= 127) return false;
            return true;
        }
        if (ip.AddressFamily == AddressFamily.InterNetworkV6)
        {
            // Permit native global unicast only, block documentation/transition/tunneling.
            if ((b[0] & 0xE0) != 0x20) return false;
            if (b[0] == 0x20 && b[1] == 0x01 &&
                (b[2] == 0x0D && b[3] == 0xB8 || b[2] == 0x00 && b[3] == 0x00)) return false;
            if (b[0] == 0x20 && b[1] == 0x02) return false;
            return !ip.IsIPv6LinkLocal && !ip.IsIPv6Multicast && !ip.IsIPv6SiteLocal;
        }
        return false;
    }

    public static async Task<IPAddress[]> ResolvePublicAsync(string hostname, CancellationToken token)
    {
        IPAddress[] addresses;
        try { addresses = await Dns.GetHostAddressesAsync(hostname, token); }
        catch (Exception ex) when (ex is SocketException or ArgumentException)
        { throw new ScanException("Could not resolve the target hostname."); }
        if (addresses.Length == 0 || addresses.Any(ip => !IsPublicAddress(ip)))
            throw new ScanException("DNS resolved to a blocked or non-public address.");
        return addresses;
    }
}
