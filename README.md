# StudentMarksManager

An ASP.NET Core 10 MVC application for managing students and their subject-wise marks, featuring strongly-typed ViewModels, automated result calculation, server/client validation, and unit tests.

## Features

- **Strongly-Typed ViewModels** (`StudentMarksManager/Models/ViewModels/`):
  - `SubjectMarkViewModel` (subject name, marks obtained `0–100`, max marks `1–100`)
  - `StudentMarkEntryViewModel` (student name, roll number, pre-initialized 5 default subjects: Mathematics, Science, English, History, Computer Science)
  - `StudentResultViewModel` (totals, percentage rounded to 2 decimal places, Pass/Fail status)
  - `StudentAcademicPageViewModel` (composite page model)
- **Automated Academic Result Engine** (`StudentMarksManager/Services/AcademicResultService.cs`):
  - Calculates total marks obtained, maximum marks, and percentage rounded to 2 decimal places (guarded against division by zero).
  - Determines **Pass** (`>= 35` in every individual subject **and** `>= 40%` overall) vs **Fail**.
  - Thread-safe `IStudentMarksRepository` (`InMemoryStudentMarksRepository`) pre-seeded with 3 sample students and structured for easy EF Core replacement.
- **Controller & Razor Views** (`StudentMarksManager/Controllers/StudentMarksController.cs`, `StudentMarksManager/Views/StudentMarks/Index.cshtml`):
  - `[ValidateAntiForgeryToken]`, server-side `ModelState` + duplicate `RollNumber` + range validation, unobtrusive client validation, and Post-Redirect-Get (PRG) with dismissible `TempData["SuccessMessage"]` alerts.

## Running Locally

```bash
dotnet build
dotnet test
dotnet run --project StudentMarksManager
```

## Deploying to Vercel

This repository includes `Dockerfile.vercel` to run the ASP.NET Core MVC application as an OCI container on Vercel Functions.

> **Note:** On Vercel's stateless container runtime, the pre-seeded in-memory repository resets when a container instance cold-starts after idle scale-to-zero. Swap `IStudentMarksRepository` with an EF Core / Marketplace database provider for durable persistence.
