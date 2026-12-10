import { afterEach, describe, expect, it, vi } from "vitest";
import { GET } from "./route";

const originalApiToken = process.env.TIINGO_API_TOKEN;

afterEach(() => {
  if (originalApiToken === undefined) {
    delete process.env.TIINGO_API_TOKEN;
  } else {
    process.env.TIINGO_API_TOKEN = originalApiToken;
  }
  vi.unstubAllGlobals();
});

describe("portfolio history endpoint", () => {
  it("returns an unavailable response when the provider fails", async () => {
    process.env.TIINGO_API_TOKEN = "test-token";
    vi.stubGlobal(
      "fetch",
      vi.fn().mockResolvedValue(new Response(null, { status: 500 })),
    );

    const response = await GET(
      new Request("http://localhost/api/portfolio-history?tickers=VTI"),
    );

    expect(response.status).toBe(502);
    await expect(response.json()).resolves.toEqual({
      error: "Historical prices could not be loaded from Tiingo.",
    });
  });

  it("rejects malformed or oversized ticker lists before calling Tiingo", async () => {
    const fetch = vi.fn();
    vi.stubGlobal("fetch", fetch);

    const response = await GET(
      new Request(
        "http://localhost/api/portfolio-history?tickers=VTI,%3Cscript%3E",
      ),
    );

    expect(response.status).toBe(400);
    expect(fetch).not.toHaveBeenCalled();
  });
});