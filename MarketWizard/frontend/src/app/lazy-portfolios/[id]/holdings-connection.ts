import { graphqlRequest } from "../../../shared/graphql";
import type { LazyPortfolioItemType } from "../../../shared/types";

export type HoldingsConnection = {
  totalCount: number;
  nodes: LazyPortfolioItemType[];
  pageInfo: { hasNextPage: boolean; endCursor: string | null };
};

export async function getHoldingsConnection(id: number, first: number, after: string | null) {
  const { lazyPortfolioById } = await graphqlRequest<{
    lazyPortfolioById: { holdingsConnection: Omit<HoldingsConnection, "nodes"> & {
      nodes: (Omit<LazyPortfolioItemType, "type"> & { type: string })[];
    } } | null;
  }>(`query LazyPortfolioHoldings($id: Int!, $first: Int!, $after: String) {
    lazyPortfolioById(id: $id) {
      holdingsConnection(first: $first, after: $after) {
        totalCount
        nodes { id weight ticker name themes type }
        pageInfo { hasNextPage endCursor }
      }
    }
  }`, { id, first, after });
  if (!lazyPortfolioById) throw new Error("Portfolio not found.");
  const connection = lazyPortfolioById.holdingsConnection;
  return { ...connection, nodes: connection.nodes.map((item) => ({
    ...item, type: item.type.toLowerCase() as LazyPortfolioItemType["type"],
  })) };
}