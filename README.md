# StudentMarksManager

An ASP.NET Core 10 MVC application for managing students and their subject-wise marks with full CRUD operations, strongly-typed ViewModels, automated result calculation, server/client validation, modern dashboard UI, and unit tests.

## Features

- **Full CRUD Management**:
  - **Create**: Collapsible Add Student panel with live total, percentage, and Pass/Fail preview bar, unobtrusive validation, and server-side antiforgery/duplicate roll checks.
  - **Read & Analytics**: KPI dashboard (Total Students, Passed, Failed, Class Average & Top Performer), instant search by name/roll number, Pass/Fail filter pills, sorting, and a printable Report Card view (`/StudentMarks/Details/{id}`).
  - **Update**: Quick Edit Modal from the dashboard table plus a dedicated `/StudentMarks/Edit/{id}` view with automatic score recalculation and duplicate roll number checks excluding the edited record.
  - **Delete**: Interactive confirmation modal plus standalone `/StudentMarks/Delete/{id}` confirmation page protected by `[ValidateAntiForgeryToken]`.
- **Strongly-Typed ViewModels** (`StudentMarksManager/Models/ViewModels/`):
  - `SubjectMarkViewModel`, `StudentMarkEntryViewModel`, `StudentEditViewModel`, `StudentResultViewModel`, `StudentAcademicPageViewModel`.
- **Automated Academic Result Engine** (`StudentMarksManager/Services/AcademicResultService.cs`):
  - Calculates total obtained/max marks and percentage rounded to 2 decimal places (with division-by-zero guard).
  - Determines **Pass** (`>= 35` in every individual subject **and** `>= 40%` overall) vs **Fail**.
  - Thread-safe `IStudentMarksRepository` (`InMemoryStudentMarksRepository`) pre-seeded with 3 sample students and structured for EF Core replacement.

## Running Locally

```bash
dotnet build
dotnet test
dotnet run --project StudentMarksManager
```

## Deploying to Vercel

This repository includes `Dockerfile.vercel` to run the ASP.NET Core MVC application as an OCI container on Vercel Functions. Optional `DATA_PROTECTION_KEY_XML` environment variable enables shared ASP.NET Core DataProtection keys across stateless container instances.
