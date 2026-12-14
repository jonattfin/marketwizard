"use client";

import type { ApolloClient } from "@apollo/client";
import { useApolloClient } from "@apollo/client/react";
import { print } from "graphql";
import { createClient } from "graphql-ws";
import { useEffect } from "react";
import {
  MarketDataUpdatedDocument,
  type MarketDataUpdatedSubscription,
} from "@/gql/generated";
import { isMockModeEnabled } from "@/lib/msw-provider";

const queryOperationNames: Record<string, string[]> = {
  indices: ["Indices", "DashboardPage"],
  topNews: ["TopNews", "DashboardPage"],
  sectorPerformance: ["SectorPerformance", "DashboardPage"],
  mapPerformance: ["MapPerformance"],
  topIndustries: ["TopIndustries", "DashboardPage"],
  worstIndustries: ["WorstIndustries", "DashboardPage"],
  topGainers: ["TopGainers", "DashboardPage"],
  topLosers: ["TopLosers", "DashboardPage"],
};

export function subscribeToMarketData(apolloClient: ApolloClient, url: string) {
  let pendingFields = new Set<string>();
  let refreshTimer: ReturnType<typeof setTimeout> | undefined;

  const refresh = (fields: string[]) => {
    const operationNames = new Set(
      fields.flatMap((field) =>
        Object.hasOwn(queryOperationNames, field)
          ? queryOperationNames[field]
          : [],
      ),
    );
    if (operationNames.size === 0) return;

    void apolloClient
      .refetchQueries({ include: [...operationNames] })
      .catch((error: unknown) =>
        console.error("Market data refresh failed", error),
      );
  };

  const queueRefresh = (fields: string[]) => {
    fields.forEach((field) => {
      pendingFields.add(field);
    });
    if (refreshTimer) return;

    refreshTimer = setTimeout(() => {
      refreshTimer = undefined;
      refresh([...pendingFields]);
      pendingFields = new Set<string>();
    }, 1_000);
  };

  const client = createClient({
    url,
    retryAttempts: Infinity,
    on: {
      connected: () => refresh(Object.keys(queryOperationNames)),
    },
  });
  const unsubscribe = client.subscribe<MarketDataUpdatedSubscription>(
    {
      query: print(MarketDataUpdatedDocument),
    },
    {
      next: (result) => {
        if (result.data?.marketDataUpdated)
          queueRefresh(result.data.marketDataUpdated.fields);
      },
      error: (error) => console.error("Market data subscription failed", error),
      complete: () => {},
    },
  );

  return () => {
    if (refreshTimer) clearTimeout(refreshTimer);
    pendingFields.clear();
    unsubscribe();
    void client.dispose();
  };
}

export function MarketDataSubscription() {
  const apolloClient = useApolloClient();

  useEffect(() => {
    if (isMockModeEnabled()) return;

    const url =
      process.env.NEXT_PUBLIC_GRAPHQL_WS_URL ||
      `${window.location.protocol === "https:" ? "wss:" : "ws:"}//${window.location.host}/graphql`;
    return subscribeToMarketData(apolloClient, url);
  }, [apolloClient]);

  return null;
}
