"use client";

import { useQuery } from "@apollo/client/react";
import { Button, Center, Text } from "@chakra-ui/react";
import { useState } from "react";
import { DashboardPageDocument } from "@/gql/generated";
import { PageControls } from "../../../shared/page-controls";
import { paginate } from "../../../shared/pagination";
import {
  type DashboardList,
  getDashboardPageData,
} from "../dashboard-connection";

export const dashboardPageSize = 10;

export function useDashboardCursor<T>(
  list: DashboardList,
  countries: string[] = [],
  period?: string,
) {
  const identity = JSON.stringify([list, countries, period]);
  const [state, setState] = useState<{
    identity: string;
    cursors: (string | null)[];
  }>({ identity, cursors: [null] });
  if (state.identity !== identity) setState({ identity, cursors: [null] });
  const cursors = state.identity === identity ? state.cursors : [null];
  const after = cursors[cursors.length - 1];
  const query = useQuery(DashboardPageDocument, {
    variables: {
      first: 10,
      after,
      countries,
      period: period ?? "",
      indices: list === "indices",
      news: list === "topNews",
      sectors: list === "sectorPerformance",
      gainers: list === "topGainers",
      losers: list === "topLosers",
      topIndustries: list === "topIndustries",
      worstIndustries: list === "worstIndustries",
    },
    notifyOnNetworkStatusChange: false,
  });
  const data = getDashboardPageData<T>(query.data, list);
  const next = () => {
    const cursor = data?.pageInfo.endCursor;
    if (data?.pageInfo.hasNextPage && cursor)
      setState({ identity, cursors: [...cursors, cursor] });
  };
  const previous = () => {
    if (cursors.length > 1)
      setState({ identity, cursors: cursors.slice(0, -1) });
  };
  return {
    ...query,
    data,
    isPending: query.loading && !query.data,
    currentPage: cursors.length,
    next,
    previous,
  };
}

export function DashboardCursorControls({
  currentPage,
  hasNextPage,
  next,
  previous,
}: {
  currentPage: number;
  hasNextPage: boolean;
  next: () => void;
  previous: () => void;
}) {
  if (currentPage === 1 && !hasNextPage) return null;
  return (
    <Center mt="4" gap="2">
      <Button size="xs" disabled={currentPage === 1} onClick={previous}>
        Previous
      </Button>
      <Text fontSize="xs">Page {currentPage}</Text>
      <Button size="xs" disabled={!hasNextPage} onClick={next}>
        Next
      </Button>
    </Center>
  );
}

export function DashboardCursorError({
  currentPage,
  previous,
  message,
}: {
  currentPage: number;
  previous: () => void;
  message: string;
}) {
  return (
    <>
      <Text role="alert">{message}</Text>
      {currentPage > 1 && (
        <Button size="xs" onClick={previous}>
          Previous page
        </Button>
      )}
    </>
  );
}

export function useDashboardPagination<T>(items: T[]) {
  const [page, setPage] = useState(1);
  const result = paginate(items, page, dashboardPageSize);
  return { ...result, count: items.length, setPage };
}

export function DashboardPagination({
  count,
  currentPage,
  setPage,
}: {
  count: number;
  currentPage: number;
  setPage: (page: number) => void;
}) {
  return (
    <PageControls
      count={count}
      page={currentPage}
      pageSize={dashboardPageSize}
      onPageChange={setPage}
    />
  );
}
