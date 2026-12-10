import { graphqlRequest } from "../../shared/graphql";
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
  const result = await graphqlRequest<{ watchlistConnection: WatchlistConnection }>(
    `query WatchlistConnection($first: Int!, $after: String) {
      watchlistConnection(first: $first, after: $after) {
        nodes { id name itemsConnection(first: 1) { totalCount } }
        pageInfo { hasNextPage endCursor }
      }
    }`,
    { first, after },
  );
  return result.watchlistConnection;
}

export async function getWatchlistItemsPage(id: string, first: number, after: string | null) {
  const result = await graphqlRequest<{ watchlist: { itemsConnection: WatchlistItemsConnection } | null }>(
    `query WatchlistItems($id: UUID!, $first: Int!, $after: String) {
      watchlist(id: $id) {
        itemsConnection(first: $first, after: $after) {
          totalCount nodes { id isin name ticker themeId }
          pageInfo { hasNextPage endCursor }
        }
      }
    }`,
    { id, first, after },
  );
  if (!result.watchlist) throw new Error("Watchlist not found.");
  return result.watchlist.itemsConnection;
}