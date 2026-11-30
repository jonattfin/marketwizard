import { NextResponse } from "next/server";
import type { HistoricalPrice } from "../../../shared/portfolio-history";

const maxTickers = 20;

export async function GET(request: Request) {
  const tickerParameter = new URL(request.url).searchParams.get("tickers");
  const tickers = tickerParameter
    ?.split(",")
    .map((ticker) => ticker.trim().toUpperCase());

  if (
    !tickers?.length ||
    tickers.length > maxTickers ||
    tickers.some((ticker) => !/^[A-Z0-9.-]{1,10}$/.test(ticker))
  ) {
    return NextResponse.json(
      { error: "Invalid ticker list." },
      { status: 400 },
    );
  }

  const apiToken = process.env.TIINGO_API_TOKEN;
  if (!apiToken) {
    return NextResponse.json(
      { error: "Historical prices are not configured." },
      { status: 503 },
    );
  }

  const uniqueTickers = [...new Set(tickers)];
  const startDate = new Date();
  startDate.setUTCFullYear(startDate.getUTCFullYear() - 10);
  const formattedStartDate = startDate.toISOString().slice(0, 10);

  try {
    const responses = await Promise.all(
      uniqueTickers.map(async (ticker) => {
        const url = new URL(
          `https://api.tiingo.com/tiingo/daily/${ticker}/prices`,
        );
        url.searchParams.set("startDate", formattedStartDate);
        url.searchParams.set("resampleFreq", "daily");

        const response = await fetch(url, {
          headers: { Authorization: `Token ${apiToken}` },
          next: { revalidate: 3600 },
        });
        if (!response.ok) throw new Error("Historical price request failed.");

        const data = (await response.json()) as TiingoPrice[];
        if (!Array.isArray(data)) {
          throw new Error("Historical price response was invalid.");
        }

        return [
          ticker,
          data
            .filter(
              (price) =>
                typeof price.date === "string" &&
                Number.isFinite(price.adjClose) &&
                price.adjClose > 0,
            )
            .map((price) => ({
              date: price.date,
              adjClose: price.adjClose,
            })),
        ] as const;
      }),
    );

    const pricesByTicker = Object.fromEntries(responses) as Record<
      string,
      HistoricalPrice[]
    >;
    return NextResponse.json({ pricesByTicker });
  } catch {
    return NextResponse.json(
      { error: "Historical prices could not be loaded from Tiingo." },
      { status: 502 },
    );
  }
}

type TiingoPrice = {
  date: string;
  adjClose: number;
};