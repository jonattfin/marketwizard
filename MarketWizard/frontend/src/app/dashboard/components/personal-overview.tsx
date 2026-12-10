"use client";

import { useQuery } from "@apollo/client/react";
import { Heading, Stack, Text } from "@chakra-ui/react";
import Link from "next/link";
import {
  PortfoliosDocument,
  SessionDocument,
  WatchlistsDocument,
} from "@/gql/generated";

export default function PersonalOverview() {
  const session = useQuery(SessionDocument);
  const enabled = session.data?.session.authenticated === true;
  const watchlists = useQuery(WatchlistsDocument, { skip: !enabled });
  const portfolios = useQuery(PortfoliosDocument, { skip: !enabled });

  if (session.loading) return <Text>Loading personal overview...</Text>;
  if (session.error)
    return <Text color="red.500">Unable to load session.</Text>;
  if (!enabled) {
    return (
      <Stack gap="2">
        <Text>Sign in to see your watchlists and portfolios.</Text>
        <Link href="/account?returnTo=%2Fdashboard">Sign in</Link>
      </Stack>
    );
  }

  return (
    <Stack gap="4">
      <Stack gap="1">
        <Heading size="sm">Watchlists</Heading>
        {watchlists.loading ? (
          <Text>Loading watchlists...</Text>
        ) : watchlists.error ? (
          <Text color="red.500">Unable to load watchlists.</Text>
        ) : watchlists.data?.watchlists.length === 0 ? (
          <Text>No watchlists yet.</Text>
        ) : (
          <Text>
            {watchlists.data?.watchlists.length} watchlists ·{" "}
            {watchlists.data?.watchlists.reduce(
              (total, list) => total + list.items.length,
              0,
            ) ?? 0}{" "}
            saved items
          </Text>
        )}
        <Link href="/watchlist">View watchlists</Link>
      </Stack>
      <Stack gap="1">
        <Heading size="sm">Portfolios</Heading>
        {portfolios.loading ? (
          <Text>Loading portfolios...</Text>
        ) : portfolios.error ? (
          <Text color="red.500">Unable to load portfolios.</Text>
        ) : portfolios.data?.portfolios.length === 0 ? (
          <Text>No portfolios yet.</Text>
        ) : (
          <Text>
            {portfolios.data?.portfolios.length} portfolios ·{" "}
            {portfolios.data?.portfolios.reduce(
              (total, portfolio) => total + portfolio.purchases.length,
              0,
            ) ?? 0}{" "}
            purchases
          </Text>
        )}
        <Link href="/portfolios">View portfolios</Link>
      </Stack>
    </Stack>
  );
}
