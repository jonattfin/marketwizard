import { StockDetails } from "@/app/stocks/[symbol]/components/stock-details";

export default async function StockDetailsPage({
  params,
}: Readonly<{ params: Promise<{ symbol: string }> }>) {
  const { symbol } = await params;
  return <StockDetails symbol={symbol} />;
}
