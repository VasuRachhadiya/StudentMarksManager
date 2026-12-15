# Third-Party Processors

| Processor | Role | Data Shared | Status | Notes |
| :--- | :--- | :--- | :--- | :--- |
| **None (Application Code)** | N/A | None | Active | Google Fonts removed; no analytics, AI, email, or payment processors used. |
| **Hosting Provider (e.g., Vercel)** | Infrastructure / Reverse Proxy (if deployed via `Dockerfile.vercel`) | HTTP request metadata (IP, headers, TLS termination) | Conditional (only if deployed to Vercel) | Review Vercel DPA, Terms of Service, and Hobby vs Pro commercial-use eligibility before deploying. |
