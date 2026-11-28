"use client";

import { useState } from "react";
import { paginate } from "../../../shared/pagination";
import { PageControls } from "../../../shared/page-controls";

export const dashboardPageSize = 10;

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
