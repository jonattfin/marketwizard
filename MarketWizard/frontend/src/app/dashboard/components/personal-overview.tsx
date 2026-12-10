"use client";

import { Heading, Stack, Text } from "@chakra-ui/react";
import { useQuery } from "@tanstack/react-query";
import Link from "next/link";
import {
  getPortfolios,
  getSession,
  getWatchlists,
} from "../../../shared/graphql";

export default function PersonalOverview() {
  const session = useQuery({ queryKey: ["session"], queryFn: getSession });
  const enabled = session.data?.authenticated === true;
  const watchlists = useQuery({
    queryKey: ["watchlists"],
    queryFn: getWatchlists,
    enabled,
  });
  const portfolios = useQuery({
    queryKey: ["portfolios"],
    queryFn: getPortfolios,
    enabled,
  });

  if (session.isPending) return <Text>Loading personal overview...</Text>;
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
        {watchlists.isPending ? (
          <Text>Loading watchlists...</Text>
        ) : watchlists.error ? (
          <Text color="red.500">Unable to load watchlists.</Text>
        ) : watchlists.data.length === 0 ? (
          <Text>No watchlists yet.</Text>
        ) : (
          <Text>
            {watchlists.data.length} watchlists ·{" "}
            {watchlists.data.reduce(
              (total, list) => total + list.items.length,
              0,
            )}{" "}
            saved items
          </Text>
        )}
        <Link href="/watchlist">View watchlists</Link>
      </Stack>
      <Stack gap="1">
        <Heading size="sm">Portfolios</Heading>
        {portfolios.isPending ? (
          <Text>Loading portfolios...</Text>
        ) : portfolios.error ? (
          <Text color="red.500">Unable to load portfolios.</Text>
        ) : portfolios.data.length === 0 ? (
          <Text>No portfolios yet.</Text>
        ) : (
          <Text>
            {portfolios.data.length} portfolios ·{" "}
            {portfolios.data.reduce(
              (total, portfolio) => total + portfolio.purchases.length,
              0,
            )}{" "}
            purchases
          </Text>
        )}
        <Link href="/portfolios">View portfolios</Link>
      </Stack>
    </Stack>
  );
}
