import { EtfThemeDetailDocument, EtfThemeFundsDocument } from "@/gql/generated";
import { apolloClient } from "@/shared/apollo-client";

export async function getThemeDetail(id: string) {
  const { data } = await apolloClient.query({
    query: EtfThemeDetailDocument,
    variables: { id },
    fetchPolicy: "no-cache",
  });
  if (!data) throw new Error("GraphQL response contained no data.");
  return data.etfById;
}

export async function getThemeFunds(
  id: string,
  first: number,
  after: string | null,
  search: string,
) {
  const { data } = await apolloClient.query({
    query: EtfThemeFundsDocument,
    variables: { id, first, after, search },
    fetchPolicy: "no-cache",
  });
  if (!data?.etfThemeFunds) throw new Error("Unable to load ETF funds.");
  return {
    ...data.etfThemeFunds,
    nodes: data.etfThemeFunds.nodes ?? [],
  };
}
