import { afterEach, expect, it, vi } from "vitest";
import { getWatchlistPage } from "./watchlist-connection";

afterEach(() => vi.unstubAllGlobals());

it("requests a cursor page using authenticated GraphQL and returns its connection", async () => {
  const connection = {
    nodes: [{ id: "one", name: "First", items: [] }],
    pageInfo: { hasNextPage: true, endCursor: "cursor" },
  };
  const fetch = vi.fn().mockResolvedValue(new Response(JSON.stringify({ data: { watchlistConnection: connection } })));
  vi.stubGlobal("fetch", fetch);

  expect(await getWatchlistPage(10, "previous")).toEqual(connection);
  const [url, options] = fetch.mock.calls[0];
  expect(url).toBe("/graphql");
  expect(options.credentials).toBe("same-origin");
  const body = JSON.parse(options.body);
  expect(body.variables).toEqual({ first: 10, after: "previous" });
  expect(body.query).toContain("watchlistConnection(first: $first, after: $after)");
});

it("propagates GraphQL authentication errors", async () => {
  vi.stubGlobal("fetch", vi.fn().mockResolvedValue(new Response(JSON.stringify({ errors: [{ message: "Sign in required" }] }))));
  await expect(getWatchlistPage(10, null)).rejects.toThrow("Sign in required");
});