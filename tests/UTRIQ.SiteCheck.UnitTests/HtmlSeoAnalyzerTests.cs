using UTRIQ.SiteCheck.Analysis.Services;
using UTRIQ.SiteCheck.Core.Contracts;
using UTRIQ.SiteCheck.Core.Models;

namespace UTRIQ.SiteCheck.UnitTests;

public sealed class HtmlSeoAnalyzerTests
{
    private static ScanReport Analyze(string fixture, string? xRobotsTag = null)
    {
        var html = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", fixture));
        var page = new FetchResult(new Uri("https://example.org/docs/start"), 200,
            "text/html", html, 140, xRobotsTag);
        return new HtmlSeoAnalyzer().Analyze(Guid.NewGuid(),
            "https://example.org/docs/start", page, robotsTxtFound: true, sitemapFound: true);
    }

    [Fact]
    public void Healthy_fixture_extracts_tags_and_does_not_flag_missing_fields()
    {
        var report = Analyze("healthy.html");
        Assert.Contains("Technical SEO", report.Title);
        Assert.Single(report.Headings.Where(h => h.Level == 1));
        Assert.Equal(1, report.InternalLinks);
        Assert.Equal(1, report.ExternalLinks);
        Assert.Equal(2, report.ImageCount);
        Assert.Equal(0, report.ImagesWithoutAlt);
        Assert.Equal(1, report.JsonLdBlocks);
        Assert.Equal(3, report.OpenGraphTags);
        Assert.DoesNotContain(report.Issues, x => x.Code == "TITLE_MISSING" || x.Code == "H1_MISSING");
    }

    [Fact]
    public void Broken_fixture_produces_specific_findings()
    {
        var report = Analyze("broken.html");
        var codes = report.Issues.Select(x => x.Code).ToHashSet();
        Assert.True(report.Noindex);
        Assert.Contains("TITLE_MISSING", codes);
        Assert.Contains("DESCRIPTION_MISSING", codes);
        Assert.Contains("H1_MISSING", codes);
        Assert.Contains("HEADING_SKIPPED", codes);
        Assert.Contains("JSONLD_INVALID", codes);
        Assert.Contains("IMAGE_ALT_MISSING", codes);
        Assert.Contains("NOINDEX", codes);
        Assert.Contains("CANONICAL_MISSING", codes);
        Assert.Equal(1, report.ImagesWithoutAlt);
    }

    [Fact]
    public void Noindex_http_header_is_detected()
    {
        var report = Analyze("healthy.html", "noindex");
        Assert.True(report.Noindex);
        Assert.Contains(report.Issues, x => x.Code == "NOINDEX" && x.Severity == IssueSeverity.Critical);
    }

    [Fact]
    public void Slow_response_and_missing_robots_are_reported()
    {
        var page = new FetchResult(new Uri("https://example.org/"), 200,
            "text/html", "<html><title>Hello</title><body><h1>Hi</h1></body></html>", 3000, null);
        var report = new HtmlSeoAnalyzer().Analyze(Guid.NewGuid(), "https://example.org/", page, false, false);
        Assert.Contains(report.Issues, x => x.Code == "RESPONSE_SLOW");
        Assert.Contains(report.Issues, x => x.Code == "ROBOTS_NOT_FOUND");
        Assert.Contains(report.Issues, x => x.Code == "SITEMAP_NOT_FOUND");
    }
}
