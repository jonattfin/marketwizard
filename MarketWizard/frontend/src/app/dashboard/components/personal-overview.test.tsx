import { ChakraProvider, defaultSystem } from "@chakra-ui/react";
import { renderToStaticMarkup } from "react-dom/server";
import { beforeEach, describe, expect, it, vi } from "vitest";
import PersonalOverview from "./personal-overview";

const queries = vi.hoisted(() => ({
  results: {} as Record<string, unknown>,
  options: {} as Record<string, { skip?: boolean }>,
}));

vi.mock("@apollo/client/react", () => ({
  useQuery: (
    document: {
      definitions: {
        kind: string;
        name?: { value: string };
      }[];
    },
    options: { skip?: boolean } = {},
  ) => {
    const operation = document.definitions.find(
      (definition) => definition.kind === "OperationDefinition",
    )?.name?.value;
    if (!operation) throw new Error("Missing GraphQL operation name.");
    queries.options[operation] = options;
    return queries.results[operation];
  },
}));

function render() {
  return renderToStaticMarkup(
    <ChakraProvider value={defaultSystem}>
      <PersonalOverview />
    </ChakraProvider>,
  );
}

describe("personal overview", () => {
  beforeEach(() => {
    queries.options = {};
    queries.results = {
      Session: { data: { session: { authenticated: true } } },
      PersonalOverviewSummary: {
        data: {
          personalOverviewSummary: {
            watchlistCount: 0,
            watchlistItemCount: 0,
            portfolioCount: 0,
            portfolioPurchaseCount: 0,
          },
        },
      },
    };
  });

  it("skips private data queries while signed out", () => {
    queries.results.Session = {
      data: { session: { authenticated: false } },
    };
    const html = render();
    expect(html).toContain("Sign in to see your watchlists and portfolios.");
    expect(html).toContain("/account?returnTo=%2Fdashboard");
    expect(queries.options.PersonalOverviewSummary.skip).toBe(true);
  });

  it("shows real counts and links without valuations", () => {
    queries.results.PersonalOverviewSummary = {
      data: {
        personalOverviewSummary: {
          watchlistCount: 2,
          watchlistItemCount: 3,
          portfolioCount: 1,
          portfolioPurchaseCount: 2,
        },
      },
    };
    const html = render();
    expect(html).toMatch(/2.*watchlists.*3.*saved items/);
    expect(html).toMatch(/1.*portfolios.*2.*purchases/);
    expect(html).toContain('href="/watchlist"');
    expect(html).toContain('href="/portfolios"');
    expect(html).not.toContain("valuation");
    expect(queries.options.PersonalOverviewSummary.skip).toBe(false);
  });

  it("distinguishes empty, loading, and failed data", () => {
    expect(render()).toContain("No watchlists yet.");
    expect(render()).toContain("No portfolios yet.");
    queries.results.PersonalOverviewSummary = { loading: true };
    const html = render();
    expect(html).toContain("Loading watchlists...");
    expect(html).toContain("Loading portfolios...");
    expect(html).not.toContain("No portfolios yet.");
    queries.results.PersonalOverviewSummary = { error: new Error("failed") };
    const failedHtml = render();
    expect(failedHtml).toContain("Unable to load watchlists.");
    expect(failedHtml).toContain("Unable to load portfolios.");
  });

  it("handles session loading and errors", () => {
    queries.results.Session = { loading: true };
    expect(render()).toContain("Loading personal overview...");
    queries.results.Session = { error: new Error("failed") };
    expect(render()).toContain("Unable to load session.");
    expect(queries.options.PersonalOverviewSummary.skip).toBe(true);
  });
});
