import { afterEach, describe, expect, it, vi } from "vitest";
import {
  addEtfPurchase,
  getEtfPage,
  getEtfs,
  getLazyPortfolioById,
  getLazyPortfolios,
  getMapPerformance,
  getSectorPerformance,
  getTopGainers,
  getTopIndustries,
  getTopLosers,
  getWorstIndustries,
  graphqlRequest,
} from "./graphql";

afterEach(() => vi.unstubAllGlobals());

describe("GraphQL requests", () => {
  it("requests an ETF cursor and search term", async () => {
    const connection = {
      totalCount: 1,
      nodes: [{ id: 1 }],
      pageInfo: { hasNextPage: false, endCursor: "end" },
    };
    const fetch = vi
      .fn()
      .mockResolvedValue(
        new Response(JSON.stringify({ data: { etfThemes: connection } })),
      );
    vi.stubGlobal("fetch", fetch);

    expect(await getEtfs(10, "cursor", "energy")).toEqual(connection);
    const request = JSON.parse(fetch.mock.calls[0][1].body);
    expect(request.query).toContain(
      "etfThemes(first: $first, after: $after, search: $search)",
    );
    expect(request.variables).toEqual({
      first: 10,
      after: "cursor",
      search: "energy",
    });
  });
  it("sends same-origin authenticated GraphQL requests and returns response data", async () => {
    const fetch = vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({ data: { session: { authenticated: true } } }),
        {
          headers: { "content-type": "application/json" },
        },
      ),
    );
    vi.stubGlobal("fetch", fetch);

    const data = await graphqlRequest<{ session: { authenticated: boolean } }>(
      "query Session { session { authenticated } }",
    );

    expect(data.session.authenticated).toBe(true);
    const [url, options] = fetch.mock.calls[0];
    expect(url).toBe("/api/graphql");
    expect(options.method).toBe("POST");
    expect(options.credentials).toBe("same-origin");
    expect(JSON.parse(options.body).query).toContain("query Session");
  });

  it("surfaces GraphQL errors returned with a successful HTTP status", async () => {
    vi.stubGlobal(
      "fetch",
      vi.fn().mockResolvedValue(
        new Response(
          JSON.stringify({ errors: [{ message: "Sign in is required." }] }),
          {
            headers: { "content-type": "application/json" },
          },
        ),
      ),
    );

    await expect(graphqlRequest("{ watchlists { id } }")).rejects.toThrow(
      "Sign in is required.",
    );
  });

  it("sends decimal ETF purchase values to the selected portfolio", async () => {
    const fetch = vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({
          data: {
            addEtfPurchase: {
              id: "purchase-id",
              isin: 123,
              name: "Defense fund",
              themeId: 7,
              pricePerShare: 10.25,
              shares: 2.5,
            },
          },
        }),
        { headers: { "content-type": "application/json" } },
      ),
    );
    vi.stubGlobal("fetch", fetch);

    const purchase = await addEtfPurchase(
      "portfolio-id",
      "Defense-ETFs",
      123,
      10.25,
      2.5,
    );

    expect(purchase.pricePerShare).toBe(10.25);
    expect(purchase.shares).toBe(2.5);
    const [url, options] = fetch.mock.calls[0];
    expect(url).toBe("/api/graphql");
    expect(JSON.parse(options.body).query).toContain("addEtfPurchase");
    expect(JSON.parse(options.body).variables).toEqual({
      portfolioId: "portfolio-id",
      theme: "Defense-ETFs",
      isin: 123,
      pricePerShare: 10.25,
      shares: 2.5,
    });
  });

  it("requests the selected ETF theme page", async () => {
    const fetch = vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({
          data: {
            etfPage: {
              numberOfEtfThemes: 12,
              items: [{ id: 2, name: "Defense ETFs", theme: "Defense-ETFs" }],
            },
          },
        }),
        { headers: { "content-type": "application/json" } },
      ),
    );
    vi.stubGlobal("fetch", fetch);

    const result = await getEtfPage(2, 10);

    expect(result.numberOfEtfThemes).toBe(12);
    expect(result.items[0].theme).toBe("Defense-ETFs");
    expect(JSON.parse(fetch.mock.calls[0][1].body).variables).toEqual({
      pageNumber: 2,
      pageSize: 10,
    });
  });

  it("requests the selected lazy portfolio page", async () => {
    const fetch = vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({
          data: {
            lazyPortfolios: {
              numberOfLazyPortfolios: 13,
              items: [{ id: 2, oneDay: 1, items: [{ id: 3, type: "S" }] }],
            },
          },
        }),
        { headers: { "content-type": "application/json" } },
      ),
    );
    vi.stubGlobal("fetch", fetch);

    const result = await getLazyPortfolios(2, 10);

    expect(result.numberOfLazyPortfolios).toBe(13);
    expect(result.items[0]["1d"]).toBe(1);
    expect(JSON.parse(fetch.mock.calls[0][1].body).variables).toEqual({
      pageNumber: 2,
      pageSize: 10,
    });
  });

  it("sends variables and converts sector enums", async () => {
    const fetch = vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({
          data: {
            topGainers: {
              date: null,
              items: [{ type: "BASIC_MATERIALS", change: 2, country: "US" }],
            },
          },
        }),
        { headers: { "content-type": "application/json" } },
      ),
    );
    vi.stubGlobal("fetch", fetch);
    const result = await getTopGainers(["US"], "1");
    expect(result.items[0].type).toBe("Basic Materials");
    const [url, options] = fetch.mock.calls[0];
    expect(url).toBe("/api/graphql");
    expect(JSON.parse(options.body).variables).toEqual({
      countries: ["US"],
      period: "1",
    });
  });

  it.each([
    ["topGainers", getTopGainers],
    ["topLosers", getTopLosers],
    ["topIndustries", getTopIndustries],
    ["worstIndustries", getWorstIndustries],
  ] as const)("sends countries and period to %s", async (field, getData) => {
    const fetch = vi
      .fn()
      .mockResolvedValue(
        new Response(
          JSON.stringify({ data: { [field]: { date: null, items: [] } } }),
          { headers: { "content-type": "application/json" } },
        ),
      );
    vi.stubGlobal("fetch", fetch);
    await getData(["USA", "JPN"], "5");
    expect(JSON.parse(fetch.mock.calls[0][1].body).variables).toEqual({
      countries: ["USA", "JPN"],
      period: "5",
    });
  });

  it("normalizes portfolio fields and preserves null results", async () => {
    const fetch = vi
      .fn()
      .mockResolvedValueOnce(
        new Response(
          JSON.stringify({
            data: {
              lazyPortfolioById: {
                id: 1,
                name: "Portfolio",
                oneDay: 3,
                items: [{ id: 2, type: "S" }],
              },
            },
          }),
          { headers: { "content-type": "application/json" } },
        ),
      )
      .mockResolvedValueOnce(
        new Response(JSON.stringify({ data: { lazyPortfolioById: null } }), {
          headers: { "content-type": "application/json" },
        }),
      );
    vi.stubGlobal("fetch", fetch);
    const result = await getLazyPortfolioById(1);
    expect(result?.["1d"]).toBe(3);
    expect(result?.items[0].type).toBe("s");
    expect(await getLazyPortfolioById(2)).toBeNull();
  });

  it("propagates GraphQL errors", async () => {
    vi.stubGlobal(
      "fetch",
      vi
        .fn()
        .mockResolvedValue(
          new Response(
            JSON.stringify({ errors: [{ message: "backend failed" }] }),
            { headers: { "content-type": "application/json" } },
          ),
        ),
    );
    await expect(getTopGainers([], "1d")).rejects.toThrow("backend failed");
  });

  it("normalizes known sectors and preserves unknown sector names", async () => {
    const fetch = vi
      .fn()
      .mockResolvedValueOnce(
        new Response(
          JSON.stringify({
            data: {
              sectorPerformance: {
                date: null,
                items: [
                  { type: "TECHNOLOGY", change: 1, country: "USA" },
                  { type: "OTHER", change: 2, country: "USA" },
                ],
              },
            },
          }),
          { headers: { "content-type": "application/json" } },
        ),
      )
      .mockResolvedValueOnce(
        new Response(
          JSON.stringify({
            data: {
              mapPerformance: [
                { sector: "ENERGY", companies: [] },
                { sector: "OTHER", companies: [] },
              ],
            },
          }),
          { headers: { "content-type": "application/json" } },
        ),
      );
    vi.stubGlobal("fetch", fetch);

    expect(
      (await getSectorPerformance(["USA"])).items.map((item) => item.type),
    ).toEqual(["Technology", "OTHER"]);
    expect(JSON.parse(fetch.mock.calls[0][1].body).variables).toEqual({
      countries: ["USA"],
    });
    expect((await getMapPerformance()).map((item) => item.sector)).toEqual([
      "Energy",
      "OTHER",
    ]);
  });

  it("uses the default portfolio and ETF page sizes", async () => {
    const fetch = vi
      .fn()
      .mockResolvedValueOnce(
        new Response(
          JSON.stringify({
            data: {
              lazyPortfolios: { numberOfLazyPortfolios: 0, items: [] },
            },
          }),
          { headers: { "content-type": "application/json" } },
        ),
      )
      .mockResolvedValueOnce(
        new Response(
          JSON.stringify({
            data: {
              etfPage: { numberOfEtfThemes: 0, items: [] },
            },
          }),
          { headers: { "content-type": "application/json" } },
        ),
      );
    vi.stubGlobal("fetch", fetch);

    await getLazyPortfolios();
    await getEtfPage();
    expect(JSON.parse(fetch.mock.calls[0][1].body).variables).toEqual({
      pageNumber: 1,
      pageSize: 5,
    });
    expect(JSON.parse(fetch.mock.calls[1][1].body).variables).toEqual({
      pageNumber: 1,
      pageSize: 10,
    });
  });
});
