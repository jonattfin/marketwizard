import { afterEach, describe, expect, it, vi } from "vitest";
import { POST } from "./route";

afterEach(() => {
  vi.unstubAllEnvs();
  vi.unstubAllGlobals();
});

describe("GraphQL proxy route", () => {
  it("forwards GraphQL requests and authentication headers to the backend", async () => {
    vi.stubEnv("SERVER_HTTP", "http://backend.test");
    const fetch = vi
      .fn()
      .mockResolvedValue(
        new Response(
          JSON.stringify({ data: { session: { authenticated: true } } }),
        ),
      );
    vi.stubGlobal("fetch", fetch);
    const request = new Request("http://localhost/api/graphql", {
      method: "POST",
      headers: {
        "content-type": "application/json",
        cookie: "session=abc",
        authorization: "Bearer token",
      },
      body: JSON.stringify({ query: "{ session { authenticated } }" }),
    });

    const response = await POST(request);
    const [url, options] = fetch.mock.calls[0];

    expect(url.toString()).toBe("http://backend.test/graphql");
    expect(options.headers.get("cookie")).toBe("session=abc");
    expect(options.headers.get("authorization")).toBe("Bearer token");
    expect(JSON.parse(options.body).query).toContain("session");
    expect(response.status).toBe(200);
  });
});
