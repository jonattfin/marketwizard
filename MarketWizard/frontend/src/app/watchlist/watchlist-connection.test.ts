import { afterEach, expect, it, vi } from "vitest";
import {
  getWatchlistItemsPage,
  getWatchlistPage,
} from "./watchlist-connection";

afterEach(() => vi.unstubAllGlobals());

it("requests a cursor page using authenticated GraphQL and returns its connection", async () => {
  const connection = {
    nodes: [{ id: "one", name: "First", itemsConnection: { totalCount: 0 } }],
    pageInfo: { hasNextPage: true, endCursor: "cursor" },
  };
  const fetch = vi
    .fn()
    .mockResolvedValue(
      new Response(
        JSON.stringify({ data: { watchlistConnection: connection } }),
      ),
    );
  vi.stubGlobal("fetch", fetch);

  expect(await getWatchlistPage(10, "previous")).toEqual(connection);
  const [url, options] = fetch.mock.calls[0];
  expect(url).toBe("/api/graphql");
  expect(options.credentials).toBe("same-origin");
  const body = JSON.parse(options.body);
  expect(body.variables).toEqual({ first: 10, after: "previous" });
  expect(body.query).toContain(
    "watchlistConnection(first: $first, after: $after)",
  );
});

it("requests an individual watchlist item cursor page", async () => {
  const itemsConnection = {
    nodes: [],
    totalCount: 0,
    pageInfo: { hasNextPage: false, endCursor: null },
  };
  const fetch = vi
    .fn()
    .mockResolvedValue(
      new Response(
        JSON.stringify({ data: { watchlist: { itemsConnection } } }),
      ),
    );
  vi.stubGlobal("fetch", fetch);
  expect(await getWatchlistItemsPage("one", 10, "cursor")).toEqual(
    itemsConnection,
  );
  const body = JSON.parse(fetch.mock.calls[0][1].body);
  expect(body.variables).toEqual({ id: "one", first: 10, after: "cursor" });
  expect(body.query).toContain("itemsConnection(first: $first, after: $after)");
});

it("reports a missing watchlist", async () => {
  vi.stubGlobal(
    "fetch",
    vi
      .fn()
      .mockResolvedValue(
        new Response(JSON.stringify({ data: { watchlist: null } })),
      ),
  );
  await expect(getWatchlistItemsPage("missing", 10, null)).rejects.toThrow(
    "Watchlist not found",
  );
});

it("propagates GraphQL authentication errors", async () => {
  vi.stubGlobal(
    "fetch",
    vi
      .fn()
      .mockResolvedValue(
        new Response(
          JSON.stringify({ errors: [{ message: "Sign in required" }] }),
        ),
      ),
  );
  await expect(getWatchlistPage(10, null)).rejects.toThrow("Sign in required");
});
