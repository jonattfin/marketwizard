import { TypedDocumentNode as DocumentNode } from '@graphql-typed-document-node/core';
export type Maybe<T> = T | null;
export type InputMaybe<T> = Maybe<T>;
export type Exact<T extends { [key: string]: unknown }> = { [K in keyof T]: T[K] };
export type MakeOptional<T, K extends keyof T> = Omit<T, K> & { [SubKey in K]?: Maybe<T[SubKey]> };
export type MakeMaybe<T, K extends keyof T> = Omit<T, K> & { [SubKey in K]: Maybe<T[SubKey]> };
export type MakeEmpty<T extends { [key: string]: unknown }, K extends keyof T> = { [_ in K]?: never };
export type Incremental<T> = T | { [P in keyof T]?: P extends ' $fragmentName' | '__typename' ? T[P] : never };
/** All built-in and custom scalars, mapped to their actual values */
export type Scalars = {
  ID: { input: string; output: string; }
  String: { input: string; output: string; }
  Boolean: { input: boolean; output: boolean; }
  Int: { input: number; output: number; }
  Float: { input: number; output: number; }
  DateTime: { input: string; output: string; }
  Decimal: { input: number; output: number; }
  Long: { input: number; output: number; }
  UUID: { input: string; output: string; }
};

export type DashboardConnectionOfGainersDto = {
  __typename?: 'DashboardConnectionOfGainersDto';
  nodes: Array<GainersDto>;
  pageInfo: DashboardPageInfo;
};

export type DashboardConnectionOfIndicePerformanceDto = {
  __typename?: 'DashboardConnectionOfIndicePerformanceDto';
  nodes: Array<IndicePerformanceDto>;
  pageInfo: DashboardPageInfo;
};

export type DashboardConnectionOfLosersDto = {
  __typename?: 'DashboardConnectionOfLosersDto';
  nodes: Array<LosersDto>;
  pageInfo: DashboardPageInfo;
};

export type DashboardConnectionOfSectorPerformanceDto = {
  __typename?: 'DashboardConnectionOfSectorPerformanceDto';
  nodes: Array<SectorPerformanceDto>;
  pageInfo: DashboardPageInfo;
};

export type DashboardConnectionOfTopIndustriesDto = {
  __typename?: 'DashboardConnectionOfTopIndustriesDto';
  nodes: Array<TopIndustriesDto>;
  pageInfo: DashboardPageInfo;
};

export type DashboardConnectionOfTopNewsDto = {
  __typename?: 'DashboardConnectionOfTopNewsDto';
  nodes: Array<TopNewsDto>;
  pageInfo: DashboardPageInfo;
};

export type DashboardConnectionOfWorstIndustriesDto = {
  __typename?: 'DashboardConnectionOfWorstIndustriesDto';
  nodes: Array<WorstIndustriesDto>;
  pageInfo: DashboardPageInfo;
};

export type DashboardPageInfo = {
  __typename?: 'DashboardPageInfo';
  endCursor?: Maybe<Scalars['String']['output']>;
  hasNextPage: Scalars['Boolean']['output'];
};

export type EtfByIdItemDto = {
  __typename?: 'EtfByIdItemDto';
  fundDomicile: Scalars['String']['output'];
  fundSize: Scalars['Float']['output'];
  isin: Scalars['Long']['output'];
  name: Scalars['String']['output'];
  replicationMethod: Scalars['String']['output'];
  ter: Scalars['Float']['output'];
  useOfProfits: Scalars['String']['output'];
};

export type EtfThemeDetailResponse = {
  __typename?: 'EtfThemeDetailResponse';
  description?: Maybe<Scalars['String']['output']>;
  imageUrl?: Maybe<Scalars['String']['output']>;
  name?: Maybe<Scalars['String']['output']>;
};

export type EtfThemeDto = {
  __typename?: 'EtfThemeDto';
  description?: Maybe<Scalars['String']['output']>;
  id: Scalars['Int']['output'];
  imageUrl?: Maybe<Scalars['String']['output']>;
  name: Scalars['String']['output'];
  theme: Scalars['String']['output'];
};

export type EtfThemeDtoItems = {
  __typename?: 'EtfThemeDtoItems';
  items: Array<EtfThemeDto>;
  numberOfEtfThemes: Scalars['Int']['output'];
};

/** A connection to a list of items. */
export type EtfThemeFundsConnection = {
  __typename?: 'EtfThemeFundsConnection';
  /** A list of edges. */
  edges?: Maybe<Array<EtfThemeFundsEdge>>;
  /** A flattened list of the nodes. */
  nodes?: Maybe<Array<EtfByIdItemDto>>;
  /** Information to aid in pagination. */
  pageInfo: PageInfo;
  /** Identifies the total count of items in the connection. */
  totalCount: Scalars['Int']['output'];
};

/** An edge in a connection. */
export type EtfThemeFundsEdge = {
  __typename?: 'EtfThemeFundsEdge';
  /** A cursor for use in pagination. */
  cursor: Scalars['String']['output'];
  /** The item at the end of the edge. */
  node: EtfByIdItemDto;
};

/** A connection to a list of items. */
export type EtfThemesConnection = {
  __typename?: 'EtfThemesConnection';
  /** A list of edges. */
  edges?: Maybe<Array<EtfThemesEdge>>;
  /** A flattened list of the nodes. */
  nodes?: Maybe<Array<EtfThemeDto>>;
  /** Information to aid in pagination. */
  pageInfo: PageInfo;
  /** Identifies the total count of items in the connection. */
  totalCount: Scalars['Int']['output'];
};

/** An edge in a connection. */
export type EtfThemesEdge = {
  __typename?: 'EtfThemesEdge';
  /** A cursor for use in pagination. */
  cursor: Scalars['String']['output'];
  /** The item at the end of the edge. */
  node: EtfThemeDto;
};

export type GainersDataDto = {
  __typename?: 'GainersDataDto';
  date?: Maybe<Scalars['DateTime']['output']>;
  gainersConnection: DashboardConnectionOfGainersDto;
  items: Array<GainersDto>;
  pagination?: Maybe<PaginationMetadata>;
};


export type GainersDataDtoGainersConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
};

export type GainersDto = {
  __typename?: 'GainersDto';
  change: Scalars['Float']['output'];
  country: Scalars['String']['output'];
  type: SectorType;
};

export type GlobalSearchDto = {
  __typename?: 'GlobalSearchDto';
  groups: Array<SearchGroupDto>;
  query: Scalars['String']['output'];
};

/** A connection to a list of items. */
export type HoldingsConnectionConnection = {
  __typename?: 'HoldingsConnectionConnection';
  /** A list of edges. */
  edges?: Maybe<Array<HoldingsConnectionEdge>>;
  /** A flattened list of the nodes. */
  nodes?: Maybe<Array<LazyPortfolioItemDto>>;
  /** Information to aid in pagination. */
  pageInfo: PageInfo;
  /** Identifies the total count of items in the connection. */
  totalCount: Scalars['Int']['output'];
};

/** An edge in a connection. */
export type HoldingsConnectionEdge = {
  __typename?: 'HoldingsConnectionEdge';
  /** A cursor for use in pagination. */
  cursor: Scalars['String']['output'];
  /** The item at the end of the edge. */
  node: LazyPortfolioItemDto;
};

export type IndicePerformanceDataDto = {
  __typename?: 'IndicePerformanceDataDto';
  date?: Maybe<Scalars['DateTime']['output']>;
  indicesConnection: DashboardConnectionOfIndicePerformanceDto;
  items: Array<IndicePerformanceDto>;
  pagination?: Maybe<PaginationMetadata>;
};


export type IndicePerformanceDataDtoIndicesConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
};

export type IndicePerformanceDto = {
  __typename?: 'IndicePerformanceDto';
  countryCode: Scalars['String']['output'];
  id: Scalars['Int']['output'];
  name: Scalars['String']['output'];
  regularMarketChangePercent: Scalars['Float']['output'];
  regularMarketPrice: Scalars['Float']['output'];
};

/** A connection to a list of items. */
export type ItemsConnectionConnection = {
  __typename?: 'ItemsConnectionConnection';
  /** A list of edges. */
  edges?: Maybe<Array<ItemsConnectionEdge>>;
  /** A flattened list of the nodes. */
  nodes?: Maybe<Array<WatchlistItemResponse>>;
  /** Information to aid in pagination. */
  pageInfo: PageInfo;
  /** Identifies the total count of items in the connection. */
  totalCount: Scalars['Int']['output'];
};

/** An edge in a connection. */
export type ItemsConnectionEdge = {
  __typename?: 'ItemsConnectionEdge';
  /** A cursor for use in pagination. */
  cursor: Scalars['String']['output'];
  /** The item at the end of the edge. */
  node: WatchlistItemResponse;
};

export enum LazyItemType {
  C = 'C',
  F = 'F',
  S = 'S'
}

/** A connection to a list of items. */
export type LazyPortfolioConnectionConnection = {
  __typename?: 'LazyPortfolioConnectionConnection';
  /** A list of edges. */
  edges?: Maybe<Array<LazyPortfolioConnectionEdge>>;
  /** A flattened list of the nodes. */
  nodes?: Maybe<Array<LazyPortfolioDto>>;
  /** Information to aid in pagination. */
  pageInfo: PageInfo;
  /** Identifies the total count of items in the connection. */
  totalCount: Scalars['Int']['output'];
};

/** An edge in a connection. */
export type LazyPortfolioConnectionEdge = {
  __typename?: 'LazyPortfolioConnectionEdge';
  /** A cursor for use in pagination. */
  cursor: Scalars['String']['output'];
  /** The item at the end of the edge. */
  node: LazyPortfolioDto;
};

export type LazyPortfolioDto = {
  __typename?: 'LazyPortfolioDto';
  description?: Maybe<Scalars['String']['output']>;
  dividendYield: Scalars['Float']['output'];
  expenseRatio: Scalars['Float']['output'];
  holdingsConnection?: Maybe<HoldingsConnectionConnection>;
  id: Scalars['Int']['output'];
  items: Array<LazyPortfolioItemDto>;
  maxDrawdown: Scalars['Float']['output'];
  name: Scalars['String']['output'];
  oneDay: Scalars['Float']['output'];
  performanceRank: Scalars['Int']['output'];
  sharpeRatio: Scalars['Float']['output'];
  ytd: Scalars['Float']['output'];
};


export type LazyPortfolioDtoHoldingsConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  before?: InputMaybe<Scalars['String']['input']>;
  first?: InputMaybe<Scalars['Int']['input']>;
  last?: InputMaybe<Scalars['Int']['input']>;
};

export type LazyPortfolioDtoItems = {
  __typename?: 'LazyPortfolioDtoItems';
  items: Array<LazyPortfolioDto>;
  numberOfLazyPortfolios: Scalars['Int']['output'];
};

export type LazyPortfolioItemDto = {
  __typename?: 'LazyPortfolioItemDto';
  id: Scalars['Int']['output'];
  name: Scalars['String']['output'];
  themes: Scalars['String']['output'];
  ticker: Scalars['String']['output'];
  type: LazyItemType;
  weight: Scalars['Float']['output'];
};

export type LosersDataDto = {
  __typename?: 'LosersDataDto';
  date?: Maybe<Scalars['DateTime']['output']>;
  items: Array<LosersDto>;
  losersConnection: DashboardConnectionOfLosersDto;
  pagination?: Maybe<PaginationMetadata>;
};


export type LosersDataDtoLosersConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
};

export type LosersDto = {
  __typename?: 'LosersDto';
  change: Scalars['Float']['output'];
  country: Scalars['String']['output'];
  type: SectorType;
};

export type MarketDataUpdate = {
  __typename?: 'MarketDataUpdate';
  fields: Array<Scalars['String']['output']>;
  updatedAt: Scalars['DateTime']['output'];
};

export type Mutation = {
  __typename?: 'Mutation';
  addEtfPurchase: PortfolioEtfPurchaseResponse;
  addEtfToWatchlist: WatchlistItemResponse;
  addLazyPortfolioToWatchlist: WatchlistItemResponse;
  addStockToWatchlist: WatchlistItemResponse;
  createPortfolio: PersonalPortfolioResponse;
  createWatchlist: WatchlistResponse;
  deletePortfolio: Scalars['Boolean']['output'];
  deleteWatchlist: Scalars['Boolean']['output'];
  login: SessionResponse;
  logout: Scalars['Boolean']['output'];
  register: SessionResponse;
  removePortfolioPurchase: Scalars['Boolean']['output'];
  removeWatchlistItem: Scalars['Boolean']['output'];
  updatePortfolio: PersonalPortfolioResponse;
  updateWatchlist: WatchlistResponse;
};


export type MutationAddEtfPurchaseArgs = {
  isin: Scalars['Long']['input'];
  portfolioId: Scalars['UUID']['input'];
  pricePerShare: Scalars['Decimal']['input'];
  shares: Scalars['Decimal']['input'];
  theme?: InputMaybe<Scalars['String']['input']>;
};


export type MutationAddEtfToWatchlistArgs = {
  isin: Scalars['Long']['input'];
  theme?: InputMaybe<Scalars['String']['input']>;
  watchlistId: Scalars['UUID']['input'];
};


export type MutationAddLazyPortfolioToWatchlistArgs = {
  lazyPortfolioId: Scalars['Int']['input'];
  watchlistId: Scalars['UUID']['input'];
};


export type MutationAddStockToWatchlistArgs = {
  symbol?: InputMaybe<Scalars['String']['input']>;
  watchlistId: Scalars['UUID']['input'];
};


export type MutationCreatePortfolioArgs = {
  name?: InputMaybe<Scalars['String']['input']>;
};


export type MutationCreateWatchlistArgs = {
  name?: InputMaybe<Scalars['String']['input']>;
};


export type MutationDeletePortfolioArgs = {
  id: Scalars['UUID']['input'];
};


export type MutationDeleteWatchlistArgs = {
  id: Scalars['UUID']['input'];
};


export type MutationLoginArgs = {
  email?: InputMaybe<Scalars['String']['input']>;
  password?: InputMaybe<Scalars['String']['input']>;
};


export type MutationRegisterArgs = {
  email?: InputMaybe<Scalars['String']['input']>;
  password?: InputMaybe<Scalars['String']['input']>;
};


export type MutationRemovePortfolioPurchaseArgs = {
  portfolioId: Scalars['UUID']['input'];
  purchaseId: Scalars['UUID']['input'];
};


export type MutationRemoveWatchlistItemArgs = {
  itemId: Scalars['UUID']['input'];
  watchlistId: Scalars['UUID']['input'];
};


export type MutationUpdatePortfolioArgs = {
  id: Scalars['UUID']['input'];
  name?: InputMaybe<Scalars['String']['input']>;
};


export type MutationUpdateWatchlistArgs = {
  id: Scalars['UUID']['input'];
  name?: InputMaybe<Scalars['String']['input']>;
};

/** Information about pagination in a connection. */
export type PageInfo = {
  __typename?: 'PageInfo';
  /** When paginating forwards, the cursor to continue. */
  endCursor?: Maybe<Scalars['String']['output']>;
  /** Indicates whether more edges exist following the set defined by the clients arguments. */
  hasNextPage: Scalars['Boolean']['output'];
  /** Indicates whether more edges exist prior the set defined by the clients arguments. */
  hasPreviousPage: Scalars['Boolean']['output'];
  /** When paginating backwards, the cursor to continue. */
  startCursor?: Maybe<Scalars['String']['output']>;
};

export type PaginationMetadata = {
  __typename?: 'PaginationMetadata';
  endCursor?: Maybe<Scalars['String']['output']>;
  first: Scalars['Int']['output'];
  hasNextPage: Scalars['Boolean']['output'];
  offset: Scalars['Int']['output'];
  totalCount: Scalars['Int']['output'];
};

export type PersonalOverviewSummaryDto = {
  __typename?: 'PersonalOverviewSummaryDto';
  portfolioCount: Scalars['Int']['output'];
  portfolioPurchaseCount: Scalars['Int']['output'];
  watchlistCount: Scalars['Int']['output'];
  watchlistItemCount: Scalars['Int']['output'];
};

export type PersonalPortfolioResponse = {
  __typename?: 'PersonalPortfolioResponse';
  id: Scalars['UUID']['output'];
  name: Scalars['String']['output'];
  purchasesConnection?: Maybe<PurchasesConnectionConnection>;
  stockPurchasesConnection?: Maybe<StockPurchasesConnectionConnection>;
};


export type PersonalPortfolioResponsePurchasesConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  before?: InputMaybe<Scalars['String']['input']>;
  first?: InputMaybe<Scalars['Int']['input']>;
  last?: InputMaybe<Scalars['Int']['input']>;
};


export type PersonalPortfolioResponseStockPurchasesConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  before?: InputMaybe<Scalars['String']['input']>;
  first?: InputMaybe<Scalars['Int']['input']>;
  last?: InputMaybe<Scalars['Int']['input']>;
};

export type PersonalPortfolioSummaryResponse = {
  __typename?: 'PersonalPortfolioSummaryResponse';
  id: Scalars['UUID']['output'];
  name: Scalars['String']['output'];
};

/** A connection to a list of items. */
export type PortfolioConnectionConnection = {
  __typename?: 'PortfolioConnectionConnection';
  /** A list of edges. */
  edges?: Maybe<Array<PortfolioConnectionEdge>>;
  /** A flattened list of the nodes. */
  nodes?: Maybe<Array<PersonalPortfolioSummaryResponse>>;
  /** Information to aid in pagination. */
  pageInfo: PageInfo;
  /** Identifies the total count of items in the connection. */
  totalCount: Scalars['Int']['output'];
};

/** An edge in a connection. */
export type PortfolioConnectionEdge = {
  __typename?: 'PortfolioConnectionEdge';
  /** A cursor for use in pagination. */
  cursor: Scalars['String']['output'];
  /** The item at the end of the edge. */
  node: PersonalPortfolioSummaryResponse;
};

export type PortfolioEtfPurchaseResponse = {
  __typename?: 'PortfolioEtfPurchaseResponse';
  id: Scalars['UUID']['output'];
  isin: Scalars['Long']['output'];
  name: Scalars['String']['output'];
  pricePerShare: Scalars['Decimal']['output'];
  shares: Scalars['Decimal']['output'];
  themeId: Scalars['Int']['output'];
};

export type PortfolioStockPurchaseResponse = {
  __typename?: 'PortfolioStockPurchaseResponse';
  id: Scalars['UUID']['output'];
  name: Scalars['String']['output'];
  pricePerShare: Scalars['Decimal']['output'];
  shares: Scalars['Decimal']['output'];
  symbol: Scalars['String']['output'];
};

/** A connection to a list of items. */
export type PurchasesConnectionConnection = {
  __typename?: 'PurchasesConnectionConnection';
  /** A list of edges. */
  edges?: Maybe<Array<PurchasesConnectionEdge>>;
  /** A flattened list of the nodes. */
  nodes?: Maybe<Array<PortfolioEtfPurchaseResponse>>;
  /** Information to aid in pagination. */
  pageInfo: PageInfo;
  /** Identifies the total count of items in the connection. */
  totalCount: Scalars['Int']['output'];
};

/** An edge in a connection. */
export type PurchasesConnectionEdge = {
  __typename?: 'PurchasesConnectionEdge';
  /** A cursor for use in pagination. */
  cursor: Scalars['String']['output'];
  /** The item at the end of the edge. */
  node: PortfolioEtfPurchaseResponse;
};

export type Query = {
  __typename?: 'Query';
  etfById?: Maybe<EtfThemeDetailResponse>;
  etfFund?: Maybe<EtfByIdItemDto>;
  etfPage: EtfThemeDtoItems;
  etfThemeFunds?: Maybe<EtfThemeFundsConnection>;
  etfThemes?: Maybe<EtfThemesConnection>;
  globalSearch: GlobalSearchDto;
  indices: IndicePerformanceDataDto;
  lazyPortfolioById?: Maybe<LazyPortfolioDto>;
  lazyPortfolioConnection?: Maybe<LazyPortfolioConnectionConnection>;
  lazyPortfolios: LazyPortfolioDtoItems;
  mapPerformance: Array<TreeMapDto>;
  personalOverviewSummary: PersonalOverviewSummaryDto;
  portfolio?: Maybe<PersonalPortfolioResponse>;
  portfolioConnection?: Maybe<PortfolioConnectionConnection>;
  sectorPerformance: SectorPerformanceDataDto;
  sentiment?: Maybe<SentimentSnapshotDto>;
  session: SessionResponse;
  stock?: Maybe<StockDetailDto>;
  stockConnection?: Maybe<StockConnectionConnection>;
  stockPage: StockDtoItems;
  topGainers: GainersDataDto;
  topIndustries: TopIndustriesDataDto;
  topLosers: LosersDataDto;
  topNews: TopNewsDataDto;
  watchlist?: Maybe<WatchlistResponse>;
  watchlistConnection?: Maybe<WatchlistConnectionConnection>;
  worstIndustries: WorstIndustriesDataDto;
};


export type QueryEtfByIdArgs = {
  id: Scalars['String']['input'];
};


export type QueryEtfFundArgs = {
  isin: Scalars['Long']['input'];
  theme: Scalars['String']['input'];
};


export type QueryEtfPageArgs = {
  pageNumber?: Scalars['Int']['input'];
  pageSize?: Scalars['Int']['input'];
};


export type QueryEtfThemeFundsArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  before?: InputMaybe<Scalars['String']['input']>;
  first?: InputMaybe<Scalars['Int']['input']>;
  id: Scalars['String']['input'];
  last?: InputMaybe<Scalars['Int']['input']>;
  search?: InputMaybe<Scalars['String']['input']>;
};


export type QueryEtfThemesArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  before?: InputMaybe<Scalars['String']['input']>;
  first?: InputMaybe<Scalars['Int']['input']>;
  last?: InputMaybe<Scalars['Int']['input']>;
  search?: InputMaybe<Scalars['String']['input']>;
};


export type QueryGlobalSearchArgs = {
  limit?: Scalars['Int']['input'];
  search: Scalars['String']['input'];
};


export type QueryIndicesArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
};


export type QueryLazyPortfolioByIdArgs = {
  id: Scalars['Int']['input'];
};


export type QueryLazyPortfolioConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  before?: InputMaybe<Scalars['String']['input']>;
  first?: InputMaybe<Scalars['Int']['input']>;
  last?: InputMaybe<Scalars['Int']['input']>;
};


export type QueryLazyPortfoliosArgs = {
  pageNumber?: Scalars['Int']['input'];
  pageSize?: Scalars['Int']['input'];
};


export type QueryPortfolioArgs = {
  id: Scalars['UUID']['input'];
};


export type QueryPortfolioConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  before?: InputMaybe<Scalars['String']['input']>;
  first?: InputMaybe<Scalars['Int']['input']>;
  last?: InputMaybe<Scalars['Int']['input']>;
};


export type QuerySectorPerformanceArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  countries: Array<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
};


export type QueryStockArgs = {
  symbol: Scalars['String']['input'];
};


export type QueryStockConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  before?: InputMaybe<Scalars['String']['input']>;
  first?: InputMaybe<Scalars['Int']['input']>;
  last?: InputMaybe<Scalars['Int']['input']>;
  search?: InputMaybe<Scalars['String']['input']>;
};


export type QueryStockPageArgs = {
  pageNumber?: Scalars['Int']['input'];
  pageSize?: Scalars['Int']['input'];
  search?: InputMaybe<Scalars['String']['input']>;
};


export type QueryTopGainersArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  countries: Array<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
  period: Scalars['String']['input'];
};


export type QueryTopIndustriesArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  countries: Array<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
  period: Scalars['String']['input'];
};


export type QueryTopLosersArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  countries: Array<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
  period: Scalars['String']['input'];
};


export type QueryTopNewsArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  countries: Array<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
};


export type QueryWatchlistArgs = {
  id: Scalars['UUID']['input'];
};


export type QueryWatchlistConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  before?: InputMaybe<Scalars['String']['input']>;
  first?: InputMaybe<Scalars['Int']['input']>;
  last?: InputMaybe<Scalars['Int']['input']>;
};


export type QueryWorstIndustriesArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  countries: Array<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
  period: Scalars['String']['input'];
};

export type SearchGroupDto = {
  __typename?: 'SearchGroupDto';
  items: Array<SearchResultDto>;
  label: Scalars['String']['output'];
  type: SearchResultType;
};

export type SearchResultDto = {
  __typename?: 'SearchResultDto';
  href: Scalars['String']['output'];
  id: Scalars['String']['output'];
  imageUrl?: Maybe<Scalars['String']['output']>;
  subtitle?: Maybe<Scalars['String']['output']>;
  symbol?: Maybe<Scalars['String']['output']>;
  title: Scalars['String']['output'];
  type: SearchResultType;
};

export enum SearchResultType {
  Etf = 'ETF',
  EtfTheme = 'ETF_THEME',
  LazyPortfolio = 'LAZY_PORTFOLIO',
  Page = 'PAGE',
  Stock = 'STOCK'
}

export type SectorPerformanceDataDto = {
  __typename?: 'SectorPerformanceDataDto';
  date?: Maybe<Scalars['DateTime']['output']>;
  items: Array<SectorPerformanceDto>;
  pagination?: Maybe<PaginationMetadata>;
  sectorsConnection: DashboardConnectionOfSectorPerformanceDto;
};


export type SectorPerformanceDataDtoSectorsConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
};

export type SectorPerformanceDto = {
  __typename?: 'SectorPerformanceDto';
  change: Scalars['Float']['output'];
  country: Scalars['String']['output'];
  type: SectorType;
};

export enum SectorType {
  BasicMaterials = 'BASIC_MATERIALS',
  ConsumerGoods = 'CONSUMER_GOODS',
  ConsumerServices = 'CONSUMER_SERVICES',
  CustomerStaples = 'CUSTOMER_STAPLES',
  Energy = 'ENERGY',
  Financials = 'FINANCIALS',
  HealthCare = 'HEALTH_CARE',
  Industrials = 'INDUSTRIALS',
  Materials = 'MATERIALS',
  Technology = 'TECHNOLOGY',
  Telecom = 'TELECOM',
  Utilities = 'UTILITIES'
}

export type SentimentIndicatorDto = {
  __typename?: 'SentimentIndicatorDto';
  history: Array<SentimentPointDto>;
  key: Scalars['String']['output'];
  name: Scalars['String']['output'];
  rating: Scalars['String']['output'];
  value: Scalars['Float']['output'];
};

export type SentimentPointDto = {
  __typename?: 'SentimentPointDto';
  date: Scalars['DateTime']['output'];
  rating?: Maybe<Scalars['String']['output']>;
  value: Scalars['Float']['output'];
};

export type SentimentSnapshotDto = {
  __typename?: 'SentimentSnapshotDto';
  date: Scalars['DateTime']['output'];
  history: Array<SentimentPointDto>;
  indicators: Array<SentimentIndicatorDto>;
  rating: Scalars['String']['output'];
  score: Scalars['Float']['output'];
};

export type SessionResponse = {
  __typename?: 'SessionResponse';
  authenticated: Scalars['Boolean']['output'];
  email?: Maybe<Scalars['String']['output']>;
};

/** A connection to a list of items. */
export type StockConnectionConnection = {
  __typename?: 'StockConnectionConnection';
  /** A list of edges. */
  edges?: Maybe<Array<StockConnectionEdge>>;
  /** A flattened list of the nodes. */
  nodes?: Maybe<Array<StockDto>>;
  /** Information to aid in pagination. */
  pageInfo: PageInfo;
  /** Identifies the total count of items in the connection. */
  totalCount: Scalars['Int']['output'];
};

/** An edge in a connection. */
export type StockConnectionEdge = {
  __typename?: 'StockConnectionEdge';
  /** A cursor for use in pagination. */
  cursor: Scalars['String']['output'];
  /** The item at the end of the edge. */
  node: StockDto;
};

export type StockDetailDto = {
  __typename?: 'StockDetailDto';
  currency: Scalars['String']['output'];
  description?: Maybe<Scalars['String']['output']>;
  exchange: Scalars['String']['output'];
  imageUrl?: Maybe<Scalars['String']['output']>;
  industry: Scalars['String']['output'];
  name: Scalars['String']['output'];
  overview?: Maybe<StockOverviewDto>;
  sector: Scalars['String']['output'];
  symbol: Scalars['String']['output'];
};

export type StockDto = {
  __typename?: 'StockDto';
  currency: Scalars['String']['output'];
  description?: Maybe<Scalars['String']['output']>;
  exchange: Scalars['String']['output'];
  imageUrl?: Maybe<Scalars['String']['output']>;
  industry: Scalars['String']['output'];
  name: Scalars['String']['output'];
  sector: Scalars['String']['output'];
  symbol: Scalars['String']['output'];
};

export type StockDtoItems = {
  __typename?: 'StockDtoItems';
  items: Array<StockDto>;
  numberOfStocks: Scalars['Int']['output'];
};

export type StockOverviewDto = {
  __typename?: 'StockOverviewDto';
  asOf?: Maybe<Scalars['DateTime']['output']>;
  basicEpsTtm?: Maybe<Scalars['Float']['output']>;
  beta1y?: Maybe<Scalars['Float']['output']>;
  ceo?: Maybe<Scalars['String']['output']>;
  cfiCode?: Maybe<Scalars['String']['output']>;
  dataSource?: Maybe<Scalars['String']['output']>;
  dividendYield?: Maybe<Scalars['Float']['output']>;
  employeeChange?: Maybe<Scalars['Float']['output']>;
  employeeCount?: Maybe<Scalars['Int']['output']>;
  epsEstimate?: Maybe<Scalars['Float']['output']>;
  foundedYear?: Maybe<Scalars['Int']['output']>;
  headquarters?: Maybe<Scalars['String']['output']>;
  ipoDate?: Maybe<Scalars['DateTime']['output']>;
  isin?: Maybe<Scalars['String']['output']>;
  marketCapitalization?: Maybe<Scalars['Float']['output']>;
  netIncome?: Maybe<Scalars['Float']['output']>;
  netIncomePerEmployee?: Maybe<Scalars['Float']['output']>;
  nextReportDate?: Maybe<Scalars['DateTime']['output']>;
  priceToEarningsTtm?: Maybe<Scalars['Float']['output']>;
  reportPeriod?: Maybe<Scalars['String']['output']>;
  revenue?: Maybe<Scalars['Float']['output']>;
  revenueEstimate?: Maybe<Scalars['Float']['output']>;
  revenuePerEmployee?: Maybe<Scalars['Float']['output']>;
  sharesFloat?: Maybe<Scalars['Float']['output']>;
  website?: Maybe<Scalars['String']['output']>;
};

/** A connection to a list of items. */
export type StockPurchasesConnectionConnection = {
  __typename?: 'StockPurchasesConnectionConnection';
  /** A list of edges. */
  edges?: Maybe<Array<StockPurchasesConnectionEdge>>;
  /** A flattened list of the nodes. */
  nodes?: Maybe<Array<PortfolioStockPurchaseResponse>>;
  /** Information to aid in pagination. */
  pageInfo: PageInfo;
  /** Identifies the total count of items in the connection. */
  totalCount: Scalars['Int']['output'];
};

/** An edge in a connection. */
export type StockPurchasesConnectionEdge = {
  __typename?: 'StockPurchasesConnectionEdge';
  /** A cursor for use in pagination. */
  cursor: Scalars['String']['output'];
  /** The item at the end of the edge. */
  node: PortfolioStockPurchaseResponse;
};

export type Subscription = {
  __typename?: 'Subscription';
  marketDataUpdated: MarketDataUpdate;
};

export type TopIndustriesDataDto = {
  __typename?: 'TopIndustriesDataDto';
  date?: Maybe<Scalars['DateTime']['output']>;
  items: Array<TopIndustriesDto>;
  pagination?: Maybe<PaginationMetadata>;
  topIndustriesConnection: DashboardConnectionOfTopIndustriesDto;
};


export type TopIndustriesDataDtoTopIndustriesConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
};

export type TopIndustriesDto = {
  __typename?: 'TopIndustriesDto';
  change: Scalars['Float']['output'];
  country: Scalars['String']['output'];
  type: SectorType;
};

export type TopNewsDataDto = {
  __typename?: 'TopNewsDataDto';
  date?: Maybe<Scalars['DateTime']['output']>;
  items: Array<TopNewsDto>;
  newsConnection: DashboardConnectionOfTopNewsDto;
  pagination?: Maybe<PaginationMetadata>;
};


export type TopNewsDataDtoNewsConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
};

export type TopNewsDto = {
  __typename?: 'TopNewsDto';
  country?: Maybe<Scalars['String']['output']>;
  date?: Maybe<Scalars['Long']['output']>;
  description?: Maybe<Scalars['String']['output']>;
  id: Scalars['Int']['output'];
  sentiment?: Maybe<Scalars['Float']['output']>;
  source?: Maybe<Scalars['String']['output']>;
  text: Scalars['String']['output'];
  url?: Maybe<Scalars['String']['output']>;
};

export type TreeMapCompanyDto = {
  __typename?: 'TreeMapCompanyDto';
  change: Scalars['Float']['output'];
  company: Scalars['String']['output'];
};

export type TreeMapDto = {
  __typename?: 'TreeMapDto';
  companies: Array<TreeMapCompanyDto>;
  sector: SectorType;
};

export enum WatchlistAssetType {
  Etf = 'ETF',
  LazyPortfolio = 'LAZY_PORTFOLIO',
  Stock = 'STOCK'
}

/** A connection to a list of items. */
export type WatchlistConnectionConnection = {
  __typename?: 'WatchlistConnectionConnection';
  /** A list of edges. */
  edges?: Maybe<Array<WatchlistConnectionEdge>>;
  /** A flattened list of the nodes. */
  nodes?: Maybe<Array<WatchlistSummaryResponse>>;
  /** Information to aid in pagination. */
  pageInfo: PageInfo;
};

/** An edge in a connection. */
export type WatchlistConnectionEdge = {
  __typename?: 'WatchlistConnectionEdge';
  /** A cursor for use in pagination. */
  cursor: Scalars['String']['output'];
  /** The item at the end of the edge. */
  node: WatchlistSummaryResponse;
};

export type WatchlistItemResponse = {
  __typename?: 'WatchlistItemResponse';
  assetType: WatchlistAssetType;
  id: Scalars['UUID']['output'];
  isin: Scalars['Long']['output'];
  lazyPortfolioId?: Maybe<Scalars['Int']['output']>;
  name: Scalars['String']['output'];
  stockSymbol?: Maybe<Scalars['String']['output']>;
  themeId: Scalars['Int']['output'];
  ticker: Scalars['String']['output'];
};

export type WatchlistResponse = {
  __typename?: 'WatchlistResponse';
  id: Scalars['UUID']['output'];
  itemsConnection?: Maybe<ItemsConnectionConnection>;
  name: Scalars['String']['output'];
};


export type WatchlistResponseItemsConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  before?: InputMaybe<Scalars['String']['input']>;
  first?: InputMaybe<Scalars['Int']['input']>;
  last?: InputMaybe<Scalars['Int']['input']>;
};

export type WatchlistSummaryResponse = {
  __typename?: 'WatchlistSummaryResponse';
  id: Scalars['UUID']['output'];
  itemCount: Scalars['Int']['output'];
  name: Scalars['String']['output'];
};

export type WorstIndustriesDataDto = {
  __typename?: 'WorstIndustriesDataDto';
  date?: Maybe<Scalars['DateTime']['output']>;
  items: Array<WorstIndustriesDto>;
  pagination?: Maybe<PaginationMetadata>;
  worstIndustriesConnection: DashboardConnectionOfWorstIndustriesDto;
};


export type WorstIndustriesDataDtoWorstIndustriesConnectionArgs = {
  after?: InputMaybe<Scalars['String']['input']>;
  first?: Scalars['Int']['input'];
};

export type WorstIndustriesDto = {
  __typename?: 'WorstIndustriesDto';
  change: Scalars['Float']['output'];
  country: Scalars['String']['output'];
  type: SectorType;
};

export type SessionQueryVariables = Exact<{ [key: string]: never; }>;


export type SessionQuery = { __typename?: 'Query', session: { __typename?: 'SessionResponse', authenticated: boolean, email?: string | null } };

export type RegisterMutationVariables = Exact<{
  email: Scalars['String']['input'];
  password: Scalars['String']['input'];
}>;


export type RegisterMutation = { __typename?: 'Mutation', register: { __typename?: 'SessionResponse', authenticated: boolean, email?: string | null } };

export type LoginMutationVariables = Exact<{
  email: Scalars['String']['input'];
  password: Scalars['String']['input'];
}>;


export type LoginMutation = { __typename?: 'Mutation', login: { __typename?: 'SessionResponse', authenticated: boolean, email?: string | null } };

export type LogoutMutationVariables = Exact<{ [key: string]: never; }>;


export type LogoutMutation = { __typename?: 'Mutation', logout: boolean };

export type WatchlistConnectionQueryVariables = Exact<{
  first: Scalars['Int']['input'];
  after?: InputMaybe<Scalars['String']['input']>;
}>;


export type WatchlistConnectionQuery = { __typename?: 'Query', watchlistConnection?: { __typename?: 'WatchlistConnectionConnection', nodes?: Array<{ __typename?: 'WatchlistSummaryResponse', id: string, name: string, itemCount: number }> | null, pageInfo: { __typename?: 'PageInfo', hasNextPage: boolean, endCursor?: string | null } } | null };

export type WatchlistItemsQueryVariables = Exact<{
  id: Scalars['UUID']['input'];
  first: Scalars['Int']['input'];
  after?: InputMaybe<Scalars['String']['input']>;
}>;


export type WatchlistItemsQuery = { __typename?: 'Query', watchlist?: { __typename?: 'WatchlistResponse', itemsConnection?: { __typename?: 'ItemsConnectionConnection', totalCount: number, nodes?: Array<{ __typename?: 'WatchlistItemResponse', id: string, isin: number, name: string, ticker: string, themeId: number, assetType: WatchlistAssetType, stockSymbol?: string | null, lazyPortfolioId?: number | null }> | null, pageInfo: { __typename?: 'PageInfo', hasNextPage: boolean, endCursor?: string | null } } | null } | null };

export type CreateWatchlistMutationVariables = Exact<{
  name: Scalars['String']['input'];
}>;


export type CreateWatchlistMutation = { __typename?: 'Mutation', createWatchlist: { __typename?: 'WatchlistResponse', id: string, name: string } };

export type UpdateWatchlistMutationVariables = Exact<{
  id: Scalars['UUID']['input'];
  name: Scalars['String']['input'];
}>;


export type UpdateWatchlistMutation = { __typename?: 'Mutation', updateWatchlist: { __typename?: 'WatchlistResponse', id: string, name: string } };

export type DeleteWatchlistMutationVariables = Exact<{
  id: Scalars['UUID']['input'];
}>;


export type DeleteWatchlistMutation = { __typename?: 'Mutation', deleteWatchlist: boolean };

export type AddEtfToWatchlistMutationVariables = Exact<{
  watchlistId: Scalars['UUID']['input'];
  theme: Scalars['String']['input'];
  isin: Scalars['Long']['input'];
}>;


export type AddEtfToWatchlistMutation = { __typename?: 'Mutation', addEtfToWatchlist: { __typename?: 'WatchlistItemResponse', id: string, isin: number, name: string, ticker: string, themeId: number } };

export type RemoveWatchlistItemMutationVariables = Exact<{
  watchlistId: Scalars['UUID']['input'];
  itemId: Scalars['UUID']['input'];
}>;


export type RemoveWatchlistItemMutation = { __typename?: 'Mutation', removeWatchlistItem: boolean };

export type PortfolioConnectionQueryVariables = Exact<{
  first: Scalars['Int']['input'];
  after?: InputMaybe<Scalars['String']['input']>;
}>;


export type PortfolioConnectionQuery = { __typename?: 'Query', portfolioConnection?: { __typename?: 'PortfolioConnectionConnection', totalCount: number, nodes?: Array<{ __typename?: 'PersonalPortfolioSummaryResponse', id: string, name: string }> | null, pageInfo: { __typename?: 'PageInfo', hasNextPage: boolean, endCursor?: string | null } } | null };

export type PortfolioPurchasesQueryVariables = Exact<{
  id: Scalars['UUID']['input'];
  first: Scalars['Int']['input'];
  after?: InputMaybe<Scalars['String']['input']>;
}>;


export type PortfolioPurchasesQuery = { __typename?: 'Query', portfolio?: { __typename?: 'PersonalPortfolioResponse', id: string, name: string, purchasesConnection?: { __typename?: 'PurchasesConnectionConnection', totalCount: number, nodes?: Array<{ __typename?: 'PortfolioEtfPurchaseResponse', id: string, isin: number, name: string, themeId: number, pricePerShare: number, shares: number }> | null, pageInfo: { __typename?: 'PageInfo', hasNextPage: boolean, endCursor?: string | null } } | null, stockPurchasesConnection?: { __typename?: 'StockPurchasesConnectionConnection', totalCount: number, nodes?: Array<{ __typename?: 'PortfolioStockPurchaseResponse', id: string, symbol: string, name: string, pricePerShare: number, shares: number }> | null, pageInfo: { __typename?: 'PageInfo', hasNextPage: boolean, endCursor?: string | null } } | null } | null };

export type PersonalOverviewSummaryQueryVariables = Exact<{ [key: string]: never; }>;


export type PersonalOverviewSummaryQuery = { __typename?: 'Query', personalOverviewSummary: { __typename?: 'PersonalOverviewSummaryDto', watchlistCount: number, watchlistItemCount: number, portfolioCount: number, portfolioPurchaseCount: number } };

export type CreatePortfolioMutationVariables = Exact<{
  name: Scalars['String']['input'];
}>;


export type CreatePortfolioMutation = { __typename?: 'Mutation', createPortfolio: { __typename?: 'PersonalPortfolioResponse', id: string, name: string } };

export type UpdatePortfolioMutationVariables = Exact<{
  id: Scalars['UUID']['input'];
  name: Scalars['String']['input'];
}>;


export type UpdatePortfolioMutation = { __typename?: 'Mutation', updatePortfolio: { __typename?: 'PersonalPortfolioResponse', id: string, name: string } };

export type DeletePortfolioMutationVariables = Exact<{
  id: Scalars['UUID']['input'];
}>;


export type DeletePortfolioMutation = { __typename?: 'Mutation', deletePortfolio: boolean };

export type AddEtfPurchaseMutationVariables = Exact<{
  portfolioId: Scalars['UUID']['input'];
  theme: Scalars['String']['input'];
  isin: Scalars['Long']['input'];
  pricePerShare: Scalars['Decimal']['input'];
  shares: Scalars['Decimal']['input'];
}>;


export type AddEtfPurchaseMutation = { __typename?: 'Mutation', addEtfPurchase: { __typename?: 'PortfolioEtfPurchaseResponse', id: string, isin: number, name: string, themeId: number, pricePerShare: number, shares: number } };

export type RemovePortfolioPurchaseMutationVariables = Exact<{
  portfolioId: Scalars['UUID']['input'];
  purchaseId: Scalars['UUID']['input'];
}>;


export type RemovePortfolioPurchaseMutation = { __typename?: 'Mutation', removePortfolioPurchase: boolean };

export type LazyPortfolioByIdQueryVariables = Exact<{
  id: Scalars['Int']['input'];
}>;


export type LazyPortfolioByIdQuery = { __typename?: 'Query', lazyPortfolioById?: { __typename?: 'LazyPortfolioDto', id: number, name: string, description?: string | null, oneDay: number, ytd: number, dividendYield: number, performanceRank: number, maxDrawdown: number, expenseRatio: number, sharpeRatio: number, items: Array<{ __typename?: 'LazyPortfolioItemDto', id: number, weight: number, ticker: string, name: string, themes: string, type: LazyItemType }> } | null };

export type LazyPortfolioConnectionQueryVariables = Exact<{
  first: Scalars['Int']['input'];
  after?: InputMaybe<Scalars['String']['input']>;
}>;


export type LazyPortfolioConnectionQuery = { __typename?: 'Query', lazyPortfolioConnection?: { __typename?: 'LazyPortfolioConnectionConnection', totalCount: number, nodes?: Array<{ __typename?: 'LazyPortfolioDto', id: number, name: string, description?: string | null, oneDay: number, ytd: number, dividendYield: number, performanceRank: number, maxDrawdown: number, expenseRatio: number, sharpeRatio: number, items: Array<{ __typename?: 'LazyPortfolioItemDto', id: number, weight: number, ticker: string, name: string, themes: string, type: LazyItemType }> }> | null, pageInfo: { __typename?: 'PageInfo', hasNextPage: boolean, endCursor?: string | null } } | null };

export type LazyPortfolioHoldingsQueryVariables = Exact<{
  id: Scalars['Int']['input'];
  first: Scalars['Int']['input'];
  after?: InputMaybe<Scalars['String']['input']>;
}>;


export type LazyPortfolioHoldingsQuery = { __typename?: 'Query', lazyPortfolioById?: { __typename?: 'LazyPortfolioDto', holdingsConnection?: { __typename?: 'HoldingsConnectionConnection', totalCount: number, nodes?: Array<{ __typename?: 'LazyPortfolioItemDto', id: number, weight: number, ticker: string, name: string, themes: string, type: LazyItemType }> | null, pageInfo: { __typename?: 'PageInfo', hasNextPage: boolean, endCursor?: string | null } } | null } | null };

export type EtfsQueryVariables = Exact<{
  first: Scalars['Int']['input'];
  after?: InputMaybe<Scalars['String']['input']>;
  search?: InputMaybe<Scalars['String']['input']>;
}>;


export type EtfsQuery = { __typename?: 'Query', etfThemes?: { __typename?: 'EtfThemesConnection', totalCount: number, nodes?: Array<{ __typename?: 'EtfThemeDto', id: number, name: string, theme: string, description?: string | null, imageUrl?: string | null }> | null, pageInfo: { __typename?: 'PageInfo', hasNextPage: boolean, endCursor?: string | null } } | null };

export type EtfFundDetailsQueryVariables = Exact<{
  theme: Scalars['String']['input'];
  isin: Scalars['Long']['input'];
}>;


export type EtfFundDetailsQuery = { __typename?: 'Query', etfById?: { __typename?: 'EtfThemeDetailResponse', name?: string | null } | null, etfFund?: { __typename?: 'EtfByIdItemDto', isin: number, name: string, fundSize: number, ter: number, useOfProfits: string, fundDomicile: string, replicationMethod: string } | null };

export type EtfThemeDetailQueryVariables = Exact<{
  id: Scalars['String']['input'];
}>;


export type EtfThemeDetailQuery = { __typename?: 'Query', etfById?: { __typename?: 'EtfThemeDetailResponse', name?: string | null, imageUrl?: string | null, description?: string | null } | null };

export type EtfThemeFundsQueryVariables = Exact<{
  id: Scalars['String']['input'];
  first: Scalars['Int']['input'];
  after?: InputMaybe<Scalars['String']['input']>;
  search?: InputMaybe<Scalars['String']['input']>;
}>;


export type EtfThemeFundsQuery = { __typename?: 'Query', etfThemeFunds?: { __typename?: 'EtfThemeFundsConnection', totalCount: number, nodes?: Array<{ __typename?: 'EtfByIdItemDto', isin: number, name: string, fundSize: number, ter: number, useOfProfits: string, fundDomicile: string, replicationMethod: string }> | null, pageInfo: { __typename?: 'PageInfo', hasNextPage: boolean, endCursor?: string | null } } | null };

export type StockPageQueryVariables = Exact<{
  pageNumber: Scalars['Int']['input'];
  pageSize: Scalars['Int']['input'];
  search?: InputMaybe<Scalars['String']['input']>;
}>;


export type StockPageQuery = { __typename?: 'Query', stockPage: { __typename?: 'StockDtoItems', numberOfStocks: number, items: Array<{ __typename?: 'StockDto', symbol: string, name: string, exchange: string, sector: string, industry: string, currency: string, description?: string | null, imageUrl?: string | null }> } };

export type StockDetailQueryVariables = Exact<{
  symbol: Scalars['String']['input'];
}>;


export type StockDetailQuery = { __typename?: 'Query', stock?: { __typename?: 'StockDetailDto', symbol: string, name: string, exchange: string, sector: string, industry: string, currency: string, description?: string | null, imageUrl?: string | null, overview?: { __typename?: 'StockOverviewDto', marketCapitalization?: number | null, dividendYield?: number | null, priceToEarningsTtm?: number | null, basicEpsTtm?: number | null, netIncome?: number | null, revenue?: number | null, sharesFloat?: number | null, beta1y?: number | null, nextReportDate?: string | null, reportPeriod?: string | null, epsEstimate?: number | null, revenueEstimate?: number | null, employeeCount?: number | null, employeeChange?: number | null, revenuePerEmployee?: number | null, netIncomePerEmployee?: number | null, ceo?: string | null, headquarters?: string | null, foundedYear?: number | null, ipoDate?: string | null, website?: string | null, cfiCode?: string | null, isin?: string | null, dataSource?: string | null, asOf?: string | null } | null } | null };

export type GlobalSearchQueryVariables = Exact<{
  search: Scalars['String']['input'];
  limit: Scalars['Int']['input'];
}>;


export type GlobalSearchQuery = { __typename?: 'Query', globalSearch: { __typename?: 'GlobalSearchDto', query: string, groups: Array<{ __typename?: 'SearchGroupDto', type: SearchResultType, label: string, items: Array<{ __typename?: 'SearchResultDto', type: SearchResultType, id: string, title: string, subtitle?: string | null, symbol?: string | null, href: string, imageUrl?: string | null }> }> } };

export type IndicesQueryVariables = Exact<{ [key: string]: never; }>;


export type IndicesQuery = { __typename?: 'Query', indices: { __typename?: 'IndicePerformanceDataDto', date?: string | null, items: Array<{ __typename?: 'IndicePerformanceDto', id: number, name: string, countryCode: string, regularMarketChangePercent: number, regularMarketPrice: number }> } };

export type SentimentQueryVariables = Exact<{ [key: string]: never; }>;


export type SentimentQuery = { __typename?: 'Query', sentiment?: { __typename?: 'SentimentSnapshotDto', date: string, score: number, rating: string, history: Array<{ __typename?: 'SentimentPointDto', date: string, value: number, rating?: string | null }>, indicators: Array<{ __typename?: 'SentimentIndicatorDto', key: string, name: string, value: number, rating: string, history: Array<{ __typename?: 'SentimentPointDto', date: string, value: number, rating?: string | null }> }> } | null };

export type TopNewsQueryVariables = Exact<{
  countries: Array<Scalars['String']['input']> | Scalars['String']['input'];
}>;


export type TopNewsQuery = { __typename?: 'Query', topNews: { __typename?: 'TopNewsDataDto', date?: string | null, items: Array<{ __typename?: 'TopNewsDto', id: number, text: string, date?: number | null, sentiment?: number | null, country?: string | null, source?: string | null, description?: string | null, url?: string | null }> } };

export type TopGainersQueryVariables = Exact<{
  countries: Array<Scalars['String']['input']> | Scalars['String']['input'];
  period: Scalars['String']['input'];
}>;


export type TopGainersQuery = { __typename?: 'Query', topGainers: { __typename?: 'GainersDataDto', date?: string | null, items: Array<{ __typename?: 'GainersDto', type: SectorType, change: number, country: string }> } };

export type TopLosersQueryVariables = Exact<{
  countries: Array<Scalars['String']['input']> | Scalars['String']['input'];
  period: Scalars['String']['input'];
}>;


export type TopLosersQuery = { __typename?: 'Query', topLosers: { __typename?: 'LosersDataDto', date?: string | null, items: Array<{ __typename?: 'LosersDto', type: SectorType, change: number, country: string }> } };

export type TopIndustriesQueryVariables = Exact<{
  countries: Array<Scalars['String']['input']> | Scalars['String']['input'];
  period: Scalars['String']['input'];
}>;


export type TopIndustriesQuery = { __typename?: 'Query', topIndustries: { __typename?: 'TopIndustriesDataDto', date?: string | null, items: Array<{ __typename?: 'TopIndustriesDto', type: SectorType, change: number, country: string }> } };

export type WorstIndustriesQueryVariables = Exact<{
  countries: Array<Scalars['String']['input']> | Scalars['String']['input'];
  period: Scalars['String']['input'];
}>;


export type WorstIndustriesQuery = { __typename?: 'Query', worstIndustries: { __typename?: 'WorstIndustriesDataDto', date?: string | null, items: Array<{ __typename?: 'WorstIndustriesDto', type: SectorType, change: number, country: string }> } };

export type SectorPerformanceQueryVariables = Exact<{
  countries: Array<Scalars['String']['input']> | Scalars['String']['input'];
}>;


export type SectorPerformanceQuery = { __typename?: 'Query', sectorPerformance: { __typename?: 'SectorPerformanceDataDto', date?: string | null, items: Array<{ __typename?: 'SectorPerformanceDto', type: SectorType, change: number, country: string }> } };

export type MapPerformanceQueryVariables = Exact<{ [key: string]: never; }>;


export type MapPerformanceQuery = { __typename?: 'Query', mapPerformance: Array<{ __typename?: 'TreeMapDto', sector: SectorType, companies: Array<{ __typename?: 'TreeMapCompanyDto', company: string, change: number }> }> };

export type DashboardPageQueryVariables = Exact<{
  first: Scalars['Int']['input'];
  after?: InputMaybe<Scalars['String']['input']>;
  countries: Array<Scalars['String']['input']> | Scalars['String']['input'];
  period: Scalars['String']['input'];
  indices: Scalars['Boolean']['input'];
  news: Scalars['Boolean']['input'];
  sectors: Scalars['Boolean']['input'];
  gainers: Scalars['Boolean']['input'];
  losers: Scalars['Boolean']['input'];
  topIndustries: Scalars['Boolean']['input'];
  worstIndustries: Scalars['Boolean']['input'];
}>;


export type DashboardPageQuery = { __typename?: 'Query', indices?: { __typename?: 'IndicePerformanceDataDto', date?: string | null, indicesConnection: { __typename?: 'DashboardConnectionOfIndicePerformanceDto', nodes: Array<{ __typename?: 'IndicePerformanceDto', id: number, name: string, countryCode: string, regularMarketChangePercent: number, regularMarketPrice: number }>, pageInfo: { __typename?: 'DashboardPageInfo', hasNextPage: boolean, endCursor?: string | null } } }, topNews?: { __typename?: 'TopNewsDataDto', date?: string | null, newsConnection: { __typename?: 'DashboardConnectionOfTopNewsDto', nodes: Array<{ __typename?: 'TopNewsDto', id: number, text: string, date?: number | null, sentiment?: number | null, country?: string | null, source?: string | null, description?: string | null, url?: string | null }>, pageInfo: { __typename?: 'DashboardPageInfo', hasNextPage: boolean, endCursor?: string | null } } }, sectorPerformance?: { __typename?: 'SectorPerformanceDataDto', date?: string | null, sectorsConnection: { __typename?: 'DashboardConnectionOfSectorPerformanceDto', nodes: Array<{ __typename?: 'SectorPerformanceDto', type: SectorType, change: number, country: string }>, pageInfo: { __typename?: 'DashboardPageInfo', hasNextPage: boolean, endCursor?: string | null } } }, topGainers?: { __typename?: 'GainersDataDto', date?: string | null, gainersConnection: { __typename?: 'DashboardConnectionOfGainersDto', nodes: Array<{ __typename?: 'GainersDto', type: SectorType, change: number, country: string }>, pageInfo: { __typename?: 'DashboardPageInfo', hasNextPage: boolean, endCursor?: string | null } } }, topLosers?: { __typename?: 'LosersDataDto', date?: string | null, losersConnection: { __typename?: 'DashboardConnectionOfLosersDto', nodes: Array<{ __typename?: 'LosersDto', type: SectorType, change: number, country: string }>, pageInfo: { __typename?: 'DashboardPageInfo', hasNextPage: boolean, endCursor?: string | null } } }, topIndustries?: { __typename?: 'TopIndustriesDataDto', date?: string | null, topIndustriesConnection: { __typename?: 'DashboardConnectionOfTopIndustriesDto', nodes: Array<{ __typename?: 'TopIndustriesDto', type: SectorType, change: number, country: string }>, pageInfo: { __typename?: 'DashboardPageInfo', hasNextPage: boolean, endCursor?: string | null } } }, worstIndustries?: { __typename?: 'WorstIndustriesDataDto', date?: string | null, worstIndustriesConnection: { __typename?: 'DashboardConnectionOfWorstIndustriesDto', nodes: Array<{ __typename?: 'WorstIndustriesDto', type: SectorType, change: number, country: string }>, pageInfo: { __typename?: 'DashboardPageInfo', hasNextPage: boolean, endCursor?: string | null } } } };

export type MarketDataUpdatedSubscriptionVariables = Exact<{ [key: string]: never; }>;


export type MarketDataUpdatedSubscription = { __typename?: 'Subscription', marketDataUpdated: { __typename?: 'MarketDataUpdate', updatedAt: string, fields: Array<string> } };


export const SessionDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"Session"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"session"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"authenticated"}},{"kind":"Field","name":{"kind":"Name","value":"email"}}]}}]}}]} as unknown as DocumentNode<SessionQuery, SessionQueryVariables>;
export const RegisterDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"Register"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"email"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"password"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"register"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"email"},"value":{"kind":"Variable","name":{"kind":"Name","value":"email"}}},{"kind":"Argument","name":{"kind":"Name","value":"password"},"value":{"kind":"Variable","name":{"kind":"Name","value":"password"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"authenticated"}},{"kind":"Field","name":{"kind":"Name","value":"email"}}]}}]}}]} as unknown as DocumentNode<RegisterMutation, RegisterMutationVariables>;
export const LoginDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"Login"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"email"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"password"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"login"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"email"},"value":{"kind":"Variable","name":{"kind":"Name","value":"email"}}},{"kind":"Argument","name":{"kind":"Name","value":"password"},"value":{"kind":"Variable","name":{"kind":"Name","value":"password"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"authenticated"}},{"kind":"Field","name":{"kind":"Name","value":"email"}}]}}]}}]} as unknown as DocumentNode<LoginMutation, LoginMutationVariables>;
export const LogoutDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"Logout"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"logout"}}]}}]} as unknown as DocumentNode<LogoutMutation, LogoutMutationVariables>;
export const WatchlistConnectionDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"WatchlistConnection"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"first"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"after"}},"type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"watchlistConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"itemCount"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}}]} as unknown as DocumentNode<WatchlistConnectionQuery, WatchlistConnectionQueryVariables>;
export const WatchlistItemsDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"WatchlistItems"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"id"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"UUID"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"first"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"after"}},"type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"watchlist"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"id"},"value":{"kind":"Variable","name":{"kind":"Name","value":"id"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"itemsConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"totalCount"}},{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"isin"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"ticker"}},{"kind":"Field","name":{"kind":"Name","value":"themeId"}},{"kind":"Field","name":{"kind":"Name","value":"assetType"}},{"kind":"Field","name":{"kind":"Name","value":"stockSymbol"}},{"kind":"Field","name":{"kind":"Name","value":"lazyPortfolioId"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}}]}}]} as unknown as DocumentNode<WatchlistItemsQuery, WatchlistItemsQueryVariables>;
export const CreateWatchlistDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"CreateWatchlist"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"name"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"createWatchlist"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"name"},"value":{"kind":"Variable","name":{"kind":"Name","value":"name"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"name"}}]}}]}}]} as unknown as DocumentNode<CreateWatchlistMutation, CreateWatchlistMutationVariables>;
export const UpdateWatchlistDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"UpdateWatchlist"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"id"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"UUID"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"name"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"updateWatchlist"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"id"},"value":{"kind":"Variable","name":{"kind":"Name","value":"id"}}},{"kind":"Argument","name":{"kind":"Name","value":"name"},"value":{"kind":"Variable","name":{"kind":"Name","value":"name"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"name"}}]}}]}}]} as unknown as DocumentNode<UpdateWatchlistMutation, UpdateWatchlistMutationVariables>;
export const DeleteWatchlistDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"DeleteWatchlist"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"id"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"UUID"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"deleteWatchlist"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"id"},"value":{"kind":"Variable","name":{"kind":"Name","value":"id"}}}]}]}}]} as unknown as DocumentNode<DeleteWatchlistMutation, DeleteWatchlistMutationVariables>;
export const AddEtfToWatchlistDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"AddEtfToWatchlist"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"watchlistId"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"UUID"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"theme"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"isin"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Long"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"addEtfToWatchlist"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"watchlistId"},"value":{"kind":"Variable","name":{"kind":"Name","value":"watchlistId"}}},{"kind":"Argument","name":{"kind":"Name","value":"theme"},"value":{"kind":"Variable","name":{"kind":"Name","value":"theme"}}},{"kind":"Argument","name":{"kind":"Name","value":"isin"},"value":{"kind":"Variable","name":{"kind":"Name","value":"isin"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"isin"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"ticker"}},{"kind":"Field","name":{"kind":"Name","value":"themeId"}}]}}]}}]} as unknown as DocumentNode<AddEtfToWatchlistMutation, AddEtfToWatchlistMutationVariables>;
export const RemoveWatchlistItemDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"RemoveWatchlistItem"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"watchlistId"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"UUID"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"itemId"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"UUID"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"removeWatchlistItem"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"watchlistId"},"value":{"kind":"Variable","name":{"kind":"Name","value":"watchlistId"}}},{"kind":"Argument","name":{"kind":"Name","value":"itemId"},"value":{"kind":"Variable","name":{"kind":"Name","value":"itemId"}}}]}]}}]} as unknown as DocumentNode<RemoveWatchlistItemMutation, RemoveWatchlistItemMutationVariables>;
export const PortfolioConnectionDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"PortfolioConnection"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"first"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"after"}},"type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"portfolioConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"totalCount"}},{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"name"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}}]} as unknown as DocumentNode<PortfolioConnectionQuery, PortfolioConnectionQueryVariables>;
export const PortfolioPurchasesDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"PortfolioPurchases"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"id"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"UUID"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"first"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"after"}},"type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"portfolio"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"id"},"value":{"kind":"Variable","name":{"kind":"Name","value":"id"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"purchasesConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"totalCount"}},{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"isin"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"themeId"}},{"kind":"Field","name":{"kind":"Name","value":"pricePerShare"}},{"kind":"Field","name":{"kind":"Name","value":"shares"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}},{"kind":"Field","name":{"kind":"Name","value":"stockPurchasesConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"totalCount"}},{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"symbol"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"pricePerShare"}},{"kind":"Field","name":{"kind":"Name","value":"shares"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}}]}}]} as unknown as DocumentNode<PortfolioPurchasesQuery, PortfolioPurchasesQueryVariables>;
export const PersonalOverviewSummaryDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"PersonalOverviewSummary"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"personalOverviewSummary"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"watchlistCount"}},{"kind":"Field","name":{"kind":"Name","value":"watchlistItemCount"}},{"kind":"Field","name":{"kind":"Name","value":"portfolioCount"}},{"kind":"Field","name":{"kind":"Name","value":"portfolioPurchaseCount"}}]}}]}}]} as unknown as DocumentNode<PersonalOverviewSummaryQuery, PersonalOverviewSummaryQueryVariables>;
export const CreatePortfolioDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"CreatePortfolio"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"name"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"createPortfolio"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"name"},"value":{"kind":"Variable","name":{"kind":"Name","value":"name"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"name"}}]}}]}}]} as unknown as DocumentNode<CreatePortfolioMutation, CreatePortfolioMutationVariables>;
export const UpdatePortfolioDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"UpdatePortfolio"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"id"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"UUID"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"name"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"updatePortfolio"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"id"},"value":{"kind":"Variable","name":{"kind":"Name","value":"id"}}},{"kind":"Argument","name":{"kind":"Name","value":"name"},"value":{"kind":"Variable","name":{"kind":"Name","value":"name"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"name"}}]}}]}}]} as unknown as DocumentNode<UpdatePortfolioMutation, UpdatePortfolioMutationVariables>;
export const DeletePortfolioDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"DeletePortfolio"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"id"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"UUID"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"deletePortfolio"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"id"},"value":{"kind":"Variable","name":{"kind":"Name","value":"id"}}}]}]}}]} as unknown as DocumentNode<DeletePortfolioMutation, DeletePortfolioMutationVariables>;
export const AddEtfPurchaseDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"AddEtfPurchase"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"portfolioId"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"UUID"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"theme"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"isin"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Long"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"pricePerShare"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Decimal"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"shares"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Decimal"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"addEtfPurchase"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"portfolioId"},"value":{"kind":"Variable","name":{"kind":"Name","value":"portfolioId"}}},{"kind":"Argument","name":{"kind":"Name","value":"theme"},"value":{"kind":"Variable","name":{"kind":"Name","value":"theme"}}},{"kind":"Argument","name":{"kind":"Name","value":"isin"},"value":{"kind":"Variable","name":{"kind":"Name","value":"isin"}}},{"kind":"Argument","name":{"kind":"Name","value":"pricePerShare"},"value":{"kind":"Variable","name":{"kind":"Name","value":"pricePerShare"}}},{"kind":"Argument","name":{"kind":"Name","value":"shares"},"value":{"kind":"Variable","name":{"kind":"Name","value":"shares"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"isin"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"themeId"}},{"kind":"Field","name":{"kind":"Name","value":"pricePerShare"}},{"kind":"Field","name":{"kind":"Name","value":"shares"}}]}}]}}]} as unknown as DocumentNode<AddEtfPurchaseMutation, AddEtfPurchaseMutationVariables>;
export const RemovePortfolioPurchaseDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"mutation","name":{"kind":"Name","value":"RemovePortfolioPurchase"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"portfolioId"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"UUID"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"purchaseId"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"UUID"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"removePortfolioPurchase"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"portfolioId"},"value":{"kind":"Variable","name":{"kind":"Name","value":"portfolioId"}}},{"kind":"Argument","name":{"kind":"Name","value":"purchaseId"},"value":{"kind":"Variable","name":{"kind":"Name","value":"purchaseId"}}}]}]}}]} as unknown as DocumentNode<RemovePortfolioPurchaseMutation, RemovePortfolioPurchaseMutationVariables>;
export const LazyPortfolioByIdDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"LazyPortfolioById"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"id"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"lazyPortfolioById"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"id"},"value":{"kind":"Variable","name":{"kind":"Name","value":"id"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"description"}},{"kind":"Field","name":{"kind":"Name","value":"oneDay"}},{"kind":"Field","name":{"kind":"Name","value":"ytd"}},{"kind":"Field","name":{"kind":"Name","value":"dividendYield"}},{"kind":"Field","name":{"kind":"Name","value":"performanceRank"}},{"kind":"Field","name":{"kind":"Name","value":"maxDrawdown"}},{"kind":"Field","name":{"kind":"Name","value":"expenseRatio"}},{"kind":"Field","name":{"kind":"Name","value":"sharpeRatio"}},{"kind":"Field","name":{"kind":"Name","value":"items"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"weight"}},{"kind":"Field","name":{"kind":"Name","value":"ticker"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"themes"}},{"kind":"Field","name":{"kind":"Name","value":"type"}}]}}]}}]}}]} as unknown as DocumentNode<LazyPortfolioByIdQuery, LazyPortfolioByIdQueryVariables>;
export const LazyPortfolioConnectionDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"LazyPortfolioConnection"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"first"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"after"}},"type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"lazyPortfolioConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"totalCount"}},{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"description"}},{"kind":"Field","name":{"kind":"Name","value":"oneDay"}},{"kind":"Field","name":{"kind":"Name","value":"ytd"}},{"kind":"Field","name":{"kind":"Name","value":"dividendYield"}},{"kind":"Field","name":{"kind":"Name","value":"performanceRank"}},{"kind":"Field","name":{"kind":"Name","value":"maxDrawdown"}},{"kind":"Field","name":{"kind":"Name","value":"expenseRatio"}},{"kind":"Field","name":{"kind":"Name","value":"sharpeRatio"}},{"kind":"Field","name":{"kind":"Name","value":"items"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"weight"}},{"kind":"Field","name":{"kind":"Name","value":"ticker"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"themes"}},{"kind":"Field","name":{"kind":"Name","value":"type"}}]}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}}]} as unknown as DocumentNode<LazyPortfolioConnectionQuery, LazyPortfolioConnectionQueryVariables>;
export const LazyPortfolioHoldingsDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"LazyPortfolioHoldings"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"id"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"first"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"after"}},"type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"lazyPortfolioById"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"id"},"value":{"kind":"Variable","name":{"kind":"Name","value":"id"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"holdingsConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"totalCount"}},{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"weight"}},{"kind":"Field","name":{"kind":"Name","value":"ticker"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"themes"}},{"kind":"Field","name":{"kind":"Name","value":"type"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}}]}}]} as unknown as DocumentNode<LazyPortfolioHoldingsQuery, LazyPortfolioHoldingsQueryVariables>;
export const EtfsDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"Etfs"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"first"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"after"}},"type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"search"}},"type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"etfThemes"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}},{"kind":"Argument","name":{"kind":"Name","value":"search"},"value":{"kind":"Variable","name":{"kind":"Name","value":"search"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"totalCount"}},{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"theme"}},{"kind":"Field","name":{"kind":"Name","value":"description"}},{"kind":"Field","name":{"kind":"Name","value":"imageUrl"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}}]} as unknown as DocumentNode<EtfsQuery, EtfsQueryVariables>;
export const EtfFundDetailsDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"EtfFundDetails"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"theme"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"isin"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Long"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"etfById"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"id"},"value":{"kind":"Variable","name":{"kind":"Name","value":"theme"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"name"}}]}},{"kind":"Field","name":{"kind":"Name","value":"etfFund"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"theme"},"value":{"kind":"Variable","name":{"kind":"Name","value":"theme"}}},{"kind":"Argument","name":{"kind":"Name","value":"isin"},"value":{"kind":"Variable","name":{"kind":"Name","value":"isin"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"isin"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"fundSize"}},{"kind":"Field","name":{"kind":"Name","value":"ter"}},{"kind":"Field","name":{"kind":"Name","value":"useOfProfits"}},{"kind":"Field","name":{"kind":"Name","value":"fundDomicile"}},{"kind":"Field","name":{"kind":"Name","value":"replicationMethod"}}]}}]}}]} as unknown as DocumentNode<EtfFundDetailsQuery, EtfFundDetailsQueryVariables>;
export const EtfThemeDetailDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"EtfThemeDetail"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"id"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"etfById"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"id"},"value":{"kind":"Variable","name":{"kind":"Name","value":"id"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"imageUrl"}},{"kind":"Field","name":{"kind":"Name","value":"description"}}]}}]}}]} as unknown as DocumentNode<EtfThemeDetailQuery, EtfThemeDetailQueryVariables>;
export const EtfThemeFundsDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"EtfThemeFunds"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"id"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"first"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"after"}},"type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"search"}},"type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"etfThemeFunds"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"id"},"value":{"kind":"Variable","name":{"kind":"Name","value":"id"}}},{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}},{"kind":"Argument","name":{"kind":"Name","value":"search"},"value":{"kind":"Variable","name":{"kind":"Name","value":"search"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"totalCount"}},{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"isin"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"fundSize"}},{"kind":"Field","name":{"kind":"Name","value":"ter"}},{"kind":"Field","name":{"kind":"Name","value":"useOfProfits"}},{"kind":"Field","name":{"kind":"Name","value":"fundDomicile"}},{"kind":"Field","name":{"kind":"Name","value":"replicationMethod"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}}]} as unknown as DocumentNode<EtfThemeFundsQuery, EtfThemeFundsQueryVariables>;
export const StockPageDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"StockPage"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"pageNumber"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"pageSize"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"search"}},"type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"stockPage"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"pageNumber"},"value":{"kind":"Variable","name":{"kind":"Name","value":"pageNumber"}}},{"kind":"Argument","name":{"kind":"Name","value":"pageSize"},"value":{"kind":"Variable","name":{"kind":"Name","value":"pageSize"}}},{"kind":"Argument","name":{"kind":"Name","value":"search"},"value":{"kind":"Variable","name":{"kind":"Name","value":"search"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"numberOfStocks"}},{"kind":"Field","name":{"kind":"Name","value":"items"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"symbol"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"exchange"}},{"kind":"Field","name":{"kind":"Name","value":"sector"}},{"kind":"Field","name":{"kind":"Name","value":"industry"}},{"kind":"Field","name":{"kind":"Name","value":"currency"}},{"kind":"Field","name":{"kind":"Name","value":"description"}},{"kind":"Field","name":{"kind":"Name","value":"imageUrl"}}]}}]}}]}}]} as unknown as DocumentNode<StockPageQuery, StockPageQueryVariables>;
export const StockDetailDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"StockDetail"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"symbol"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"stock"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"symbol"},"value":{"kind":"Variable","name":{"kind":"Name","value":"symbol"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"symbol"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"exchange"}},{"kind":"Field","name":{"kind":"Name","value":"sector"}},{"kind":"Field","name":{"kind":"Name","value":"industry"}},{"kind":"Field","name":{"kind":"Name","value":"currency"}},{"kind":"Field","name":{"kind":"Name","value":"description"}},{"kind":"Field","name":{"kind":"Name","value":"imageUrl"}},{"kind":"Field","name":{"kind":"Name","value":"overview"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"marketCapitalization"}},{"kind":"Field","name":{"kind":"Name","value":"dividendYield"}},{"kind":"Field","name":{"kind":"Name","value":"priceToEarningsTtm"}},{"kind":"Field","name":{"kind":"Name","value":"basicEpsTtm"}},{"kind":"Field","name":{"kind":"Name","value":"netIncome"}},{"kind":"Field","name":{"kind":"Name","value":"revenue"}},{"kind":"Field","name":{"kind":"Name","value":"sharesFloat"}},{"kind":"Field","name":{"kind":"Name","value":"beta1y"}},{"kind":"Field","name":{"kind":"Name","value":"nextReportDate"}},{"kind":"Field","name":{"kind":"Name","value":"reportPeriod"}},{"kind":"Field","name":{"kind":"Name","value":"epsEstimate"}},{"kind":"Field","name":{"kind":"Name","value":"revenueEstimate"}},{"kind":"Field","name":{"kind":"Name","value":"employeeCount"}},{"kind":"Field","name":{"kind":"Name","value":"employeeChange"}},{"kind":"Field","name":{"kind":"Name","value":"revenuePerEmployee"}},{"kind":"Field","name":{"kind":"Name","value":"netIncomePerEmployee"}},{"kind":"Field","name":{"kind":"Name","value":"ceo"}},{"kind":"Field","name":{"kind":"Name","value":"headquarters"}},{"kind":"Field","name":{"kind":"Name","value":"foundedYear"}},{"kind":"Field","name":{"kind":"Name","value":"ipoDate"}},{"kind":"Field","name":{"kind":"Name","value":"website"}},{"kind":"Field","name":{"kind":"Name","value":"cfiCode"}},{"kind":"Field","name":{"kind":"Name","value":"isin"}},{"kind":"Field","name":{"kind":"Name","value":"dataSource"}},{"kind":"Field","name":{"kind":"Name","value":"asOf"}}]}}]}}]}}]} as unknown as DocumentNode<StockDetailQuery, StockDetailQueryVariables>;
export const GlobalSearchDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"GlobalSearch"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"search"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"limit"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"globalSearch"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"search"},"value":{"kind":"Variable","name":{"kind":"Name","value":"search"}}},{"kind":"Argument","name":{"kind":"Name","value":"limit"},"value":{"kind":"Variable","name":{"kind":"Name","value":"limit"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"query"}},{"kind":"Field","name":{"kind":"Name","value":"groups"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"type"}},{"kind":"Field","name":{"kind":"Name","value":"label"}},{"kind":"Field","name":{"kind":"Name","value":"items"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"type"}},{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"title"}},{"kind":"Field","name":{"kind":"Name","value":"subtitle"}},{"kind":"Field","name":{"kind":"Name","value":"symbol"}},{"kind":"Field","name":{"kind":"Name","value":"href"}},{"kind":"Field","name":{"kind":"Name","value":"imageUrl"}}]}}]}}]}}]}}]} as unknown as DocumentNode<GlobalSearchQuery, GlobalSearchQueryVariables>;
export const IndicesDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"Indices"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"indices"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"items"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"countryCode"}},{"kind":"Field","name":{"kind":"Name","value":"regularMarketChangePercent"}},{"kind":"Field","name":{"kind":"Name","value":"regularMarketPrice"}}]}}]}}]}}]} as unknown as DocumentNode<IndicesQuery, IndicesQueryVariables>;
export const SentimentDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"Sentiment"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"sentiment"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"score"}},{"kind":"Field","name":{"kind":"Name","value":"rating"}},{"kind":"Field","name":{"kind":"Name","value":"history"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"value"}},{"kind":"Field","name":{"kind":"Name","value":"rating"}}]}},{"kind":"Field","name":{"kind":"Name","value":"indicators"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"key"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"value"}},{"kind":"Field","name":{"kind":"Name","value":"rating"}},{"kind":"Field","name":{"kind":"Name","value":"history"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"value"}},{"kind":"Field","name":{"kind":"Name","value":"rating"}}]}}]}}]}}]}}]} as unknown as DocumentNode<SentimentQuery, SentimentQueryVariables>;
export const TopNewsDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"TopNews"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"countries"}},"type":{"kind":"NonNullType","type":{"kind":"ListType","type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"topNews"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"countries"},"value":{"kind":"Variable","name":{"kind":"Name","value":"countries"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"items"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"text"}},{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"sentiment"}},{"kind":"Field","name":{"kind":"Name","value":"country"}},{"kind":"Field","name":{"kind":"Name","value":"source"}},{"kind":"Field","name":{"kind":"Name","value":"description"}},{"kind":"Field","name":{"kind":"Name","value":"url"}}]}}]}}]}}]} as unknown as DocumentNode<TopNewsQuery, TopNewsQueryVariables>;
export const TopGainersDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"TopGainers"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"countries"}},"type":{"kind":"NonNullType","type":{"kind":"ListType","type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"period"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"topGainers"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"countries"},"value":{"kind":"Variable","name":{"kind":"Name","value":"countries"}}},{"kind":"Argument","name":{"kind":"Name","value":"period"},"value":{"kind":"Variable","name":{"kind":"Name","value":"period"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"items"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"type"}},{"kind":"Field","name":{"kind":"Name","value":"change"}},{"kind":"Field","name":{"kind":"Name","value":"country"}}]}}]}}]}}]} as unknown as DocumentNode<TopGainersQuery, TopGainersQueryVariables>;
export const TopLosersDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"TopLosers"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"countries"}},"type":{"kind":"NonNullType","type":{"kind":"ListType","type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"period"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"topLosers"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"countries"},"value":{"kind":"Variable","name":{"kind":"Name","value":"countries"}}},{"kind":"Argument","name":{"kind":"Name","value":"period"},"value":{"kind":"Variable","name":{"kind":"Name","value":"period"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"items"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"type"}},{"kind":"Field","name":{"kind":"Name","value":"change"}},{"kind":"Field","name":{"kind":"Name","value":"country"}}]}}]}}]}}]} as unknown as DocumentNode<TopLosersQuery, TopLosersQueryVariables>;
export const TopIndustriesDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"TopIndustries"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"countries"}},"type":{"kind":"NonNullType","type":{"kind":"ListType","type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"period"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"topIndustries"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"countries"},"value":{"kind":"Variable","name":{"kind":"Name","value":"countries"}}},{"kind":"Argument","name":{"kind":"Name","value":"period"},"value":{"kind":"Variable","name":{"kind":"Name","value":"period"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"items"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"type"}},{"kind":"Field","name":{"kind":"Name","value":"change"}},{"kind":"Field","name":{"kind":"Name","value":"country"}}]}}]}}]}}]} as unknown as DocumentNode<TopIndustriesQuery, TopIndustriesQueryVariables>;
export const WorstIndustriesDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"WorstIndustries"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"countries"}},"type":{"kind":"NonNullType","type":{"kind":"ListType","type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"period"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"worstIndustries"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"countries"},"value":{"kind":"Variable","name":{"kind":"Name","value":"countries"}}},{"kind":"Argument","name":{"kind":"Name","value":"period"},"value":{"kind":"Variable","name":{"kind":"Name","value":"period"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"items"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"type"}},{"kind":"Field","name":{"kind":"Name","value":"change"}},{"kind":"Field","name":{"kind":"Name","value":"country"}}]}}]}}]}}]} as unknown as DocumentNode<WorstIndustriesQuery, WorstIndustriesQueryVariables>;
export const SectorPerformanceDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"SectorPerformance"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"countries"}},"type":{"kind":"NonNullType","type":{"kind":"ListType","type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"sectorPerformance"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"countries"},"value":{"kind":"Variable","name":{"kind":"Name","value":"countries"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"items"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"type"}},{"kind":"Field","name":{"kind":"Name","value":"change"}},{"kind":"Field","name":{"kind":"Name","value":"country"}}]}}]}}]}}]} as unknown as DocumentNode<SectorPerformanceQuery, SectorPerformanceQueryVariables>;
export const MapPerformanceDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"MapPerformance"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"mapPerformance"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"sector"}},{"kind":"Field","name":{"kind":"Name","value":"companies"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"company"}},{"kind":"Field","name":{"kind":"Name","value":"change"}}]}}]}}]}}]} as unknown as DocumentNode<MapPerformanceQuery, MapPerformanceQueryVariables>;
export const DashboardPageDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"query","name":{"kind":"Name","value":"DashboardPage"},"variableDefinitions":[{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"first"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Int"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"after"}},"type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"countries"}},"type":{"kind":"NonNullType","type":{"kind":"ListType","type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"period"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"String"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"indices"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Boolean"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"news"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Boolean"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"sectors"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Boolean"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"gainers"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Boolean"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"losers"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Boolean"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"topIndustries"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Boolean"}}}},{"kind":"VariableDefinition","variable":{"kind":"Variable","name":{"kind":"Name","value":"worstIndustries"}},"type":{"kind":"NonNullType","type":{"kind":"NamedType","name":{"kind":"Name","value":"Boolean"}}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"indices"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"directives":[{"kind":"Directive","name":{"kind":"Name","value":"include"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"if"},"value":{"kind":"Variable","name":{"kind":"Name","value":"indices"}}}]}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"indicesConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"name"}},{"kind":"Field","name":{"kind":"Name","value":"countryCode"}},{"kind":"Field","name":{"kind":"Name","value":"regularMarketChangePercent"}},{"kind":"Field","name":{"kind":"Name","value":"regularMarketPrice"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}},{"kind":"Field","name":{"kind":"Name","value":"topNews"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"countries"},"value":{"kind":"Variable","name":{"kind":"Name","value":"countries"}}},{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"directives":[{"kind":"Directive","name":{"kind":"Name","value":"include"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"if"},"value":{"kind":"Variable","name":{"kind":"Name","value":"news"}}}]}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"newsConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"id"}},{"kind":"Field","name":{"kind":"Name","value":"text"}},{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"sentiment"}},{"kind":"Field","name":{"kind":"Name","value":"country"}},{"kind":"Field","name":{"kind":"Name","value":"source"}},{"kind":"Field","name":{"kind":"Name","value":"description"}},{"kind":"Field","name":{"kind":"Name","value":"url"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}},{"kind":"Field","name":{"kind":"Name","value":"sectorPerformance"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"countries"},"value":{"kind":"Variable","name":{"kind":"Name","value":"countries"}}},{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"directives":[{"kind":"Directive","name":{"kind":"Name","value":"include"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"if"},"value":{"kind":"Variable","name":{"kind":"Name","value":"sectors"}}}]}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"sectorsConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"type"}},{"kind":"Field","name":{"kind":"Name","value":"change"}},{"kind":"Field","name":{"kind":"Name","value":"country"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}},{"kind":"Field","name":{"kind":"Name","value":"topGainers"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"countries"},"value":{"kind":"Variable","name":{"kind":"Name","value":"countries"}}},{"kind":"Argument","name":{"kind":"Name","value":"period"},"value":{"kind":"Variable","name":{"kind":"Name","value":"period"}}},{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"directives":[{"kind":"Directive","name":{"kind":"Name","value":"include"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"if"},"value":{"kind":"Variable","name":{"kind":"Name","value":"gainers"}}}]}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"gainersConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"type"}},{"kind":"Field","name":{"kind":"Name","value":"change"}},{"kind":"Field","name":{"kind":"Name","value":"country"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}},{"kind":"Field","name":{"kind":"Name","value":"topLosers"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"countries"},"value":{"kind":"Variable","name":{"kind":"Name","value":"countries"}}},{"kind":"Argument","name":{"kind":"Name","value":"period"},"value":{"kind":"Variable","name":{"kind":"Name","value":"period"}}},{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"directives":[{"kind":"Directive","name":{"kind":"Name","value":"include"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"if"},"value":{"kind":"Variable","name":{"kind":"Name","value":"losers"}}}]}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"losersConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"type"}},{"kind":"Field","name":{"kind":"Name","value":"change"}},{"kind":"Field","name":{"kind":"Name","value":"country"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}},{"kind":"Field","name":{"kind":"Name","value":"topIndustries"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"countries"},"value":{"kind":"Variable","name":{"kind":"Name","value":"countries"}}},{"kind":"Argument","name":{"kind":"Name","value":"period"},"value":{"kind":"Variable","name":{"kind":"Name","value":"period"}}},{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"directives":[{"kind":"Directive","name":{"kind":"Name","value":"include"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"if"},"value":{"kind":"Variable","name":{"kind":"Name","value":"topIndustries"}}}]}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"topIndustriesConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"type"}},{"kind":"Field","name":{"kind":"Name","value":"change"}},{"kind":"Field","name":{"kind":"Name","value":"country"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}},{"kind":"Field","name":{"kind":"Name","value":"worstIndustries"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"countries"},"value":{"kind":"Variable","name":{"kind":"Name","value":"countries"}}},{"kind":"Argument","name":{"kind":"Name","value":"period"},"value":{"kind":"Variable","name":{"kind":"Name","value":"period"}}},{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"directives":[{"kind":"Directive","name":{"kind":"Name","value":"include"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"if"},"value":{"kind":"Variable","name":{"kind":"Name","value":"worstIndustries"}}}]}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"date"}},{"kind":"Field","name":{"kind":"Name","value":"worstIndustriesConnection"},"arguments":[{"kind":"Argument","name":{"kind":"Name","value":"first"},"value":{"kind":"Variable","name":{"kind":"Name","value":"first"}}},{"kind":"Argument","name":{"kind":"Name","value":"after"},"value":{"kind":"Variable","name":{"kind":"Name","value":"after"}}}],"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"nodes"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"type"}},{"kind":"Field","name":{"kind":"Name","value":"change"}},{"kind":"Field","name":{"kind":"Name","value":"country"}}]}},{"kind":"Field","name":{"kind":"Name","value":"pageInfo"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"hasNextPage"}},{"kind":"Field","name":{"kind":"Name","value":"endCursor"}}]}}]}}]}}]}}]} as unknown as DocumentNode<DashboardPageQuery, DashboardPageQueryVariables>;
export const MarketDataUpdatedDocument = {"kind":"Document","definitions":[{"kind":"OperationDefinition","operation":"subscription","name":{"kind":"Name","value":"MarketDataUpdated"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"marketDataUpdated"},"selectionSet":{"kind":"SelectionSet","selections":[{"kind":"Field","name":{"kind":"Name","value":"updatedAt"}},{"kind":"Field","name":{"kind":"Name","value":"fields"}}]}}]}}]} as unknown as DocumentNode<MarketDataUpdatedSubscription, MarketDataUpdatedSubscriptionVariables>;