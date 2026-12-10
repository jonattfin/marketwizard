import { graphqlRequest } from "../../shared/graphql";
import { SectorType } from "../../shared/types";

export type DashboardConnection<T> = {
  nodes: T[];
  pageInfo: { hasNextPage: boolean; endCursor: string | null };
};

const fields = {
  indices: [
    "indicesConnection",
    "id name countryCode regularMarketChangePercent regularMarketPrice",
  ],
  topNews: [
    "newsConnection",
    "id text date sentiment country source description url",
  ],
  sectorPerformance: ["sectorsConnection", "type change country"],
  topGainers: ["gainersConnection", "type change country"],
  topLosers: ["losersConnection", "type change country"],
  topIndustries: ["topIndustriesConnection", "type change country"],
  worstIndustries: ["worstIndustriesConnection", "type change country"],
} as const;

export type DashboardList = keyof typeof fields;

const sectors: Record<string, SectorType> = {
  BASIC_MATERIALS: SectorType.BasicMaterials,
  TELECOM: SectorType.Telecom,
  CONSUMER_GOODS: SectorType.ConsumerGoods,
  CUSTOMER_STAPLES: SectorType.CustomerStaples,
  CONSUMER_SERVICES: SectorType.ConsumerServices,
  ENERGY: SectorType.Energy,
  FINANCIALS: SectorType.Financials,
  HEALTH_CARE: SectorType.HealthCare,
  INDUSTRIALS: SectorType.Industrials,
  MATERIALS: SectorType.Materials,
  UTILITIES: SectorType.Utilities,
  TECHNOLOGY: SectorType.Technology,
};

export async function getDashboardPage<T>(
  list: DashboardList,
  countries: string[],
  period: string | undefined,
  after: string | null,
) {
  const [connection, selection] = fields[list];
  const hasCountries = list !== "indices";
  const hasPeriod = period !== undefined;
  const query = `query DashboardPage($first: Int!, $after: String${hasCountries ? ", $countries: [String!]!" : ""}${hasPeriod ? ", $period: String!" : ""}) {
    ${list}${hasCountries ? `(countries: $countries${hasPeriod ? ", period: $period" : ""})` : ""} {
      date ${connection}(first: $first, after: $after) {
        nodes { ${selection} } pageInfo { hasNextPage endCursor }
      }
    }
  }`;
  const result = await graphqlRequest<
    Record<string, { date: Date; [key: string]: Date | DashboardConnection<T> }>
  >(query, {
    first: 10,
    after,
    ...(hasCountries ? { countries } : {}),
    ...(hasPeriod ? { period } : {}),
  });
  const snapshot = result[list];
  const page = snapshot[connection] as DashboardConnection<T>;
  const nodes =
    list !== "indices" && list !== "topNews"
      ? page.nodes.map((node) => {
          const item = node as T & { type: string };
          return { ...item, type: sectors[item.type] ?? item.type };
        })
      : page.nodes;
  return { date: snapshot.date, ...page, nodes };
}
