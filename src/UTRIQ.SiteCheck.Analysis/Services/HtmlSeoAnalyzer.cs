using AngleSharp.Html.Parser;
using UTRIQ.SiteCheck.Core.Contracts;
using UTRIQ.SiteCheck.Core.Models;

namespace UTRIQ.SiteCheck.Analysis.Services;

/// <summary>Pure HTML analysis: no network, UI, persistence or tracking dependencies.</summary>
public sealed class HtmlSeoAnalyzer : IHtmlAnalyzer
{
    public ScanReport Analyze(Guid id, string requestedUrl, FetchResult page,
        bool robotsTxtFound, bool sitemapFound)
    {
        var document = new HtmlParser().ParseDocument(page.Body);
        var r = new ScanReport
        {
            Id = id,
            RequestedUrl = requestedUrl,
            FinalUrl = page.FinalUrl.GetLeftPart(UriPartial.Path),
            HttpStatus = page.StatusCode,
            ResponseTimeMs = page.ElapsedMs,
            RobotsTxtFound = robotsTxtFound,
            SitemapFound = sitemapFound,
            Title = document.QuerySelector("title")?.TextContent.Trim(),
            MetaDescription = document.QuerySelector("meta[name='description' i]")?.GetAttribute("content")?.Trim(),
            CanonicalUrl = document.QuerySelector("link[rel~='canonical' i]")?.GetAttribute("href")?.Trim()
        };
        void Add(string code, IssueSeverity severity, string summary, string impact, string fix) =>
            r.Issues.Add(new SeoIssue(code, severity, summary, impact, fix));

        if (string.IsNullOrWhiteSpace(r.Title))
            Add("TITLE_MISSING", IssueSeverity.Critical, "Missing HTML title", "Search results may show a generic title.", "Add a unique, descriptive <title> element.");
        else if (r.Title.Length is < 30 or > 65)
            Add("TITLE_LENGTH", IssueSeverity.Warning, "Title length needs review", "Search snippets may truncate or be unclear.", "Aim for a concise, natural title near 30–65 characters; not a fixed ranking rule.");

        if (string.IsNullOrWhiteSpace(r.MetaDescription))
            Add("DESCRIPTION_MISSING", IssueSeverity.Warning, "Missing meta description", "Search result snippets may be less compelling.", "Write a helpful unique meta description for this page.");
        else if (r.MetaDescription.Length is < 70 or > 170)
            Add("DESCRIPTION_LENGTH", IssueSeverity.Info, "Meta description length needs review", "The snippet may be too short or truncated.", "Use a concise, page-specific summary; exact display length varies.");

        foreach (var node in document.QuerySelectorAll("h1,h2,h3,h4,h5,h6"))
        {
            if (int.TryParse(node.LocalName[1..], out var level))
                r.Headings.Add(new HeadingInfo(level, node.TextContent.Trim()));
        }
        var h1 = r.Headings.Count(x => x.Level == 1);
        if (h1 == 0)
            Add("H1_MISSING", IssueSeverity.Warning, "No H1 heading", "The primary topic may be harder to identify.", "Add one descriptive page-level H1 heading.");
        else if (h1 > 1)
            Add("H1_MULTIPLE", IssueSeverity.Info, "Multiple H1 headings", "Multiple H1s can weaken editorial hierarchy, though they are valid HTML.", "Review the heading outline for clarity.");
        for (var i = 1; i < r.Headings.Count; i++)
            if (r.Headings[i].Level > r.Headings[i - 1].Level + 1)
            {
                Add("HEADING_SKIPPED", IssueSeverity.Info, "Skipped heading level", "An inconsistent outline can hinder navigation.", "Use a logical heading hierarchy without unnecessary level jumps.");
                break;
            }

        if (string.IsNullOrWhiteSpace(r.CanonicalUrl))
            Add("CANONICAL_MISSING", IssueSeverity.Warning, "Missing canonical link", "Search engines may choose a different canonical page.", "Declare a canonical URL when appropriate for your indexing strategy.");
        else if (!Uri.TryCreate(page.FinalUrl, r.CanonicalUrl, out var canon) ||
                 canon.Scheme is not ("http" or "https"))
            Add("CANONICAL_INVALID", IssueSeverity.Warning, "Invalid canonical URL", "The canonical hint may be ignored.", "Use a valid HTTP(S) canonical URL.");

        var robotsMeta = string.Join(",", document.QuerySelectorAll("meta[name='robots' i],meta[name='googlebot' i]")
            .Select(n => n.GetAttribute("content") ?? ""));
        var robotsDirectives = robotsMeta + "," + (page.XRobotsTag ?? "");
        r.Noindex = robotsDirectives.Split(',').Any(s => s.Trim().Equals("noindex", StringComparison.OrdinalIgnoreCase));
        if (r.Noindex)
            Add("NOINDEX", IssueSeverity.Critical, "Noindex directive found", "Search engines are asked not to index the page.", "Remove noindex only if you want this page indexed.");

        var og = document.QuerySelectorAll("meta[property^='og:' i]");
        r.OpenGraphTags = og.Length;
        if (r.OpenGraphTags == 0)
            Add("OG_MISSING", IssueSeverity.Info, "No Open Graph tags", "Shared links may have less predictable previews.", "Add og:title, og:description, and og:image when social sharing matters.");

        foreach (var script in document.QuerySelectorAll("script[type='application/ld+json' i]"))
        {
            r.JsonLdBlocks++;
            try { using var json = System.Text.Json.JsonDocument.Parse(script.TextContent); }
            catch (System.Text.Json.JsonException)
            {
                Add("JSONLD_INVALID", IssueSeverity.Warning, "Invalid JSON-LD", "Structured data cannot be parsed as JSON.", "Correct the JSON syntax in the structured-data script.");
            }
        }

        foreach (var anchor in document.QuerySelectorAll("a[href]"))
        {
            var href = anchor.GetAttribute("href");
            if (!Uri.TryCreate(page.FinalUrl, href, out var destination) ||
                destination.Scheme is not ("http" or "https")) continue;
            if (string.Equals(destination.IdnHost, page.FinalUrl.IdnHost, StringComparison.OrdinalIgnoreCase)) r.InternalLinks++;
            else r.ExternalLinks++;
        }
        var imgs = document.QuerySelectorAll("img");
        r.ImageCount = imgs.Length;
        r.ImagesWithoutAlt = imgs.Count(x => !x.HasAttribute("alt"));
        if (r.ImagesWithoutAlt > 0)
            Add("IMAGE_ALT_MISSING", IssueSeverity.Warning, "Images missing alt attributes", "Assistive technology may lack meaningful alternatives.", "Add useful alt text to informative images; use alt=\"\" for decorative images.");

        if (!robotsTxtFound)
            Add("ROBOTS_NOT_FOUND", IssueSeverity.Info, "robots.txt not found", "Crawler rules and sitemap hints are not explicitly declared.", "Consider adding a robots.txt appropriate for your site.");
        if (!sitemapFound)
            Add("SITEMAP_NOT_FOUND", IssueSeverity.Info, "Sitemap not found", "Discovery of important URLs may be less convenient.", "Publish a sitemap.xml and reference it from robots.txt.");
        if (page.StatusCode >= 400)
            Add("HTTP_ERROR", IssueSeverity.Critical, "HTTP error status", "The page may be unavailable to crawlers.", "Resolve the server response and retest.");
        if (page.ElapsedMs > 1500)
            Add("RESPONSE_SLOW", IssueSeverity.Warning, "High HTTP response time", "Slow initial responses can hurt user experience.", "Check server caching and backend performance; this is not a Core Web Vitals measurement.");
        return r;
    }
}
