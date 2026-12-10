"use client";

import { useQuery } from "@apollo/client/react";
import { Heading, Stack, Text } from "@chakra-ui/react";
import Link from "next/link";
import {
  PersonalOverviewSummaryDocument,
  SessionDocument,
} from "@/gql/generated";

export default function PersonalOverview() {
  const session = useQuery(SessionDocument);
  const enabled = session.data?.session.authenticated === true;
  const overview = useQuery(PersonalOverviewSummaryDocument, {
    skip: !enabled,
  });
  const summary = overview.data?.personalOverviewSummary;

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
        {overview.loading ? (
          <Text>Loading watchlists...</Text>
        ) : overview.error ? (
          <Text color="red.500">Unable to load watchlists.</Text>
        ) : summary?.watchlistCount === 0 ? (
          <Text>No watchlists yet.</Text>
        ) : (
          <Text>
            {summary?.watchlistCount ?? 0} watchlists ·{" "}
            {summary?.watchlistItemCount ?? 0} saved items
          </Text>
        )}
        <Link href="/watchlist">View watchlists</Link>
      </Stack>
      <Stack gap="1">
        <Heading size="sm">Portfolios</Heading>
        {overview.loading ? (
          <Text>Loading portfolios...</Text>
        ) : overview.error ? (
          <Text color="red.500">Unable to load portfolios.</Text>
        ) : summary?.portfolioCount === 0 ? (
          <Text>No portfolios yet.</Text>
        ) : (
          <Text>
            {summary?.portfolioCount ?? 0} portfolios ·{" "}
            {summary?.portfolioPurchaseCount ?? 0} purchases
          </Text>
        )}
        <Link href="/portfolios">View portfolios</Link>
      </Stack>
    </Stack>
  );
}
