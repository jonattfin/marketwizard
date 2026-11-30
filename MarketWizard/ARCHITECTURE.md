# Architecture

MarketWizard is a modular monolith: `MarketWizard.Server` is still the single deployable HTTP host, and it composes four feature modules through `MarketWizard.Application`.

## Modules

| Module | Owns |
|---|---|
| `MarketWizard.Modules.MarketData` | Market snapshot queries and refresh notifications, scheduled refresh job, market repositories, Redis-backed market cache |
| `MarketWizard.Modules.Catalog` | ETF and curated-portfolio queries, repositories, and initial sample-data seeding |
| `MarketWizard.Modules.Workspace` | Account, watchlist, and personal-portfolio commands, queries, and repositories |
| `MarketWizard.Modules.Sentiment` | Fear & Greed ingestion, scheduled refresh, snapshot queries, source integration, and persistence adapter |

## Dependency direction

- `MarketWizard.Server` composes `MarketWizard.Application`, shared `MarketWizard.Infrastructure`, authentication, and GraphQL.
- `MarketWizard.Application` is the composition root for the four modules and scans their assemblies for MediatR handlers.
- Each feature module depends on `MarketWizard.Contracts` and shared `MarketWizard.Infrastructure`; modules do not reference one another.
- `MarketWizard.Infrastructure` owns the shared EF Core context and migrations. It applies migrations first, then invokes registered `IDatabaseSeeder` implementations from the catalog module.
- `MarketWizard.Contracts` contains the interfaces and DTOs crossing module boundaries, plus the shared database-seeding contract. It does not contain module implementation details.
- Feature namespaces follow their project and folder ownership, for example `MarketWizard.Modules.Catalog.Application.Queries`; shared application errors use `MarketWizard.Contracts.Exceptions`.

## Current shared-data limitation

This structure creates code and registration boundaries, not independent data ownership. All modules still use one `MarketWizardContext`, PostgreSQL database, and migration history. In particular, watchlist items and portfolio purchases reference ETF catalogue rows through database foreign keys. Keep those relationships explicit until a separate data-boundary change defines stable ETF identifiers and migration behavior.

The host remains responsible for authentication, GraphQL HTTP/WebSocket endpoints, and the in-memory market update subscription. The market refresh runs every five minutes and sentiment refresh runs daily at 03:00; both schedules remain in the same process.

## Local observability

The AppHost includes Seq for local development and sends the server's OpenTelemetry logs and traces to it alongside the Aspire dashboard; metrics continue to use the configured OTLP dashboard exporter. Seq data is stored in a Docker-managed volume, and the AppHost accepts Seq's EULA for local startup. Keep this resource local-only: do not expose it to untrusted networks or treat its default configuration as production-ready, and manage the persistent volume's retention and sensitive telemetry deliberately.