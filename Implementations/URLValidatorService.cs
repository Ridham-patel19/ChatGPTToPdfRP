
using System.Net;
using System.Net.Sockets;

namespace AIchatToPdf;

public class URLValidatorService : IURLValidatore
{

    private static readonly string[] BlockHosts = { "localhost", "127.0.0.1", "0.0.0.0", "::1" };
    public async Task<ValidationResult> ValidateAsync(Uri uri)
    {

        if(uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp)
         return ValidationResult.Fail("Only HTTP?HTPPS URLs allowed.");

        if (BlockHosts.Contains(uri.Host, StringComparer.OrdinalIgnoreCase))
            return ValidationResult.Fail("Blocked host.");

            string host = uri.Host;


IPAddress[] addresses;
        try
        {
             addresses = await Dns.GetHostAddressesAsync(uri.Host);
        }
        catch
        {
            return ValidationResult.Fail("No host is find by DNS lookup");
        }

        foreach(var addr in addresses)
        {
             if (IsPrivateOrReserved(addr))
                return ValidationResult.Fail("Target resolves to a private/internal IP.");
        }    

        return ValidationResult.Ok();
        
    }

    private static bool IsPrivateOrReserved(IPAddress ip)
    {
        if (IPAddress.IsLoopback(ip)) return true;
        var bytes = ip.GetAddressBytes();
        if (ip.AddressFamily == AddressFamily.InterNetwork)
        {
            // 10.0.0.0/8, 172.16.0.0/12, 192.168.0.0/16, 169.254.0.0/16 (link-local)
            if (bytes[0] == 10) return true;
            if (bytes[0] == 172 && bytes[1] is >= 16 and <= 31) return true;
            if (bytes[0] == 192 && bytes[1] == 168) return true;
            if (bytes[0] == 169 && bytes[1] == 254) return true;
        }
        return false;
    }
}
