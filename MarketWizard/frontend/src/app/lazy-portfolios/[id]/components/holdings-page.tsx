"use client";

import { Button, HStack, Text } from "@chakra-ui/react";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import { useState } from "react";
import { getHoldingsConnection } from "@/app/lazy-portfolios/[id]/holdings-connection";

export function useHoldingsPage(id: number) {
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const query = useQuery({
    queryKey: ["lazy-portfolio-holdings", id, cursors[cursors.length - 1]],
    queryFn: () => getHoldingsConnection(id, 10, cursors[cursors.length - 1]),
    placeholderData: keepPreviousData,
  });
  return { ...query, cursors, setCursors };
}

export function HoldingsPageControls({ page }: { page: ReturnType<typeof useHoldingsPage> }) {
  if (!page.data) return null;
  return (
    <HStack aria-label="Holdings pagination">
      <Button disabled={page.isPlaceholderData || page.cursors.length === 1} onClick={() => page.setCursors((cursors) => cursors.slice(0, -1))}>Previous</Button>
      <Text>Page {page.cursors.length} · {page.data.totalCount} holdings</Text>
      <Button disabled={page.isPlaceholderData || !page.data.pageInfo.hasNextPage || !page.data.pageInfo.endCursor} onClick={() => {
        const cursor = page.data?.pageInfo.endCursor;
        if (cursor) page.setCursors((cursors) => [...cursors, cursor]);
      }}>Next</Button>
    </HStack>
  );
}