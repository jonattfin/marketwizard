import { graphqlRequest } from "../../shared/graphql";
import type { WatchListType } from "../../shared/types";

export type WatchlistConnection = {
  nodes: WatchListType[];
  pageInfo: { hasNextPage: boolean; endCursor: string | null };
};

export async function getWatchlistPage(first: number, after: string | null) {
  const result = await graphqlRequest<{ watchlistConnection: WatchlistConnection }>(
    `query WatchlistConnection($first: Int!, $after: String) {
      watchlistConnection(first: $first, after: $after) {
        nodes { id name items { id isin name ticker themeId } }
        pageInfo { hasNextPage endCursor }
      }
    }`,
    { first, after },
  );
  return result.watchlistConnection;
}