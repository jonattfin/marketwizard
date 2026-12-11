# Stock Detail Overview Tab

| Field | Value |
|---|---|
| Status | Draft |
| Owner | Product and Engineering |
| Last updated | 2026-12-11 |
| Related areas | Catalog, Market Data, GraphQL, Next.js frontend |

## Summary

Add an Overview tab to the stock detail page that presents TradingView-like
fundamental information. The initial experience should show key statistics,
upcoming earnings, employee information, and company information in a compact,
responsive layout similar to the supplied reference.

The existing stock name, symbol, exchange, currency, and description header
must remain on the page. The overview content becomes the default detail
tab, while the rest of the detail page remains unchanged until additional
stock tabs are introduced.

## Reference

The supplied TradingView reference uses this visual structure:

1. Page-level stock identity.
2. An Overview tab content area.
3. A full-width **Key stats** section with four columns on wide screens.
4. An **Upcoming earnings** section with four columns.
5. An **Employees** section with four columns.
6. A **Company info** section with a four-column metadata grid followed by
   the company description.
7. Dark section surfaces with clear label/value hierarchy and muted
   secondary units.

The implementation must use MarketWizard and Chakra UI design conventions
rather than copying TradingView branding or assets.

## Problem

The stock detail page currently displays only sector, industry, and
description data. Users cannot get a quick financial snapshot or identify
important company profile and earnings fields without leaving MarketWizard.

## Goals

- Make the stock detail overview scannable and visually consistent.
- Present market, valuation, earnings, employee, and company-profile data.
- Support desktop, tablet, and mobile layouts without horizontal overflow.
- Clearly distinguish unavailable data from zero values.
- Preserve existing stock detail navigation and GraphQL behavior.
- Keep overview data provider-independent at the application contract level.

## Non-goals

The initial release does not include:

- Live intraday quotes or a real-time stock chart.
- Interactive key-stat historical charts.
- News, analyst ratings, ownership, dividends history, SEC filings, or
  transcripts.
- Editable or personalized statistics.
- Multiple currencies or locale-specific number customization.
- A TradingView widget or TradingView-trademarked UI.
- Additional stock tabs such as Forecast, Financials, or Technicals.

## Primary user stories

### Review a stock snapshot

As an investor, I want to open a stock detail page and immediately see key
market, valuation, and company facts without reading a long description.

### Check the next earnings report

As an investor, I want to see the next earnings date and available estimates
so that I can understand the upcoming reporting event.

### Compare company scale

As an investor, I want to view employee count and per-employee operating
metrics so that I can compare companies consistently.

### Understand company profile

As a user, I want to find sector, industry, headquarters, founding date,
CEO, website, and identifiers from one overview section.

### Handle missing market data

As a user, I want missing provider data to be labeled as unavailable rather
than shown as a misleading zero or as an application error.

## Scope

### Stock detail header

The detail page continues to show:

- Breadcrumb: Home > Stocks > Symbol
- Company name and symbol
- Exchange and currency
- Existing stock image, if available

### Overview tab

The Overview tab is the default tab and contains the sections below.

#### Key stats

Display the following fields when available:

| Field | Label |
|---|---|
| Market capitalization | Market capitalization |
| Dividend yield | Dividend yield (indicated) |
| Trailing price-to-earnings ratio | Price to earnings Ratio (TTM) |
| Basic trailing EPS | Basic EPS (TTM) |
| Net income | Net Income (FY) |
| Revenue | Revenue (FY) |
| Shares outstanding or float | Shares float |
| Beta | Beta (1Y) |

Values should include units and currency through the existing formatting
helpers. Percentage values should include a percent sign. Missing values
should render `-`.

#### Upcoming earnings

Display:

- Next report date
- Report period
- Earnings-per-share estimate
- Revenue estimate

Date values should use the application locale and a fallback such as `-`
when unavailable. The report period may use a fiscal-quarter label such as
`Q1 2026`.

#### Employees

Display:

- Employee count
- Period-over-period change
- Revenue per employee
- Net income per employee

An employee change should use a signed green value for positive growth and a
signed red value for negative growth. No positive or negative styling should
be inferred when the change is unavailable.

#### Company info

Display:

- Sector
- Industry
- CEO
- Headquarters
- Founded year
- IPO date
- Website
- CFI code
- ISIN or alternative identifier

The company description remains below the metadata grid.

Only identifiers that have usable values are displayed. External websites
and identifiers should open or copy safely according to existing application
behavior. External links must use `target="_blank"` and
`rel="noopener noreferrer"`.

## Functional requirements

### FR-1: Overview tab

The stock detail page shows a default Overview tab. The tab must use the
existing Chakra UI Tabs API and support keyboard navigation.

### FR-2: Existing header

The existing stock identity and breadcrumb remain visible outside tab
content. Sector and industry are not duplicated in the top body after they
appear in Company info.

### FR-3: Data loading

The overview uses the existing stock GraphQL request and renders a loading
state while stock data is in flight. It must not issue a separate request
for an overview unless provider snapshot caching cannot be represented in
the existing query.

### FR-4: Missing data

GraphQL nullable fields represent unavailable provider data. The UI renders
`-` for missing values and does not render `NaN`, `Infinity`, negative
zeros, or raw `null`.

### FR-5: Data freshness

When displayed, overview data includes an accessible data-source label or
tooltip and an as-of date. Provider and as-of metadata must not be mistaken
for the live market price.

### FR-6: Currency and units

The frontend receives numeric values and unit metadata rather than formatted
display strings. Formatting is centralized and respects currency and
application locale conventions.

### FR-7: Responsive layout

The key-stat and metadata grids use:

| Viewport | Columns |
|---|---|
| Large desktop | 4 |
| Desktop/tablet | 2 |
| Mobile | 1 |

The layout must not produce page or section-level horizontal overflow.

### FR-8: Accessibility

- Each section has a heading.
- Data labels and values use semantic description-list markup.
- Positive and negative employee changes are not communicated by color alone;
  include a sign and accessible text.
- External links have accessible names.
- Tabs expose selected state and support arrow-key navigation.
- Loading and error states are announced with existing application patterns.

## GraphQL contract draft

The existing stock detail query may be expanded with a snapshot object:

```graphql
query StockDetail($symbol: String!) {
  stock(symbol: $symbol) {
    symbol
    name
    exchange
    sector
    industry
    currency
    description
    imageUrl
    overview {
      marketCapitalization
      dividendYield
      priceToEarningsTtm
      basicEpsTtm
      netIncome
      revenue
      sharesFloat
      beta1y
      nextReportDate
      reportPeriod
      epsEstimate
      revenueEstimate
      employeeCount
      employeeChange
      revenuePerEmployee
      netIncomePerEmployee
      ceo
      headquarters
      foundedYear
      ipoDate
      website
      cfiCode
      isin
      dataSource
      asOf
    }
  }
}
```

Final field names and scalar types must follow repository GraphQL
conventions. Monetary and numeric values should use existing decimal
handling and nullable types.

### Provider-neutral backend shape

The overview object must be provider-neutral. It may be sourced by a licensed
market-data provider, an internal seed, or a future importer. The provider
name belongs in metadata only, not in field names or frontend feature logic.

## Backend design

Add a stock overview snapshot persistence model, for example:

- `StockOverviewSnapshot`
- `StockSymbol`
- `MarketCapitalization`
- `DividendYield`
- `PriceToEarningsTtm`
- `BasicEpsTtm`
- `NetIncome`
- `Revenue`
- `SharesFloat`
- `Beta1y`
- `NextReportDate`
- `ReportPeriod`
- `EpsEstimate`
- `RevenueEstimate`
- `EmployeeCount`
- `EmployeeChange`
- `RevenuePerEmployee`
- `NetIncomePerEmployee`
- `Ceo`
- `Headquarters`
- `FoundedYear`
- `IpoDate`
- `Website`
- `CfiCode`
- `Isin`
- `DataSource`
- `AsOf`
- `UpdatedAt`

Keep the snapshot separate from the `Stock` identity/catalog entity because
fundamental values are volatile and can have independent source and freshness
metadata. Add a migration and seed only explicitly available development
values; do not fabricate market statistics.

For the initial implementation:

- The Catalog module maps public catalog stock fields.
- The Market Data module owns provider snapshot ingestion and stale-value
  policy.
- The GraphQL stock detail result joins or maps the latest valid snapshot.
- Snapshot retrieval remains a repository/application concern, not a
  presentation concern.

No provider SDK or package should be added until a concrete licensed provider
is selected and credentials/configuration are available.

## Frontend design

Create focused components under
`frontend/src/app/stocks/[symbol]/components/`:

- `stock-details.tsx`: page identity and tabs container
- `stock-overview.tsx`: section composition
- `stock-overview-section.tsx`: repeated section shell
- `stock-stat-grid.tsx`: label/value description-list grid
- `stock-value.tsx`: centralized missing-value and formatting behavior

Keep GraphQL result formatting out of `StockDetails`. Reuse existing
Chakra UI spacing, typography, and table/card conventions.

The Overview tab should use `Tabs.Root lazyMount unmountOnExit` so that
provider snapshot state is not needed until the tab is active.

## Formatting rules

| Data kind | Example |
|---|---|
| Market cap | `8.16B USD` |
| Yield | `0.40%` |
| Ratio | `20.64` |
| EPS | `4.10 USD` |
| Revenue | `508.32M USD` |
| Employee count | `4.02K` |
| Employee change | `+482 +11.63%` |
| Website | `elastic.co` |
| Missing | `-` |

The exact compact notation and currency position must use a shared frontend
formatter. Do not repeat provider units in labels and values.

## Error handling

- A missing stock remains `Stock not found`.
- GraphQL failure remains a concise stock-detail error.
- A missing overview snapshot is not an entire-page error.
- Provider ingestion failures log server-side and leave existing snapshot
  values unchanged where the stale-value policy permits.
- A stale or unavailable snapshot is presented with an unavailable label
  rather than silently replaced by catalog fields.

## Security and privacy

- Overview fields are public catalog data.
- The provider credential and request configuration remain server-side.
- External URLs must use validated protocols; render plain text if the
  protocol is not `http` or `https`.
- Route symbols are decoded once and validated/encoded for GraphQL and links.
- Do not expose provider API keys or raw provider payloads to GraphQL or
  browser state.

## Test plan

### Unit tests

- Missing numeric values render `-`.
- Zero values render `0`, not `-`.
- Positive employee change is formatted with a positive sign.
- Negative employee change is formatted with a negative sign.
- Currency values use the stock currency.
- Compact values use the expected suffixes.
- Invalid provider URLs render as text.
- The UI does not render `NaN`, `Infinity`, or negative zero.

### Component tests

- The Overview tab is selected by default.
- Four-column, two-column, and one-column layouts render at breakpoints.
- Key stats, earnings, employees, and company info render in section order.
- A missing overview snapshot renders unavailable values.
- External website links open safely.
- Keyboard tab navigation works.
- Loading and GraphQL error states render correctly.

### Repository tests

- The latest overview snapshot is selected by symbol.
- Future-dated or malformed snapshots are rejected or ignored according to
  repository policy.
- Snapshot updates do not alter the stock catalog identity.
- Stock detail GraphQL returns overview fields and metadata.

### Integration tests

- `/stocks/{symbol}` renders the existing header and Overview tab.
- Unknown symbols return the existing not-found state.
- Encoded symbols resolve safely.
- Provider snapshot data appears in the GraphQL result.
- Unavailable provider data does not fail the page.

### Acceptance tests

```gherkin
Feature: Stock detail overview

  Scenario: User opens a stock overview
    Given a stock with catalog and overview data exists
    When I open "/stocks/AAPL"
    Then I see the stock identity
    And the Overview tab is selected
    And I see Key stats
    And I see Upcoming earnings
    And I see Employees
    And I see Company info

  Scenario: Overview data is unavailable
    Given a stock exists without an overview snapshot
    When I open the stock detail page
    Then I see the catalog information
    And overview metrics are shown as unavailable
    And the stock detail page does not fail

  Scenario: Small-screen layout
    Given I open a stock detail page on a mobile viewport
    When the Overview tab renders
    Then overview sections use a single column
    And the page does not overflow horizontally
```

## Implementation plan

### Phase 1: Contract and persistence

1. Add a provider-neutral stock overview snapshot entity and migration.
2. Add overview snapshot fields to the Catalog and Market Data contracts.
3. Expand `StockDto` or introduce a dedicated `StockDetailDto` so the
   detail query can expose overview data without affecting stock-list DTOs.
4. Add repository methods for fetching the latest snapshot by stock symbol.
5. Add unit and repository tests for missing, valid, and stale snapshots.

### Phase 2: GraphQL

1. Add the overview object to the stock detail operation.
2. Map snapshot fields, source, and as-of metadata.
3. Keep overview values nullable.
4. Add GraphQL integration coverage for available and unavailable snapshots.
5. Run GraphQL code generation and verify generated TypeScript types.

### Phase 3: Frontend structure

1. Wrap the existing stock identity with a Chakra Tabs root.
2. Set Overview as the default selected tab.
3. Add `stock-overview.tsx`, the section shell, stat grid, and value formatter.
4. Compose the four reference sections in the requested order.
5. Preserve the breadcrumb and existing loading/not-found/error states.

### Phase 4: Responsive and accessible UI

1. Implement the 4/2/1-column responsive grid.
2. Add semantic labels and description-list markup.
3. Format signed employee changes and positive/negative accessible text.
4. Validate safe external links.
5. Add component and acceptance coverage for desktop and mobile layouts.

### Phase 5: Data seeding and provider integration

1. Seed no fabricated values into the overview snapshot table.
2. If provider credentials exist, add one provider adapter behind an internal
   importer interface.
3. Schedule or trigger snapshot refreshes using the existing market-sync
   infrastructure.
4. Define stale snapshot behavior and source/as-of display.
5. Verify no provider secrets reach frontend payloads.

### Phase 6: Validation and rollout

1. Run targeted backend tests and stock detail frontend tests.
2. Run frontend formatting, lint, code generation, and build checks.
3. Verify `/stocks/{symbol}` for an overview-enabled stock and a stock
   without snapshot data.
4. Check tablet and mobile viewport layouts.
5. Roll out behind no flag if seed/catalog data is sufficient, or behind an
   environment feature flag if provider data is operationally incomplete.

## Dependencies

- Existing `Stock` catalog entity and `StockDto`
- Existing `GetStockQuery` and stock repository
- GraphQL stock detail operation and code generation
- Chakra UI Tabs and layout primitives
- Existing number and date formatting conventions
- Optional licensed market-data provider adapter

No dependency manifest change is required for the initial UI-only contract
work. A provider package may be introduced only after provider selection.

## Rollout

Recommended rollout:

1. Add contract and UI for unavailable snapshots.
2. Seed a small set of explicitly sourced development values.
3. Integrate the provider snapshot importer.
4. Enable overview metrics for all stocks after freshness checks pass.

## Open decisions

- Which licensed provider supplies fundamental and earnings data?
- Should stale snapshots remain visible with an as-of label, or be hidden
  after a freshness threshold?
- Is shares float preferred over shares outstanding when a source provides
  both?
- What fiscal and reporting periods should appear for irregular reporters?
- Should company identifiers be copyable as well as linked?
- Should heading chevrons become links to dedicated detail sections in a
  later release?
