"use client";

import { Text } from "@chakra-ui/react";
import { ResponsiveHeatMap } from "@nivo/heatmap";
import { useNivoTheme } from "@/shared/nivoTheme";
import {
  calculateCorrelationMatrix,
  type HistoricalPrice,
} from "@/shared/portfolio-history";
import type { LazyPortfolioItemType } from "@/shared/types";

export type CorrelationTableType = {
  items: LazyPortfolioItemType[];
  pricesByTicker?: Record<string, HistoricalPrice[]>;
  isHistoryPending: boolean;
  historyError: Error | null;
};

export const CorrelationTable = ({
  items,
  pricesByTicker,
  isHistoryPending,
  historyError,
}: CorrelationTableType) => {
  const theme = useNivoTheme();
  if (isHistoryPending) return <Text>Loading adjusted price history…</Text>;
  if (historyError) return <Text>{historyError.message}</Text>;

  const data = calculateCorrelationMatrix(items, pricesByTicker ?? {});
  if (data.length === 0) {
    return (
      <Text>
        Correlations are unavailable until there is enough shared adjusted-price
        history to compare daily returns.
      </Text>
    );
  }

  return (
    <>
      <Text>Daily adjusted-price returns over all shared available dates.</Text>
      <div style={{ height: 400 }}>
        <ResponsiveHeatMap
          data={data}
          theme={theme}
          margin={{ top: 60, right: 90, bottom: 60, left: 90 }}
          axisTop={{ tickRotation: -90 }}
          axisRight={{ legend: "Ticker", legendOffset: 70 }}
          axisLeft={{ legend: "Ticker", legendOffset: -72 }}
          emptyColor="#555555"
          legends={[
            {
              anchor: "bottom",
              translateX: 0,
              translateY: 30,
              length: 400,
              thickness: 8,
              direction: "row",
              tickPosition: "after",
              tickSize: 3,
              tickSpacing: 4,
              tickOverlap: false,
              tickFormat: ">-.2s",
              title: "Correlation →",
              titleAlign: "start",
              titleOffset: 4,
            },
          ]}
        />
      </div>
    </>
  );
};
