# CDN and External Services Audit

## Summary

After remediation, `StudentMarksManager` loads **zero** external runtime scripts, stylesheets, fonts, analytics, or widgets. All runtime frontend dependencies are served locally from `wwwroot/lib/`.

## Findings & Remediation

### 1. Google Fonts (`fonts.googleapis.com`, `fonts.gstatic.com`) — **REMOVED**

- **Previously Found In:** `StudentMarksManager/Views/Shared/_Layout.cshtml` (lines 7–9)
- **Resource:** `Plus Jakarta Sans` (weights 400, 500, 600, 700) and `JetBrains Mono` (weights 500, 600)
- **Provider:** Google LLC
- **Privacy Implications:** Loading fonts from Google Fonts transmits every visitor's IP address and User-Agent to Google servers on page load prior to user consent (implicating GDPR/ePrivacy and DPDP Act transparency).
- **Security & Availability:** Introduces an external runtime dependency and weakens strict `Content-Security-Policy` (`style-src 'self'`, `font-src 'self'`).
- **Action Taken:** Removed the 3 Google Fonts `<link>` tags from `_Layout.cshtml` and updated `wwwroot/css/site.css` to use local OS system font stacks (`system-ui, -apple-system, "Segoe UI", Roboto, "Helvetica Neue", Arial, sans-serif` and `ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, "Liberation Mono", "Courier New", monospace`).

### 2. Local Bundled Assets (Retained)

- Bootstrap `5.3.3`, jQuery `3.7.1`, jQuery Validation `1.21.0`, and jQuery Validation Unobtrusive are served locally from `wwwroot/lib/` via ASP.NET Core `MapStaticAssets()`.
- **External Requests:** None.
- **Cost:** Free (MIT / Apache-2.0).

### 3. Static Documentation Links (Non-Runtime)

- `Views/Home/Index.cshtml` contains a standard anchor link (`<a href="https://learn.microsoft.com/aspnet/core">`). It is not loaded automatically by the browser.
