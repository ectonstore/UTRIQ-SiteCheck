# Security policy

## Supported version

Initial release: **0.1.x** (best-effort community support; no guaranteed SLA).

## Reporting a vulnerability

**Do not publish exploitation steps or sensitive details in a public issue.** Use GitHub's *Report a vulnerability* / private security advisory feature for this repository once enabled. If unavailable, contact the repository maintainers privately through an official channel listed on the repository (none is invented in this template).

Include affected commit, technical reproduction using systems you own, impact, and suggested mitigation. Do not attempt SSRF or network tests against systems without permission.

## Operational safeguards

- Local-only default host binding (`127.0.0.1`). No authentication is implemented.
- Scan URL validation, blocked private/loopback/special-use IPs, DNS checks before requests and **again in `SocketsHttpHandler.ConnectCallback`**; proxies disabled, redirects handled manually (max 3).
- Robots directives enforced before fetching HTML and sitemap URLs; `401`/`403`/`5xx` robots responses fail closed.
- Single-page audits, 1 MiB HTML cap, 128 KiB robots cap, request timeout 12s, scan timeout 45s, single worker and a queue cap of 20, 6 scan submissions/minute per client IP.
- Antiforgery validation on scan submission, encoded Razor views/HTML exports, CSP, security headers, no external JS assets or tracking scripts.

**Threat model caveats:** this is a sample single-user local tool, not a production internet-facing multi-tenant service. DNS/server trust, outbound firewall policies, rate limits and all package licenses should be reviewed again before public deployment. DNS checks are fail-closed for mixed public and private resolved addresses; relying on a network egress firewall is still recommended.

## Secrets

No API tokens are needed. Never commit database content, `.env`, secrets, personal URLs or imported scan data. Review `.gitignore` and GitHub Actions output before publishing.
