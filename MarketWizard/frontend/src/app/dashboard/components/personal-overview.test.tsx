import { ChakraProvider, defaultSystem } from "@chakra-ui/react";
import { renderToStaticMarkup } from "react-dom/server";
import { beforeEach, describe, expect, it, vi } from "vitest";
import PersonalOverview from "./personal-overview";

const queries = vi.hoisted(() => ({
  results: {} as Record<string, unknown>,
  options: {} as Record<string, { enabled?: boolean }>,
}));

vi.mock("@tanstack/react-query", () => ({
  useQuery: (options: { queryKey: string[]; enabled?: boolean }) => {
    queries.options[options.queryKey[0]] = options;
    return queries.results[options.queryKey[0]];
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
      session: { data: { authenticated: true } },
      watchlists: { data: [] },
      portfolios: { data: [] },
    };
  });

  it("gates personal queries while signed out", () => {
    queries.results.session = { data: { authenticated: false } };
    const html = render();
    expect(html).toContain("Sign in to see your watchlists and portfolios.");
    expect(html).toContain("/account?returnTo=%2Fdashboard");
    expect(queries.options.watchlists.enabled).toBe(false);
    expect(queries.options.portfolios.enabled).toBe(false);
  });

  it("shows real counts and links without valuations", () => {
    queries.results.watchlists = {
      data: [{ items: [{}, {}] }, { items: [{}] }],
    };
    queries.results.portfolios = { data: [{ purchases: [{}, {}] }] };
    const html = render();
    expect(html).toMatch(/2.*watchlists.*3.*saved items/);
    expect(html).toMatch(/1.*portfolios.*2.*purchases/);
    expect(html).toContain('href="/watchlist"');
    expect(html).toContain('href="/portfolios"');
    expect(html).not.toContain("valuation");
    expect(queries.options.watchlists.enabled).toBe(true);
    expect(queries.options.portfolios.enabled).toBe(true);
  });

  it("distinguishes empty, loading, and failed data", () => {
    expect(render()).toContain("No watchlists yet.");
    expect(render()).toContain("No portfolios yet.");
    queries.results.watchlists = { isPending: true };
    queries.results.portfolios = { error: new Error("failed") };
    const html = render();
    expect(html).toContain("Loading watchlists...");
    expect(html).toContain("Unable to load portfolios.");
    expect(html).not.toContain("No portfolios yet.");
  });

  it("handles session loading and errors", () => {
    queries.results.session = { isPending: true };
    expect(render()).toContain("Loading personal overview...");
    queries.results.session = { error: new Error("failed") };
    expect(render()).toContain("Unable to load session.");
    expect(queries.options.watchlists.enabled).toBe(false);
  });
});
