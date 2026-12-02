"use client";

import { Breadcrumb, Stack, Tabs } from "@chakra-ui/react";
import { useQuery } from "@tanstack/react-query";
import { LuSquareCheck, LuUser } from "react-icons/lu";
import { AllocationTable } from "@/app/lazy-portfolios/[id]/components/allocation-table";
import { CorrelationTable } from "@/app/lazy-portfolios/[id]/components/correlation-table";
import { PortfolioReturns } from "@/app/lazy-portfolios/[id]/components/portfolio-returns";
import { getLazyPortfolioById } from "@/shared/graphql";
import Loading from "@/shared/loading";
import type { HistoricalPrice } from "@/shared/portfolio-history";
import type { LazyPortfolioType } from "@/shared/types";

const useLazyPortfolioById = (id: string) => {
  return useQuery<LazyPortfolioType | null>({
    queryKey: ["lazy-portfolio", id],
    queryFn: () => getLazyPortfolioById(Number(id)),
  });
};

export type LazyPortfolioDetailsType = {
  id: string;
};

export default function LazyPortfolioDetails({
  id,
}: Readonly<LazyPortfolioDetailsType>) {
  const { isPending, error, data: portfolio } = useLazyPortfolioById(id);
  const tickers = [
    ...new Set((portfolio?.items ?? []).map((item) => item.ticker)),
  ].sort();
  const tickerParameter = tickers.join(",");
  const {
    data: history,
    isPending: isHistoryPending,
    error: historyError,
  } = useQuery({
    queryKey: ["portfolio-history", tickerParameter],
    queryFn: async () => {
      const response = await fetch(
        `/api/portfolio-history?tickers=${encodeURIComponent(tickerParameter)}`,
      );
      const result = (await response.json()) as {
        error?: string;
        pricesByTicker?: Record<string, HistoricalPrice[]>;
      };
      if (!response.ok) {
        throw new Error(result.error ?? "Historical prices are unavailable.");
      }
      return result.pricesByTicker ?? {};
    },
    enabled: Boolean(portfolio && tickerParameter),
    staleTime: 60 * 60 * 1000,
  });

  if (isPending) return <Loading />;
  if (error || !portfolio) return `Page ${error}`;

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
      <AllocationTable key={portfolio.id} portfolioId={portfolio.id} items={portfolio?.items} />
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
            isHistoryPending={isHistoryPending && Boolean(tickerParameter)}
            historyError={historyError}
          />
        </Tabs.Content>
        <Tabs.Content value="Correlations">
          <div style={{ width: "100%", height: "100%", overflow: "auto" }}>
            <CorrelationTable
              items={portfolio.items}
              pricesByTicker={history}
              isHistoryPending={isHistoryPending && Boolean(tickerParameter)}
              historyError={historyError}
            />
          </div>
        </Tabs.Content>
      </Tabs.Root>
    </Stack>
  );
}
