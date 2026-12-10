# Database migrations

EF Core migrations are the only mechanism that creates or changes the application schema. On server startup, `DatabaseInitializationService` applies pending migrations and then runs the portfolio and ETF seeders. The seeders only insert missing sample rows; they do not create or alter tables. Aspire waits for PostgreSQL before starting the server, and there is no separate migration runner.

## Normal development and deployment

- For an empty database, start the application. EF Core creates the migration history and applies all migrations before seeding.
- For a database that has already been managed by migrations, deploy the application normally. Pending migrations run in order, and existing records are not replaced by the sample seeders.
- Add future schema changes as migrations from the infrastructure project, using the server as the startup project:

  ```powershell
  dotnet ef migrations add <MigrationName> --project MarketWizard.Infrastructure --startup-project MarketWizard.Server --context MarketWizardContext
  ```

- Review both the generated migration and `MarketWizardContextModelSnapshot.cs`. Do not edit an already released migration to change a deployed schema.

## Adopting a legacy database

Older application versions used `EnsureCreated`, raw `ALTER TABLE`, and seed-time `CREATE TABLE IF NOT EXISTS`. These methods do not provide reliable migration history. A database made by those versions is **not** automatically considered migrated: applying the new migration to it without preparation can fail because some or all of the migration's tables already exist. Do not solve this by adding `IF NOT EXISTS` to migrations or by dropping existing tables.

Before adoption, stop all application instances and take a verified PostgreSQL backup. Inspect `__EFMigrationsHistory` and compare the actual columns, types, primary/foreign keys, and indexes with the schema represented by all migrations. Preserve any user data; the new migration is additive, but a manually baselined database must already contain the schema being recorded as applied.

- **Empty database:** do not baseline it; let the application apply migrations normally.
- **History contains `20261125182158_Initial` and `20261127194500_AddMapPerformance`, and the four ETF/portfolio tables already exactly match `20261129143000_AddEtfAndLazyPortfolios`:** after verifying the backup and schema, record that migration as applied in `__EFMigrationsHistory` instead of running its `CREATE TABLE` operations against those already-existing tables.
- **No history table, but the complete schema exactly matches the first three migrations** (including `CronJobs.MapPerformance`, the ETF and portfolio tables, constraints and indexes): after verification, create the standard EF history table and record those three migration IDs as applied. Leave the date-index migration pending so it can create the index. This is a one-time baseline, not a way to repair a partial database; if the date index already exists, verify it separately and record its migration as applied too.
- **Partial, divergent, or unfamiliar schema/history:** do not baseline or start the application against it. Back it up, determine which data and schema need preserving, then make a separately reviewed migration/reconciliation procedure or restore into a fresh database and migrate there. Never mark a migration as applied unless every schema effect it represents is already present.

For a verified full-schema baseline, the standard history table shape is:

```sql
CREATE TABLE "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);
```

Only after confirming that the schema matches the migrations, insert the migration IDs (`20261125182158_Initial`, `20261127194500_AddMapPerformance`, and `20261129143000_AddEtfAndLazyPortfolios`) with product version `10.0.15` inside a transaction. If a history table already exists, preserve its rows and record only the verified missing migration. Have a database owner review the exact baseline transaction before applying it.