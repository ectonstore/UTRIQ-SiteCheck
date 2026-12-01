# Architecture

## Dependency direction

```text
Web (MVC + worker) ---> Analysis ---> Core (contracts / DTOs / URL guard)
             |                            ^
             +-------> Infrastructure ----+
```

The UI submits a URL via an antiforgery-protected POST; a `ScanEntry` is written to SQLite; a bounded in-memory channel queues the scan ID. One `BackgroundService` worker persists state transitions, then invokes `ISeoScanner`. A status endpoint serves progress polling without holding an HTTP connection open. The scanner fetches robots rules, checks permission before every HTML redirect, analyzes a capped HTML response, probes an optional sitemap, and persists the report. The MVC page, HTML export and JSON export read the report from SQLite.

- **Core:** stable `ScanReport`, `SeoIssue`, `ScanEntry`, interfaces and public URL safety validator.
- **Analysis:** pure `HtmlSeoAnalyzer` with AngleSharp and a `RobotsRules` parser. `SeoScanner` orchestrates one URL with `ISafeHttpFetcher` injected, testable with fake transports.
- **Infrastructure:** `SafeHttpFetcher` owns socket-level DNS revalidation; `SqliteScanRepository` uses EF Core context factory.
- **Web:** Razor views, localized UI copy, background queue, rate limiter, exports and local-only listening configuration.

## Tradeoffs

SQLite is initialized with `EnsureCreated` for the very small v0.1 schema; **no EF migrations yet**. The bounded channel is in-memory; jobs interrupted by process termination can remain `Queued` or `Running`. Progress percentages reflect broad stages rather than actual crawling completion (this MVP has no multi-page crawl). Only one worker runs to limit target traffic. No auth or distributed queue.

## Model

`ScanRow(Id GUID, Url TEXT, State TEXT, CreatedAtUtc, StartedAtUtc?, CompletedAtUtc?, Error?, ReportJson?)`; `ReportJson` stores a version-agnostic serialized snapshot of `ScanReport`. We do not retain fetched HTML or image bytes.

## Extending safely

Add new checks as pure functions/services, not in controllers. Add deterministic fixtures and tests. Retain all URL/redirect/IP restrictions and robots checks; expose new settings only with safe upper limits. Provide a schema migration before changing persistent data in a future version.
