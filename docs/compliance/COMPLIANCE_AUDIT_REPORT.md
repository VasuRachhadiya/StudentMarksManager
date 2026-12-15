# Compliance Audit Report

**Project:** `StudentMarksManager`  
**Audit Date:** 2026-12-15  
**Baseline Commit:** `7b92deb` (Backup branch: `backup/pre-compliance-audit`)  

> [!IMPORTANT]
> This report reduces preventable technical, licensing, privacy, and security risks. It does not guarantee immunity from lawsuits, penalties, cyberattacks, or regulatory notices, and does not constitute formal legal advice.

---

## A. Project Details

- **Project Name:** StudentMarksManager
- **Technology Stack:** C# / ASP.NET Core 10.0 MVC (`net10.0`), Razor Views, Bootstrap 5.3.3, jQuery 3.7.1, jQuery Validation 1.21.0, xUnit 2.9.3
- **Architecture:** Single-tier MVC web application with `InMemoryStudentMarksRepository` (thread-safe in-memory store pre-seeded with 3 fictional students)
- **Hosting / Deployment Target:** `Dockerfile.vercel` (OCI container targeting Vercel Functions or standard Docker host)
- **Project Purpose:** Academic student subject-wise marks entry, automated total/percentage/Pass-Fail calculation, and printable report cards.

## B. External Resource Inventory

- **CDNs / External Fonts:** **None** (Google Fonts `fonts.googleapis.com` / `fonts.gstatic.com` were removed from `_Layout.cshtml` and replaced with local OS system font stacks in `site.css`).
- **Bundled Local Libraries:** Bootstrap `5.3.3`, jQuery `3.7.1`, jQuery Validation `1.21.0`, jQuery Validation Unobtrusive (`wwwroot/lib/`).
- **Analytics / AI / Payments / External APIs:** None.

## C. Cost Inventory

- **Application Code & Dependencies:** **\$0** (no paid APIs, no subscriptions, no usage-based billing).
- **Hosting (`Dockerfile.vercel` -> Vercel):** Vercel Hobby is free for **personal, non-commercial** projects only. Commercial or institutional use requires Vercel Pro (paid) or self-hosting the Docker container.

## D. Intellectual Property & Licenses

- **Project License:** **UNSPECIFIED** (no root `LICENSE` file; flagged in [MANUAL_REVIEW_REQUIRED.md](./MANUAL_REVIEW_REQUIRED.md)).
- **Third-Party Libraries:** All bundled frontend libraries (`MIT` / `Apache-2.0`) and test packages (`MIT` / `Apache-2.0`) are permissive; `NOTICE` and [THIRD_PARTY_LICENSES.md](./THIRD_PARTY_LICENSES.md) generated.
- **Asset Provenance:** `wwwroot/favicon.ico` and inline SVGs marked `UNVERIFIED` in [ASSET_PROVENANCE.md](./ASSET_PROVENANCE.md).

## E. Security Assessment

- **Implemented Protections:** CSRF tokens (`[ValidateAntiForgeryToken]`), Razor HTML encoding, strict `script-src 'self'` CSP, `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy`, `Permissions-Policy`, HTTP-only cookies, and server-side range/length validation.
- **Test Evidence:** `dotnet build -c Release` (**PASSED**, 0 warnings/0 errors); `dotnet test --no-restore -c Release` (**PASSED**, 25/25); NuGet vulnerability scan (**PASSED**, 0 vulnerabilities). Live HTTP header/browser E2E: **NOT TESTED**.
- **Full Details:** See [SECURITY_AUDIT_REPORT.md](./SECURITY_AUDIT_REPORT.md).

## F. Legal & Regulatory Assessment

- **India (DPDP Act, 2023 / DPDP Rules, 2025 / IT Act, 2000 / CERT-In Directions):** Applicable if deployed with real student personal data (especially minors under 18, requiring verifiable parental consent under Section 9). See [PRIVACY_COMPLIANCE_NOTES.md](./PRIVACY_COMPLIANCE_NOTES.md).
- **International (GDPR / UK GDPR / COPPA / FERPA):** Applicable only if serving users in those jurisdictions/contexts. Removing Google Fonts eliminates unconsented IP transfer to Google.
- **Hosting Terms:** Verify Vercel Hobby non-commercial eligibility before deploying.

## G. Changes Implemented

- Removed external Google Fonts CDN from `_Layout.cshtml` and switched `site.css` to local system fonts.
- Replaced inline `onclick="window.print()"` in `Details.cshtml` with `.js-print-report` in `site.js` to enable strict `script-src 'self'` CSP.
- Added HTTP security headers middleware and HTTP-only cookie policies in `Program.cs`.
- Replaced placeholder `Views/Home/Privacy.cshtml` with an accurate application privacy notice.
- Created `NOTICE`, `sbom.spdx.json`, and all 14+ compliance/security documents in `docs/compliance/`.

## H. Outstanding Issues

| Severity | Finding | Why It Matters | Recommended Solution | Review Needed |
| :--- | :--- | :--- | :--- | :--- |
| **HIGH** | No authentication or RBAC | Anyone with URL access can read/modify/delete records | Add ASP.NET Core Identity / OIDC + `[Authorize]` before public deployment | Developer |
| **HIGH** | Hosting plan commercial eligibility (`Dockerfile.vercel`) | Vercel Hobby forbids commercial/institutional use | Verify with Vercel or use commercial-allowed Docker host | Operator / Legal |
| **HIGH** | DPDP Act 2023 / Rules 2025 readiness for real student data | Real student/minor data requires consent, notices, and retention controls | Complete `PRIVACY_POLICY_DRAFT.md`, replace `[OPERATOR_PRIVACY_CONTACT]`, consult counsel | Legal |
| **MEDIUM** | Missing root `LICENSE` file | Unclear reuse/distribution rights for the repo | Add an explicit `LICENSE` file (e.g., MIT) | Operator |
| **MEDIUM** | `favicon.ico` & inline SVG provenance `UNVERIFIED` | Unclear upstream attribution for commercial use | Replace `favicon.ico` with original asset; verify SVG origin | Developer |
| **MEDIUM** | Container runs as `root` on port 80; `AllowedHosts: *` | Larger container blast radius; permissive host header | Test `USER $APP_UID` on port 8080; restrict `AllowedHosts` | Developer |
| **LOW** | Live browser / WCAG 2.2 / HTTP header runtime checks not executed | Automated unit tests do not test browser rendering or screen readers | Run live app & manual accessibility/header checks | Developer |

## I. Final Assessment

| Audit Area | Assessment |
| :--- | :--- |
| External CDNs, Fonts & Zero-Cost Codebase | **COMPLIANT WITH CHECKED REQUIREMENT** |
| Open-Source Dependency Licenses (Bundled & NuGet) | **COMPLIANT WITH CHECKED REQUIREMENT** (minor `jquery-validation-unobtrusive` metadata discrepancy documented in `NOTICE`) |
| Project-Wide Licensing & Asset Provenance | **POTENTIAL RISK** (missing root `LICENSE`; `favicon.ico` & inline SVGs `UNVERIFIED`) |
| Application Security (Local/Demo Scope) | **COMPLIANT WITH CHECKED REQUIREMENT** (25/25 tests passed) |
| Application Security (Public/Production Scope) | **NON-COMPLIANT** (no authentication/RBAC) |
| Hosting Plan Eligibility | **POTENTIAL RISK** (depends on commercial vs personal use) |
| Privacy & Legal Compliance (Public/Institutional) | **POTENTIAL RISK** (requires operator legal review & completion of placeholders) |
| Live Browser / Accessibility (WCAG 2.2) | **NOT VERIFIED** |
