# API and Cost Inventory

## 1. External APIs & Paid Services

| Service / API | Status | Purpose | Cost | Credit Card / Auto-Billing Risk | Action |
| :--- | :--- | :--- | :--- | :--- | :--- |
| External AI / LLM APIs | None | N/A | \$0 | None | N/A |
| External Databases | None | Uses `InMemoryStudentMarksRepository` | \$0 | None | N/A |
| Email / SMS / Payment / Analytics APIs | None | N/A | \$0 | None | N/A |
| Google Fonts CDN | **Removed** | Previously loaded typography | \$0 | None | Removed for privacy & CSP compliance |

## 2. Hosting & Infrastructure (`Dockerfile.vercel`)

| Platform | Plan | Pricing / Limits | Commercial-Use Eligibility | Hidden Billing Risk | Notes |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **Vercel** (intended target per `Dockerfile.vercel`) | Hobby (Free) vs Pro (Paid) | Hobby is free with usage limits; Pro is paid per-seat + usage. | **Hobby is strictly non-commercial/personal only.** Commercial, school, or organizational use requires Pro or another host. | **POTENTIAL RISK** if deployed on Pro with overages, or **ToS VIOLATION** if commercial/institutional use is hosted on Hobby. | Obtain written clarification or use self-hosted Docker / free-tier commercial-allowed host if deploying for an institution. |
| **Microsoft Container Registry (`mcr.microsoft.com`)** | Public Base Images | Free to pull `dotnet/sdk:10.0` and `dotnet/aspnet:10.0` | Permitted | None | Standard .NET container base images. |

## 3. Cost Conclusion

The application codebase itself has **zero recurring costs, zero paid APIs, and zero usage-based billing integrations**.
