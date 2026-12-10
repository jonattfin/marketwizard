"use client";

import {Chart, useChart} from "@chakra-ui/charts";
import {Text} from "@chakra-ui/react";
import {
    CartesianGrid,
    Line,
    LineChart,
    Tooltip,
    XAxis,
    YAxis,
} from "recharts";
import {ReturnTable} from "@/app/lazy-portfolios/[id]/components/return-table";
import {LazyPortfolioItemType} from "@/shared/types";
import {
    calculatePortfolioGrowth,
    type HistoricalPrice,
} from "@/shared/portfolio-history";

export type PortfolioReturnsType = {
    portfolioId: number;
    items: LazyPortfolioItemType[];
    pricesByTicker?: Record<string, HistoricalPrice[]>;
    isHistoryPending: boolean;
    historyError: Error | null;
};

export const PortfolioReturns = ({
                                     portfolioId,
                                     items,
                                     pricesByTicker,
                                     isHistoryPending,
                                     historyError,
                                 }: PortfolioReturnsType) => {
    const data = calculatePortfolioGrowth(items, pricesByTicker ?? {});
    const chart = useChart({
        data,
        series: [{name: "value", color: "teal.solid"}],
    });

    if (isHistoryPending) return <Text>Loading adjusted price history…</Text>;
    if (historyError) return <Text>{historyError.message}</Text>;

    if (data.length < 2) {
        return (
            <Text>
                Historical performance is unavailable until adjusted price data is
                available for every holding on shared trading dates.
            </Text>
        );
    }

    return (
        <>
            <Text>
                Growth of $100 using dividend- and split-adjusted ETF prices, with
                calendar-year rebalancing. Actual ETF history only; fees and taxes are
                not modeled.
            </Text>
            <Chart.Root maxH="sm" chart={chart}>
                <LineChart
                    data={chart.data}
                    margin={{left: 40, right: 40, top: 40}}
                    responsive
                >
                    <CartesianGrid stroke={chart.color("border")} strokeDasharray="3 3"/>
                    <XAxis
                        dataKey={chart.key("date")}
                        tickFormatter={(value) =>
                            new Date(`${value}T00:00:00`).toLocaleDateString(undefined, {
                                month: "short",
                                year: "2-digit",
                            })
                        }
                        stroke={chart.color("border")}
                    />
                    <YAxis
                        dataKey={chart.key("value")}
                        stroke={chart.color("border")}
                        tickFormatter={(value: number) => `$${value.toFixed(0)}`}
                    />
                    <Tooltip
                        animationDuration={100}
                        cursor={{stroke: chart.color("border")}}
                        content={<Chart.Tooltip hideLabel/>}
                    />
                    <Line
                        isAnimationActive={false}
                        dataKey={chart.key("value")}
                        stroke={chart.color("teal.solid")}
                        dot={false}
                        strokeWidth={2}
                    />
                </LineChart>
            </Chart.Root>
            <ReturnTable portfolioId={portfolioId} items={items} pricesByTicker={pricesByTicker ?? {}}/>
        </>
    );
};
