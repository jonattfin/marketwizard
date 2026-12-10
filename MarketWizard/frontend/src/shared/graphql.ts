import { gql } from "@apollo/client";
import type { OperationDefinitionNode } from "graphql";
import { apolloClient } from "./apollo-client";
import {
  type EtfThemeByIdType,
  type EtfThemeType,
  type IndicePerformanceDataType,
  type LazyPortfolioType,
  type PersonalPortfolioType,
  type PortfolioEtfPurchaseType,
  type SectorPerformanceDataType,
  SectorType,
  type SentimentSnapshotType,
  type SessionType,
  type TopNewsDataType,
  type TreeMapType,
  type WatchListType,
  type WatchlistItemType,
} from "./types";

export async function graphqlRequest<T>(
  query: string,
  variables?: Record<string, unknown>,
): Promise<T> {
  const document = gql(query);
  const operation = document.definitions.find(
    (definition): definition is OperationDefinitionNode =>
      definition.kind === "OperationDefinition",
  );
  if (!operation) throw new Error("GraphQL document contains no operation");
  if (operation.operation === "subscription") {
    throw new Error("GraphQL subscriptions must use the WebSocket client");
  }

  if (operation.operation === "mutation") {
    const result = await apolloClient.mutate<T, Record<string, unknown>>({
      mutation: document,
      variables,
    });
    if (!result.data) throw new Error("GraphQL response contained no data");
    return result.data;
  }

  const result = await apolloClient.query<T, Record<string, unknown>>({
    query: document,
    variables,
    fetchPolicy: "no-cache",
  });
  if (!result.data) throw new Error("GraphQL response contained no data");
  return result.data;
}

async function query<T>(
  document: ReturnType<typeof gql>,
  variables?: Record<string, unknown>,
): Promise<T> {
  const result = await apolloClient.query<T, Record<string, unknown>>({
    query: document,
    variables,
    fetchPolicy: "no-cache",
  });
  if (!result.data) throw new Error("GraphQL response contained no data");
  return result.data;
}

const indicesQuery = gql`query Indices { indices { date items { id name countryCode regularMarketChangePercent regularMarketPrice } } }`;
const sentimentQuery = gql`query Sentiment { sentiment { date score rating history { date value rating } indicators { key name value rating history { date value rating } } } }`;
const newsQuery = gql`query TopNews($countries: [String!]!) { topNews(countries: $countries) { date items { id text date sentiment country source description url } } }`;
const gainersQuery = gql`query TopGainers($countries: [String!]!, $period: String!) { topGainers(countries: $countries, period: $period) { date items { type change country } } }`;
const losersQuery = gql`query TopLosers($countries: [String!]!, $period: String!) { topLosers(countries: $countries, period: $period) { date items { type change country } } }`;
const industriesQuery = gql`query TopIndustries($countries: [String!]!, $period: String!) { topIndustries(countries: $countries, period: $period) { date items { type change country } } }`;
const worstIndustriesQuery = gql`query WorstIndustries($countries: [String!]!, $period: String!) { worstIndustries(countries: $countries, period: $period) { date items { type change country } } }`;
const sectorQuery = gql`query SectorPerformance($countries: [String!]!) { sectorPerformance(countries: $countries) { date items { type change country } } }`;
const mapQuery = gql`query MapPerformance { mapPerformance { sector companies { company change } } }`;
const portfoliosQuery = gql`query LazyPortfolios($pageNumber: Int!, $pageSize: Int!) { lazyPortfolios(pageNumber: $pageNumber, pageSize: $pageSize) { numberOfLazyPortfolios items { id name description oneDay ytd dividendYield performanceRank maxDrawdown expenseRatio sharpeRatio items { id weight ticker name themes type } } } }`;
const portfolioQuery = gql`query LazyPortfolioById($id: Int!) { lazyPortfolioById(id: $id) { id name description oneDay ytd dividendYield performanceRank maxDrawdown expenseRatio sharpeRatio items { id weight ticker name themes type } } }`;
const etfsQuery = gql`query Etfs($first: Int!, $after: String, $search: String) { etfThemes(first: $first, after: $after, search: $search) { totalCount nodes { id name theme description imageUrl } pageInfo { hasNextPage endCursor } } }`;
const etfPageQuery = gql`query EtfPage($pageNumber: Int!, $pageSize: Int!) { etfPage(pageNumber: $pageNumber, pageSize: $pageSize) { numberOfEtfThemes items { id name theme description imageUrl } } }`;
const etfQuery = gql`query EtfById($id: String!) { etfById(id: $id) { name imageUrl description items { isin name fundSize ter useOfProfits fundDomicile replicationMethod } } }`;
const sessionQuery = `query Session { session { authenticated email } }`;
const watchlistsQuery = `query Watchlists { watchlists { id name items { id isin name ticker themeId } } }`;
const personalPortfoliosQuery = `query Portfolios { portfolios { id name purchases { id isin name themeId pricePerShare shares } } }`;
const registerMutation = `mutation Register($email: String!, $password: String!) { register(email: $email, password: $password) { authenticated email } }`;
const loginMutation = `mutation Login($email: String!, $password: String!) { login(email: $email, password: $password) { authenticated email } }`;
const logoutMutation = `mutation Logout { logout }`;
const createWatchlistMutation = `mutation CreateWatchlist($name: String!) { createWatchlist(name: $name) { id name items { id isin name ticker themeId } } }`;
const updateWatchlistMutation = `mutation UpdateWatchlist($id: UUID!, $name: String!) { updateWatchlist(id: $id, name: $name) { id name items { id isin name ticker themeId } } }`;
const deleteWatchlistMutation = `mutation DeleteWatchlist($id: UUID!) { deleteWatchlist(id: $id) }`;
const addEtfToWatchlistMutation = `mutation AddEtfToWatchlist($watchlistId: UUID!, $theme: String!, $isin: Long!) { addEtfToWatchlist(watchlistId: $watchlistId, theme: $theme, isin: $isin) { id isin name ticker themeId } }`;
const removeWatchlistItemMutation = `mutation RemoveWatchlistItem($watchlistId: UUID!, $itemId: UUID!) { removeWatchlistItem(watchlistId: $watchlistId, itemId: $itemId) }`;
const createPortfolioMutation = `mutation CreatePortfolio($name: String!) { createPortfolio(name: $name) { id name purchases { id isin name themeId pricePerShare shares } } }`;
const updatePortfolioMutation = `mutation UpdatePortfolio($id: UUID!, $name: String!) { updatePortfolio(id: $id, name: $name) { id name purchases { id isin name themeId pricePerShare shares } } }`;
const deletePortfolioMutation = `mutation DeletePortfolio($id: UUID!) { deletePortfolio(id: $id) }`;
const addEtfPurchaseMutation = `mutation AddEtfPurchase($portfolioId: UUID!, $theme: String!, $isin: Long!, $pricePerShare: Decimal!, $shares: Decimal!) { addEtfPurchase(portfolioId: $portfolioId, theme: $theme, isin: $isin, pricePerShare: $pricePerShare, shares: $shares) { id isin name themeId pricePerShare shares } }`;
const removePortfolioPurchaseMutation = `mutation RemovePortfolioPurchase($portfolioId: UUID!, $purchaseId: UUID!) { removePortfolioPurchase(portfolioId: $portfolioId, purchaseId: $purchaseId) }`;

export async function getSession() {
  return (await graphqlRequest<{ session: SessionType }>(sessionQuery)).session;
}

export async function getWatchlists() {
  return (
    await graphqlRequest<{ watchlists: WatchListType[] }>(watchlistsQuery)
  ).watchlists;
}

export async function getPortfolios() {
  return (
    await graphqlRequest<{ portfolios: PersonalPortfolioType[] }>(
      personalPortfoliosQuery,
    )
  ).portfolios;
}

export async function registerAccount(email: string, password: string) {
  return (
    await graphqlRequest<{ register: SessionType }>(registerMutation, {
      email,
      password,
    })
  ).register;
}

export async function loginAccount(email: string, password: string) {
  return (
    await graphqlRequest<{ login: SessionType }>(loginMutation, {
      email,
      password,
    })
  ).login;
}

export async function logoutAccount() {
  return (await graphqlRequest<{ logout: boolean }>(logoutMutation)).logout;
}

export async function createWatchlist(name: string) {
  return (
    await graphqlRequest<{ createWatchlist: WatchListType }>(
      createWatchlistMutation,
      { name },
    )
  ).createWatchlist;
}

export async function updateWatchlist(id: string, name: string) {
  return (
    await graphqlRequest<{ updateWatchlist: WatchListType }>(
      updateWatchlistMutation,
      { id, name },
    )
  ).updateWatchlist;
}

export async function deleteWatchlist(id: string) {
  return (
    await graphqlRequest<{ deleteWatchlist: boolean }>(
      deleteWatchlistMutation,
      {
        id,
      },
    )
  ).deleteWatchlist;
}

export async function addEtfToWatchlist(
  watchlistId: string,
  theme: string,
  isin: number,
) {
  return (
    await graphqlRequest<{ addEtfToWatchlist: WatchlistItemType }>(
      addEtfToWatchlistMutation,
      { watchlistId, theme, isin },
    )
  ).addEtfToWatchlist;
}

export async function removeWatchlistItem(watchlistId: string, itemId: string) {
  return (
    await graphqlRequest<{ removeWatchlistItem: boolean }>(
      removeWatchlistItemMutation,
      { watchlistId, itemId },
    )
  ).removeWatchlistItem;
}

export async function createPortfolio(name: string) {
  return (
    await graphqlRequest<{ createPortfolio: PersonalPortfolioType }>(
      createPortfolioMutation,
      { name },
    )
  ).createPortfolio;
}

export async function updatePortfolio(id: string, name: string) {
  return (
    await graphqlRequest<{ updatePortfolio: PersonalPortfolioType }>(
      updatePortfolioMutation,
      { id, name },
    )
  ).updatePortfolio;
}

export async function deletePortfolio(id: string) {
  return (
    await graphqlRequest<{ deletePortfolio: boolean }>(
      deletePortfolioMutation,
      { id },
    )
  ).deletePortfolio;
}

export async function addEtfPurchase(
  portfolioId: string,
  theme: string,
  isin: number,
  pricePerShare: number,
  shares: number,
) {
  return (
    await graphqlRequest<{ addEtfPurchase: PortfolioEtfPurchaseType }>(
      addEtfPurchaseMutation,
      { portfolioId, theme, isin, pricePerShare, shares },
    )
  ).addEtfPurchase;
}

export async function removePortfolioPurchase(
  portfolioId: string,
  purchaseId: string,
) {
  return (
    await graphqlRequest<{ removePortfolioPurchase: boolean }>(
      removePortfolioPurchaseMutation,
      { portfolioId, purchaseId },
    )
  ).removePortfolioPurchase;
}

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

function normalizeSectors(
  data: SectorPerformanceDataType,
): SectorPerformanceDataType {
  return {
    ...data,
    items: data.items.map((item) => ({
      ...item,
      type: sectors[item.type] ?? item.type,
    })),
  };
}

type GraphPortfolio = Omit<LazyPortfolioType, "1d" | "items"> & {
  oneDay: number;
  items: (Omit<LazyPortfolioType["items"][number], "type"> & {
    type: string;
  })[];
};
function normalizePortfolio(portfolio: GraphPortfolio): LazyPortfolioType {
  return {
    ...portfolio,
    "1d": portfolio.oneDay,
    items: portfolio.items.map((item) => ({
      ...item,
      type: item.type.toLowerCase() as "s" | "c" | "f",
    })),
  };
}

export async function getIndices() {
  return (await query<{ indices: IndicePerformanceDataType }>(indicesQuery))
    .indices;
}
export async function getSentiment() {
  return (
    await query<{ sentiment: SentimentSnapshotType | null }>(sentimentQuery)
  ).sentiment;
}
export async function getTopNews(countries: string[]) {
  return (await query<{ topNews: TopNewsDataType }>(newsQuery, { countries }))
    .topNews;
}
export async function getTopGainers(countries: string[], period: string) {
  return normalizeSectors(
    (
      await query<{ topGainers: SectorPerformanceDataType }>(gainersQuery, {
        countries,
        period,
      })
    ).topGainers,
  );
}
export async function getTopLosers(countries: string[], period: string) {
  return normalizeSectors(
    (
      await query<{ topLosers: SectorPerformanceDataType }>(losersQuery, {
        countries,
        period,
      })
    ).topLosers,
  );
}
export async function getTopIndustries(countries: string[], period: string) {
  return normalizeSectors(
    (
      await query<{ topIndustries: SectorPerformanceDataType }>(
        industriesQuery,
        { countries, period },
      )
    ).topIndustries,
  );
}
export async function getWorstIndustries(countries: string[], period: string) {
  return normalizeSectors(
    (
      await query<{ worstIndustries: SectorPerformanceDataType }>(
        worstIndustriesQuery,
        { countries, period },
      )
    ).worstIndustries,
  );
}
export async function getSectorPerformance(countries: string[]) {
  return normalizeSectors(
    (
      await query<{ sectorPerformance: SectorPerformanceDataType }>(
        sectorQuery,
        { countries },
      )
    ).sectorPerformance,
  );
}
export async function getMapPerformance() {
  const data = (await query<{ mapPerformance: TreeMapType[] }>(mapQuery))
    .mapPerformance;
  return data.map((item) => ({
    ...item,
    sector: sectors[item.sector] ?? item.sector,
  }));
}
export async function getLazyPortfolios(pageNumber = 1, pageSize = 5) {
  const data = (
    await query<{
      lazyPortfolios: {
        numberOfLazyPortfolios: number;
        items: GraphPortfolio[];
      };
    }>(portfoliosQuery, { pageNumber, pageSize })
  ).lazyPortfolios;
  return { ...data, items: data.items.map(normalizePortfolio) };
}
export async function getLazyPortfolioById(id: number) {
  const data = (
    await query<{ lazyPortfolioById: GraphPortfolio | null }>(portfolioQuery, {
      id,
    })
  ).lazyPortfolioById;
  return data ? normalizePortfolio(data) : null;
}
export async function getEtfs(
  first: number,
  after: string | null,
  search: string,
) {
  return (
    await query<{
      etfThemes: {
        totalCount: number;
        nodes: EtfThemeType[];
        pageInfo: { hasNextPage: boolean; endCursor: string | null };
      };
    }>(etfsQuery, { first, after, search })
  ).etfThemes;
}
export async function getEtfPage(pageNumber = 1, pageSize = 10) {
  return (
    await query<{
      etfPage: {
        numberOfEtfThemes: number;
        items: EtfThemeType[];
      };
    }>(etfPageQuery, { pageNumber, pageSize })
  ).etfPage;
}
export async function getEtfById(id: string) {
  return (await query<{ etfById: EtfThemeByIdType | null }>(etfQuery, { id }))
    .etfById;
}
