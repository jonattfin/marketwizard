import WatchlistContent from "@/app/watchlist/components/watchlist-page";
import { Metadata } from "next";

export const metadata: Metadata = {
  title: "Watchlist - Market Wizard",
  description: "...",
};

export default function WatchlistPage() {
  return <WatchlistContent />;
}
