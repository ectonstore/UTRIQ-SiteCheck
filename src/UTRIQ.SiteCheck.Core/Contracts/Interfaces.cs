using UTRIQ.SiteCheck.Core.Models;

namespace UTRIQ.SiteCheck.Core.Contracts;

public interface IScanRepository
{
    Task CreateAsync(ScanEntry entry, CancellationToken token);
    Task<ScanEntry?> GetAsync(Guid id, CancellationToken token);
    Task<IReadOnlyList<ScanEntry>> RecentAsync(int count, CancellationToken token);
    Task SaveAsync(ScanEntry entry, CancellationToken token);
}

public sealed record FetchResult(Uri FinalUrl, int StatusCode, string ContentType,
    string Body, long ElapsedMs, string? XRobotsTag);

public interface ISafeHttpFetcher
{
    Task<FetchResult> FetchAsync(Uri url,
        Func<Uri, CancellationToken, Task<bool>>? permission,
        int maxBodyBytes, bool readBody, CancellationToken token);
}

public interface ISeoScanner
{
    Task<ScanReport> ScanAsync(Guid id, string url, CancellationToken token);
}

public interface IHtmlAnalyzer
{
    ScanReport Analyze(Guid id, string requestedUrl, FetchResult page,
        bool robotsTxtFound, bool sitemapFound);
}

public sealed class ScanException(string message) : Exception(message);
