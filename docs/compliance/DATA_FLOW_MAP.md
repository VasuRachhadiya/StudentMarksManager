# Data Flow Map

## 1. Overview

`StudentMarksManager` is a single-tier ASP.NET Core MVC web application with an in-memory repository (`InMemoryStudentMarksRepository`).

## 2. Data Flows

```text
[User Browser]
    │
    │  HTTPS / HTTP (Form POST / GET; Antiforgery & TempData HTTP-only cookies)
    ▼
[Reverse Proxy / Vercel Edge (if deployed)] ──(X-Forwarded-For, X-Forwarded-Proto)──▶ [ASP.NET Core Kestrel]
                                                                                            │
                                                                                            ▼
                                                                             [StudentMarksController]
                                                                                            │
                                                                                            ▼
                                                                             [AcademicResultService]
                                                                                            │
                                                                                            ▼
                                                                      [InMemoryStudentMarksRepository]
                                                                       (Volatile Process RAM; Seeded)
```

## 3. Data Elements Processed

| Data Element | Source | Processing | Storage Location | Retention | External Transmission |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Student Name | User form input / Seed data | Validated (`2–100` chars), trimmed, HTML-encoded in Razor | Process RAM (`_records` list) | Until deleted or process restarts | None |
| Roll Number | User form input / Seed data | Validated (`<= 20` chars), uniqueness checked, HTML-encoded | Process RAM (`_records` list) | Until deleted or process restarts | None |
| Subject Marks & Max Marks | User form input / Seed data | Validated (`0–100`), summed, percentage & Pass/Fail computed | Process RAM (`_records` list) | Until deleted or process restarts | None |
| Antiforgery & TempData Cookies | ASP.NET Core Framework | Encrypted/signed with DataProtection (`DATA_PROTECTION_KEY_XML` if set) | User browser cookie | Session / Short-lived | None |
