using UTRIQ.SiteCheck.Analysis.Robots;
using UTRIQ.SiteCheck.Core.Contracts;
using UTRIQ.SiteCheck.Core.Models;
using UTRIQ.SiteCheck.Core.Security;

namespace UTRIQ.SiteCheck.Analysis.Services;

public sealed class SeoScanner(ISafeHttpFetcher fetcher, IHtmlAnalyzer analyzer) : ISeoScanner
{
    // A single page per job (no crawling). Page/robots/sitemap fetches each have a
    // 3-redirect limit, connect-time IP validation, and a total 45-second job timeout.
    private sealed record OriginPolicy(bool Found, bool Available, RobotsRules Rules);

    public async Task<ScanReport> ScanAsync(Guid id, string url, CancellationToken token)
    {
        var start = PublicUrlGuard.Parse(url);
        var policies = new Dictionary<string, OriginPolicy>(StringComparer.OrdinalIgnoreCase);
        async Task<OriginPolicy> GetPolicy(Uri target, CancellationToken ct)
        {
            var origin = target.GetLeftPart(UriPartial.Authority);
            if (policies.TryGetValue(origin, out var cached)) return cached;
            var robotsUri = new Uri(origin + "/robots.txt");
            var response = await fetcher.FetchAsync(robotsUri, null, 128 * 1024, true, ct);
            OriginPolicy policy;
            if (response.StatusCode is 401 or 403 || response.StatusCode >= 500)
                policy = new OriginPolicy(false, false, new RobotsRules());
            else if (response.StatusCode is >= 200 and < 300)
                policy = new OriginPolicy(true, true, RobotsRules.Parse(response.Body));
            else
                policy = new OriginPolicy(false, true, new RobotsRules());
            policies[origin] = policy;
            return policy;
        }
        async Task<bool> Allowed(Uri uri, CancellationToken ct)
        {
            var policy = await GetPolicy(uri, ct);
            return policy.Available && policy.Rules.IsAllowed(uri);
        }

        var page = await fetcher.FetchAsync(start, Allowed, 1024 * 1024, true, token);
        if (page.StatusCode < 200 || page.StatusCode >= 500)
            throw new ScanException($"Target returned HTTP {page.StatusCode}.");
        if (!page.ContentType.Contains("html", StringComparison.OrdinalIgnoreCase))
            throw new ScanException("The target did not return an HTML document.");

        var finalOrigin = page.FinalUrl.GetLeftPart(UriPartial.Authority);
        var policyFinal = await GetPolicy(page.FinalUrl, token);
        var sitemapCandidates = policyFinal.Rules.SitemapUrls
            .Select(s => Uri.TryCreate(s, UriKind.Absolute, out var u) ? u : null)
            .Where(u => u is not null && u.GetLeftPart(UriPartial.Authority)
                .Equals(finalOrigin, StringComparison.OrdinalIgnoreCase))
            .Take(1).Cast<Uri>().ToList();
        sitemapCandidates.Add(new Uri(finalOrigin + "/sitemap.xml"));
        var sitemapFound = false;
        foreach (var candidate in sitemapCandidates.DistinctBy(x => x.AbsoluteUri).Take(2))
        {
            try
            {
                async Task<bool> AllowedSitemap(Uri target, CancellationToken ct) =>
                    target.GetLeftPart(UriPartial.Authority).Equals(finalOrigin, StringComparison.OrdinalIgnoreCase)
                    && await Allowed(target, ct);
                var result = await fetcher.FetchAsync(candidate, AllowedSitemap, 0, false, token);
                if (result.StatusCode is >= 200 and < 300) { sitemapFound = true; break; }
            }
            catch (ScanException) { /* Sitemap optional; no bypass for main page. */ }
            catch (HttpRequestException) { /* Unavailable optional resource. */ }
            catch (OperationCanceledException) when (!token.IsCancellationRequested)
            { /* Timed-out optional resource; continue with the page findings. */ }
        }
        return analyzer.Analyze(id, start.GetLeftPart(UriPartial.Path), page, policyFinal.Found, sitemapFound);
    }
}
