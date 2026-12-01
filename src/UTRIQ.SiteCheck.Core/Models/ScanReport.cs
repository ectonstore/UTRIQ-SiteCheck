namespace UTRIQ.SiteCheck.Core.Models;

public enum IssueSeverity { Critical, Warning, Info }
public enum ScanState { Queued, Running, Completed, Failed }

public sealed record SeoIssue(
    string Code,
    IssueSeverity Severity,
    string Summary,
    string Impact,
    string Recommendation);

public sealed record HeadingInfo(int Level, string Text);

public sealed class ScanReport
{
    public Guid Id { get; set; }
    public string RequestedUrl { get; set; } = "";
    public string FinalUrl { get; set; } = "";
    public DateTimeOffset ScannedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public int HttpStatus { get; set; }
    public long ResponseTimeMs { get; set; }
    public string? Title { get; set; }
    public string? MetaDescription { get; set; }
    public string? CanonicalUrl { get; set; }
    public bool Noindex { get; set; }
    public bool RobotsTxtFound { get; set; }
    public bool SitemapFound { get; set; }
    public int InternalLinks { get; set; }
    public int ExternalLinks { get; set; }
    public int ImagesWithoutAlt { get; set; }
    public int ImageCount { get; set; }
    public int JsonLdBlocks { get; set; }
    public int OpenGraphTags { get; set; }
    public List<HeadingInfo> Headings { get; set; } = [];
    public List<SeoIssue> Issues { get; set; } = [];
}

public sealed class ScanEntry
{
    public Guid Id { get; set; }
    public string Url { get; set; } = "";
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? StartedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public ScanState State { get; set; } = ScanState.Queued;
    public string? Error { get; set; }
    public ScanReport? Report { get; set; }
}
