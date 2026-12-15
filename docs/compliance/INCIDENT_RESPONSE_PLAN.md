# Incident Response Plan

## 1. Purpose
This plan outlines steps for responding to suspected security incidents, data breaches, or availability issues if `StudentMarksManager` is deployed beyond local development.

## 2. Roles
- **Incident Lead / Maintainer:** `[INCIDENT_LEAD_CONTACT]`
- **Hosting / Infrastructure Contact:** `[HOSTING_ADMIN_CONTACT]`
- **Legal / Privacy Advisor:** `[LEGAL_CONTACT]`

## 3. Response Phases
1. **Detection & Triage:** Preserve server/container logs, identify affected endpoints, and assess whether real personal data was exposed.
2. **Containment:** If deployed publicly without authentication and unauthorized access occurs, take the deployment offline or restrict network access at the reverse proxy/firewall immediately.
3. **Eradication & Recovery:** Rotate `DATA_PROTECTION_KEY_XML` if key compromise is suspected; redeploy from a verified clean Git commit.
4. **Notification:**
   - Under India's **CERT-In Directions (2022)**, certain cyber incidents must be reported within **6 hours** of noticing/being brought to notice (verify current applicability with legal counsel).
   - Under India's **DPDP Act, 2023**, personal data breaches involving real user data trigger notification obligations to the Data Protection Board of India and affected Data Principals once relevant rules are in force.
5. **Post-Incident Review:** Document root cause, update controls, and record lessons learned.
