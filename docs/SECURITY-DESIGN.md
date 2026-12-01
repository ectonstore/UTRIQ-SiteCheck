# Security design and threat model

**Intended deployment:** localhost-only, personal use. No login and no user isolation; do NOT bind to a public interface or place behind a public proxy without adding auth, audit logging, egress filtering and tenant isolation first.

## SSRF defenses

1. Parse absolute HTTP(S) URL, reject URL credentials/fragments, single-label/internal hostnames and non-standard ports.
2. Resolve all DNS answers, fail closed if any is non-public; hard-block loopback/private/link-local/metadata/multicast/documentation addresses and IPv6 transition ranges.
3. Disable HTTP proxy and auto redirects; on each redirect (maximum 3) revalidate URL and robots policy.
4. On actual `SocketsHttpHandler.ConnectCallback`, resolve and validate DNS **again**, then connect to the checked IP address rather than letting the HTTP stack perform a subsequent unchecked resolution. The TLS request retains the hostname for certificate verification.
5. Use a conservative IPv6 allow policy (native global unicast only); IPv6 literal targets are not supported in v0.1.

Remaining risks: new routing/transition ranges, egress capabilities of hosting environment, DNS resolution service behavior, and new protocol features. An OS/network egress firewall is recommended defense in depth. These controls are not a blanket guarantee against SSRF.

## Respectful requests

- One target page, no link traversal.
- `robots.txt` checked before HTML/sitemap, with longest-match allow/disallow precedence. On robots errors 401/403/5xx, fail closed; transport failures fail the scan.
- Probe a same-origin sitemap from robots or `/sitemap.xml` only; do not download full sitemap documents.
- One background worker, 20 pending jobs, six submissions/minute per remote IP; 12s HTTP timeout; 45s job timeout; HTML 1 MiB and robots 128 KiB maximum.

## Data and output handling

- SQLite stores URL and structured report, **not HTML page bodies**.
- All untrusted content rendered by Razor/standalone HTML export is HTML encoded; JSON output is serialized, not hand-built.
- `no-referrer`, `nosniff`, CSP and X-Frame-Options response headers.
- Antiforgery token for scan submissions and a localization cookie only; no analytics, tracking, or API secrets.
- SQLite path resides under `App_Data` and is `.gitignore`d; default host binding is loopback.

## Caveats and limitations

URLs may contain sensitive path/query text. Avoid scanning confidential, authenticated or token-bearing URLs. Results are readable by anyone who has access to the local server. Rate limiting in-process does not safely handle multiple app instances/reverse proxies. See [LIMITATIONS](LIMITATIONS.md) and [SECURITY](../SECURITY.md).
