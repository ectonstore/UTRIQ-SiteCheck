# UTRIQ SiteCheck

**Free, open-source, local-first technical SEO checks for individual web pages.**

[العربية](README.ar.md) · [Security](SECURITY.md) · [Contributing](CONTRIBUTING.md) · [Roadmap](docs/ROADMAP.md)

> **Independent project.** UTRIQ SiteCheck is NOT the commercial UTRIQ Scout service. This repository contains no commercial source code, customer data, API tokens, or private integrations.

## What it does

Paste a public HTTPS/HTTP page URL to review its HTML and initial HTTP response. The output is an actionable list of findings, their severity, impact and recommended fix.

- Checks page title and meta description; H1–H6 hierarchy; canonical; meta robots and X-Robots-Tag (`noindex`)
- Counts Open Graph tags, JSON-LD blocks (and validates JSON syntax), internal/external links and images lacking the `alt` attribute
- Consults `robots.txt` before requesting the page; optionally probes for an XML sitemap
- Measures **HTTP response time**, not Core Web Vitals or Lighthouse scores
- Interactive responsive MVC dashboard, Arabic RTL by default / English, light/dark mode
- Progress polling, local SQLite scan history, standalone HTML/JSON report downloads
- Built-in public-IP validation at connect time, manual redirect validation, strict timeouts, bounded responses, and per-client scan rate limiting

### Important limits

**MVP scope: one HTML page per scan.** It does NOT spider an entire site, render JavaScript, evaluate browser performance, measure Core Web Vitals, verify backlinks, calculate Google ranking scores, provide authentication or support distributed jobs. It is designed for **single-user, localhost use**. Don't expose it publicly without authentication and operational security review. [More limitations](docs/LIMITATIONS.md).

## Tech stack

.NET **10 LTS** · C# · ASP.NET Core MVC and Razor Views · Tailwind CSS 3 build tooling + offline-ready CSS · JavaScript · EF Core 10 + SQLite · xUnit · GitHub Actions. No API key required.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) and an internet connection on first restore
- Node.js 20+ (optional for regular use, required to regenerate Tailwind CSS)
- Git (for contributing / GitHub publication)
- Windows PowerShell or another terminal; Windows, Linux and macOS supported by .NET

## Quick start (Windows PowerShell)

```powershell
Expand-Archive -Path .\UTRIQ-SiteCheck.zip -DestinationPath .\SiteCheck
Set-Location .\SiteCheck\UTRIQ-SiteCheck

dotnet --version
dotnet restore .\UTRIQ.SiteCheck.sln
# Optional: rebuild Tailwind CSS from its source (first use: npm install)
npm install
npm run css:build

dotnet run --project .\src\UTRIQ.SiteCheck.Web
```

Open **http://127.0.0.1:5186** (launch profile) or use the URL printed by ASP.NET Core. The database is created automatically at `src/UTRIQ.SiteCheck.Web/App_Data/sitecheck.db` on first launch (EF Core `EnsureCreated`). Don't commit `App_Data`.

For a deterministic URL without a launch profile:

```powershell
dotnet run --project .\src\UTRIQ.SiteCheck.Web --no-launch-profile --urls http://127.0.0.1:5186
```

Tailwind rebuild is optional for launching the supplied base UI; generated utilities are applied after `npm run css:build`. To watch CSS changes run `npm run css:watch` in a second terminal.

## Usage

1. Paste `https://example.org/` or another **public** HTML URL.
2. Start the scan; the progress page will poll until the bounded job completes.
3. Review critical, warning and informational issues; filter by severity.
4. Download **HTML** (standalone, print-friendly) or **JSON** (stable field names); inspect history on the dashboard.

URLs must be absolute HTTP(S), without inline credentials/fragments, using ports 80/443. Local/private/special-use hosts and addresses are rejected. DNS validation is repeated at socket connect time and for redirect destinations. Redirect count is capped at 3, HTML response size at 1 MiB and scans at 45 seconds.

### Local sample

See [`docs/examples/sample-page.html`](docs/examples/sample-page.html), containing intentionally broken metadata, and [`docs/examples/expected-findings.md`](docs/examples/expected-findings.md) for **expected** findings. The example is a static test case, **not** a claim that a live scan was executed.

## Development and testing

```powershell
dotnet restore .\UTRIQ.SiteCheck.sln
dotnet build .\UTRIQ.SiteCheck.sln --configuration Release --no-restore
dotnet test .\UTRIQ.SiteCheck.sln --configuration Release --no-build
npm install
npm run css:build
```

Tests cover HTML fixtures, JSON-LD errors, `noindex`, canonical, heading structure, robots directives, public IP restrictions, HTML export encoding, SQLite persistence and scanner orchestration with a fake HTTP transport (no external calls). CI executes build, tests and CSS generation on pushes and pull requests.

**Verification disclosure for this initial ZIP:** The authoring environment had no `dotnet` executable and could not reach the .NET installer/NuGet, so `dotnet restore`, `dotnet build`, and `dotnet test` could **not** be executed here. They must pass locally or in GitHub Actions before labeling this release verified. A structural file audit and JavaScript syntax checks can be performed without .NET; see `docs/VERIFICATION.md`.

## Architecture

```text
src/
  UTRIQ.SiteCheck.Core/             # immutable contracts / models / URL guard
  UTRIQ.SiteCheck.Analysis/         # pure HTML and robots interpretation / scanner
  UTRIQ.SiteCheck.Infrastructure/   # DNS-pinned HTTP transport and EF Core SQLite
  UTRIQ.SiteCheck.Web/              # MVC, Razor UI, async worker, downloads

tests/
  UTRIQ.SiteCheck.UnitTests/        # fixtures / deterministic rules
  UTRIQ.SiteCheck.IntegrationTests/ # SQLite + scanner pipeline
```

Dependencies: Web → Analysis / Infrastructure / Core; Analysis → Core; Infrastructure → Core. The HTTP transport interface lives in Core so the parser is testable offline. There is no reference to UTRIQ Scout or other commercial projects.

Details: [Architecture](docs/ARCHITECTURE.md) · [Security design](docs/SECURITY-DESIGN.md) · [Limitations](docs/LIMITATIONS.md).

## Localization

Arabic (`ar-SA`) is the default. Use the header language switch for English (`en-US`), saved in a first-party HTTP-only locale cookie. Interface strings and Arabic issue explanations are located in `src/UTRIQ.SiteCheck.Web/Localization/UiText.cs`. JSON export uses stable, English metadata field names.

## Screenshots

Authentic app screenshots must be captured **after building and running the actual MVC application**. None are bundled in this initial archive because .NET was unavailable in the authoring environment; see [capture instructions](docs/screenshots/README.md). No mockup is presented as an application screenshot.

## Dependency licenses

MIT project. Direct dependencies were selected for compatible licenses: AngleSharp (MIT), EF Core (MIT), Tailwind CSS (MIT), xUnit (Apache-2.0), and Microsoft .NET SDK components (MIT). Before a release, check the complete transitive dependency graph with a license auditing tool after package restore. See [license notes](docs/DEPENDENCIES.md).

## Roadmap

Next steps include `sitemap.xml` indexes, optional safe multi-page crawl, real database migrations, configurable retention, more robots edge cases, accessibility improvements, Docker deployment and authenticated multi-user mode. These are **not implemented** in v0.1.0. See [ROADMAP.md](docs/ROADMAP.md).

## Contributing

Please read [CONTRIBUTING.md](CONTRIBUTING.md), [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) and [SECURITY.md](SECURITY.md). Small fixes, regression tests and bilingual documentation updates are welcome. Submit issues using the templates and make pull requests against `main`.

## License

[MIT](LICENSE) © 2026 UTRIQ SiteCheck contributors.
