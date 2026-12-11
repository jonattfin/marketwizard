"use client";

import { useMutation, useQuery } from "@apollo/client/react";
import { Button, Flex, IconButton, Stack, Table, Text } from "@chakra-ui/react";
import Link from "next/link";
import { useState } from "react";
import { LuPencilOff } from "react-icons/lu";
import { WATCHLIST_PAGE_SIZE } from "@/app/watchlist/components/watchlist-pagination";
import type { WatchlistSummary } from "@/app/watchlist/watchlist-connection";
import { toaster } from "@/components/ui/toaster";
import { Tooltip } from "@/components/ui/tooltip";
import {
  RemoveWatchlistItemDocument,
  WatchlistConnectionDocument,
  WatchlistItemsDocument,
  PersonalOverviewSummaryDocument,
} from "@/gql/generated";

export type WatchlistTableType = {
  watchlist: WatchlistSummary;
};

const ETF_THEMES: Record<number, string> = {
  1: "SP500-ETFs",
  2: "Nasdaq-100-ETFs",
  3: "MSCI-World-ETFs",
  4: "Defense-ETFs",
  5: "AI-ETFs",
};

const getEtfTheme = (themeId: number) =>
  ETF_THEMES[themeId] ?? "";

export const WatchlistTable = ({ watchlist }: WatchlistTableType) => {
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const after = cursors[cursors.length - 1];
  const page = useQuery(WatchlistItemsDocument, {
    variables: { id: watchlist.id, first: WATCHLIST_PAGE_SIZE, after },
  });
  const [removeItem] = useMutation(RemoveWatchlistItemDocument, {
    refetchQueries: [
      WatchlistItemsDocument,
      WatchlistConnectionDocument,
      PersonalOverviewSummaryDocument,
    ],
    awaitRefetchQueries: true,
  });
  const itemsConnection = page.data?.watchlist?.itemsConnection;

  const handleDelete = async (id: string, itemId: string) => {
    try {
      await removeItem({ variables: { watchlistId: id, itemId } });
      setCursors([null]);

      toaster.create({
        title: `Watchlist item deleted successfully!`,
        type: "success",
      });
    } catch (e) {
      toaster.create({
        title: e instanceof Error ? e.message : "Watchlist item delete failed.",
        type: "error",
      });
    }
  };

  if (page.loading && !itemsConnection) return <Text>Loading items...</Text>;
  if (page.error) return <Text color="red.500">{page.error.message}</Text>;
  if (!itemsConnection)
    return <Text color="red.500">Unable to load watchlist items.</Text>;

  return (
    <Stack>
      <Table.Root striped>
        <Table.Header>
          <Table.Row>
            <Table.ColumnHeader>Name</Table.ColumnHeader>
            <Table.ColumnHeader>ISIN</Table.ColumnHeader>
            <Table.ColumnHeader textAlign="end"></Table.ColumnHeader>
          </Table.Row>
        </Table.Header>
        <Table.Body>
          {(itemsConnection.nodes ?? []).map((item) => (
            <Table.Row key={item.id}>
              <Table.Cell>
                {item.isin > 0 ? (
                  <Button asChild variant="plain" p="0" height="auto">
                    <Link
                      href={`/etfs/isin/${item.isin}?theme=${encodeURIComponent(getEtfTheme(item.themeId))}`}
                    >
                      {item.name}
                    </Link>
                  </Button>
                ) : item.stockSymbol ? (
                  <Button asChild variant="plain" p="0" height="auto">
                    <Link href={`/stocks/${encodeURIComponent(item.stockSymbol)}`}>
                      {item.name}
                    </Link>
                  </Button>
                ) : item.lazyPortfolioId ? (
                  <Button asChild variant="plain" p="0" height="auto">
                    <Link href={`/lazy-portfolios/${item.lazyPortfolioId}`}>
                      {item.name}
                    </Link>
                  </Button>
                ) : (
                  item.name
                )}
              </Table.Cell>
              <Table.Cell>{item.isin ?? item.ticker}</Table.Cell>
              <Table.Cell textAlign="end">
                <Flex gap="4" justify="flex-end">
                  <IconButton
                    size="sm"
                    variant="outline"
                    color="red.300"
                    aria-label="Delete ETF from watchlist"
                    onClick={() => handleDelete(watchlist.id, item.id)}
                  >
                    <Tooltip content="Delete item">
                      <LuPencilOff />
                    </Tooltip>
                  </IconButton>
                </Flex>
              </Table.Cell>
            </Table.Row>
          ))}
        </Table.Body>
      </Table.Root>
      {(cursors.length > 1 || itemsConnection.pageInfo.hasNextPage) && (
        <Stack
          direction="row"
          aria-label={`${watchlist.name} items pagination`}
        >
          <Button
            disabled={cursors.length === 1 || page.loading}
            onClick={() => setCursors((pages) => pages.slice(0, -1))}
          >
            Previous page
          </Button>
          <Button
            disabled={
              !itemsConnection.pageInfo.hasNextPage ||
              !itemsConnection.pageInfo.endCursor ||
              page.loading
            }
            onClick={() => {
              const cursor = itemsConnection.pageInfo.endCursor;
              if (cursor) setCursors((pages) => [...pages, cursor]);
            }}
          >
            Next page
          </Button>
        </Stack>
      )}
      <div>&nbsp;</div>
    </Stack>
  );
};
