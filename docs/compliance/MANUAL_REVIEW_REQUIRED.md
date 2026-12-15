# Manual Review Required

The following items require human, legal, or operational review before deploying `StudentMarksManager` beyond local/educational demonstration:

1. **[HIGH] Authentication & Access Control:**
   - The application currently has **no user login, authentication, or role-based access control (RBAC)**. Anyone with network access to the app can view, create, edit, and delete all student records.
   - *Action:* Do not deploy with real student personal data on a public URL without implementing authentication and authorization.

2. **[HIGH] Hosting Plan Eligibility (`Dockerfile.vercel` / Vercel):**
   - Vercel's free Hobby plan is restricted to **personal, non-commercial** projects. Deploying for a school, college administration, coaching center, or business may violate Vercel's Terms of Service.
   - *Action:* Confirm plan eligibility with Vercel or deploy the Docker container on an appropriate commercial-allowed host.

3. **[HIGH] Indian & International Legal Applicability (DPDP Act 2023 / DPDP Rules 2025):**
   - If used with real student data (especially minors under 18), consult qualified legal counsel to verify current DPDP Rules commencement dates, verifiable parental consent mechanisms (Section 9), and data fiduciary obligations.
   - Replace `[OPERATOR_PRIVACY_CONTACT]` in `Views/Home/Privacy.cshtml` and placeholders in `PRIVACY_POLICY_DRAFT.md` before any public deployment.

4. **[MEDIUM] Missing Repository `LICENSE` File:**
   - The repository root currently has no `LICENSE` file.
   - *Action:* Decide on a project license (e.g., MIT, Apache-2.0, or proprietary) and add a `LICENSE` file at the repository root.

5. **[MEDIUM] Asset Provenance (`favicon.ico` and Inline SVGs):**
   - `wwwroot/favicon.ico` (default .NET template icon) and inline SVGs in Razor views lack explicit upstream attribution records.
   - *Action:* Replace `favicon.ico` with an original icon and confirm SVG authorship before commercial distribution.

6. **[MEDIUM] Container Non-Root User (`Dockerfile.vercel`) & `AllowedHosts`:**
   - `Dockerfile.vercel` runs as `root` on port 80 and `appsettings.json` sets `"AllowedHosts": "*"`.
   - *Action:* Test non-root `USER app` with port `8080` (or platform `$PORT`) and restrict `AllowedHosts` to your actual domain(s) in production.

7. **[LOW] Manual Accessibility & Live Browser Testing:**
   - Automated WCAG 2.2 / screen-reader / keyboard navigation / contrast testing and live HTTP header verification in a running container were not executed in this audit.
