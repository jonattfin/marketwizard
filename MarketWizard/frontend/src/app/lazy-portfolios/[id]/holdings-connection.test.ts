import { afterEach, describe, expect, it, vi } from "vitest";
import { getHoldingsConnection } from "./holdings-connection";

afterEach(() => vi.unstubAllGlobals());

describe("holdings connection", () => {
  it("forwards cursor arguments and normalizes holding types", async () => {
    const fetch = vi.fn().mockResolvedValue(new Response(JSON.stringify({ data: {
      lazyPortfolioById: { holdingsConnection: {
        totalCount: 11, nodes: [{ id: 11, ticker: "ABC", type: "S" }],
        pageInfo: { hasNextPage: false, endCursor: "end" },
      } },
    } })));
    vi.stubGlobal("fetch", fetch);
    const result = await getHoldingsConnection(7, 10, "cursor");
    expect(JSON.parse(fetch.mock.calls[0][1].body).variables).toEqual({ id: 7, first: 10, after: "cursor" });
    expect(result.nodes[0].type).toBe("s");
    expect(result.pageInfo.hasNextPage).toBe(false);
    expect(result.totalCount).toBe(11);
  });

  it("reports missing portfolios and GraphQL errors", async () => {
    vi.stubGlobal("fetch", vi.fn().mockResolvedValueOnce(new Response(JSON.stringify({ data: { lazyPortfolioById: null } })))
      .mockResolvedValueOnce(new Response(JSON.stringify({ errors: [{ message: "unavailable" }] }))));
    await expect(getHoldingsConnection(7, 10, null)).rejects.toThrow("Portfolio not found");
    await expect(getHoldingsConnection(7, 10, null)).rejects.toThrow("unavailable");
  });
});