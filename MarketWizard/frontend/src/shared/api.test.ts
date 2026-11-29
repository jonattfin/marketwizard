import { afterEach, describe, expect, it, vi } from "vitest";
import { apiRequest } from "./api";

afterEach(() => vi.unstubAllGlobals());

describe("apiRequest", () => {
  it("sends JSON requests with same-origin credentials", async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValue(
        new Response(JSON.stringify({ id: "list-1" }), { status: 201 }),
      );
    vi.stubGlobal("fetch", fetchMock);

    const result = await apiRequest<{ id: string }>("/api/watchlists", {
      method: "POST",
      body: JSON.stringify({ name: "My ETFs" }),
    });

    expect(result.id).toBe("list-1");
    const [url, options] = fetchMock.mock.calls[0];
    expect(url).toBe("/api/watchlists");
    expect(options.credentials).toBe("same-origin");
    expect(options.headers.get("Content-Type")).toBe("application/json");
  });

  it("surfaces server errors and accepts empty successful responses", async () => {
    const fetchMock = vi
      .fn()
      .mockResolvedValueOnce(
        new Response(JSON.stringify({ error: "Sign in required" }), {
          status: 401,
        }),
      )
      .mockResolvedValueOnce(new Response(null, { status: 204 }));
    vi.stubGlobal("fetch", fetchMock);

    await expect(apiRequest("/api/watchlists")).rejects.toThrow(
      "Sign in required",
    );
    await expect(
      apiRequest("/api/auth/logout", { method: "POST" }),
    ).resolves.toBeUndefined();
  });
});
