using UTRIQ.SiteCheck.Analysis.Robots;

namespace UTRIQ.SiteCheck.UnitTests;

public sealed class RobotsRulesTests
{
    [Fact]
    public void Disallows_private_path_but_allows_more_specific_exception()
    {
        var rules = RobotsRules.Parse("User-agent: *\nDisallow: /private/\nAllow: /private/public/\n");
        Assert.False(rules.IsAllowed(new Uri("https://example.com/private/file.html")));
        Assert.True(rules.IsAllowed(new Uri("https://example.com/private/public/file.html")));
    }

    [Fact]
    public void Named_agent_takes_precedence_over_star()
    {
        var rules = RobotsRules.Parse("User-agent: *\nDisallow: /\nUser-agent: UTRIQSiteCheck\nAllow: /\n");
        Assert.True(rules.IsAllowed(new Uri("https://example.com/")));
    }

    [Fact]
    public void Supports_wildcards_end_anchor_and_sitemaps()
    {
        var rules = RobotsRules.Parse("User-agent: *\nDisallow: /*.pdf$\nSitemap: https://example.com/sitemap.xml\n");
        Assert.False(rules.IsAllowed(new Uri("https://example.com/files/report.pdf")));
        Assert.True(rules.IsAllowed(new Uri("https://example.com/files/report.pdf?download=1")));
        Assert.Single(rules.SitemapUrls);
    }

    [Fact]
    public void Default_is_allowed_when_no_matching_rule()
    {
        Assert.True(RobotsRules.Parse("User-agent: AnotherBot\nDisallow: /\n")
            .IsAllowed(new Uri("https://example.com/")));
    }
}
