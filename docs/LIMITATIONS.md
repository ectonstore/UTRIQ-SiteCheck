# Known limitations (v0.1.0)

- **One page only.** No sitemap crawl, broken-link status verification, JavaScript execution, screenshots, client-side Web Vitals or Google ranking metrics.
- Does not fetch images, stylesheets, or other resources. Link counts are raw anchor counts, not unique pages.
- Robots parser handles user agents, allow/disallow, `*` wildcards and `$` anchors. It is intentionally not a full audit of all RFC 9309 corner cases; URI escaping/Unicode matching may differ from some crawlers.
- Does not authenticate with target websites and deliberately avoids private addresses. Only public HTTP(S) on ports 80/443; IPv6 literal URLs blocked, public AAAA records supported within restrictive rules.
- No auth in the local app. Never expose it to untrusted users.
- In-memory scan queue is not durable across restarts; interrupted jobs may remain in a pending state.
- SQLite is created with `EnsureCreated`. Migrations/versioned schema upgrades are not yet implemented.
- No automatic data expiration or retention limits; remove the SQLite file while the app is stopped to clear history.
- HTTP response time depends on network location, DNS and redirects; **not** FCP, LCP, INP, CLS, or Core Web Vitals.
- Server response must declare an HTML content type; non-HTML responses are rejected.
- UTF-8 and advertised response charset are honored when known. Mislabelled legacy charsets may decode incorrectly.
- Redirects capped at 3; 45-second total timeout; scan submission rate limited to 6 per minute per client IP.
- `sitemap.xml` presence does not validate sitemap XML or sitemap index hierarchy.
- Tailwind CSS build needs npm on development machines; fallback authored `site.css` allows UI layout before rebuilding utilities.
- No authentic app screenshots until a host with .NET runs the application and captures them.
