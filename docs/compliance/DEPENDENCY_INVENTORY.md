# Dependency Inventory

## 1. Application Project (`StudentMarksManager/StudentMarksManager.csproj`)

- **Target Framework:** `net10.0` (`Microsoft.NET.Sdk.Web`)
- **NuGet PackageReferences:** None (0 top-level, 0 transitive NuGet packages).
- **Framework Reference:** `Microsoft.AspNetCore.App` (ASP.NET Core 10.0 shared framework).

## 2. Client-Side Bundled Dependencies (`StudentMarksManager/wwwroot/lib/`)

| Library | Version | Directory | Purpose |
| :--- | :--- | :--- | :--- |
| Bootstrap | 5.3.3 | `wwwroot/lib/bootstrap/` | Responsive grid, tables, forms, modals, alerts |
| jQuery | 3.7.1 | `wwwroot/lib/jquery/` | DOM & validation dependency |
| jQuery Validation | 1.21.0 | `wwwroot/lib/jquery-validation/` | Client-side form validation |
| jQuery Validation Unobtrusive | Unversioned in header | `wwwroot/lib/jquery-validation-unobtrusive/` | ASP.NET Core DataAnnotations client-side validation bridge |

## 3. Test Project (`StudentMarksManager.Tests/StudentMarksManager.Tests.csproj`)

| Package | Version | Scope |
| :--- | :--- | :--- |
| `coverlet.collector` | 6.0.4 | Direct (Test coverage) |
| `Microsoft.NET.Test.Sdk` | 17.14.1 | Direct (Test runner) |
| `xunit` | 2.9.3 | Direct (Test framework) |
| `xunit.runner.visualstudio` | 3.1.4 | Direct (Test adapter) |
| `Microsoft.CodeCoverage` | 17.14.1 | Transitive |
| `Microsoft.TestPlatform.ObjectModel` | 17.14.1 | Transitive |
| `Microsoft.TestPlatform.TestHost` | 17.14.1 | Transitive |
| `Newtonsoft.Json` | 13.0.3 | Transitive |
| `xunit.abstractions` | 2.0.3 | Transitive |
| `xunit.analyzers` | 1.18.0 | Transitive |
| `xunit.assert` | 2.9.3 | Transitive |
| `xunit.core` | 2.9.3 | Transitive |
| `xunit.extensibility.core` | 2.9.3 | Transitive |
| `xunit.extensibility.execution` | 2.9.3 | Transitive |

Vulnerability check (`dotnet list StudentMarksManager.Tests/StudentMarksManager.Tests.csproj package --vulnerable --include-transitive`): **0 known vulnerable packages** reported against configured NuGet sources.
