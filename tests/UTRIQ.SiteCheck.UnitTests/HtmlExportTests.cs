using UTRIQ.SiteCheck.Core.Models;
using UTRIQ.SiteCheck.Web.Services;

namespace UTRIQ.SiteCheck.UnitTests;

public sealed class HtmlExportTests
{
    [Fact]
    public void Escapes_untrusted_html_in_exported_report()
    {
        var report = new ScanReport
        {
            FinalUrl = "https://example.org/?test=<script>alert(1)</script>",
            Title = "<img src=x onerror=alert(2)>",
            Issues = [new SeoIssue("TEST", IssueSeverity.Info, "<script>bad()</script>",
                "bad", "fix")]
        };
        var html = HtmlReportWriter.Render(report);
        Assert.DoesNotContain("<script>bad()", html);
        Assert.DoesNotContain("<img src=x", html);
        Assert.Contains("&lt;script&gt;", html);
    }
}
