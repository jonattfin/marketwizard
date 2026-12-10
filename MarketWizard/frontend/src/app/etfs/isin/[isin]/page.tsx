import { EtfDetails } from "@/app/etfs/isin/[isin]/components/etf-details";

export default async function EtfDetailsPage({
  params,
  searchParams,
}: Readonly<{
  params: Promise<{ isin: string }>;
  searchParams: Promise<{ theme?: string | string[] }>;
}>) {
  const { isin } = await params;
  const { theme } = await searchParams;
  return (
    <EtfDetails
      isin={isin}
      theme={typeof theme === "string" ? theme : undefined}
    />
  );
}
