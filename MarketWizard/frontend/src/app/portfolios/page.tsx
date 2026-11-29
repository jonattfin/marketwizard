import type { Metadata } from "next";
import PortfoliosContent from "@/app/portfolios/components/portfolios-page";

export const metadata: Metadata = {
  title: "My Portfolios - Market Wizard",
  description: "Track your ETF purchases across personal portfolios.",
};

export default function PortfoliosPage() {
  return <PortfoliosContent />;
}
