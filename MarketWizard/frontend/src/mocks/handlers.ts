import { HttpResponse, http } from "msw";

type GraphQLPayload = {
  operationName?: string;
  query?: string;
  variables?: Record<string, unknown>;
};

type Watchlist = {
  id: string;
  name: string;
  itemCount: number;
  items: Array<Record<string, unknown>>;
};

type Portfolio = {
  id: string;
  name: string;
  etfPurchases: Array<Record<string, unknown>>;
  stockPurchases: Array<Record<string, unknown>>;
};

let session: { authenticated: boolean; email: string | null } = {
  authenticated: true,
  email: "demo@marketwizard.local",
};

const watchlists: Watchlist[] = [
  {
    id: "7bd0ad98-1e5f-4fb5-a7bd-5011f41d3ea1",
    name: "Magnificent 7",
    itemCount: 2,
    items: [
      {
        id: "ef019a5c-8c7d-4df4-baf4-7edc7e8c1e11",
        isin: null,
        name: "Apple",
        ticker: "AAPL",
        themeId: null,
        assetType: "Stock",
        stockSymbol: "AAPL",
        lazyPortfolioId: null,
      },
      {
        id: "f0dbefea-02ad-4dc5-a6bb-8b2e2f1cb1c9",
        isin: null,
        name: "Microsoft",
        ticker: "MSFT",
        themeId: null,
        assetType: "Stock",
        stockSymbol: "MSFT",
        lazyPortfolioId: null,
      },
    ],
  },
];

const portfolios: Portfolio[] = [
  {
    id: "a5fd3c2c-9fe4-4f5c-bc0e-31f1a5e43e72",
    name: "Core portfolio",
    etfPurchases: [
      {
        id: "d819752c-bf10-49ca-b41e-a107dce10d55",
        isin: 853858,
        name: "Vanguard FTSE All-World UCITS ETF",
        themeId: 3,
        pricePerShare: 104.25,
        shares: 12,
      },
    ],
    stockPurchases: [],
  },
];

const indices = [
  {
    id: "SPX",
    name: "S&P 500",
    countryCode: "US",
    regularMarketChangePercent: 0.82,
    regularMarketPrice: 6086.37,
  },
  {
    id: "NDX",
    name: "Nasdaq 100",
    countryCode: "US",
    regularMarketChangePercent: 1.13,
    regularMarketPrice: 21457.62,
  },
  {
    id: "STOXX",
    name: "STOXX Europe 600",
    countryCode: "EU",
    regularMarketChangePercent: -0.24,
    regularMarketPrice: 523.18,
  },
];

const sectorTypes = [
  "Technology",
  "Health Care",
  "Financials",
  "Industrials",
  "Energy",
];

const itemChanges = (offset = 0) =>
  sectorTypes.map((type, index) => ({
    type,
    change: 1.8 - index * 0.65 + offset,
    country: "United States",
  }));

const news = [
  {
    id: 1,
    text: "Markets rise as technology shares lead gains",
    date: "2026-12-14T20:00:00Z",
    sentiment: 0.72,
    country: "United States",
    source: "MarketWizard",
    description: "Technology stocks supported a broad risk-on session.",
    url: "https://example.com/market-news",
  },
];

const lazyPortfolios = [
  {
    id: 1,
    name: "Ray Dalio All Weather",
    description:
      "A diversified balanced portfolio designed for multiple economic environments.",
    oneDay: 0.42,
    ytd: 8.7,
    dividendYield: 2.4,
    performanceRank: 1,
    maxDrawdown: -8.2,
    expenseRatio: 0.18,
    sharpeRatio: 1.21,
    items: [
      {
        id: 11,
        weight: 30,
        ticker: "VTI",
        name: "Vanguard Total Stock Market",
        themes: "Equity US",
        type: "s",
      },
      {
        id: 12,
        weight: 40,
        ticker: "TLT",
        name: "iShares 20+ Year Treasury Bond",
        themes: "Bond US",
        type: "f",
      },
      {
        id: 13,
        weight: 15,
        ticker: "IEI",
        name: "iShares 3-7 Year Treasury Bond",
        themes: "Bond US",
        type: "f",
      },
      {
        id: 14,
        weight: 7.5,
        ticker: "DBC",
        name: "Invesco DB Commodity Tracking",
        themes: "Commodity",
        type: "c",
      },
      {
        id: 15,
        weight: 7.5,
        ticker: "GLD",
        name: "SPDR Gold Shares",
        themes: "Gold",
        type: "c",
      },
    ],
  },
  {
    id: 2,
    name: "Warren Buffett Portfolio",
    description:
      "A concentrated long-term equity portfolio with a small defensive bond allocation.",
    oneDay: 0.71,
    ytd: 12.4,
    dividendYield: 1.9,
    performanceRank: 2,
    maxDrawdown: -11.5,
    expenseRatio: 0.08,
    sharpeRatio: 1.34,
    items: [
      {
        id: 21,
        weight: 90,
        ticker: "VV",
        name: "Vanguard Large-Cap ETF",
        themes: "Equity US",
        type: "s",
      },
      {
        id: 22,
        weight: 10,
        ticker: "SHY",
        name: "iShares 1-3 Year Treasury Bond",
        themes: "Bond US",
        type: "f",
      },
    ],
  },
];

const etfThemes = [
  {
    id: 1,
    name: "S&P 500 ETFs",
    theme: "SP500-ETFs",
    description: "Broad exposure to large US companies.",
    imageUrl: "/globe.svg",
  },
  {
    id: 2,
    name: "Nasdaq 100 ETFs",
    theme: "Nasdaq-100-ETFs",
    description: "Exposure to leading technology and growth companies.",
    imageUrl: "/globe.svg",
  },
  {
    id: 3,
    name: "MSCI World ETFs",
    theme: "MSCI-World-ETFs",
    description: "Diversified developed-market equity exposure.",
    imageUrl: "/globe.svg",
  },
  {
    id: 4,
    name: "Defense ETFs",
    theme: "Defense-ETFs",
    description: "Exposure to aerospace and defense companies.",
    imageUrl: "/globe.svg",
  },
  {
    id: 5,
    name: "AI ETFs",
    theme: "AI-ETFs",
    description: "Exposure to artificial intelligence companies.",
    imageUrl: "/globe.svg",
  },
];

const stocks = [
  {
    symbol: "AAPL",
    name: "Apple Inc.",
    exchange: "NASDAQ",
    sector: "Technology",
    industry: "Consumer Electronics",
    currency: "USD",
    description:
      "Designs, manufactures, and markets consumer electronics and software.",
    imageUrl: "",
  },
  {
    symbol: "MSFT",
    name: "Microsoft Corporation",
    exchange: "NASDAQ",
    sector: "Technology",
    industry: "Software",
    currency: "USD",
    description:
      "Develops software, cloud services, and productivity applications.",
    imageUrl: "",
  },
  {
    symbol: "NVDA",
    name: "NVIDIA Corporation",
    exchange: "NASDAQ",
    sector: "Technology",
    industry: "Semiconductors",
    currency: "USD",
    description:
      "Develops graphics processors and accelerated computing platforms.",
    imageUrl: "",
  },
];

function operationName(payload: GraphQLPayload) {
  if (payload.operationName) return payload.operationName;
  const match = payload.query?.match(/(?:query|mutation)\s+(\w+)/);
  return match?.[1] ?? "";
}

function paginate<T>(values: T[], first = 10, after?: string | null) {
  const start = after ? Number.parseInt(after, 10) || 0 : 0;
  const page = values.slice(start, start + first);
  const end = start + page.length;
  return {
    nodes: page,
    totalCount: values.length,
    pageInfo: {
      hasNextPage: end < values.length,
      endCursor: end < values.length ? String(end) : null,
    },
  };
}

function dataResponse(data: Record<string, unknown>) {
  return HttpResponse.json({ data });
}

export const handlers = [
  http.post("/api/graphql", async ({ request }) => {
    const payload = (await request.json()) as GraphQLPayload;
    const name = operationName(payload);
    const variables = payload.variables ?? {};

    switch (name) {
      case "Session":
        return dataResponse({ session });

      case "Register":
      case "Login":
        session = {
          authenticated: true,
          email: String(variables.email ?? "demo@marketwizard.local"),
        };
        return dataResponse({
          [name === "Register" ? "register" : "login"]: session,
        });

      case "Logout":
        session = { authenticated: false, email: null };
        return dataResponse({ logout: true });

      case "Indices":
        return dataResponse({
          indices: { date: "2026-12-14T20:00:00Z", items: indices },
        });

      case "Sentiment":
        return dataResponse({
          sentiment: {
            date: "2026-12-14T20:00:00Z",
            score: 64,
            rating: "Greed",
            history: [
              { date: "2026-12-12", value: 58, rating: "Greed" },
              { date: "2026-12-13", value: 61, rating: "Greed" },
              { date: "2026-12-14", value: 64, rating: "Greed" },
            ],
            indicators: [
              {
                key: "marketMomentum",
                name: "Market momentum",
                value: 72,
                rating: "Greed",
                history: [],
              },
            ],
          },
        });

      case "TopNews":
        return dataResponse({
          topNews: { date: "2026-12-14T20:00:00Z", items: news },
        });

      case "TopGainers":
        return dataResponse({
          topGainers: { date: "2026-12-14T20:00:00Z", items: itemChanges(1) },
        });

      case "TopLosers":
        return dataResponse({
          topLosers: {
            date: "2026-12-14T20:00:00Z",
            items: itemChanges(-2).map((item) => ({
              ...item,
              change: -Math.abs(item.change),
            })),
          },
        });

      case "TopIndustries":
        return dataResponse({
          topIndustries: {
            date: "2026-12-14T20:00:00Z",
            items: itemChanges(0.4),
          },
        });

      case "WorstIndustries":
        return dataResponse({
          worstIndustries: {
            date: "2026-12-14T20:00:00Z",
            items: itemChanges(-0.8),
          },
        });

      case "SectorPerformance":
        return dataResponse({
          sectorPerformance: {
            date: "2026-12-14T20:00:00Z",
            items: itemChanges(),
          },
        });

      case "MapPerformance":
        return dataResponse({
          mapPerformance: sectorTypes.map((sector, index) => ({
            sector,
            companies: [
              { company: `Company ${index + 1}`, change: 2.1 - index * 0.5 },
            ],
          })),
        });

      case "DashboardPage": {
        const first = Number(variables.first ?? 10);
        const after =
          typeof variables.after === "string" ? variables.after : null;
        return dataResponse({
          indices:
            variables.indices === false
              ? undefined
              : {
                  date: "2026-12-14T20:00:00Z",
                  indicesConnection: paginate(indices, first, after),
                },
          topNews:
            variables.news === false
              ? undefined
              : {
                  date: "2026-12-14T20:00:00Z",
                  newsConnection: paginate(news, first, after),
                },
          sectorPerformance:
            variables.sectors === false
              ? undefined
              : {
                  date: "2026-12-14T20:00:00Z",
                  sectorsConnection: paginate(itemChanges(), first, after),
                },
          topGainers:
            variables.gainers === false
              ? undefined
              : {
                  date: "2026-12-14T20:00:00Z",
                  gainersConnection: paginate(itemChanges(1), first, after),
                },
          topLosers:
            variables.losers === false
              ? undefined
              : {
                  date: "2026-12-14T20:00:00Z",
                  losersConnection: paginate(itemChanges(-2), first, after),
                },
          topIndustries:
            variables.topIndustries === false
              ? undefined
              : {
                  date: "2026-12-14T20:00:00Z",
                  topIndustriesConnection: paginate(
                    itemChanges(0.4),
                    first,
                    after,
                  ),
                },
          worstIndustries:
            variables.worstIndustries === false
              ? undefined
              : {
                  date: "2026-12-14T20:00:00Z",
                  worstIndustriesConnection: paginate(
                    itemChanges(-0.8),
                    first,
                    after,
                  ),
                },
        });
      }

      case "LazyPortfolioConnection": {
        const first = Number(variables.first ?? 10);
        const after =
          typeof variables.after === "string" ? variables.after : null;
        return dataResponse({
          lazyPortfolioConnection: paginate(lazyPortfolios, first, after),
        });
      }

      case "LazyPortfolioById":
        return dataResponse({
          lazyPortfolioById:
            lazyPortfolios.find(
              (portfolio) => portfolio.id === Number(variables.id),
            ) ?? null,
        });

      case "LazyPortfolioHoldings": {
        const portfolio = lazyPortfolios.find(
          (item) => item.id === Number(variables.id),
        );
        const first = Number(variables.first ?? 10);
        const after =
          typeof variables.after === "string" ? variables.after : null;
        return dataResponse({
          lazyPortfolioById: portfolio
            ? { holdingsConnection: paginate(portfolio.items, first, after) }
            : null,
        });
      }

      case "Etfs": {
        const first = Number(variables.first ?? 10);
        const after =
          typeof variables.after === "string" ? variables.after : null;
        return dataResponse({ etfThemes: paginate(etfThemes, first, after) });
      }

      case "EtfThemeDetail":
        return dataResponse({
          etfById:
            etfThemes.find(
              (theme) => String(theme.id) === String(variables.id),
            ) ?? null,
        });

      case "EtfThemeFunds":
        return dataResponse({
          etfThemeFunds: paginate(
            etfThemes.map((theme, index) => ({
              isin: 853858 + index,
              name: `${theme.name} UCITS ETF`,
              fundSize: 12_000_000_000 - index * 1_000_000_000,
              ter: 0.07 + index * 0.03,
              useOfProfits: "Accumulating",
              fundDomicile: "Ireland",
              replicationMethod: "Physical",
            })),
            Number(variables.first ?? 10),
            typeof variables.after === "string" ? variables.after : null,
          ),
        });

      case "EtfFundDetails":
        return dataResponse({
          etfById: { name: "ETF theme" },
          etfFund: {
            isin: Number(variables.isin ?? 853858),
            name: "Vanguard FTSE All-World UCITS ETF",
            fundSize: 12_000_000_000,
            ter: 0.22,
            useOfProfits: "Accumulating",
            fundDomicile: "Ireland",
            replicationMethod: "Physical",
          },
        });

      case "StockPage":
        return dataResponse({
          stockPage: { numberOfStocks: stocks.length, items: stocks },
        });

      case "StockDetail":
        return dataResponse({
          stock: {
            ...(stocks.find((stock) => stock.symbol === variables.symbol) ??
              stocks[0]),
            overview: {
              marketCapitalization: 3_500_000_000_000,
              dividendYield: 0.42,
              priceToEarningsTtm: 31.5,
              basicEpsTtm: 6.2,
              netIncome: 100_000_000_000,
              revenue: 390_000_000_000,
              sharesFloat: 15_000_000_000,
              beta1y: 1.2,
              nextReportDate: "2027-01-28",
              reportPeriod: "2026-12-31",
              epsEstimate: 7.4,
              revenueEstimate: 430_000_000_000,
              employeeCount: 164000,
              employeeChange: 2.4,
              revenuePerEmployee: 2_378_000,
              netIncomePerEmployee: 609_000,
              ceo: "Demo Chief Executive",
              headquarters: "Cupertino, CA",
              foundedYear: 1976,
              ipoDate: "1980-12-12",
              website: "https://example.com",
              cfiCode: "ESVUFR",
              isin: "US0378331005",
              dataSource: "Mock",
              asOf: "2026-12-14",
            },
          },
        });

      case "GlobalSearch": {
        const search = String(variables.search ?? "");
        return dataResponse({
          globalSearch: {
            query: search,
            groups: [
              {
                type: "Stocks",
                label: "Stocks",
                items: stocks
                  .filter(
                    (stock) =>
                      stock.name.toLowerCase().includes(search.toLowerCase()) ||
                      stock.symbol.toLowerCase().includes(search.toLowerCase()),
                  )
                  .map((stock) => ({
                    type: "Stock",
                    id: stock.symbol,
                    title: stock.name,
                    subtitle: stock.symbol,
                    symbol: stock.symbol,
                    href: `/stocks/${stock.symbol}`,
                    imageUrl: "",
                  })),
              },
            ],
          },
        });
      }

      case "WatchlistConnection": {
        const first = Number(variables.first ?? 10);
        const after =
          typeof variables.after === "string" ? variables.after : null;
        const page = paginate(watchlists, first, after);
        return dataResponse({
          watchlistConnection: {
            ...page,
            nodes: page.nodes.map(({ id, name, itemCount }) => ({
              id,
              name,
              itemCount,
            })),
          },
        });
      }

      case "WatchlistItems": {
        const watchlist = watchlists.find((item) => item.id === variables.id);
        const first = Number(variables.first ?? 10);
        const after =
          typeof variables.after === "string" ? variables.after : null;
        return dataResponse({
          watchlist: watchlist
            ? { itemsConnection: paginate(watchlist.items, first, after) }
            : null,
        });
      }

      case "CreateWatchlist": {
        const watchlist: Watchlist = {
          id: crypto.randomUUID(),
          name: String(variables.name ?? "New watchlist"),
          itemCount: 0,
          items: [],
        };
        watchlists.push(watchlist);
        return dataResponse({
          createWatchlist: { id: watchlist.id, name: watchlist.name },
        });
      }

      case "UpdateWatchlist": {
        const watchlist = watchlists.find((item) => item.id === variables.id);
        if (watchlist)
          watchlist.name = String(variables.name ?? watchlist.name);
        return dataResponse({
          updateWatchlist: watchlist
            ? { id: watchlist.id, name: watchlist.name }
            : null,
        });
      }

      case "DeleteWatchlist": {
        const index = watchlists.findIndex((item) => item.id === variables.id);
        return dataResponse({
          deleteWatchlist:
            index >= 0 ? watchlists.splice(index, 1).length > 0 : false,
        });
      }

      case "AddEtfToWatchlist": {
        const watchlist = watchlists.find(
          (item) => item.id === variables.watchlistId,
        );
        const item = {
          id: crypto.randomUUID(),
          isin: Number(variables.isin),
          name: "Mock ETF",
          ticker: "MOCK",
          themeId: Number(variables.theme),
          assetType: "ETF",
          stockSymbol: null,
          lazyPortfolioId: null,
        };
        if (watchlist) {
          watchlist.items.push(item);
          watchlist.itemCount = watchlist.items.length;
        }
        return dataResponse({ addEtfToWatchlist: item });
      }

      case "RemoveWatchlistItem": {
        const watchlist = watchlists.find(
          (item) => item.id === variables.watchlistId,
        );
        if (watchlist) {
          watchlist.items = watchlist.items.filter(
            (item) => item.id !== variables.itemId,
          );
          watchlist.itemCount = watchlist.items.length;
        }
        return dataResponse({ removeWatchlistItem: true });
      }

      case "PortfolioConnection": {
        const first = Number(variables.first ?? 10);
        const after =
          typeof variables.after === "string" ? variables.after : null;
        return dataResponse({
          portfolioConnection: paginate(
            portfolios.map(({ id, name }) => ({ id, name })),
            first,
            after,
          ),
        });
      }

      case "PortfolioPurchases": {
        const portfolio = portfolios.find((item) => item.id === variables.id);
        return dataResponse({
          portfolio: portfolio
            ? {
                id: portfolio.id,
                name: portfolio.name,
                purchasesConnection: paginate(portfolio.etfPurchases, 10, null),
                stockPurchasesConnection: paginate(
                  portfolio.stockPurchases,
                  10,
                  null,
                ),
              }
            : null,
        });
      }

      case "PersonalOverviewSummary":
        return dataResponse({
          personalOverviewSummary: {
            watchlistCount: watchlists.length,
            watchlistItemCount: watchlists.reduce(
              (count, watchlist) => count + watchlist.itemCount,
              0,
            ),
            portfolioCount: portfolios.length,
            portfolioPurchaseCount: portfolios.reduce(
              (count, portfolio) =>
                count +
                portfolio.etfPurchases.length +
                portfolio.stockPurchases.length,
              0,
            ),
          },
        });

      case "CreatePortfolio": {
        const portfolio: Portfolio = {
          id: crypto.randomUUID(),
          name: String(variables.name ?? "New portfolio"),
          etfPurchases: [],
          stockPurchases: [],
        };
        portfolios.push(portfolio);
        return dataResponse({
          createPortfolio: { id: portfolio.id, name: portfolio.name },
        });
      }

      case "UpdatePortfolio": {
        const portfolio = portfolios.find((item) => item.id === variables.id);
        if (portfolio)
          portfolio.name = String(variables.name ?? portfolio.name);
        return dataResponse({
          updatePortfolio: portfolio
            ? { id: portfolio.id, name: portfolio.name }
            : null,
        });
      }

      case "DeletePortfolio": {
        const index = portfolios.findIndex((item) => item.id === variables.id);
        return dataResponse({
          deletePortfolio:
            index >= 0 ? portfolios.splice(index, 1).length > 0 : false,
        });
      }

      case "AddEtfPurchase": {
        const portfolio = portfolios.find(
          (item) => item.id === variables.portfolioId,
        );
        const purchase = {
          id: crypto.randomUUID(),
          isin: Number(variables.isin),
          name: "Mock ETF",
          themeId: Number(variables.theme),
          pricePerShare: Number(variables.pricePerShare),
          shares: Number(variables.shares),
        };
        if (portfolio) portfolio.etfPurchases.push(purchase);
        return dataResponse({ addEtfPurchase: purchase });
      }

      case "RemovePortfolioPurchase": {
        const portfolio = portfolios.find(
          (item) => item.id === variables.portfolioId,
        );
        if (portfolio) {
          portfolio.etfPurchases = portfolio.etfPurchases.filter(
            (item) => item.id !== variables.purchaseId,
          );
          portfolio.stockPurchases = portfolio.stockPurchases.filter(
            (item) => item.id !== variables.purchaseId,
          );
        }
        return dataResponse({ removePortfolioPurchase: true });
      }

      default:
        return HttpResponse.json(
          {
            errors: [
              {
                message: `Mock handler does not implement GraphQL operation: ${name || "UnknownOperation"}`,
              },
            ],
          },
          { status: 200 },
        );
    }
  }),
];
