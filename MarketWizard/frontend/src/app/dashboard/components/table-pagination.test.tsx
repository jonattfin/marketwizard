import { describe, expect, it } from "vitest";
import { renderToStaticMarkup } from "react-dom/server";
import { dashboardPageSize, useDashboardPagination } from "./table-pagination";
import { paginate } from "../../../shared/pagination";

describe("dashboard pagination", () => {
  it("renders at most ten items on the initial page", () => {
    const values = Array.from({ length: 21 }, (_, index) => index + 1);
    function List() {
      const { items, count } = useDashboardPagination(values);
      return <div data-count={count}>{items.join(",")}</div>;
    }
    expect(dashboardPageSize).toBe(10);
    expect(renderToStaticMarkup(<List />)).toBe(
      '<div data-count="21">1,2,3,4,5,6,7,8,9,10</div>',
    );
    expect(paginate(values, 3, dashboardPageSize).items).toEqual([21]);
    expect(paginate(values.slice(0, 5), 3, dashboardPageSize).currentPage).toBe(
      1,
    );
  });
});
