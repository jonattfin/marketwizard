"use client";

import { useQuery } from "@apollo/client/react";
import { Breadcrumb, Stack, Tabs } from "@chakra-ui/react";
import { useEffect, useState } from "react";
import { LuSquareCheck, LuUser } from "react-icons/lu";
import { AllocationTable } from "@/app/lazy-portfolios/[id]/components/allocation-table";
import { CorrelationTable } from "@/app/lazy-portfolios/[id]/components/correlation-table";
import { PortfolioReturns } from "@/app/lazy-portfolios/[id]/components/portfolio-returns";
import { LazyPortfolioByIdDocument } from "@/gql/generated";
import { normalizePortfolio } from "@/shared/api-data";
import Loading from "@/shared/loading";
import type { HistoricalPrice } from "@/shared/portfolio-history";

export type LazyPortfolioDetailsType = {
  id: string;
};

export default function LazyPortfolioDetails({
  id,
}: Readonly<LazyPortfolioDetailsType>) {
  const query = useQuery(LazyPortfolioByIdDocument, {
    variables: { id: Number(id) },
  });
  const portfolioData = query.data?.lazyPortfolioById;
  const portfolio = portfolioData ? normalizePortfolio(portfolioData) : null;
  const hasPortfolioData = portfolioData !== null && portfolioData !== undefined;
  const tickers = [
    ...new Set((portfolio?.items ?? []).map((item) => item.ticker)),
  ].sort();
  const tickerParameter = tickers.join(",");
  const [historyState, setHistoryState] = useState<{
    tickers: string;
    loading: boolean;
    data?: Record<string, HistoricalPrice[]>;
    error?: Error;
  }>({ tickers: "", loading: false });

  useEffect(() => {
    if (!hasPortfolioData || !tickerParameter) {
      setHistoryState({ tickers: tickerParameter, loading: false, data: {} });
      return;
    }

    const controller = new AbortController();
    setHistoryState({ tickers: tickerParameter, loading: true });
    void fetch(
      `/api/portfolio-history?tickers=${encodeURIComponent(tickerParameter)}`,
      { signal: controller.signal },
    )
      .then(async (response) => {
        const result = (await response.json()) as {
          error?: string;
          pricesByTicker?: Record<string, HistoricalPrice[]>;
        };
        if (!response.ok)
          throw new Error(result.error ?? "Historical prices are unavailable.");
        setHistoryState({
          tickers: tickerParameter,
          loading: false,
          data: result.pricesByTicker ?? {},
        });
      })
      .catch((error: unknown) => {
        if (controller.signal.aborted) return;
        setHistoryState({
          tickers: tickerParameter,
          loading: false,
          error:
            error instanceof Error
              ? error
              : new Error("Historical prices are unavailable."),
        });
      });

    return () => controller.abort();
  }, [hasPortfolioData, tickerParameter]);

  const history =
    historyState.tickers === tickerParameter ? historyState.data : undefined;
  const isHistoryPending =
    Boolean(tickerParameter) &&
    (historyState.tickers !== tickerParameter || historyState.loading);
  const historyError =
    historyState.tickers === tickerParameter ? historyState.error : undefined;

  if (query.loading) return <Loading />;
  if (query.error || !portfolio) return `Page ${query.error}`;

  return (
    <Stack>
      <div>&nbsp;</div>
      <Breadcrumb.Root>
        <Breadcrumb.List>
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/">Home</Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.Link href="/lazy-portfolios">
              Lazy Portfolios
            </Breadcrumb.Link>
          </Breadcrumb.Item>
          <Breadcrumb.Separator />
          <Breadcrumb.Item>
            <Breadcrumb.CurrentLink data-testid={"portfolio-title"}>
              {portfolio?.name}
            </Breadcrumb.CurrentLink>
          </Breadcrumb.Item>
        </Breadcrumb.List>
      </Breadcrumb.Root>
      <div>&nbsp;</div>
      <div>{portfolio?.description}</div>
      <div>&nbsp;</div>
      <AllocationTable
        key={portfolio.id}
        portfolioId={portfolio.id}
        items={portfolio?.items}
      />
      <div>&nbsp;</div>
      <Tabs.Root defaultValue="Performance">
        <Tabs.List>
          <Tabs.Trigger value="Performance">
            <LuUser />
            Performance
          </Tabs.Trigger>
          <Tabs.Trigger value="Correlations">
            <LuSquareCheck />
            Correlations
          </Tabs.Trigger>
        </Tabs.List>
        <Tabs.Content value="Performance">
          <PortfolioReturns
            key={portfolio.id}
            portfolioId={portfolio.id}
            items={portfolio.items}
            pricesByTicker={history}
            isHistoryPending={isHistoryPending}
            historyError={historyError ?? null}
          />
        </Tabs.Content>
        <Tabs.Content value="Correlations">
          <div style={{ width: "100%", height: "100%", overflow: "auto" }}>
            <CorrelationTable
              items={portfolio.items}
              pricesByTicker={history}
              isHistoryPending={isHistoryPending}
              historyError={historyError ?? null}
            />
          </div>
        </Tabs.Content>
      </Tabs.Root>
    </Stack>
  );
}
