import { describe, expect, it } from "vitest";
import { filterFunds, filterThemes } from "./discovery";

describe("ETF discovery", () => {
  const themes = [
    { id: 1, name: "World ETFs", theme: "world" },
    { id: 2, name: "Defense ETFs", theme: "defense" },
  ];
  const funds = [
    {
      isin: 123,
      name: "Global Fund",
      fundSize: 100,
      ter: 0.5,
      useOfProfits: "Accumulating",
      fundDomicile: "Ireland",
      replicationMethod: "Physical",
    },
  ];

  it("searches all theme names and identifiers case-insensitively", () => {
    expect(filterThemes(themes, " DEFENSE ")).toEqual([themes[1]]);
    expect(filterThemes(themes, "")).toEqual(themes);
    expect(filterThemes(themes, "missing")).toEqual([]);
  });

  it("searches fund names, identifiers and attributes", () => {
    for (const term of [
      "GLOBAL",
      "123",
      "ireland",
      "accumulating",
      "physical",
    ]) {
      expect(filterFunds(funds, term)).toEqual(funds);
    }
    expect(filterFunds(funds, "missing")).toEqual([]);
  });
});
