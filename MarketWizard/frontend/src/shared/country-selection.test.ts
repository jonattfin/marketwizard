import { describe, expect, it } from "vitest";
import { updateCountries } from "./country-selection";

describe("country selection", () => {
  it("keeps at least one country and ignores duplicate selections", () => {
    expect(updateCountries(["USA"], "USA", false)).toEqual(["USA"]);
    expect(updateCountries(["USA"], "USA", true)).toEqual(["USA"]);
    expect(updateCountries(["USA"], "JPN", true)).toEqual(["USA", "JPN"]);
    expect(updateCountries(["USA", "JPN"], "USA", false)).toEqual(["JPN"]);
  });
});