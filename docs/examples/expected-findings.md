# Static fixture: expected findings (not a live scan)

Source: [`sample-page.html`](sample-page.html). For the HTML in this file, `HtmlSeoAnalyzer` is expected to detect:

- `TITLE_MISSING` (Critical)
- `NOINDEX` (Critical)
- `DESCRIPTION_MISSING` (Warning)
- `H1_MISSING` (Warning)
- `CANONICAL_MISSING` (Warning)
- `JSONLD_INVALID` (Warning)
- `IMAGE_ALT_MISSING` (Warning)
- `OG_MISSING` (Info)

Expected numeric fields: `ImageCount=1`, `ImagesWithoutAlt=1`, `JsonLdBlocks=1`, `InternalLinks=1`, `ExternalLinks=1` **when parsed using a base URL of `https://example.org/`**. Additional `ROBOTS_NOT_FOUND` / `SITEMAP_NOT_FOUND` issues depend on optional probe results. Nothing here implies an actual HTTP fetch was executed.
