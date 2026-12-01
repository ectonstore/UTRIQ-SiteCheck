using System.Net;
using System.Text;
using UTRIQ.SiteCheck.Core.Models;

namespace UTRIQ.SiteCheck.Web.Services;

public static class HtmlReportWriter
{
    // Exported report is self-contained, includes no remote assets or scripts.
    public static string Render(ScanReport report)
    {
        static string Esc(string? s) => WebUtility.HtmlEncode(s ?? "");
        var html = new StringBuilder();
        html.Append("<!doctype html><html lang=\"en\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><title>UTRIQ SiteCheck Report</title>");
        html.Append("<style>body{font:16px system-ui,sans-serif;max-width:880px;margin:40px auto;padding:0 22px;color:#182133;line-height:1.6}h1{color:#1259d5}article{border:1px solid #e1e7f0;border-radius:12px;padding:16px;margin:14px 0}small{color:#687489}b{font-weight:750}table{border-collapse:collapse;width:100%}td{border-bottom:1px solid #e8edf5;padding:8px;overflow-wrap:anywhere}</style></head><body>");
        html.Append("<h1>UTRIQ SiteCheck</h1><p>Independent technical SEO report</p><table>");
        Row("Page", report.FinalUrl);
        Row("Scanned (UTC)", report.ScannedAtUtc.ToString("u"));
        Row("HTTP status", report.HttpStatus.ToString());
        Row("HTTP response time", report.ResponseTimeMs + " ms");
        Row("Title", report.Title);
        Row("Meta description", report.MetaDescription);
        Row("Canonical", report.CanonicalUrl);
        Row("H1 headings", report.Headings.Count(h => h.Level == 1).ToString());
        Row("Images without alt", report.ImagesWithoutAlt.ToString());
        Row("Internal / external links", report.InternalLinks + " / " + report.ExternalLinks);
        Row("JSON-LD blocks", report.JsonLdBlocks.ToString());
        Row("Open Graph tags", report.OpenGraphTags.ToString());
        html.Append("</table><h2>Findings (" + report.Issues.Count + ")</h2>");
        foreach (var issue in report.Issues.OrderBy(x => x.Severity))
        {
            html.Append("<article><small>" + Esc(issue.Severity.ToString()) + " · " + Esc(issue.Code) + "</small><h3>" + Esc(issue.Summary) + "</h3><p>" + Esc(issue.Impact) + "</p><p><b>How to fix:</b> " + Esc(issue.Recommendation) + "</p></article>");
        }
        html.Append("<small>Single-page static HTML scan; not a Core Web Vitals or search ranking audit.</small></body></html>");
        return html.ToString();

        void Row(string key, string? value) =>
            html.Append("<tr><td><b>" + Esc(key) + "</b></td><td>" + Esc(value) + "</td></tr>");
    }
}
