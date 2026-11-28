import { describe, expect, it } from "vitest";
import { paginate } from "./pagination";

describe("client-side pagination", () => {
  it("returns the selected page and clamps pages after the list shrinks", () => {
    expect(paginate([1, 2, 3, 4, 5, 6], 2, 5)).toEqual({ currentPage: 2, items: [6] });
    expect(paginate([1, 2], 2, 5)).toEqual({ currentPage: 1, items: [1, 2] });
    expect(paginate([], 2, 5)).toEqual({ currentPage: 1, items: [] });
  });

  it("limits pages to ten items and exposes the remainder", () => {
    const values = Array.from({ length: 21 }, (_, index) => index);
    expect(paginate(values, 1, 10).items).toEqual(values.slice(0, 10));
    expect(paginate(values, 2, 10).items).toEqual(values.slice(10, 20));
    expect(paginate(values, 3, 10).items).toEqual([20]);
  });
});