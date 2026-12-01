# Roadmap

## v0.1.0 — included in source package
- [x] Single-page HTML SEO checks
- [x] `robots.txt` rules + same-origin sitemap presence probe
- [x] JSON-LD parse validation, internal/external links, missing-alt and response timing
- [x] Safe HTTP fetcher, IP checks, manual redirects, timeouts, rate limiting
- [x] Local SQLite history and queued background scan execution
- [x] Bilingual RTL/LTR MVC UI and HTML/JSON export
- [x] Offline unit/integration test sources, GitHub CI configuration, docs
- [ ] **Verified** `dotnet build` and `dotnet test` on a .NET 10 SDK host
- [ ] Real screenshots captured from a running app

## Potential v0.2.x — not implemented
- [ ] True EF Core migrations and stale-job recovery
- [ ] Robots test expansion (RFC 9309 edge cases and redirects)
- [ ] Additional meta tag checks, hreflang, pagination hints
- [ ] Configurable scan history retention and delete actions
- [ ] More accessibility/regression tests and actual browser screenshots

## Later / community proposals — not implemented
- [ ] Authenticated multi-user mode, if public deployment becomes a goal
- [ ] Safe, consent-aware multi-page crawl with bounded concurrency
- [ ] Sitemap XML parser and diagnostics
- [ ] Optional separate headless-browser analysis and Core Web Vitals connector
- [ ] Docker image and deployment security hardening
