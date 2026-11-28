---
sessionId: session-261129-011035-v4w6
---

# Requirements

### Outcome
- Load lazy portfolio lists and details from PostgreSQL through the existing .NET GraphQL and REST endpoints.
- Initialize the database with the existing eight example portfolios. These are sample values, not verified or live market data; display a clear sample-data notice.
- Show all portfolios using the existing client-side pagination, including an empty state and a clear missing-portfolio state.
- Keep unrelated placeholder performance and correlation analytics out of scope; they remain mock data and should not be presented as database-backed.

# Technical Design

### Current implementation
`frontend/src/shared/graphql.ts` calls the .NET GraphQL endpoint through `frontend/next.config.ts`. `GetLazyPortfoliosHandler` and `GetLazyPortfolioByIdHandler` delegate to `MarketWizard.Infrastructure/Repositories/PortfolioRepository.cs`, which contains hardcoded data and limits the list to five entries. Dashboard data uses `CronJobRepository` and `MarketWizardContext` with PostgreSQL.

### Storage and data access
- Add EF Core portfolio and holding entities under `MarketWizard.Infrastructure/Persistence/Entities`, with a one-to-many relationship, stable integer IDs, a foreign key and an index for holdings by portfolio. Portfolio columns mirror `LazyPortfolioDto`: name, nullable description, one-day and YTD returns, dividend yield, performance rank, maximum drawdown, expense ratio and Sharpe ratio. Holding columns mirror `LazyPortfolioItemDto`: weight, ticker, name, themes and item type. Preserve the existing numerical units and enum mappings.
- Update `MarketWizardContext` and the initialization path in `BackgroundServices/MarketSyncBackgroundService.cs`. Since existing databases use `EnsureCreatedAsync` rather than migration history, use an idempotent PostgreSQL schema upgrade compatible with both fresh and existing databases; do not blindly switch existing databases to `MigrateAsync`. Keep EF model/migration artifacts consistent with the chosen bootstrap approach.
- Seed the existing eight examples and their holdings once, preserving IDs; never overwrite existing records on restart. Identify the seeded records as sample data, including their metrics.
- Replace the in-memory implementation in `PortfolioRepository` with asynchronous, read-only EF queries, deterministic ID ordering, DTO mapping and total count; register it as scoped in `ServiceRegistration.cs` to match the scoped database context. Return `null` for a missing ID and propagate database failures rather than silently returning mocks.
- Keep the existing API payloads and list/detail GraphQL documents. Since `portfolios-list.tsx` already paginates locally, make the default list query return the complete dataset rather than the current first five; retain explicit repository pagination only if needed by other callers.
- Update the list and detail UI to handle empty/missing results and identify the examples as sample data. Leave existing unrelated chart and correlation placeholders unchanged and visibly distinguish them from stored portfolio fields.

### Flow
```mermaid
graph LR
UI --> GraphQL
GraphQL --> MediatR
MediatR --> PortfolioRepository
PortfolioRepository --> EFCore
EFCore --> PostgreSQL
```

### Boundaries
No provider integration, live metric calculation, portfolio editing, or conversion of the unrelated placeholder analytics is included. `frontend/src/app/database` is a separate legacy Next.js data path and is not the active GraphQL portfolio source.

# Testing

### Validation
- Test fresh database creation and upgrade of an existing `EnsureCreated` database; run initialization twice and verify no duplicates or overwritten data.
- Test list and detail mapping, holding types, stable ordering, counts, empty database, missing ID and database failures against PostgreSQL.
- Verify GraphQL and REST preserve their response contracts, and the UI displays all eight seeded examples across pages, detail holdings, sample notice and empty/missing states.
- Run relevant .NET dispatch tests and frontend GraphQL/UI tests; extend them for the new behaviors.

# Delivery Steps

### * Step 1: Create portfolio storage and seed examples
PostgreSQL has portfolio and holding tables populated with the existing sample records.
- Add EF entities and mappings for portfolio metrics and holdings in `MarketWizard.Infrastructure/Persistence`.
- Implement an idempotent schema upgrade compatible with the existing `EnsureCreatedAsync` initialization and align EF model artifacts.
- Seed the existing examples without overwriting existing rows; verify fresh initialization, upgrades and repeated startup.

###   Step 2: Serve portfolio records through existing endpoints
List and detail requests read portfolio records from PostgreSQL.
- Replace `PortfolioRepository` mock reads with scoped EF Core queries and DTO mapping.
- Preserve GraphQL and REST contracts, return the full list for existing client-side pagination, and handle missing records and database failures.
- Add repository and endpoint coverage for counts, ordering, mapping and missing records.

###   Step 3: Connect portfolio UI states and sample labeling
The list and detail pages display database-backed portfolio fields and clearly identify example data.
- Update list and detail states for empty results and missing records; retain existing pagination and views.
- Add a sample-data notice and distinguish existing placeholder analytics from stored data.
- Verify all eight examples, pagination, detail holdings, and frontend GraphQL regressions.