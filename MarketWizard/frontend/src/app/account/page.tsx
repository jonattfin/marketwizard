import type { Metadata } from "next";
import AccountForm from "@/app/account/components/account-form";

export const metadata: Metadata = {
  title: "Account - Market Wizard",
  description: "Sign in or create a Market Wizard account.",
};

export default async function AccountPage({
  searchParams,
}: Readonly<{
  searchParams: Promise<{ returnTo?: string | string[] }>;
}>) {
  const { returnTo } = await searchParams;
  const requestedPath = Array.isArray(returnTo) ? returnTo[0] : returnTo;
  const destination =
    requestedPath?.startsWith("/") &&
    !requestedPath.startsWith("//") &&
    !Array.from(requestedPath).some(
      (char) =>
        char === "\\" || char.charCodeAt(0) < 32 || char.charCodeAt(0) === 127,
    )
      ? requestedPath
      : "/watchlist";

  return <AccountForm returnTo={destination} />;
}
