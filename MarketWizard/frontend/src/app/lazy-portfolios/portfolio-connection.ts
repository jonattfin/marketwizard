import { LazyPortfolioConnectionDocument } from "@/gql/generated";
import { normalizePortfolio } from "@/shared/api-data";
import { apolloClient } from "@/shared/apollo-client";

export async function getLazyPortfolioConnection(
  first: number,
  after: string | null,
) {
  const { data } = await apolloClient.query({
    query: LazyPortfolioConnectionDocument,
    variables: { first, after },
    fetchPolicy: "no-cache",
  });
  if (!data) throw new Error("GraphQL response contained no data.");
  const connection = data.lazyPortfolioConnection;
  if (!connection) throw new Error("Unable to load lazy portfolios.");
  return {
    ...connection,
    nodes: (connection.nodes ?? []).map(normalizePortfolio),
  };
}
