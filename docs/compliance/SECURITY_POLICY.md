# Security Policy

## Supported Versions

| Version / Branch | Supported |
| :--- | :--- |
| `main` (net10.0) | Yes |
| `backup/pre-compliance-audit` | Snapshot only (pre-remediation) |

## Reporting a Vulnerability

If you discover a security vulnerability in `StudentMarksManager`, please report it privately to the repository maintainer (`[SECURITY_CONTACT_EMAIL]`) rather than opening a public issue.

Include:
1. A description of the vulnerability and affected file(s) or endpoint(s).
2. Steps to reproduce.
3. Potential impact.

## Security Controls in Place

- Server-side input validation and range checks (`0–100` marks, `1–100` max marks, `2–100` char names).
- Cross-Site Request Forgery (CSRF) protection via `[ValidateAntiForgeryToken]` on all state-changing POST endpoints (`Create`, `Edit`, `Delete`).
- HTML output encoding via ASP.NET Core Razor views and safe DOM property assignment (`textContent`, `.value`) in `site.js`.
- Security response headers (`Content-Security-Policy`, `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`, `Permissions-Policy`).
- HTTP-only Antiforgery and TempData cookies.
