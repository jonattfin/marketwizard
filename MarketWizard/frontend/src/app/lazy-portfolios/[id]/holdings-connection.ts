import { LazyPortfolioHoldingsDocument } from "@/gql/generated";
import { normalizeLazyItemType } from "@/shared/api-data";
import { apolloClient } from "@/shared/apollo-client";
import type { LazyPortfolioItemType } from "../../../shared/types";

export type HoldingsConnection = {
  totalCount: number;
  nodes: LazyPortfolioItemType[];
  pageInfo: { hasNextPage: boolean; endCursor: string | null };
};

export async function getHoldingsConnection(
  id: number,
  first: number,
  after: string | null,
) {
  const { data } = await apolloClient.query({
    query: LazyPortfolioHoldingsDocument,
    variables: { id, first, after },
    fetchPolicy: "no-cache",
  });
  if (!data) throw new Error("GraphQL response contained no data.");
  const connection = data.lazyPortfolioById?.holdingsConnection;
  if (!connection) throw new Error("Portfolio not found.");
  return {
    ...connection,
    nodes: (connection.nodes ?? []).map(
      (item): LazyPortfolioItemType => ({
        ...item,
        type: normalizeLazyItemType(item.type),
      }),
    ),
  };
}
