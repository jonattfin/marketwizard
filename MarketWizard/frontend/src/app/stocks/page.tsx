import { Metadata } from "next";
import { StockList } from "@/app/stocks/components/stock-list";

export const metadata: Metadata = {
  title: "Stocks - Market Wizard",
  description: "Discover individual stocks and their market sectors.",
};

export default function StocksPage() {
  return <StockList />;
}
