import {
  WatchlistConnectionDocument,
  WatchlistItemsDocument,
} from "@/gql/generated";
import { apolloClient } from "@/shared/apollo-client";
import type { WatchlistItemType } from "../../shared/types";

export type WatchlistSummary = {
  id: string;
  name: string;
  itemsConnection: { totalCount: number };
};

export type WatchlistItemsConnection = {
  nodes: WatchlistItemType[];
  totalCount: number;
  pageInfo: { hasNextPage: boolean; endCursor: string | null };
};

export type WatchlistConnection = {
  nodes: WatchlistSummary[];
  pageInfo: { hasNextPage: boolean; endCursor: string | null };
};

export async function getWatchlistPage(first: number, after: string | null) {
  const { data } = await apolloClient.query({
    query: WatchlistConnectionDocument,
    variables: { first, after },
    fetchPolicy: "no-cache",
  });
  if (!data) throw new Error("GraphQL response contained no data.");
  const connection = data.watchlistConnection;
  if (!connection) throw new Error("Unable to load watchlists.");
  return {
    nodes: (connection.nodes ?? []).map((watchlist) => ({
      ...watchlist,
      itemsConnection: watchlist.itemsConnection ?? { totalCount: 0 },
    })),
    pageInfo: connection.pageInfo,
  };
}

export async function getWatchlistItemsPage(
  id: string,
  first: number,
  after: string | null,
) {
  const { data } = await apolloClient.query({
    query: WatchlistItemsDocument,
    variables: { id, first, after },
    fetchPolicy: "no-cache",
  });
  if (!data) throw new Error("GraphQL response contained no data.");
  if (!data.watchlist?.itemsConnection) throw new Error("Watchlist not found.");
  return {
    ...data.watchlist.itemsConnection,
    nodes: data.watchlist.itemsConnection.nodes ?? [],
  };
}
