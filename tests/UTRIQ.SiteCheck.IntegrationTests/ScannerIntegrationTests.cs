using UTRIQ.SiteCheck.Analysis.Services;
using UTRIQ.SiteCheck.Core.Contracts;

namespace UTRIQ.SiteCheck.IntegrationTests;

public sealed class ScannerIntegrationTests
{
    private sealed class FakeFetcher : ISafeHttpFetcher
    {
        public List<string> Requests { get; } = [];
        public Task<FetchResult> FetchAsync(Uri url,
            Func<Uri, CancellationToken, Task<bool>>? permission,
            int maxBodyBytes, bool readBody, CancellationToken token)
        {
            return Go();
            async Task<FetchResult> Go()
            {
                if (permission is not null && !await permission(url, token))
                    throw new ScanException("Blocked by robots.txt.");
                Requests.Add(url.AbsoluteUri);
                var status = url.AbsolutePath switch { "/robots.txt" => 200, "/sitemap.xml" => 200, _ => 200 };
                var text = url.AbsolutePath switch
                {
                    "/robots.txt" => "User-agent: UTRIQSiteCheck\nDisallow: /private\n",
                    "/sitemap.xml" => "<?xml version=\"1.0\"?><urlset />",
                    _ => "<html><head><title>SiteCheck sample page with useful title</title>" +
                         "<meta name=\"description\" content=\"A description of this sample page for integration testing and making sure the expected scanning pipeline works correctly.\">" +
                         "<link rel=\"canonical\" href=\"https://example.org/\"></head>" +
                         "<body><h1>Hello</h1><a href=\"/other\">More</a></body></html>"
                };
                return new FetchResult(url, status, url.AbsolutePath == "/" ? "text/html" : "text/plain", text, 120, null);
            }
        }
    }

    [Fact]
    public async Task End_to_end_analysis_respects_robots_and_checks_sitemap()
    {
        var fetcher = new FakeFetcher();
        var scanner = new SeoScanner(fetcher, new HtmlSeoAnalyzer());
        var report = await scanner.ScanAsync(Guid.NewGuid(), "https://example.org/", CancellationToken.None);
        Assert.True(report.RobotsTxtFound);
        Assert.True(report.SitemapFound);
        Assert.Equal(1, report.InternalLinks);
        Assert.Contains(fetcher.Requests, x => x.EndsWith("/robots.txt"));
        Assert.Contains(fetcher.Requests, x => x.EndsWith("/sitemap.xml"));
    }

    [Fact]
    public async Task Robots_restriction_prevents_page_fetch()
    {
        var fetcher = new FakeFetcher();
        var scanner = new SeoScanner(fetcher, new HtmlSeoAnalyzer());
        await Assert.ThrowsAsync<ScanException>(() =>
            scanner.ScanAsync(Guid.NewGuid(), "https://example.org/private", CancellationToken.None));
        Assert.DoesNotContain(fetcher.Requests, x => x.EndsWith("/private"));
    }
}
