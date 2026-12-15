# Asset Provenance

Inventory of all non-code static and visual assets in `StudentMarksManager`.

| Asset / Path | Type | Source / Author | License Status | Commercial Use | Notes / Action |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `StudentMarksManager/wwwroot/favicon.ico` | Icon | Default ASP.NET Core MVC project template | `UNVERIFIED` (standard .NET template asset) | `UNVERIFIED` | Replace with an original project icon if publishing commercially. |
| Inline SVGs in `_Layout.cshtml`, `Index.cshtml`, `Details.cshtml` | Vector Icons | Authored in-repo (Feather/Lucide-style geometric paths) | `UNVERIFIED` (no external attribution file present) | `UNVERIFIED` | If derived from Feather Icons or Lucide, both are MIT/ISC; verify origin or replace with original SVGs if commercializing. |
| `StudentMarksManager/wwwroot/css/site.css` | Stylesheet | Project-authored CSS | Project-owned | Yes (subject to project license) | Updated to use local system font stacks only. |
| `StudentMarksManager/wwwroot/js/site.js` | JavaScript | Project-authored JS | Project-owned | Yes (subject to project license) | Handles live preview, table filtering/sorting, modals, and print button. |
| Sample Student Data (`AcademicResultService.cs`) | Seed Data | Fictional sample names (`Aarav Sharma`, `Priya Patel`, `Rohan Verma`) | Project-authored fictional data | Yes | Not real student PII. |
| External Fonts (Previously Google Fonts) | Typography | **REMOVED** during remediation | N/A | N/A | Replaced with zero-cost, zero-network local system font stacks. |
