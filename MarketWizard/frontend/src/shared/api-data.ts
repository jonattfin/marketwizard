import {
  LazyItemType as GraphLazyItemType,
  SectorType as GraphSectorType,
} from "@/gql/generated";
import {
  type LazyPortfolioItemType,
  type LazyPortfolioType,
  SectorType,
} from "@/shared/types";

const sectors: Record<GraphSectorType, SectorType> = {
  [GraphSectorType.BasicMaterials]: SectorType.BasicMaterials,
  [GraphSectorType.Telecom]: SectorType.Telecom,
  [GraphSectorType.ConsumerGoods]: SectorType.ConsumerGoods,
  [GraphSectorType.CustomerStaples]: SectorType.CustomerStaples,
  [GraphSectorType.ConsumerServices]: SectorType.ConsumerServices,
  [GraphSectorType.Energy]: SectorType.Energy,
  [GraphSectorType.Financials]: SectorType.Financials,
  [GraphSectorType.HealthCare]: SectorType.HealthCare,
  [GraphSectorType.Industrials]: SectorType.Industrials,
  [GraphSectorType.Materials]: SectorType.Materials,
  [GraphSectorType.Utilities]: SectorType.Utilities,
  [GraphSectorType.Technology]: SectorType.Technology,
};

const lazyItemTypes: Record<GraphLazyItemType, LazyPortfolioItemType["type"]> =
  {
    [GraphLazyItemType.S]: "s",
    [GraphLazyItemType.C]: "c",
    [GraphLazyItemType.F]: "f",
  };

export function normalizeLazyItemType(
  type: GraphLazyItemType,
): LazyPortfolioItemType["type"] {
  return lazyItemTypes[type];
}

export function normalizeSector(sector: GraphSectorType): SectorType {
  return sectors[sector];
}

export function normalizePortfolio(portfolio: {
  id: number;
  name: string;
  description?: string | null;
  oneDay: number;
  ytd: number;
  dividendYield: number;
  performanceRank: number;
  maxDrawdown: number;
  expenseRatio: number;
  sharpeRatio: number;
  items: {
    id: number;
    weight: number;
    ticker: string;
    name: string;
    themes: string;
    type: GraphLazyItemType;
  }[];
}): LazyPortfolioType {
  return {
    id: portfolio.id,
    name: portfolio.name,
    description: portfolio.description ?? undefined,
    "1d": portfolio.oneDay,
    ytd: portfolio.ytd,
    dividendYield: portfolio.dividendYield,
    performanceRank: portfolio.performanceRank,
    maxDrawdown: portfolio.maxDrawdown,
    expenseRatio: portfolio.expenseRatio,
    sharpeRatio: portfolio.sharpeRatio,
    items: portfolio.items.map((item) => ({
      ...item,
      type: normalizeLazyItemType(item.type),
    })),
  };
}
