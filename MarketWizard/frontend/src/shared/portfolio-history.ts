export type HistoricalPrice = {
    date: string;
    adjClose: number;
};

export type PortfolioHistoryPoint = {
    date: string;
    value: number;
};

export type HoldingReturns = {
    ticker: string;
    ytd: number | null;
    "1m": number | null;
    "6m": number | null;
    "1y": number | null;
    "5y": number | null;
};

type WeightedHolding = {
    ticker: string;
    weight: number;
};

const returnPeriods = ["1m", "6m", "1y", "5y"] as const;

export function calculatePortfolioGrowth(
    holdings: WeightedHolding[],
    pricesByTicker: Record<string, HistoricalPrice[]>,
): PortfolioHistoryPoint[] {
    const weights = normalizeWeights(holdings);
    if (!weights) return [];

    const aligned = alignPrices(weights, pricesByTicker);
    if (aligned.length < 2) return [];

    const initialWeights = weights.map((holding) => holding.weight);
    let currentWeights = [...initialWeights];
    let value = 100;
    let previousYear = aligned[0].date.slice(0, 4);
    const result: PortfolioHistoryPoint[] = [
        {date: aligned[0].date, value},
    ];

    for (let index = 1; index < aligned.length; index += 1) {
        const previous = aligned[index - 1];
        const current = aligned[index];
        const year = current.date.slice(0, 4);

        if (year !== previousYear) currentWeights = [...initialWeights];

        const dailyReturns = weights.map((_, holdingIndex) => {
            return (
                current.prices[holdingIndex] / previous.prices[holdingIndex] - 1
            );
        });
        const portfolioReturn = dailyReturns.reduce(
            (total, dailyReturn, holdingIndex) =>
                total + currentWeights[holdingIndex] * dailyReturn,
            0,
        );

        value *= 1 + portfolioReturn;
        currentWeights = currentWeights.map((weight, holdingIndex) => {
            return (
                (weight * (1 + dailyReturns[holdingIndex])) / (1 + portfolioReturn)
            );
        });
        result.push({date: current.date, value});
        previousYear = year;
    }

    return result;
}

export function calculateHoldingReturns(
    holdings: WeightedHolding[],
    pricesByTicker: Record<string, HistoricalPrice[]>,
    asOfDate?: string,
): HoldingReturns[] {
    return holdings.map(({ticker}) => {
        const prices = normalizePrices(pricesByTicker[ticker] ?? []);
        const latest = asOfDate
            ? prices.filter((price) => price.date <= asOfDate).at(-1)
            : prices.at(-1);
        const effectiveAsOfDate = latest?.date ?? asOfDate;
        if (!effectiveAsOfDate) {
            return {
                ticker,
                ytd: null,
                "1m": null,
                "6m": null,
                "1y": null,
                "5y": null,
            };
        }

        const getReturn = (baselineDate: string): number | null => {
            const baseline = [...prices]
                .filter((price) => price.date <= baselineDate)
                .at(-1);
            if (!latest || !baseline || baseline.adjClose <= 0) return null;
            const earliestAllowedBaseline = new Date(
                `${baselineDate}T00:00:00.000Z`,
            );
            earliestAllowedBaseline.setUTCDate(
                earliestAllowedBaseline.getUTCDate() - 7,
            );
            if (
                baseline.date < earliestAllowedBaseline.toISOString().slice(0, 10)
            ) {
                return null;
            }
            return latest.adjClose / baseline.adjClose - 1;
        };

        const yearStart = `${effectiveAsOfDate.slice(0, 4)}-01-01`;
        const dates = Object.fromEntries(
            returnPeriods.map((period) => [
                period,
                subtractPeriod(effectiveAsOfDate, period),
            ]),
        ) as Record<(typeof returnPeriods)[number], string>;

        return {
            ticker,
            ytd: getReturn(yearStart),
            "1m": getReturn(dates["1m"]),
            "6m": getReturn(dates["6m"]),
            "1y": getReturn(dates["1y"]),
            "5y": getReturn(dates["5y"]),
        };
    });
}

export function calculateCorrelationMatrix(
    holdings: WeightedHolding[],
    pricesByTicker: Record<string, HistoricalPrice[]>,
): { id: string; data: { x: string; y: number }[] }[] {
    const weights = normalizeWeights(holdings);
    if (!weights || weights.length === 0) return [];

    const aligned = alignPrices(weights, pricesByTicker);
    if (aligned.length < 3) return [];

    const returns = weights.map((_, holdingIndex) =>
        aligned.slice(1).map((point, index) => {
            return point.prices[holdingIndex] / aligned[index].prices[holdingIndex] - 1;
        }),
    );
    const standardDeviations = returns.map(standardDeviation);
    if (standardDeviations.some((deviation) => deviation === 0)) return [];

    return weights.map((holding, rowIndex) => ({
        id: holding.ticker,
        data: weights.map((other, columnIndex) => ({
            x: other.ticker,
            y: correlation(
                returns[rowIndex],
                returns[columnIndex],
                standardDeviations[rowIndex],
                standardDeviations[columnIndex],
            ),
        })),
    }));
}

function normalizeWeights(holdings: WeightedHolding[]) {
    const weightsByTicker = new Map<string, number>();
    for (const holding of holdings) {
        if (
            !holding.ticker ||
            !Number.isFinite(holding.weight) ||
            holding.weight < 0
        ) {
            return null;
        }
        weightsByTicker.set(
            holding.ticker,
            (weightsByTicker.get(holding.ticker) ?? 0) + holding.weight,
        );
    }

    const totalWeight = [...weightsByTicker.values()].reduce(
        (total, weight) => total + weight,
        0,
    );
    if (totalWeight <= 0) return null;

    return [...weightsByTicker.entries()]
        .filter(([, weight]) => weight > 0)
        .map(([ticker, weight]) => ({ticker, weight: weight / totalWeight}));
}

function alignPrices(
    holdings: WeightedHolding[],
    pricesByTicker: Record<string, HistoricalPrice[]>,
) {
    const prices = holdings.map(
        (holding) =>
            new Map(
                normalizePrices(pricesByTicker[holding.ticker] ?? []).map((price) => [
                    price.date,
                    price.adjClose,
                ]),
            ),
    );
    if (prices.some((history) => history.size === 0)) return [];

    const dates = [...prices[0].keys()].filter((date) =>
        prices.every((history) => history.has(date)),
    );

    return dates.flatMap((date) => {
        const alignedPrices = prices.map((history) => history.get(date));
        if (alignedPrices.some((price) => price === undefined)) return [];

        return [
            {
                date,
                prices: alignedPrices.filter(
                    (price): price is number => price !== undefined,
                ),
            },
        ];
    });
}

function normalizePrices(prices: HistoricalPrice[]) {
    return prices
        .filter(
            (price) =>
                /^\d{4}-\d{2}-\d{2}/.test(price.date) &&
                Number.isFinite(price.adjClose) &&
                price.adjClose > 0,
        )
        .map((price) => ({...price, date: price.date.slice(0, 10)}))
        .sort((left, right) => left.date.localeCompare(right.date));
}

function subtractPeriod(date: string, period: (typeof returnPeriods)[number]) {
    const dateValue = new Date(`${date}T00:00:00.000Z`);
    const months = {"1m": 1, "6m": 6, "1y": 12, "5y": 60}[period];
    const targetMonth = new Date(
        Date.UTC(dateValue.getUTCFullYear(), dateValue.getUTCMonth() - months, 1),
    );
    const lastDayOfMonth = new Date(
        Date.UTC(
            targetMonth.getUTCFullYear(),
            targetMonth.getUTCMonth() + 1,
            0,
        ),
    ).getUTCDate();
    targetMonth.setUTCDate(Math.min(dateValue.getUTCDate(), lastDayOfMonth));
    return targetMonth.toISOString().slice(0, 10);
}

function standardDeviation(values: number[]) {
    const mean = values.reduce((total, value) => total + value, 0) / values.length;
    return Math.sqrt(
        values.reduce((total, value) => total + (value - mean) ** 2, 0) /
        values.length,
    );
}

function correlation(
    left: number[],
    right: number[],
    leftDeviation: number,
    rightDeviation: number,
) {
    const leftMean = left.reduce((total, value) => total + value, 0) / left.length;
    const rightMean =
        right.reduce((total, value) => total + value, 0) / right.length;
    const covariance = left.reduce(
        (total, value, index) =>
            total + (value - leftMean) * (right[index] - rightMean),
        0,
    );
    return Math.max(
        -1,
        Math.min(1, covariance / left.length / leftDeviation / rightDeviation),
    );
}