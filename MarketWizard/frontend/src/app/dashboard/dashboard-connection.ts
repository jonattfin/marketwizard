import {
  DashboardPageDocument,
  type DashboardPageQuery,
  SectorType as GraphSectorType,
} from "@/gql/generated";
import { normalizeSector } from "@/shared/api-data";
import { apolloClient } from "@/shared/apollo-client";

export type DashboardConnection<T> = {
  nodes: T[];
  pageInfo: { hasNextPage: boolean; endCursor: string | null };
  date?: string | null;
};

export type DashboardList =
  | "indices"
  | "topNews"
  | "sectorPerformance"
  | "topGainers"
  | "topLosers"
  | "topIndustries"
  | "worstIndustries";

type DashboardPage = {
  date?: string | null;
  connection?: {
    nodes?: unknown[] | null;
    pageInfo: { hasNextPage: boolean; endCursor?: string | null };
  } | null;
};

function isGraphSectorType(value: unknown): value is GraphSectorType {
  return Object.values(GraphSectorType).some((sector) => sector === value);
}

export function getDashboardPageData<T>(
  data: DashboardPageQuery | undefined,
  list: DashboardList,
): DashboardConnection<T> | undefined {
  let page: DashboardPage | undefined;
  switch (list) {
    case "indices":
      page = data?.indices
        ? {
            date: data.indices.date,
            connection: data.indices.indicesConnection,
          }
        : undefined;
      break;
    case "topNews":
      page = data?.topNews
        ? { date: data.topNews.date, connection: data.topNews.newsConnection }
        : undefined;
      break;
    case "sectorPerformance":
      page = data?.sectorPerformance
        ? {
            date: data.sectorPerformance.date,
            connection: data.sectorPerformance.sectorsConnection,
          }
        : undefined;
      break;
    case "topGainers":
      page = data?.topGainers
        ? {
            date: data.topGainers.date,
            connection: data.topGainers.gainersConnection,
          }
        : undefined;
      break;
    case "topLosers":
      page = data?.topLosers
        ? {
            date: data.topLosers.date,
            connection: data.topLosers.losersConnection,
          }
        : undefined;
      break;
    case "topIndustries":
      page = data?.topIndustries
        ? {
            date: data.topIndustries.date,
            connection: data.topIndustries.topIndustriesConnection,
          }
        : undefined;
      break;
    case "worstIndustries":
      page = data?.worstIndustries
        ? {
            date: data.worstIndustries.date,
            connection: data.worstIndustries.worstIndustriesConnection,
          }
        : undefined;
      break;
  }

  const connection = page?.connection;
  if (!connection) return undefined;
  const nodes = connection.nodes ?? [];
  const normalizedNodes =
    list === "indices" || list === "topNews"
      ? nodes
      : nodes.map((node) => {
          if (typeof node !== "object" || node === null || !("type" in node))
            throw new Error(
              "GraphQL response contained a sector without a type.",
            );
          if (!isGraphSectorType(node.type))
            throw new Error(
              "GraphQL response contained a sector with an invalid type.",
            );
          return {
            ...node,
            type: normalizeSector(node.type),
          };
        });

  return {
    date: page?.date,
    nodes: normalizedNodes as T[],
    pageInfo: {
      hasNextPage: connection.pageInfo.hasNextPage,
      endCursor: connection.pageInfo.endCursor ?? null,
    },
  };
}

export async function getDashboardPage<T>(
  list: DashboardList,
  countries: string[],
  period: string | undefined,
  after: string | null,
): Promise<DashboardConnection<T>> {
  const { data } = await apolloClient.query({
    query: DashboardPageDocument,
    variables: {
      first: 10,
      after,
      countries,
      period: period ?? "",
      indices: list === "indices",
      news: list === "topNews",
      sectors: list === "sectorPerformance",
      gainers: list === "topGainers",
      losers: list === "topLosers",
      topIndustries: list === "topIndustries",
      worstIndustries: list === "worstIndustries",
    },
    fetchPolicy: "no-cache",
  });
  const page = getDashboardPageData<T>(data, list);
  if (!page) throw new Error(`GraphQL response did not contain ${list}.`);
  return page;
}
