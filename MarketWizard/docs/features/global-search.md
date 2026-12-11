# Global Search

| Field | Value |
|---|---|
| Status | Draft |
| Owner | Product and Engineering |
| Last updated | 2026-12-11 |
| Related areas | Header, Catalog, Market Data, Workspace, GraphQL, Next.js frontend |

## Summary

Provide a single search experience from the application header. Users can find stocks, ETF themes, individual ETFs, lazy portfolios, and application pages without first navigating to a section-specific page.

## Problem

MarketWizard currently distributes search across individual pages. Users must know the destination area before searching, and they receive results only for that one area.

The global search should reduce navigation time and make symbols, names, themes, and portfolios discoverable from anywhere in the authenticated or unauthenticated application.

## Goals

- Search the primary MarketWizard catalog from the header.
- Return grouped, ranked results in a fast interactive overlay.
- Navigate directly to a matching asset or application page.
- Support mouse, touch, and keyboard use.
- Preserve existing section-specific search behavior.

## Non-goals

The initial release does not include:

- Full-text indexing or a separate search service.
- Searching private portfolio holdings or watchlist contents.
- Searching news, sentiment snapshots, or market indices.
- Personalized result ranking.
- Search analytics exports or result advertisements.
- Advanced operators such as filters, booleans, or quoted fields.

## Primary user stories

### Discover an asset

As a user, I want to type a symbol or name into the header search so that I can open the relevant asset without navigating through catalog pages.

### Discover an ETF theme

As a user, I want to search for a theme such as "AI" or "MSCI World" so that I can see the ETF theme and its funds.

### Find a lazy portfolio

As a user, I want to search by portfolio name or contained asset so that I can open a matching lazy portfolio.

### Navigate quickly

As a keyboard user, I want to open search with a shortcut and select a result with the keyboard so that I can navigate without using a pointer.

## Scope

The initial index consists of:

| Result type | Searchable fields | Destination |
|---|---|---|
| Stock | Symbol, name, exchange, sector, industry | `/stocks/{symbol}` |
| ETF theme | Name, theme slug, description | `/etfs/theme/{theme}` |
| ETF fund | Name, ISIN | `/etfs/theme/{theme}/{isin}` or equivalent existing detail route |
| Lazy portfolio | Name, description, item ticker, item name | `/lazy-portfolios/{id}` |
| Application page | Page name and aliases | Existing application route |

Search may include public catalog data and static application routes only. Authentication-specific records must not be exposed in global search.

## User experience

### Header

The desktop header should contain a single search control with:

- Placeholder text such as `Search stocks, ETFs, portfolios...`
- Optional keyboard hint: `Ctrl+K` or `Cmd+K`
- A search icon
- A clear control when text is present

On narrow viewports, the header should show a search icon instead of the full field. Activating it opens a full-screen or near-full-screen search dialog.

### Search overlay

Selecting or focusing the search control opens a result panel beneath it.

The panel should show:

- A loading state only after the search has begun
- Group headings such as Stocks, ETF themes, Lazy portfolios, and Pages
- At least one secondary descriptor per result
- A category badge
- A result count or empty state
- A destination affordance

An empty search should show recent searches or suggested destinations. For the initial release, showing only a small set of suggested application pages is acceptable.

### Keyboard behavior

| Input | Behavior |
|---|---|
| `Ctrl+K` / `Cmd+K` | Focus or open global search |
| `Escape` | Close the search overlay |
| Arrow down | Move selection to the next result |
| Arrow up | Move selection to the previous result |
| `Enter` | Open the selected result |
| `Tab` | Move focus through controls according to normal dialog behavior |

The keyboard selection must be visible and must not become lost when new results replace an existing result list.

### Submission

Selecting a result navigates directly to it.

Pressing Enter with no highlighted result should navigate to a dedicated `/search?q={query}` results page or otherwise show a full-results view. A dedicated page is preferred for displaying more than the overlay limit.

## Interaction rules

- Debounce text input by approximately 250 milliseconds.
- Cancel or ignore responses from superseded search requests.
- Request no search for whitespace-only input.
- Limit the initial overlay to 8–12 results in total.
- Limit each result group according to the available ranking slot.
- Preserve a prior result list while loading refreshed results only when it does not misrepresent loading state.
- A query with no matches displays: `No results found for "{query}".`
- Search text and navigation targets must be safe for URL encoding.

## Ranking

Results should be ranked deterministically by match quality:

1. Exact symbol or ISIN match.
2. Exact name match.
3. Prefix match on symbol or name.
4. Full-word match.
5. Partial or contains match.

Within the same match rank:

1. Stocks before ETF themes or funds when symbols collide.
2. Alphabetical title order.
3. Existing catalog identifier order as a final tie-breaker.

Short unrelated result sets must not be padded with lower-quality matches.

## Functional requirements

### FR-1: Header availability

Global search is available on every application route in the shared layout.

### FR-2: Global search query

The frontend sends a normalized text query to GraphQL.

The backend returns groups containing:

- Result type
- Stable identifier
- Title
- Optional subtitle
- Optional symbol or ISIN
- Destination URL
- Optional image URL

### FR-3: Stocks

The backend searches stock symbol, name, exchange, sector, and industry.

Exact and prefix symbol matches take priority over broader name or sector matches.

### FR-4: ETF themes

The backend searches ETF theme name and theme slug.

Theme description matching may be included in a later implementation if required.

### FR-5: ETF funds

The backend searches individual ETF names and ISIN values. Search results must link only to the theme and fund combination represented by the data.

### FR-6: Lazy portfolios

The backend searches portfolio name and description. It may also search contained tickers and item names.

### FR-7: Application pages

The backend or frontend may use a static allowlist of application pages.

The allowlist must not expose routes that require authentication or routes that are not implemented.

### FR-8: Dedicated full-results view

Submitting a query opens `/search?q={encodedQuery}` and shows paginated or incrementally loaded results by category.

The dedicated view is part of the initial scope only if it is required to support result discovery beyond the overlay limit.

## GraphQL contract draft

```graphql
query GlobalSearch($search: String!, $limit: Int!) {
  globalSearch(search: $search, limit: $limit) {
    query
    groups {
      type
      label
      items {
        id
        title
        subtitle
        symbol
        href
        imageUrl
      }
    }
  }
}
```

The final schema should enforce a safe result limit, for example 1–20.

## Backend design

Add a Catalog module query and handler, for example:

- `SearchCatalogQuery`
- `SearchCatalogHandler`
- `SearchResultDto`
- `SearchGroupDto`
- `SearchResultType`

The initial implementation may query existing EF Core repositories and in-memory catalog seed data. The search handler must remain independent of HTTP concerns.

For early data sizes:

- Stock repository: normalized symbol and name filtering.
- ETF repository: theme and fund filtering.
- Portfolio repository: lazy portfolio name, description, and items.
- Static application pages: allowlisted server or shared frontend definitions.

Do not add a PostgreSQL full-text search dependency or a separate index for the initial release unless measured data volume proves that existing queries are insufficient.

## Frontend design

Create dedicated shared components for:

- Search dialog and result overlay
- Search input and keyboard handling
- Result groups
- Individual result rows
- Search request and cancellation state

The existing header component should remain responsible for layout, while the global search component owns search behavior and rendering.

Search requests should use Apollo or the application's existing GraphQL client. Request cancellation or stale-response protection must prevent an earlier query from replacing a newer query.

## Accessibility

- The search control has an accessible name.
- The overlay is rendered as a dialog or combobox with the appropriate ARIA state.
- Result selection is communicated to assistive technology.
- Focus moves into the dialog on mobile and returns to the trigger when closed.
- Text contrast and focus indicators meet existing application standards.
- The component remains usable without hover.
- Loading, empty, and error states are announced appropriately.
- All interactive elements have at least a 44 x 44 CSS pixel touch target on touch devices.

## Responsive behavior

| Viewport | Behavior |
|---|---|
| Desktop | Full-width search field in the header or a suitable row below the header |
| Tablet | Compact search field or icon according to available header width |
| Mobile | Search icon opens a full-width dialog |

The search UI must not cause horizontal page overflow.

## Performance requirements

- Overlay opens in under 100 ms.
- Debounced search begins within 250 ms of the last keystroke.
- Cached repeated searches return immediately after the first successful response.
- The initial response should be returned in under 300 ms at the expected local development data size.
- Rendering no more than 12 overlay results keeps interaction responsive.

## Error handling

- GraphQL failure shows a concise error such as `Search is temporarily unavailable`.
- Network or server errors are not presented as empty results.
- Invalid or oversized input is normalized or rejected by validation.
- Oversized input should not be sent to the server.
- The application retains normal header navigation if search fails.

## Security and privacy

- Return only public catalog and static application data.
- Do not include private user holdings or watchlists in the initial search index.
- Normalize and parameterize all database queries.
- Limit query length, for example to 100 characters.
- Apply server-side result limits.
- Escape all displayed text and encode route parameters.

## Telemetry

The initial implementation may record aggregate events for:

- Search opened
- Search submitted
- Result selected
- Search result type selected
- Zero-result search

Do not record raw personal search text without an explicit privacy requirement. Prefer storing a normalized or hashed value, or no query text at all.

## Test plan

### Unit tests

- Exact symbol match ranks above partial symbol match.
- Stock search covers symbol, name, sector, and industry.
- ETF theme search covers name and slug.
- ETF fund search covers name and ISIN.
- Lazy portfolio search covers name and contained item names.
- Whitespace input returns no query.
- Query length and result limits are enforced.
- Route parameters are encoded.
- Stable tie-breaking produces deterministic results.

### Component tests

- Search opens and closes.
- Search result updates after debounce.
- Stale search responses do not replace newer results.
- Arrow keys change selection.
- Enter opens the active result.
- Escape closes the dialog.
- Empty, loading, and error states render correctly.
- Mobile search opens and restores focus.

### Integration tests

- GraphQL returns public stock results.
- GraphQL returns ETF theme and fund results.
- GraphQL returns lazy portfolio results.
- Private workspace records are not returned.
- `Ctrl+K` and `Cmd+K` focus search.
- Direct navigation to a result route succeeds.

### Acceptance tests

Example scenarios:

```gherkin
Feature: Global search

  Scenario: User finds a stock by symbol
    Given I am on any public page
    And the global search is open
    When I enter "AAPL"
    Then I see Apple in the Stocks result group
    And selecting it opens the Apple stock detail page

  Scenario: User finds an ETF theme
    Given I am on any public page
    And the global search is open
    When I enter "MSCI World"
    Then I see the MSCI World ETFs theme
    And selecting it opens the MSCI World theme page

  Scenario: User finds a lazy portfolio
    Given I am on any public page
    And the global search is open
    When I enter "Warren Buffett"
    Then I see the Warren Buffett Portfolio
    And selecting it opens that lazy portfolio page

  Scenario: User finds no matches
    Given I am on any public page
    And the global search is open
    When I enter "not-a-real-market-item"
    Then I see a no-results state
    And I do not see an application error

  Scenario: Keyboard user selects a result
    Given I am on any public page
    When I press the global search shortcut
    And I enter "VTI"
    And I press the down arrow
    And I press Enter
    Then the selected result page opens
```

## Dependencies

Existing repositories and GraphQL types can support the initial implementation:

- `IStockRepository`
- `IEtfRepository`
- `IPortfolioRepository`
- `GetStocksQuery`
- `GetEtfThemes`
- `GetLazyPortfolioConnection`
- Existing Next.js header layout
- Existing Chakra UI components

No dependency manifest change is required unless the implementation introduces a new autocomplete or virtualized-list library.

## Rollout

Recommended rollout:

1. Implement stock and application-page results.
2. Add ETF themes and funds.
3. Add lazy portfolios.
4. Add a dedicated full-results route if the overlay proves insufficient.
5. Extend to news and indices only after their catalog data and routes are stable.

## Open decisions

- Should the ETF fund route use the existing theme route or introduce `/etfs/{isin}`?
- Should submitted searches open `/search` or show an expandable overlay?
- Should recent searches be stored locally, and for how long?
- Should the search include ETF theme descriptions?
- What match threshold prevents low-quality partial matches?
- Is exact ISIN search more important than ETF name ranking?
