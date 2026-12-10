import { describe, expect, it } from "vitest";
import {
  calculateCorrelationMatrix,
  calculateHoldingReturns,
  calculatePortfolioGrowth,
  type HistoricalPrice,
} from "./portfolio-history";

const holdings = [
  { ticker: "AAA", weight: 50 },
  { ticker: "BBB", weight: 50 },
];

const priceHistory = (values: [string, number][]): HistoricalPrice[] =>
  values.map(([date, adjClose]) => ({ date, adjClose }));

describe("portfolio historical performance", () => {
  it("calculates weighted daily growth and rebalances at the start of a new year", () => {
    const growth = calculatePortfolioGrowth(holdings, {
      AAA: priceHistory([
        ["2024-12-30", 100],
        ["2024-12-31", 200],
        ["2025-01-02", 220],
      ]),
      BBB: priceHistory([
        ["2024-12-30", 100],
        ["2024-12-31", 100],
        ["2025-01-02", 100],
      ]),
    });

    expect(growth).toEqual([
      { date: "2024-12-30", value: 100 },
      { date: "2024-12-31", value: 150 },
      { date: "2025-01-02", value: 157.5 },
    ]);
  });

  it("uses only shared dates and returns no series without enough overlap", () => {
    const growth = calculatePortfolioGrowth(holdings, {
      AAA: priceHistory([
        ["2024-01-01", 100],
        ["2024-01-02", 110],
      ]),
      BBB: priceHistory([
        ["2024-01-02", 100],
        ["2024-01-03", 110],
      ]),
    });

    expect(growth).toEqual([]);
  });

  it("leaves return periods unavailable when the requested history is missing", () => {
    const returns = calculateHoldingReturns(
      [{ ticker: "AAA", weight: 100 }],
      {
        AAA: priceHistory([
          ["2025-12-30", 100],
          ["2025-12-31", 110],
        ]),
      },
      "2025-12-31",
    );

    expect(returns).toEqual([
      {
        ticker: "AAA",
        ytd: null,
        "1m": null,
        "6m": null,
        "1y": null,
        "5y": null,
      },
    ]);
  });

  it("calculates YTD and trailing returns from adjusted closes", () => {
    const returns = calculateHoldingReturns(
      [{ ticker: "AAA", weight: 100 }],
      {
        AAA: priceHistory([
          ["2024-12-30", 100],
          ["2024-12-31", 101],
          ["2025-05-30", 200],
          ["2025-06-30", 220],
        ]),
      },
      "2025-06-30",
    );

    expect(returns[0].ytd).toBeCloseTo(220 / 101 - 1);
    expect(returns[0]["1m"]).toBeCloseTo(0.1);
    expect(returns[0]["6m"]).toBeCloseTo(1.2);
    expect(returns[0]["1y"]).toBeNull();
    expect(returns[0]["5y"]).toBeNull();
  });

  it("anchors return periods to each holding's latest available price", () => {
    const returns = calculateHoldingReturns(
      [{ ticker: "AAA", weight: 100 }],
      {
        AAA: priceHistory([
          ["2023-12-29", 100],
          ["2024-01-02", 110],
        ]),
      },
    );

    expect(returns[0].ytd).toBeCloseTo(0.1);
  });

  it("calculates correlations from aligned actual returns", () => {
    const correlations = calculateCorrelationMatrix(holdings, {
      AAA: priceHistory([
        ["2024-01-01", 100],
        ["2024-01-02", 110],
        ["2024-01-03", 99],
        ["2024-01-04", 108.9],
      ]),
      BBB: priceHistory([
        ["2024-01-01", 50],
        ["2024-01-02", 55],
        ["2024-01-03", 49.5],
        ["2024-01-04", 54.45],
      ]),
    });

    expect(correlations[0].data[1].y).toBeCloseTo(1);
  });
});