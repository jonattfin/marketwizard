"use client";

import type { WatchListType } from "@/shared/types";
import {
  Flex,
  IconButton,
  Stack,
  Table,
} from "@chakra-ui/react";
import { useState } from "react";
import { LuPencilOff } from "react-icons/lu";
import { Tooltip } from "@/components/ui/tooltip";
import { queryClient } from "@/shared/queryClient";
import { toaster } from "@/components/ui/toaster";
import { WATCHLIST_PAGE_SIZE, WatchlistPagination } from "@/app/watchlist/components/watchlist-pagination";
import { paginate } from "@/shared/pagination";
import { apiRequest } from "@/shared/api";

export type WatchlistTableType = {
  watchlist: WatchListType;
};

export const WatchlistTable = ({ watchlist }: WatchlistTableType) => {
  const [page, setPage] = useState(1);
  const { currentPage, items } = paginate(watchlist.items, page, WATCHLIST_PAGE_SIZE);

  const handleDelete = async (id: string, itemId: string) => {
    try {
      await apiRequest(`/api/watchlists/${id}/items/${itemId}`, {
        method: "DELETE",
      });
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
          {items.map((item) => (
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
      <WatchlistPagination
        count={watchlist.items.length}
        page={currentPage}
        onPageChange={setPage}
        label={`${watchlist.name} items pagination`}
      />
      <div>&nbsp;</div>
    </Stack>
  );
};
