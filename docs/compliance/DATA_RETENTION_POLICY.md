# Data Retention Policy

## 1. Current Build (In-Memory Repository)
- **Storage Medium:** Process RAM (`InMemoryStudentMarksRepository`).
- **Retention Period:** Ephemeral. All user-created/edited records are lost when the application process stops, restarts, or scales down.
- **Deletion:** Users can delete individual records via `/StudentMarks/Delete/{id}` or the Dashboard Delete modal.

## 2. Recommendations for Persistent Storage Upgrades
If `IStudentMarksRepository` is later backed by a database (e.g., EF Core + PostgreSQL/SQL Server):
1. Define an explicit academic-year retention schedule (e.g., purge or anonymize temporary records after `[RETENTION_PERIOD]`).
2. Implement soft-delete or hard-delete workflows with audit logging.
3. Encrypt backups at rest and restrict backup access to least-privilege operators.
