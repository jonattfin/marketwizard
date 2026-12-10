"use client";

import { useQuery } from "@apollo/client/react";
import { Button, HStack, Text } from "@chakra-ui/react";
import { useState } from "react";
import { LazyPortfolioHoldingsDocument } from "@/gql/generated";
import { normalizeLazyItemType } from "@/shared/api-data";

export function useHoldingsPage(id: number) {
  const [cursors, setCursors] = useState<(string | null)[]>([null]);
  const query = useQuery(LazyPortfolioHoldingsDocument, {
    variables: { id, first: 10, after: cursors[cursors.length - 1] },
  });
  const connection = query.data?.lazyPortfolioById?.holdingsConnection;
  const data = connection
    ? {
        ...connection,
        nodes: (connection.nodes ?? []).map((item) => ({
          ...item,
          type: normalizeLazyItemType(item.type),
        })),
      }
    : undefined;
  return { ...query, data, cursors, setCursors };
}

export function HoldingsPageControls({
  page,
}: {
  page: ReturnType<typeof useHoldingsPage>;
}) {
  if (!page.data) return null;
  return (
    <HStack aria-label="Holdings pagination">
      <Button
        disabled={page.loading || page.cursors.length === 1}
        onClick={() => page.setCursors((cursors) => cursors.slice(0, -1))}
      >
        Previous
      </Button>
      <Text>
        Page {page.cursors.length} · {page.data.totalCount} holdings
      </Text>
      <Button
        disabled={
          page.loading ||
          !page.data.pageInfo.hasNextPage ||
          !page.data.pageInfo.endCursor
        }
        onClick={() => {
          const cursor = page.data?.pageInfo.endCursor;
          if (cursor) page.setCursors((cursors) => [...cursors, cursor]);
        }}
      >
        Next
      </Button>
    </HStack>
  );
}
