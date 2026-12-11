import type { ApolloClient } from "@apollo/client";
import { createClient } from "graphql-ws";
import { describe, expect, it, vi } from "vitest";
import { subscribeToMarketData } from "./market-data-subscription";

vi.mock("graphql-ws", () => ({ createClient: vi.fn() }));

describe("market data subscription", () => {
  it("refetches affected Apollo operations, catches up on reconnect, and cleans up", () => {
    vi.useFakeTimers();
    const unsubscribe = vi.fn();
    const dispose = vi.fn();
    const subscribe = vi.fn().mockReturnValue(unsubscribe);
    vi.mocked(createClient).mockReturnValue({ subscribe, dispose } as never);
    const refetchQueries = vi.fn().mockResolvedValue({});
    const apolloClient = { refetchQueries } as unknown as ApolloClient;

    const stop = subscribeToMarketData(apolloClient, "ws://localhost/graphql");
    const options = vi.mocked(createClient).mock.calls.at(-1)?.[0];
    expect(options?.url).toBe("ws://localhost/graphql");
    expect(subscribe.mock.calls[0][0].query).toContain("marketDataUpdated {");
    const sink = subscribe.mock.calls[0][1];
    sink.next({
      data: {
        marketDataUpdated: {
          fields: [
            "indices",
            "topNews",
            "sectorPerformance",
            "mapPerformance",
            "topIndustries",
            "worstIndustries",
            "topGainers",
            "topLosers",
            "topNews",
            "unknown",
          ],
        },
      },
    });
    expect(refetchQueries).not.toHaveBeenCalled();
    vi.advanceTimersByTime(1_000);
    expect(refetchQueries).toHaveBeenCalledWith({
      include: [
        "Indices",
        "DashboardPage",
        "TopNews",
        "SectorPerformance",
        "MapPerformance",
        "TopIndustries",
        "WorstIndustries",
        "TopGainers",
        "TopLosers",
      ],
    });

    options?.on?.connected?.({} as never, undefined, false);
    expect(refetchQueries).toHaveBeenCalledTimes(2);
    stop();
    expect(unsubscribe).toHaveBeenCalledOnce();
    expect(dispose).toHaveBeenCalledOnce();
    vi.useRealTimers();
  });

  it("ignores unknown or empty notifications and reports subscription errors", () => {
    const subscribe = vi.fn().mockReturnValue(vi.fn());
    vi.mocked(createClient).mockReturnValue({
      subscribe,
      dispose: vi.fn(),
    } as never);
    const refetchQueries = vi.fn().mockResolvedValue({});
    const apolloClient = { refetchQueries } as unknown as ApolloClient;
    const errorLog = vi.spyOn(console, "error").mockImplementation(() => {});
    try {
      const stop = subscribeToMarketData(
        apolloClient,
        "ws://localhost/graphql",
      );
      const sink = subscribe.mock.calls[0][1];
      sink.next({ data: null });
      sink.next({ data: { marketDataUpdated: null } });
      sink.next({
        data: { marketDataUpdated: { fields: ["unknown", "constructor"] } },
      });
      expect(refetchQueries).not.toHaveBeenCalled();
      const error = new Error("connection failed");
      sink.error(error);
      expect(errorLog).toHaveBeenCalledWith(
        "Market data subscription failed",
        error,
      );
      stop();
    } finally {
      errorLog.mockRestore();
    }
  });
});
