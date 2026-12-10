"use client";

import { Button, Flex, IconButton, Stack, Table, Text } from "@chakra-ui/react";
import { useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { LuPencilOff } from "react-icons/lu";
import { WATCHLIST_PAGE_SIZE } from "@/app/watchlist/components/watchlist-pagination";
import { getWatchlistItemsPage, type WatchlistSummary } from "@/app/watchlist/watchlist-connection";
import { toaster } from "@/components/ui/toaster";
import { Tooltip } from "@/components/ui/tooltip";
import { removeWatchlistItem } from "@/shared/graphql";
import { queryClient } from "@/shared/queryClient";

export type WatchlistTableType = {
  watchlist: WatchlistSummary;
};

export const WatchlistTable = ({ watchlist }: WatchlistTableType) => {
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const after = cursors[cursors.length - 1];
  const page = useQuery({
    queryKey: ["watchlists", "items", watchlist.id, after],
    queryFn: () => getWatchlistItemsPage(watchlist.id, WATCHLIST_PAGE_SIZE, after),
  });

  const handleDelete = async (id: string, itemId: string) => {
    try {
      await removeWatchlistItem(id, itemId);
      setCursors([null]);
      await queryClient.invalidateQueries({ queryKey: ["watchlists"] });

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

  if (page.isPending) return <Text>Loading items...</Text>;
  if (page.error) return <Text color="red.500">{page.error.message}</Text>;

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
          {page.data.nodes.map((item) => (
            <Table.Row key={item.id}>
              <Table.Cell>{item.name}</Table.Cell>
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
      {(cursors.length > 1 || page.data.pageInfo.hasNextPage) && (
        <Stack direction="row" aria-label={`${watchlist.name} items pagination`}>
          <Button disabled={cursors.length === 1 || page.isFetching} onClick={() => setCursors((pages) => pages.slice(0, -1))}>Previous page</Button>
          <Button disabled={!page.data.pageInfo.hasNextPage || !page.data.pageInfo.endCursor || page.isFetching} onClick={() => {
            const cursor = page.data.pageInfo.endCursor;
            if (cursor) setCursors((pages) => [...pages, cursor]);
          }}>Next page</Button>
        </Stack>
      )}
      <div>&nbsp;</div>
    </Stack>
  );
};
