import { afterEach, expect, it, vi } from "vitest";
import { getThemeDetail, getThemeFunds } from "./funds-graphql";

afterEach(() => vi.unstubAllGlobals());

it("requests metadata without the full fund list and forwards connection variables", async () => {
  const fetchMock = vi.fn()
    .mockResolvedValueOnce({ ok: true, json: async () => ({ data: { etfById: { name: "Theme" } } }) })
    .mockResolvedValueOnce({ ok: true, json: async () => ({ data: { etfThemeFunds: { totalCount: 0, nodes: [], pageInfo: { hasNextPage: false, endCursor: null } } } }) });
  vi.stubGlobal("fetch", fetchMock);
  expect(await getThemeDetail("theme")).toEqual({ name: "Theme" });
  expect(await getThemeFunds("theme", 10, "cursor", "ireland")).toMatchObject({ totalCount: 0 });
  const detail = JSON.parse(fetchMock.mock.calls[0][1].body);
  const funds = JSON.parse(fetchMock.mock.calls[1][1].body);
  expect(detail.query).not.toContain("items");
  expect(funds.query).toContain("etfThemeFunds");
  expect(funds.variables).toEqual({ id: "theme", first: 10, after: "cursor", search: "ireland" });
});