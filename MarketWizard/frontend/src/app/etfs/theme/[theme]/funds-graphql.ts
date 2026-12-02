import { graphqlRequest } from "../../../../shared/graphql";
import type { EtfByIdItemType, EtfThemeByIdType } from "@/shared/types";

const themeQuery = `query EtfThemeDetail($id: String!) { etfById(id: $id) { name imageUrl description } }`;
const fundsQuery = `query EtfThemeFunds($id: String!, $first: Int!, $after: String, $search: String) { etfThemeFunds(id: $id, first: $first, after: $after, search: $search) { totalCount nodes { isin name fundSize ter useOfProfits fundDomicile replicationMethod } pageInfo { hasNextPage endCursor } } }`;

export async function getThemeDetail(id: string) {
  return (await graphqlRequest<{ etfById: Omit<EtfThemeByIdType, "items"> | null }>(themeQuery, { id })).etfById;
}

export async function getThemeFunds(id: string, first: number, after: string | null, search: string) {
  return (await graphqlRequest<{ etfThemeFunds: { totalCount: number; nodes: EtfByIdItemType[]; pageInfo: { hasNextPage: boolean; endCursor: string | null } } }>(fundsQuery, { id, first, after, search })).etfThemeFunds;
}