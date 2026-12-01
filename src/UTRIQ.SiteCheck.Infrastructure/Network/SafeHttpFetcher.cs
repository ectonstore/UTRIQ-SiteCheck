using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using UTRIQ.SiteCheck.Core.Contracts;
using UTRIQ.SiteCheck.Core.Security;

namespace UTRIQ.SiteCheck.Infrastructure.Network;

public sealed class SafeHttpFetcher : ISafeHttpFetcher, IDisposable
{
    private const int RedirectLimit = 3;
    private readonly HttpClient _http;

    public SafeHttpFetcher()
    {
        var handler = new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            UseProxy = false,
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli,
            MaxResponseHeadersLength = 32,
            PooledConnectionLifetime = TimeSpan.FromSeconds(15),
            ConnectCallback = async (context, token) =>
            {
                // DNS rebinding prevention: resolution + public-IP validation at connection time.
                var addresses = await PublicUrlGuard.ResolvePublicAsync(context.DnsEndPoint.Host, token);
                var endpoint = context.DnsEndPoint;
                // Attempt each verified address so dual-stack sites still work if IPv6 is unavailable.
                SocketException? lastError = null;
                foreach (var address in addresses)
                {
                    var socket = new Socket(address.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                    try
                    {
                        await socket.ConnectAsync(new IPEndPoint(address, endpoint.Port), token);
                        return new NetworkStream(socket, ownsSocket: true);
                    }
                    catch (SocketException ex) { lastError = ex; socket.Dispose(); }
                    catch { socket.Dispose(); throw; }
                }
                throw new HttpRequestException("No validated address was reachable.", lastError);
            }
        };
        _http = new HttpClient(handler, disposeHandler: true) { Timeout = TimeSpan.FromSeconds(12) };
        _http.DefaultRequestHeaders.UserAgent.ParseAdd("UTRIQSiteCheck/0.1");
        _http.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/xhtml+xml,text/plain;q=0.7,*/*;q=0.1");
    }

    public async Task<FetchResult> FetchAsync(Uri url,
        Func<Uri, CancellationToken, Task<bool>>? permission,
        int maxBodyBytes, bool readBody, CancellationToken token)
    {
        var current = url;
        var watch = Stopwatch.StartNew();
        for (int redirect = 0; redirect <= RedirectLimit; redirect++)
        {
            PublicUrlGuard.Validate(current);
            // Preflight check before even requesting; ConnectCallback rechecks DNS.
            await PublicUrlGuard.ResolvePublicAsync(current.IdnHost, token);
            if (permission is not null && !await permission(current, token))
                throw new ScanException("The site's robots.txt does not allow this scan.");
            using var request = new HttpRequestMessage(HttpMethod.Get, current);
            using var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token);
            if ((int)response.StatusCode is >= 300 and < 400 && response.Headers.Location is not null)
            {
                if (redirect == RedirectLimit) throw new ScanException("Too many redirects (maximum 3).");
                current = response.Headers.Location.IsAbsoluteUri
                    ? response.Headers.Location : new Uri(current, response.Headers.Location);
                continue;
            }
            string body = "";
            if (readBody && (int)response.StatusCode is >= 200 and < 300)
            {
                await using var stream = await response.Content.ReadAsStreamAsync(token);
                using var memory = new MemoryStream();
                var buffer = new byte[8192];
                while (true)
                {
                    var read = await stream.ReadAsync(buffer.AsMemory(), token);
                    if (read == 0) break;
                    if (memory.Length + read > maxBodyBytes)
                        throw new ScanException("Response exceeds the configured size limit.");
                    memory.Write(buffer, 0, read);
                }
                Encoding encoding;
                try
                {
                    encoding = response.Content.Headers.ContentType?.CharSet is { Length: > 0 } charset
                        ? Encoding.GetEncoding(charset.Trim('"')) : Encoding.UTF8;
                }
                catch (ArgumentException) { encoding = Encoding.UTF8; }
                body = encoding.GetString(memory.ToArray());
            }
            watch.Stop();
            return new FetchResult(current, (int)response.StatusCode,
                response.Content.Headers.ContentType?.MediaType ?? "", body,
                watch.ElapsedMilliseconds,
                response.Headers.TryGetValues("X-Robots-Tag", out var values)
                    ? string.Join(",", values) : null);
        }
        throw new ScanException("Redirect limit reached.");
    }

    public void Dispose() => _http.Dispose();
}
