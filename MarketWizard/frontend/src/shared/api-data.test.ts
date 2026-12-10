import { describe, expect, it } from "vitest";
import {
  LazyItemType as GraphLazyItemType,
  SectorType as GraphSectorType,
} from "@/gql/generated";
import {
  normalizeLazyItemType,
  normalizePortfolio,
  normalizeSector,
} from "./api-data";
import { SectorType } from "./types";

describe("GraphQL response mappings", () => {
  it("maps generated sector enums to display labels", () => {
    expect(normalizeSector(GraphSectorType.BasicMaterials)).toBe(
      SectorType.BasicMaterials,
    );
    expect(normalizeSector(GraphSectorType.Technology)).toBe(
      SectorType.Technology,
    );
  });

  it("maps portfolio enums and the one-day field to app types", () => {
    expect(normalizeLazyItemType(GraphLazyItemType.S)).toBe("s");
    expect(
      normalizePortfolio({
        id: 1,
        name: "Portfolio",
        description: null,
        oneDay: 3,
        ytd: 4,
        dividendYield: 5,
        performanceRank: 6,
        maxDrawdown: 7,
        expenseRatio: 8,
        sharpeRatio: 9,
        items: [
          {
            id: 2,
            weight: 0.5,
            ticker: "ETF",
            name: "ETF name",
            themes: "themes",
            type: GraphLazyItemType.F,
          },
        ],
      }),
    ).toMatchObject({
      "1d": 3,
      description: undefined,
      items: [{ type: "f" }],
    });
  });
});
