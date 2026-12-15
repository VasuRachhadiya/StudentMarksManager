# Remediation Changelog

- **Baseline Commit:** `7b92deb` (`feat: dedicated Create page, sequential numeric roll numbers, and refined UI`)
- **Backup Branch Created:** `backup/pre-compliance-audit` at `7b92deb`

## Changes Implemented

| # | Problem | Affected File(s) | Risk | Fix Implemented | Verification |
| :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | External Google Fonts CDN (`fonts.googleapis.com`, `fonts.gstatic.com`) transmitted visitor IPs to Google and weakened CSP | `StudentMarksManager/Views/Shared/_Layout.cshtml`, `StudentMarksManager/wwwroot/css/site.css` | HIGH (Privacy / External CDN) | Removed Google Fonts `<link>` tags; updated CSS to use local OS system font stacks (`system-ui`, `ui-monospace`, etc.) | Verified by code inspection, Release build, and test suite |
| 2 | Inline `onclick="window.print()"` prevented strict `script-src 'self'` CSP | `StudentMarksManager/Views/StudentMarks/Details.cshtml`, `StudentMarksManager/wwwroot/js/site.js` | MEDIUM (XSS / CSP) | Replaced inline `onclick` with `.js-print-report` class wired in `site.js` | Verified by code inspection and Release build |
| 3 | Missing HTTP security headers (`CSP`, `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Permissions-Policy`) | `StudentMarksManager/Program.cs` | MEDIUM (Hardening) | Added security headers middleware in `Program.cs` with strict `script-src 'self'` | Verified by code inspection and Release build; live HTTP header check `NOT TESTED` (no live server test run) |
| 4 | Antiforgery and TempData cookies lacked explicit `HttpOnly`, `SameSite`, and `SecurePolicy` configuration | `StudentMarksManager/Program.cs` | LOW/MEDIUM (Cookie Hardening) | Configured `AddAntiforgery` and `CookieTempDataProviderOptions` with `HttpOnly = true`, `SameSite = Lax`, `SecurePolicy = SameAsRequest` | Verified by Release build and controller tests |
| 5 | `Views/Home/Privacy.cshtml` contained default ASP.NET Core template placeholder text | `StudentMarksManager/Views/Home/Privacy.cshtml` | MEDIUM (Transparency / DPDP) | Replaced placeholder with accurate application privacy notice covering in-memory storage, essential cookies, and institutional deployment duties | Verified by code inspection and Release build |
| 6 | Missing compliance, licensing, SBOM, and security governance documentation | `NOTICE`, `docs/compliance/*` | MEDIUM (Governance / IP) | Generated `NOTICE`, `THIRD_PARTY_LICENSES.md`, `ASSET_PROVENANCE.md`, `DEPENDENCY_INVENTORY.md`, `sbom.spdx.json`, and full audit reports | Verified files created |
