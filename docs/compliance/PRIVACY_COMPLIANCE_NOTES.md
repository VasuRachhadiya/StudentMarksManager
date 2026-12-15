# Privacy Compliance Notes

## 1. Current State Assessment

- **Personal Data Processed:** Student names, roll numbers, and subject-wise marks. In the current repository build, only 3 fictional seed records exist (`Aarav Sharma`, `Priya Patel`, `Rohan Verma`), stored in volatile memory (`InMemoryStudentMarksRepository`).
- **External Data Sharing:** **None** after remediation. External Google Fonts loading was removed from `_Layout.cshtml`, eliminating automatic transmission of visitor IP addresses and User-Agents to Google LLC.
- **Cookies:** Strictly necessary HTTP-only cookies only (`Antiforgery` and `TempData`), configured with `HttpOnly = true`, `SameSite = SameSiteMode.Lax`, and `SecurePolicy = CookieSecurePolicy.SameAsRequest`.
- **Privacy Notice:** Updated `StudentMarksManager/Views/Home/Privacy.cshtml` from the default placeholder to an accurate notice reflecting the application's actual data handling.

## 2. Indian Legal Applicability

- **Digital Personal Data Protection Act, 2023 (DPDP Act) & DPDP Rules, 2025:**
  - *If used purely locally / as a fictional student project:* Low/minimal operational risk when no real personal data is entered.
  - *If deployed for real students (especially school/college students):* Student names, roll numbers, and marks constitute digital personal data. Processing requires a lawful basis (consent or legitimate use), clear notice, reasonable security safeguards, and—for children under 18 (Section 9)—**verifiable parental consent** and a prohibition on tracking/behavioral monitoring.
  - *Note:* Verify current commencement dates and notifications of the DPDP Rules, 2025 on official MeitY / Gazette of India portals with qualified Indian legal counsel before institutional launch.
- **Information Technology Act, 2000 (Sections 43, 43A, 66, 72A) & CERT-In Directions (2022):**
  - Requires reasonable security practices and incident logging/reporting if operated as a public or institutional service.

## 3. International Legal Applicability

- **GDPR / UK GDPR:** Triggered only if offering services to or monitoring individuals in the EEA/UK. Removing Google Fonts eliminates unconsented third-party IP transfers to the US.
- **COPPA / FERPA (US):** Triggered only if targeting US children under 13 or US educational institutions.

## 4. Related Privacy Documents

- [PRIVACY_POLICY_DRAFT.md](./PRIVACY_POLICY_DRAFT.md)
- [DATA_RETENTION_POLICY.md](./DATA_RETENTION_POLICY.md)
- [THIRD_PARTY_PROCESSORS.md](./THIRD_PARTY_PROCESSORS.md)
