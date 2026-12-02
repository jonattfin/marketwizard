import { graphqlRequest } from "@/shared/graphql";
import type { LazyPortfolioType } from "@/shared/types";

type GraphPortfolio = Omit<LazyPortfolioType, "1d" | "items"> & {
  oneDay: number;
  items: (Omit<LazyPortfolioType["items"][number], "type"> & { type: string })[];
};

export async function getLazyPortfolioConnection(first: number, after: string | null) {
  const { lazyPortfolioConnection } = await graphqlRequest<{
    lazyPortfolioConnection: {
      totalCount: number;
      nodes: GraphPortfolio[];
      pageInfo: { hasNextPage: boolean; endCursor: string | null };
    };
  }>(`query LazyPortfolioConnection($first: Int!, $after: String) {
    lazyPortfolioConnection(first: $first, after: $after) {
      totalCount
      nodes { id name description oneDay ytd dividendYield performanceRank maxDrawdown expenseRatio sharpeRatio items { id weight ticker name themes type } }
      pageInfo { hasNextPage endCursor }
    }
  }`, { first, after });
  return {
    ...lazyPortfolioConnection,
    nodes: lazyPortfolioConnection.nodes.map((portfolio): LazyPortfolioType => ({
      ...portfolio,
      "1d": portfolio.oneDay,
      items: portfolio.items.map((item) => ({
        ...item,
        type: item.type.toLowerCase() as "s" | "c" | "f",
      })),
    })),
  };
}