# Security Audit Report

**Project:** `StudentMarksManager` (.NET 10.0 / ASP.NET Core MVC)  
**Audit Date:** 2026-12-15  
**Reference Standards:** OWASP ASVS, OWASP Web Security Testing Guide  

> [!NOTE]
> No software audit can guarantee that an application is 100% secure or immune from cyberattacks.

## 1. Security Controls Verified in Code

| Control | Status | Details |
| :--- | :--- | :--- |
| **CSRF Protection** | IMPLEMENTED | `[ValidateAntiForgeryToken]` on `Create`, `Edit`, and `DeleteConfirmed` POST actions; `@Html.AntiForgeryToken()` in all forms; HTTP-only Antiforgery cookie configured in `Program.cs`. |
| **XSS Prevention** | IMPLEMENTED | Razor `@` automatic HTML encoding; `site.js` uses `.value` and `.textContent` for user-supplied strings in the edit/delete modals; strict `script-src 'self'` CSP added in `Program.cs` after removing inline `onclick` in `Details.cshtml`. |
| **Input Validation** | IMPLEMENTED | DataAnnotations (`[Required]`, `[StringLength]`, `[Range(0, 100)]`) + server-side validation in `StudentMarksController` and `AcademicResultService` (`ArgumentException`, `ArgumentOutOfRangeException`). |
| **SQL Injection** | NOT APPLICABLE | No SQL database; uses thread-safe in-memory `InMemoryStudentMarksRepository` with `Lock`. |
| **Security Headers** | IMPLEMENTED | `X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: strict-origin-when-cross-origin`, `Permissions-Policy`, and `Content-Security-Policy` added in `Program.cs`. |
| **Cookie Hardening** | IMPLEMENTED | Antiforgery and TempData cookies explicitly set to `HttpOnly = true`, `SameSite = SameSiteMode.Lax`, `SecurePolicy = CookieSecurePolicy.SameAsRequest`. |
| **Secret Exposure** | PASSED (Inspection) | No hardcoded API keys, passwords, or connection strings found; optional `DATA_PROTECTION_KEY_XML` read from environment variable. |
| **Dependency Vulnerabilities** | PASSED | `dotnet list package --vulnerable --include-transitive` reported 0 known vulnerable packages. |

## 2. Outstanding Security Findings

### [HIGH] Missing Authentication & Role-Based Access Control
- **What is wrong:** `Program.cs` calls `app.UseAuthorization()`, but no authentication scheme (`UseAuthentication()`) or `[Authorize]` attributes are configured. All CRUD endpoints are publicly accessible.
- **Impact:** Anyone who can reach a deployed URL can view, add, modify, or delete student records.
- **Recommended Solution:** Implement ASP.NET Core Identity or OIDC/OAuth authentication with `[Authorize]` before any non-local/institutional deployment. Preserved unauthenticated flow for current local/demo UX.

### [MEDIUM] Container Runs as `root` (`Dockerfile.vercel`)
- **What is wrong:** `Dockerfile.vercel` does not specify a non-root `USER` (and binds to privileged port 80).
- **Impact:** Increases blast radius if a container runtime vulnerability is exploited.
- **Recommended Solution:** Switch to `USER $APP_UID` and non-privileged port `8080` (or `$PORT`) after verifying Vercel container runtime port expectations.

### [MEDIUM] Permissive `AllowedHosts` & `ForwardedHeaders`
- **What is wrong:** `appsettings.json` sets `"AllowedHosts": "*"`, and `Program.cs` clears `KnownIPNetworks` / `KnownProxies`.
- **Impact:** If deployed directly without a trusted reverse proxy, `Host` and `X-Forwarded-*` headers could be spoofed.
- **Recommended Solution:** Restrict `AllowedHosts` to actual production domains and configure `KnownProxies`/`KnownIPNetworks` where proxy IPs are static.

### [LOW] `HomeController.Index` Unused Template Route
- **What is wrong:** Default `/Home/Index` view remains accessible alongside `/StudentMarks/Index`.
- **Impact:** Minimal; exposes a generic ASP.NET Core welcome page.

## 3. Test & Verification Evidence

| Check | Status | Result |
| :--- | :--- | :--- |
| `dotnet build -c Release` | **PASSED** | 0 Warnings, 0 Errors |
| `dotnet test --no-restore -c Release` | **PASSED** | 25 Passed, 0 Failed, 0 Skipped |
| `dotnet list package --vulnerable --include-transitive` | **PASSED** | 0 vulnerable packages |
| Live HTTP response header & browser E2E test | **NOT TESTED** | Verified via code inspection and unit/controller tests; live server/browser E2E not executed |
