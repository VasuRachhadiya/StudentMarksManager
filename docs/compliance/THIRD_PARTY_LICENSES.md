# Third-Party Licenses

This document records all third-party software libraries, NuGet packages, and frontend assets bundled or referenced in `StudentMarksManager` and `StudentMarksManager.Tests`.

## 1. Frontend Libraries (`StudentMarksManager/wwwroot/lib/`)

| Component | Exact Version | License Identifier | Source / Copyright | Commercial Use | Modification & Redistribution | Attribution Required | Copyleft / Source Disclosure |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| Bootstrap | 5.3.3 | `MIT` | Copyright (c) 2011-2024 The Bootstrap Authors / Twitter, Inc. | Permitted | Permitted | Yes (preserve copyright & license notice) | None |
| jQuery | 3.7.1 | `MIT` | Copyright OpenJS Foundation and other contributors | Permitted | Permitted | Yes (preserve copyright & license notice) | None |
| jQuery Validation Plugin | 1.21.0 | `MIT` | Copyright (c) 2024 Jörn Zaefferer | Permitted | Permitted | Yes (preserve copyright & license notice) | None |
| jQuery Validation Unobtrusive | UNVERIFIED (bundled in template) | `MIT` (per `LICENSE.txt`) / `Apache-2.0` (per `.min.js` header) | Copyright (c) .NET Foundation and Contributors | Permitted | Permitted | Yes (preserve copyright & license notice; Apache-2.0 requires `NOTICE` if present) | None |

> [!NOTE]
> `jquery-validation-unobtrusive` has a minor metadata discrepancy between its bundled `LICENSE.txt` (MIT) and the header comment in `jquery.validate.unobtrusive.min.js` (Apache-2.0). Both are permissive and compatible with proprietary or open-source distribution. Both notices are preserved in `NOTICE`.

## 2. Runtime & NuGet Packages (`StudentMarksManager`)

`StudentMarksManager.csproj` targets `net10.0` using `Microsoft.NET.Sdk.Web` and has **zero** external NuGet `<PackageReference>` entries. It relies solely on the .NET 10 / ASP.NET Core 10 shared framework (`Microsoft.NETCore.App` / `Microsoft.AspNetCore.App`, MIT License, Copyright (c) .NET Foundation and Contributors).

## 3. Test-Only NuGet Packages (`StudentMarksManager.Tests`)

These packages are used strictly for unit/controller testing (`IsPackable=false`) and are not shipped in the production container image (`Dockerfile.vercel` publishes only `StudentMarksManager.csproj`).

| Package | Resolved Version | License (Verified / Status) | Type |
| :--- | :--- | :--- | :--- |
| `coverlet.collector` | 6.0.4 | `MIT` (standard NuGet metadata; verify in NuGet cache if distributing tests) | Direct |
| `Microsoft.NET.Test.Sdk` | 17.14.1 | `MIT` | Direct |
| `xunit` | 2.9.3 | `Apache-2.0` | Direct |
| `xunit.runner.visualstudio` | 3.1.4 | `Apache-2.0` | Direct |
| `Microsoft.CodeCoverage` | 17.14.1 | `MIT` | Transitive |
| `Microsoft.TestPlatform.ObjectModel` | 17.14.1 | `MIT` | Transitive |
| `Microsoft.TestPlatform.TestHost` | 17.14.1 | `MIT` | Transitive |
| `Newtonsoft.Json` | 13.0.3 | `MIT` | Transitive |
| `xunit.abstractions` | 2.0.3 | `Apache-2.0` | Transitive |
| `xunit.analyzers` | 1.18.0 | `Apache-2.0` | Transitive |
| `xunit.assert` | 2.9.3 | `Apache-2.0` | Transitive |
| `xunit.core` | 2.9.3 | `Apache-2.0` | Transitive |
| `xunit.extensibility.core` | 2.9.3 | `Apache-2.0` | Transitive |
| `xunit.extensibility.execution` | 2.9.3 | `Apache-2.0` | Transitive |

## 4. Container Base Images (`Dockerfile.vercel`)

- `mcr.microsoft.com/dotnet/sdk:10.0` (build stage)
- `mcr.microsoft.com/dotnet/aspnet:10.0` (final runtime stage)
- Base OS and .NET runtime components are subject to Microsoft's container image license terms and underlying Debian/Ubuntu OS package licenses (not enumerated in source; inspect container image manifest if distributing the OCI image externally).
