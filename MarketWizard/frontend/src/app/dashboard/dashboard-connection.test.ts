import { afterEach, expect, it, vi } from "vitest";
import { SectorType } from "../../shared/types";
import { type DashboardList, getDashboardPage } from "./dashboard-connection";

afterEach(() => vi.unstubAllGlobals());

it.each([
  ["indices", "indicesConnection", undefined],
  ["topNews", "newsConnection", undefined],
  ["sectorPerformance", "sectorsConnection", undefined],
  ["topGainers", "gainersConnection", "1"],
  ["topLosers", "losersConnection", "1"],
  ["topIndustries", "topIndustriesConnection", "1"],
  ["worstIndustries", "worstIndustriesConnection", "1"],
] as [DashboardList, string, string | undefined][])(
  "requests %s cursor pages",
  async (list, field, period) => {
    const nodes =
      list === "indices" || list === "topNews"
        ? [{ id: "1" }]
        : [{ type: "BASIC_MATERIALS", country: "US", change: 1 }];
    const pageInfo = { hasNextPage: true, endCursor: "next" };
    const fetch = vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({
          data: {
            [list]: { date: "2026-01-01", [field]: { nodes, pageInfo } },
          },
        }),
      ),
    );
    vi.stubGlobal("fetch", fetch);
    const result = await getDashboardPage<{ id?: string; type?: SectorType }>(
      list,
      ["US"],
      period,
      "cursor",
    );
    const body = JSON.parse(fetch.mock.calls[0][1].body);
    expect(body.query).toContain(`${field}(first: $first, after: $after)`);
    expect(body.variables).toEqual({
      first: 10,
      after: "cursor",
      countries: ["US"],
      period: period ?? "",
      indices: list === "indices",
      news: list === "topNews",
      sectors: list === "sectorPerformance",
      gainers: list === "topGainers",
      losers: list === "topLosers",
      topIndustries: list === "topIndustries",
      worstIndustries: list === "worstIndustries",
    });
    expect(result.pageInfo).toEqual(pageInfo);
    expect(result.date).toBe("2026-01-01");
    if (list !== "indices" && list !== "topNews")
      expect(result.nodes[0].type).toBe(SectorType.BasicMaterials);
  },
);

it("propagates GraphQL errors", async () => {
  vi.stubGlobal(
    "fetch",
    vi
      .fn()
      .mockResolvedValue(
        new Response(JSON.stringify({ errors: [{ message: "unavailable" }] })),
      ),
  );
  await expect(
    getDashboardPage("indices", [], undefined, null),
  ).rejects.toThrow("unavailable");
});
