# Architecture

MarketWizard is a modular monolith: `MarketWizard.Server` is still the single deployable HTTP host, and it composes four feature modules through `MarketWizard.Application`.

## Modules

| Module | Owns |
|---|---|
| `MarketWizard.Modules.MarketData` | Market snapshot queries and refresh notifications, scheduled refresh job, market repositories, Redis-backed market cache |
| `MarketWizard.Modules.Catalog` | ETF, stock, and curated-portfolio queries, repositories, global catalog search, stock overview snapshots, and initial sample-data seeding |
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

This structure creates code and registration boundaries, not independent data ownership. All modules still use one `MarketWizardContext`, PostgreSQL database, and migration history. In particular, watchlist items and portfolio purchases reference ETF catalogue rows through database foreign keys, and stock overview snapshots reference stock symbols. Keep those relationships explicit until a separate data-boundary change defines stable identifiers and migration behavior.

The host remains responsible for authentication, GraphQL HTTP/WebSocket endpoints, and the in-memory market update subscription. Market data is refreshed in Redis every second and persisted to PostgreSQL once per UTC day; sentiment refresh runs daily at 03:00. Both market schedules and the sentiment schedule remain in the same process.

The catalog module owns stock detail and global search projections. Stock identity remains catalog data; volatile fundamental, earnings, employee, and company-profile values are stored as provider-neutral overview snapshots in PostgreSQL.

## Mermaid project map

The diagram below shows the deployable services, the main module boundaries, the external integrations, and the primary user use cases.

```mermaid
flowchart LR
    User["Investor / visitor"]

    subgraph Local["Aspire local environment"]
        AppHost["MarketWizard.AppHost<br/>service orchestration"]
        Seq["Seq<br/>local logs and traces"]
        PgAdmin["pgAdmin / pgweb"]
    end

    subgraph Frontend["Next.js frontend"]
        UI["React pages<br/>dashboard, markets, sentiment, ETFs, stocks,<br/>lazy portfolios, account, watchlists, portfolios"]
        Apollo["Apollo Client<br/>queries and mutations"]
        WSClient["graphql-ws client<br/>market refresh subscription"]
        GraphQLProxy["/api/graphql proxy"]
        GlobalSearch["Global search overlay and results page"]
    end

    subgraph Server["MarketWizard.Server - ASP.NET Core host"]
        Auth["Cookie authentication<br/>MarketWizard.Auth"]
        GraphQL["Hot Chocolate GraphQL<br/>HTTP /graphql"]
        Subscriptions["In-memory subscriptions<br/>WebSocket /graphql"]
        Validation["MediatR + FluentValidation"]

        subgraph Application["MarketWizard.Application - composition root"]
            MDModule["MarketData module"]
            CatalogModule["Catalog module"]
            WorkspaceModule["Workspace module"]
            SentimentModule["Sentiment module"]
        end

        Infrastructure["Shared Infrastructure<br/>EF Core context, migrations, seeders"]
    end

    subgraph Data["State and caches"]
        PostgreSQL[("PostgreSQL<br/>MarketWizard database")]
        Redis[("Redis<br/>market query cache")]
    end

    subgraph External["External / generated data sources"]
        MockMarket["In-process mock market source<br/>indices, news, sectors, movers,<br/>industries and map performance"]
        CNN["CNN Fear & Greed API"]
        OTel["OpenTelemetry / OTLP endpoint"]
    end

    User -->|"browse and manage data"| UI
    UI --> Apollo
    UI --> WSClient
    Apollo -->|"HTTP with auth cookie"| GraphQLProxy
    GraphQLProxy -->|"forward /graphql request + cookie"| GraphQL
    WSClient -->|"same-origin rewrite or NEXT_PUBLIC_GRAPHQL_WS_URL"| Subscriptions
    AppHost -->|"starts and waits for"| UI
    AppHost -->|"starts and waits for"| Server
    AppHost -->|"provisions"| PostgreSQL
    AppHost -->|"provisions"| Redis
    AppHost -->|"local telemetry UI"| Seq
    AppHost -.-> PgAdmin
    PgAdmin -.-> PostgreSQL

    GraphQL --> Auth
    GraphQL --> Validation
    Validation --> MDModule
    Validation --> CatalogModule
    Validation --> WorkspaceModule
    Validation --> SentimentModule
    Subscriptions -->|"publish updated fields"| WSClient

    MDModule -->|"Coravel: every 1 sec + startup"| MockMarket
    MDModule -->|"filtered/paged reads"| Infrastructure
    MDModule -->|"live snapshot cache"| Redis
    MDModule -->|"Coravel: daily UTC snapshot upsert"| Infrastructure
    MDModule -->|"MarketDataUpdated notification"| Subscriptions

    CatalogModule -->|"ETF themes, funds, stocks, overview snapshots and lazy portfolios"| Infrastructure
    WorkspaceModule -->|"accounts, watchlists and purchases"| Infrastructure
    SentimentModule -->|"Coravel: daily 03:00 + startup"| CNN
    SentimentModule -->|"daily snapshot"| Infrastructure

    Infrastructure -->|"migrations, seed and queries"| PostgreSQL
    Server -.->|"logs, metrics and traces"| Seq
    Server -.->|"metrics and traces"| OTel

    classDef boundary fill:#f8fafc,stroke:#64748b,color:#0f172a;
    classDef module fill:#eef2ff,stroke:#6366f1,color:#1e1b4b;
    classDef store fill:#ecfdf5,stroke:#10b981,color:#064e3b;
    classDef external fill:#fff7ed,stroke:#f97316,color:#7c2d12;
    class MDModule,CatalogModule,WorkspaceModule,SentimentModule module;
    class PostgreSQL,Redis store;
    class MockMarket,CNN,OTel external;
```

### Main request and refresh flows

```mermaid
sequenceDiagram
    autonumber
    actor User
    participant UI as Next.js UI
    participant Proxy as /api/graphql
    participant GQL as GraphQL host
    participant Med as MediatR handler
    participant Repo as Module repository
    participant Cache as Redis
    participant DB as PostgreSQL

    User->>UI: Open dashboard or catalog
    UI->>Proxy: GraphQL query + auth cookie
    Proxy->>GQL: Forward request
    GQL->>Med: Dispatch typed query

    alt Market dashboard query
        Med->>Repo: Fetch filtered and paginated snapshot
        Repo->>Cache: Read live snapshot
        alt Cache miss or cache unavailable
            Repo->>DB: Read latest JSONB snapshot
            DB-->>Repo: Market data
        else Cache hit
            Cache-->>Repo: Cached market data
        end
    else Global search, stock detail or workspace query
        Repo->>DB: Query EF Core entities
        DB-->>Repo: Search, stock, account, ETF or portfolio data
    end

    Repo-->>Med: DTO
    Med-->>GQL: Query result
    GQL-->>Proxy: GraphQL response
    Proxy-->>UI: JSON response
```

```mermaid
sequenceDiagram
    autonumber
    participant Scheduler as Coravel scheduler
    participant Sync as Market sync handler
    participant Source as Mock market repository
    participant DB as PostgreSQL
    participant Cache as Redis
    participant GQL as In-memory subscription
    participant UI as Browser

    Scheduler->>Sync: Run every second or at startup
    loop 10 countries and 5 periods
        Sync->>Source: Generate market snapshot components
        Source-->>Sync: News, sectors, industries and movers
    end
    Sync->>Cache: Replace live consolidated snapshot
    Sync->>GQL: Publish MarketDataUpdated
    GQL->>UI: Send updated field names over WebSocket
    UI->>GQL: Refetch active market queries
```

### Main use cases

```mermaid
flowchart TB
    Visitor["Visitor"]

    Visitor --> UC1["Explore market dashboard<br/>indices, news, sectors, movers,<br/>industries and market map"]
    Visitor --> UC2["Review Fear & Greed<br/>score, rating and indicator history"]
    Visitor --> UC3["Discover ETF themes<br/>search, paginate and inspect funds"]
    Visitor --> UC4["Compare lazy portfolios<br/>holdings, allocation and seeded metrics"]
    Visitor --> UC11["Search stocks, ETFs, portfolios and pages<br/>from the shared header"]
    Visitor --> UC12["Review stock detail overview<br/>key stats, earnings, employees and company info"]

    Visitor --> UC5["Register or log in<br/>with email and password"]
    UC5 --> Account["Authenticated account"]

    Account --> UC6["Create, rename or delete watchlists"]
    Account --> UC7["Add or remove catalog ETFs<br/>from a watchlist"]
    Account --> UC8["Create, rename or delete<br/>personal portfolios"]
    Account --> UC9["Record or remove ETF purchases<br/>ISIN, shares and price"]
    Account --> UC10["View personal overview<br/>and paged holdings"]
    UC3 -->|"select ETF"| UC7
    UC3 -->|"select ETF"| UC9
```

### Data and processing notes

- All feature modules share one `MarketWizardContext` and one PostgreSQL database. The modular boundary is currently an organization and composition boundary rather than independent data ownership.
- Catalog stock identity remains in `Stock`, while time-versioned provider-neutral fundamental values are stored in `StockOverviewSnapshot` and the latest snapshot is used for stock detail.
- Stock overview UI receives nullable fields through `StockDetailDto`; missing values render as unavailable instead of as zero.
- Global search queries public catalog stocks, ETF themes and funds, lazy portfolios, and allowed application pages through the catalog module.
- PostgreSQL stores market snapshot fields as serialized JSON. Country and period filtering plus cursor pagination happen in memory for the latest live or persisted snapshot.
- Redis holds the live market snapshot and refreshes every second. A daily UTC job upserts that snapshot into one PostgreSQL row for the current day.
- GraphQL subscriptions are in-memory. They refresh connected clients but are not durable, replayable, or shared across server instances.
- The market source is currently mock data generated in `MiscRepository`; the rest of the pipeline is production-shaped and persists snapshots.
- The sentiment source is the CNN Fear & Greed endpoint, refreshed daily and once at startup.
- Workspace mutations are user-scoped and use an HTTP-only cookie plus server-side identity claims.

## Local observability

The AppHost includes Seq for local development and sends the server's OpenTelemetry logs and traces to it alongside the Aspire dashboard; metrics continue to use the configured OTLP dashboard exporter. Seq data is stored in a Docker-managed volume, and the AppHost accepts Seq's EULA for local startup. Keep this resource local-only: do not expose it to untrusted networks or treat its default configuration as production-ready, and manage the persistent volume's retention and sensitive telemetry deliberately.